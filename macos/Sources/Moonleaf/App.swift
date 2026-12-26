// App.swift
// The desktop companion window, its status item, menus and render loop.
// Windows used a layered WinForms window updated through UpdateLayeredWindow;
// here an AppKit borderless window draws the same 224x180 buffer with nearest
// neighbour scaling, and the idle timer runs at 3.3 fps.

import Foundation
import AppKit

final class PixelView: NSView {
    var image: CGImage?
    weak var controller: AppController?
    private var grab = NSPoint.zero
    private var moved = false

    override var isOpaque: Bool { return false }
    override func acceptsFirstMouse(for event: NSEvent?) -> Bool { true }
    override var acceptsFirstResponder: Bool { return true }

    /// The frame is drawn with nearest-neighbour scaling and no antialiasing,
    /// which is verifiable offscreen. A layer hand-off was cheaper but compositor
    /// filtering cannot be checked without screen capture, so sharpness wins.
    func show(_ image: CGImage?) {
        self.image = image
        needsDisplay = true
    }

    override func draw(_ dirtyRect: NSRect) {
        guard let ctx = NSGraphicsContext.current?.cgContext else { return }
        ctx.clear(bounds)
        guard let image else { return }
        ctx.interpolationQuality = .none
        ctx.setShouldAntialias(false)
        ctx.draw(image, in: bounds)
    }

    override func mouseDown(with event: NSEvent) {
        grab = event.locationInWindow
        moved = false
    }

    override func mouseDragged(with event: NSEvent) {
        guard let now = window?.convertPoint(toScreen: event.locationInWindow) else { return }
        if !moved {
            let dx = now.x - (grab.x + (window?.frame.minX ?? 0))
            let dy = now.y - (grab.y + (window?.frame.minY ?? 0))
            if abs(dx) < 3 && abs(dy) < 3 { return }
            moved = true
        }
        window?.setFrameOrigin(NSPoint(x: now.x - grab.x, y: now.y - grab.y))
    }

    override func mouseUp(with event: NSEvent) {
        if moved {
            controller?.rememberPosition()
            return
        }
        // Convert to art coordinates, the same mapping Window.cs used for clicks.
        let p = convert(event.locationInWindow, from: nil)
        let units = CGFloat(controller?.options.pixelScale ?? 4)
        let ax = Int(p.x * 2 / units) - Library.X
        let ay = Int((bounds.height - p.y) * 2 / units) - Library.Y
        controller?.click(x: ax, y: ay, right: false)
    }

    private var lastScroll = -Double.infinity
    override func scrollWheel(with event: NSEvent) {
        let p = convert(event.locationInWindow, from: nil)
        let units = CGFloat(controller?.options.pixelScale ?? 4)
        let x = Int(p.x * 2 / units) - Library.X
        let y = Int((bounds.height - p.y) * 2 / units) - Library.Y
        guard AppController.hitsRadio(x, y), event.scrollingDeltaY != 0,
              event.momentumPhase.isEmpty,
              !event.hasPreciseScrollingDeltas || event.timestamp - lastScroll > 0.25 else { return }
        lastScroll = event.timestamp
        controller?.tune(event.scrollingDeltaY > 0 ? -1 : 1)
    }

    override func rightMouseDown(with event: NSEvent) {
        controller?.showMenu(at: event)
    }

    override func keyDown(with event: NSEvent) {
        if event.keyCode == 53 { controller?.hideLibrary() }
    }
}

final class CompanionWindow: NSWindow {
    override var canBecomeKey: Bool { return true }
    override var canBecomeMain: Bool { return false }
}

final class AppController: NSObject, NSApplicationDelegate, NSMenuDelegate {
    let options = Options()
    let art = Library()
    private(set) var activity = Activity()
    let signals = Signals()
    let radio = Radio()

    var window: CompanionWindow!
    var view: PixelView!
    private var statusItem: NSStatusItem?
    private var timer: Timer?
    private var frame = 0
    private var summonFrame = 0
    private var ambient = 0
    private var tick = 0
    private var nextPose = Date.distantPast
    private var previousPose: [Mood: Int] = [:]
    private var artSubject = -1
    private var scene: (mood: Mood, variant: Int)?
    private var pinnedPose: Int?
    private var pinned: (mood: Mood, expires: Date)?
    private let desk = Desk()
    private var chosenPose: Int?
    private var lamp: Bool?
    private var lastActive = Date()
    private var forwarding: FileLock?
    private var incoming: AstraInbox?
    private var ledgerPanel: NSPanel?

    private func showLedger() {
        if let panel = ledgerPanel, panel.isVisible { panel.orderOut(nil); return }
        let page = LedgerPage(frame: NSRect(x: 0, y: 0, width: 696, height: 602))
        let panel = NSPanel(contentRect: page.frame, styleMask: [.titled, .closable, .resizable], backing: .buffered, defer: false)
        panel.title = "Moonleaf Ledger"
        panel.titleVisibility = .hidden
        panel.titlebarAppearsTransparent = true
        panel.styleMask.insert(.fullSizeContentView)
        panel.isReleasedWhenClosed = false
        panel.level = window.level
        panel.contentMinSize = NSSize(width: 468, height: 460)
        panel.setFrameAutosaveName("MoonleafLedger")
        page.autoresizingMask = [.width, .height]
        panel.contentView = page
        page.refresh = { [weak self, weak page] in
            guard let self = self, self.forwarding != nil else {
                page?.data = Ledger(notice: "Turn on Connect to Hermes")
                return
            }
            let home = URL(fileURLWithPath: self.hermesLog).deletingLastPathComponent().deletingLastPathComponent()
            page?.data = Ledger.read(home.appendingPathComponent("state.db").path)
        }
        page.library = { [weak self, weak panel] in
            panel?.orderOut(nil)
            self?.window.makeKeyAndOrderFront(nil)
        }
        ledgerPanel = panel
        page.refresh?()
        if !panel.setFrameUsingName("MoonleafLedger") { panel.center() }
        panel.makeKeyAndOrderFront(nil)
    }

    private var lettersUp = false

    static func shouldSleep(_ quiet: TimeInterval) -> Bool { quiet >= 1800 }

    private func syncForwarding() {
        let enabled = options.letters && window.isVisible && !window.isMiniaturized && !NSApp.isHidden
        if enabled == (forwarding != nil) { return }
        if enabled {
            guard let lock = FileLock(path: FileLock.forwarding), lock.tryLock() else { return }
            guard lock.beginSession() else { lock.unlock(); return }
            forwarding = lock
            signals.poll(Activity(), Date.timeIntervalSinceReferenceDate)
            #if !FAMILIAR_TEST
            incoming = AstraInbox()
            tail = Tail(hermesLog)
            #endif
        } else {
            ledgerPanel?.close()
            forwarding?.unlock()
            forwarding = nil
            tail = nil
            incoming = nil
            activity = Activity()
            lettersUp = false
        }
        desk.setEnabled(enabled)
    }

    @objc private func toggleForwarding() {
        options.letters.toggle()
        options.save()
        step()
    }

    func applicationWillTerminate(_ notification: Notification) {
        forwarding?.unlock()
        forwarding = nil
        desk.setEnabled(false)
    }
    private var lastMood: Mood = .idle
    private var tail: Tail?

    private var hermesLog: String {
        return FileManager.default.homeDirectoryForCurrentUser
            .appendingPathComponent(".hermes/logs/agent.log").path
    }

    func applicationDidFinishLaunching(_ notification: Notification) {
        NSApp.setActivationPolicy(.accessory)
        art.theme = options.theme
        art.station = options.station
        art.prepare()

        let w = CGFloat(Library.W * options.pixelScale / 2)
        let h = CGFloat(Library.H * options.pixelScale / 2)
        window = CompanionWindow(contentRect: NSRect(x: 0, y: 0, width: w, height: h),
                                 styleMask: [.borderless], backing: .buffered, defer: false)
        window.isOpaque = false
        window.backgroundColor = .clear
        window.hasShadow = false
        window.level = options.keepOnTop ? .floating : .normal
        window.collectionBehavior = [.canJoinAllSpaces, .stationary, .ignoresCycle]
        window.hidesOnDeactivate = false
        window.isMovableByWindowBackground = false
        window.ignoresMouseEvents = false

        view = PixelView(frame: NSRect(x: 0, y: 0, width: w, height: h))
        view.wantsLayer = true
        view.controller = self
        window.contentView = view

        let saved = Prefs.readLines(Prefs.windowFile)
        if saved.count > 10 { lamp = Bool(saved[10].lowercased()) }
        restorePosition()
        window.orderFrontRegardless()

        let item = NSStatusBar.system.statusItem(withLength: NSStatusItem.variableLength)
        if let button = item.button {
            button.image = statusImage()
            button.image?.isTemplate = false
            button.toolTip = "Hermes-chan · Moonleaf Library"
        }
        let menu = NSMenu()
        menu.delegate = self
        item.menu = menu
        statusItem = item

        radio.onChange = { [weak self] in self?.refreshRadioState() }

        let t = Timer(timeInterval: 0.30, repeats: true) { [weak self] _ in self?.step() }
        t.tolerance = 0.12
        RunLoop.main.add(t, forMode: .common)
        timer = t
        step()
    }

    func applicationShouldHandleReopen(_ sender: NSApplication, hasVisibleWindows flag: Bool) -> Bool {
        if !window.isVisible { hideAction() }
        return true
    }

    // MARK: - Render loop

    private func step() {
        tick += 1
        let now = Date()
        let stamp = now.timeIntervalSinceReferenceDate

        syncForwarding()
        let before = activity.count
        if tick % 2 == 1, let tail { tail.poll(activity, stamp) }
        if forwarding != nil && tick % 2 == 0 { signals.poll(activity, stamp) }
        if forwarding != nil && tick % 4 == 0 {
            lettersUp = FileLock.isOpen(FileLock.letterOpen) || FileLock.isOpen(FileLock.questionOpen)
        }

        #if !FAMILIAR_TEST
        if tick % 3 == 0 { incoming?.poll(now) }
        desk.poll()
        #endif
        let reaction = activity.get(stamp)
        if activity.ignorePulse(stamp) { desk.clearFinishedTool() }
        let summoned = activity.delegating(stamp) || desk.delegating
        if !summoned { summonFrame = 0 }
        else if scene?.mood == .delegating { summonFrame = frame }
        var mood = summoned ? Mood.delegating : (desk.mood ?? reaction)
        if before != activity.count || summoned || desk.mood != nil || reaction == .approval || lettersUp { lastActive = now }
        
        if let p = pinned, now < p.expires { mood = p.0 }
        else if pinned != nil { pinned = nil; scene = nil }

        if pinned == nil {
            chosenPose = nil
            pinnedPose = nil
        }
        // Independent of Hermes's outgoing child lease. Review UI always wins.
        let ending = incoming?.outcome ?? ""
        art.astraCount = incoming?.count ?? 0
        if art.astraCount > 0 || !ending.isEmpty {
            lastActive = now
            if pinned == nil && reaction != .permission { mood = .incoming }
        }
        if reaction == .permission { mood = .permission }
        if lettersUp || reaction == .approval { mood = .approval }
        let sleeping = mood == .idle && pinned == nil && Self.shouldSleep(now.timeIntervalSince(lastActive))
        if sleeping { mood = .resting }
        if desk.mood == .permission { mood = .permission }
        if !window.isVisible { schedule(interval: 0.30); return }
        lastMood = mood
        let poses = Library.poseCount(mood)
        if sleeping { art.variant = 3 }
        else if pinned?.0 == mood, let chosenPose { art.variant = chosenPose }
        else if mood == .delegating { art.variant = 0 }
        else if pinned == nil && mood == .study { art.variant = activity.studyPose % poses }
        else if pinned?.0 == mood, let held = pinnedPose { art.variant = held }
        else if scene?.mood != mood || now >= nextPose || (mood == .art && artSubject != activity.artPose)
                    || (mood == .resting && art.variant == 3) {
            let last = previousPose[mood]
            if mood == .art && pinned == nil {
                artSubject = activity.artPose
                art.variant = Int.random(in: 0..<poses) == 0 ? poses - 1 : artSubject
            } else if mood == .composing {
                art.variant = ((last ?? -1) + 1) % poses
            } else {
                repeat { art.variant = Int.random(in: 0..<poses) }
                while (poses > 1 && art.variant == last) || (mood == .resting && art.variant == 3)
            }
            previousPose[mood] = art.variant
            if pinned?.0 == mood { pinnedPose = art.variant }
            nextPose = now.addingTimeInterval(mood == .idle ? 14 : mood == .resting ? 19 :
                                             mood == .thinking || mood == .composing ? 6 : 8)
        }

        art.theme = options.theme
        art.station = options.station
        art.daylight = Library.lightAt(now)
        art.playing = radio.isPlaying
        art.lampOn = lamp ?? !isNight(now)
        art.shift = 0

        let still = (mood == .idle && art.variant < 7 && art.variant != 5) || mood == .resting
        // Like ChangeScene/Peek on Windows, a new scene or pose starts at frame
        // zero. Without this a click reaction resumed the global counter at an
        // arbitrary phase and looped mid-gesture instead of playing in full.
        let result = mood == .incoming && pinned == nil ? ending : ""
        if scene?.mood != mood || scene?.variant != art.variant || art.astraResult != result {
            art.astraResult = result
            scene = (mood, art.variant)
            frame = mood == .delegating ? summonFrame : 0
        }
        ambient += still ? 1 : 2
        art.Draw(mood, frame, ambient)
        if options.crt {
            view.show(art.bitmap(scale: max(1, options.units / 2), crt: true))
        } else {
            view.show(art.bitmap(scale: 1))
        }
        frame += 1

        schedule(interval: still ? 0.30 : 0.125)
        if tick % 300 == 0 { statusItem?.button?.image = statusImage() }
    }

    private var currentInterval: Double = 0.30

    private func schedule(interval: Double) {
        guard abs(currentInterval - interval) > 0.001 else { return }
        currentInterval = interval
        timer?.invalidate()
        let t = Timer(timeInterval: interval, repeats: true) { [weak self] _ in self?.step() }
        t.tolerance = interval * 0.4
        RunLoop.main.add(t, forMode: .common)
        timer = t
    }

    private func isNight(_ date: Date) -> Bool {
        return Library.lightAt(date) == 4
    }

    // MARK: - Interaction

    func click(x: Int, y: Int, right: Bool) {
        lastActive = Date()
        if abs(x - 88) <= 10 && abs(y + 17) <= 10 {
            cycleLibraryScale()
            return
        }
        if (121...135).contains(x) && (124...151).contains(y) { showLedger(); return }
        if abs(x - 88) <= 9 && abs(y - 132) <= 9 {
            setTheme(options.theme >= Library.automaticTheme ? 0 : (options.theme + 1) % Library.automaticTheme)
            return
        }
        if Self.hitsRadio(x, y) {
            if (3...16).contains(x) && (90...108).contains(y) { tune(1) }
            else { toggleRadio() }
            return
        }
        // The calico: pats.
        if x >= 130 && x <= 185 && y >= 77 && y <= 115 {
            pin(.pet)
            return
        }
        // Teacup on the desk.
        if x >= 34 && x <= 60 && y >= 100 && y <= 122 {
            pin(.tea)
            return
        }
        // The lamp toggles the room light.
        if abs(x - 33) <= 13 && (69...103).contains(y) {
            toggleLamp()
            return
        }
        if right { return }
        pin(.hello)
    }

    @objc private func toggleLamp() {
        lamp = !art.lampOn
        step()
        rememberPosition()
    }

    private func pin(_ m: Mood) {
        pinned = (m, Date().addingTimeInterval(3.3))
        chosenPose = nil
        pinnedPose = nil
        scene = nil
        lastMood = .idle
        step()
    }

    static func hitsRadio(_ x: Int, _ y: Int) -> Bool {
        ((-19...20).contains(x) && (81...115).contains(y)) ||
        ((-21 ... -10).contains(x) && (64...83).contains(y))
    }

    func tune(_ delta: Int) {
        lastActive = Date()
        let count = RadioChannel.names.count
        options.station = (options.station + delta + count) % count
        options.save()
        if radio.isPlaying { radio.start(station: options.station) }
        step()
    }

    @objc private func toggleRadio() {
        radio.setVolume(Float(options.volume) / 100)
        radio.toggle(station: options.station)
        step()
    }

    @objc private func toggleTop() {
        options.keepOnTop.toggle()
        window.level = options.keepOnTop ? .floating : .normal
        rememberPosition()
    }

    private func refreshRadioState() {
        statusItem?.button?.image = statusImage()
    }

    func hideLibrary() {
        window.orderOut(nil)
        syncForwarding()
        statusItem?.button?.appearsDisabled = true
    }

    func rememberPosition() {
        var lines = Prefs.readLines(Prefs.windowFile)
        while lines.count < 13 { lines.append("0") }
        lines[0] = String(Int(window.frame.minX))
        lines[1] = String(Int(window.frame.minY))
        lines[2] = String(options.units / 2)
        lines[3] = options.keepOnTop ? "True" : "False"
        lines[10] = art.lampOn ? "True" : "False"
        lines[11] = String(options.units)
        lines[12] = options.crt ? "True" : "False"
        Prefs.writeLines(Prefs.windowFile, lines)
    }

    private func restorePosition() {
        let lines = Prefs.readLines(Prefs.windowFile)
        let screen = NSScreen.main?.visibleFrame ?? NSRect(x: 0, y: 0, width: 1440, height: 900)
        var x = screen.maxX - window.frame.width - 40
        var y = screen.minY + 40
        if lines.count >= 2, let lx = Double(lines[0]), let ly = Double(lines[1]) {
            x = lx; y = ly
        }
        x = max(screen.minX, min(x, screen.maxX - window.frame.width))
        y = max(screen.minY, min(y, screen.maxY - window.frame.height))
        window.setFrameOrigin(NSPoint(x: x, y: y))
    }

    private func statusImage() -> NSImage? {
        // A 36px portrait, cut from the live frame so the tray matches the room.
        let art = Library()
        art.theme = options.theme
        art.prepare()
        art.playing = radio.isPlaying
        art.Draw(.idle, 12, 12)
        guard let crop = art.bitmap(scale: 1) else { return nil }
        let rect = CGRect(x: 64 + Library.X, y: 40, width: 44, height: 44)
        guard let cg = crop.cropping(to: rect) else { return nil }
        let img = NSImage(cgImage: cg, size: NSSize(width: 22, height: 22))
        return img
    }

    // MARK: - Menus

    func showMenu(at event: NSEvent) {
        let menu = buildMenu()
        NSMenu.popUpContextMenu(menu, with: event, for: view)
    }

    func menuNeedsUpdate(_ menu: NSMenu) {
        let fresh = buildMenu()
        menu.removeAllItems()
        for item in fresh.items { fresh.removeItem(item); menu.addItem(item) }
    }

    private func buildMenu() -> NSMenu {
        let menu = NSMenu()

        let link = menu.addItem(withTitle: "Connect to Hermes", action: #selector(toggleForwarding), keyEquivalent: "")
        link.target = self
        link.state = options.letters ? .on : .off
        menu.addItem(desk.menuItem())
        let top = menu.addItem(withTitle: "Always on top", action: #selector(toggleTop), keyEquivalent: "")
        top.target = self
        top.state = options.keepOnTop ? .on : .off
        let light = menu.addItem(withTitle: "Desk lamp", action: #selector(toggleLamp), keyEquivalent: "")
        light.target = self
        light.state = art.lampOn ? .on : .off
        let crtItem = menu.addItem(withTitle: "CRT pixel filter", action: #selector(toggleCrt), keyEquivalent: "")
        crtItem.target = self
        crtItem.state = options.crt ? .on : .off
        let palettes = NSMenuItem(title: "Palette", action: nil, keyEquivalent: "")
        let paletteMenu = NSMenu()
        for (i, name) in Library.themeTitles.enumerated() {
            let item = NSMenuItem(title: name, action: #selector(chooseTheme(_:)), keyEquivalent: "")
            item.target = self
            item.tag = i
            item.state = options.theme == i ? .on : .off
            paletteMenu.addItem(item)
        }
        palettes.submenu = paletteMenu
        menu.addItem(palettes)

        let sizeItem = NSMenuItem(title: "Library size", action: nil, keyEquivalent: "")
        let sizeMenu = NSMenu()
        sizeMenu.autoenablesItems = false
        for units in Options.libraryScales {
            let item = NSMenuItem(title: "\(units / 2)×   ·   \(Library.W * units / 2) × \(Library.H * units / 2)",
                                  action: #selector(chooseUnits(_:)), keyEquivalent: "")
            item.target = self
            item.isEnabled = fits(units)
            item.tag = units
            item.state = options.units == units ? .on : .off
            sizeMenu.addItem(item)
        }
        sizeItem.submenu = sizeMenu
        menu.addItem(sizeItem)

        let radioItem = NSMenuItem(title: radio.isPlaying ? "Radio · " + radio.label : "Radio", action: nil, keyEquivalent: "")
        let radioMenu = NSMenu()
        for (i, name) in RadioChannel.names.enumerated() {
            let item = NSMenuItem(title: name, action: #selector(chooseStation(_:)), keyEquivalent: "")
            item.target = self
            item.tag = i
            item.state = (options.station == i) ? .on : .off
            radioMenu.addItem(item)
        }
        radioMenu.addItem(.separator())
        radioMenu.autoenablesItems = false
        let power = radioMenu.addItem(withTitle: radio.isPlaying ? "Stop radio" : "Play radio", action: #selector(toggleRadio), keyEquivalent: "")
        power.target = self
        let volume = NSMenu()
        radioMenu.addItem(withTitle: "Radio volume", action: nil, keyEquivalent: "").submenu = volume
        for value in [15, 30, 50, 70, 85, 100] {
            let item = volume.addItem(withTitle: "\(value)%", action: #selector(changeVolume(_:)), keyEquivalent: "")
            item.target = self
            item.tag = value
            item.state = options.volume == value ? .on : .off
        }
        let next = NSMenuItem(title: "Next piece", action: #selector(skipTrack), keyEquivalent: "")
        next.target = self
        next.isEnabled = radio.isPlaying
        radioMenu.addItem(next)
        let prev = radioMenu.addItem(withTitle: "Previous piece", action: #selector(previousTrack), keyEquivalent: "")
        prev.target = self
        prev.isEnabled = radio.isPlaying
        radioItem.submenu = radioMenu
        menu.addItem(radioItem)

        let anim = NSMenuItem(title: "Animations", action: nil, keyEquivalent: "")
        let animMenu = NSMenu()
        let auto = NSMenuItem(title: "Follow Hermes", action: #selector(resumeAuto), keyEquivalent: "")
        auto.target = self
        auto.state = pinned == nil ? .on : .off
        animMenu.addItem(auto)
        animMenu.addItem(.separator())
        let computer = NSMenu()
        for (i, name) in Library.moodLabels.enumerated() {
            guard let m = Mood(rawValue: i) else { continue }
            let count = Library.poseCount(m)
            let group = NSMenu()
            if !m.computer { animMenu.addItem(withTitle: name, action: nil, keyEquivalent: "").submenu = group }
            for v in 0..<count {
                let title = m.computer ? name : Library.poseTitle(i, v)
                let item = NSMenuItem(title: title, action: #selector(playMood(_:)), keyEquivalent: "")
                item.target = self
                item.representedObject = [i, v]
                item.state = (pinned?.0 == m && chosenPose == v) ? .on : .off
                (m.computer ? computer : group).addItem(item)
            }
        }
        animMenu.addItem(withTitle: "Computer use", action: nil, keyEquivalent: "").submenu = computer
        anim.submenu = animMenu
        menu.addItem(anim)

        menu.addItem(.separator())
        let sample = NSMenuItem(title: "Sample approval letter…", action: #selector(showSampleLetter), keyEquivalent: "")
        sample.target = self
        menu.addItem(sample)
        let openNotes = NSMenuItem(title: "Show app in Finder…", action: #selector(openFolder), keyEquivalent: "")
        openNotes.target = self
        menu.addItem(openNotes)

        menu.addItem(.separator())
        let hide = NSMenuItem(title: window.isVisible ? "Hide library" : "Show library", action: #selector(hideAction), keyEquivalent: "")
        hide.target = self
        menu.addItem(hide)
        let quit = NSMenuItem(title: "Quit Moonleaf", action: #selector(quit), keyEquivalent: "q")
        quit.target = self
        menu.addItem(quit)
        return menu
    }

    @objc private func chooseTheme(_ sender: NSMenuItem) {
        setTheme(sender.tag)
    }

    @objc private func toggleCrt() {
        options.crt.toggle()
        rememberPosition()
        step()
    }

    private func setTheme(_ value: Int) {
        options.theme = value
        options.save()
        art.lastTheme = -1
        step()
    }

    @objc private func chooseUnits(_ sender: NSMenuItem) {
        resizeLibrary(sender.tag)
    }

    private func cycleLibraryScale() {
        let scales = Options.libraryScales
        let start = scales.firstIndex(of: options.units) ?? 1
        for step in 1...scales.count {
            let candidate = scales[(start + step) % scales.count]
            if fits(candidate) {
                resizeLibrary(candidate)
                return
            }
        }
    }

    private func fits(_ units: Int) -> Bool {
        guard let screen = window.screen ?? NSScreen.main else { return false }
        return CGFloat(Library.W * units / 2) <= screen.visibleFrame.width &&
               CGFloat(Library.H * units / 2) <= screen.visibleFrame.height
    }

    private func resizeLibrary(_ units: Int) {
        guard fits(units) else { return }
        options.units = units
        let w = CGFloat(Library.W * options.units / 2)
        let h = CGFloat(Library.H * options.units / 2)
        let origin = window.frame.origin
        window.setContentSize(NSSize(width: w, height: h))
        view.frame = NSRect(x: 0, y: 0, width: w, height: h)
        window.setFrameOrigin(origin)
        if let visible = window.screen?.visibleFrame {
            window.setFrameOrigin(NSPoint(x: max(visible.minX,min(origin.x,visible.maxX-w)), y: max(visible.minY,min(origin.y,visible.maxY-h))))
        }
        rememberPosition()
        step()
    }

    @objc private func chooseStation(_ sender: NSMenuItem) {
        tune(sender.tag - options.station)
    }

    @objc private func changeVolume(_ sender: NSMenuItem) {
        options.volume = sender.tag
        options.save()
        radio.setVolume(Float(sender.tag) / 100)
    }

    @objc private func previousTrack() { radio.previous(); step() }

    @objc private func skipTrack() {
        radio.next()
        step()
    }

    @objc private func playMood(_ sender: NSMenuItem) {
        guard let pair = sender.representedObject as? [Int], pair.count == 2,
              let m = Mood(rawValue: pair[0]) else { return }
        lastActive = Date()
        pinned = (m, Date().addingTimeInterval(8))
        chosenPose = pair[1]
        pinnedPose = nil
        scene = nil
        step()
    }

    @objc private func resumeAuto() {
        pinned = nil
        chosenPose = nil
        pinnedPose = nil
        nextPose = .distantPast
        step()
    }

    @objc private func showSampleLetter() {
        let card = ApprovalCard(anchor: window.frame,
                                command: "Read the catalogue of spring flowers",
                                description: "Practice only. No action will run or grant permission.",
                                surface: "Library practice",
                                seconds: 120, demo: true)
        card.runModal()
    }

    @objc private func openFolder() {
        NSWorkspace.shared.selectFile(nil, inFileViewerRootedAtPath:
            Bundle.main.bundleURL.deletingLastPathComponent().path)
    }

    @objc private func hideAction() {
        if window.isVisible { hideLibrary(); return }
        window.orderFrontRegardless()
        statusItem?.button?.appearsDisabled = false
        step()
    }
    @objc private func quit() { NSApp.terminate(nil) }
}

#if FAMILIAR_TEST
extension AppController {
    func testQuiet(_ seconds: Double) { lastActive = Date().addingTimeInterval(-seconds); step() }
    var testPinned: Mood? { pinned?.mood }
    var testMood: Mood { lastMood }
    var testVariant: Int { art.variant }
    var testDrawnFrame: Int { max(0, frame - 1) }
    var testChosenPose: Int? { chosenPose }
}
#endif
