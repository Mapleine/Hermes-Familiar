// Letter.swift
// Port of src/Letter.cs and src/Question.cs.
//
// Security model preserved exactly:
//  * the plugin starts one child process per request and writes the redacted
//    fields to its private stdin pipe — never argv, never a temp file;
//  * the child answers on stdout with "<id> <digest> once|session|deny";
//  * only an exact, explicit, in-window answer grants consent; Escape, closing
//    or expiry always denies;
//  * one review at a time, serialised with a file lock (macOS stand-in for the
//    Windows named mutex).

import Foundation
import AppKit

let letterInk: UInt32 = 0x2C1B33, letterWine: UInt32 = 0x6D3045,
            letterCream: UInt32 = 0xFFF0C9, letterAmber: UInt32 = 0xFFC062

func focusHermesApp() -> Bool {
    let apps = NSWorkspace.shared.runningApplications.filter {
        guard let n = $0.localizedName?.lowercased() else { return false }
        return n.contains("hermes") && !n.contains("familiar") && !n.contains("moonleaf")
    }
    guard let app = apps.first else { return false }
    app.activate(options: [.activateAllWindows])
    return true
}

// MARK: - File locks (stand-ins for the Windows named mutex / events)

final class FileLock {
    private var fd: Int32 = -1
    private let path: String

    init?(path: String) {
        self.path = path
        fd = open(path, O_RDWR | O_CREAT, 0o600)
        if fd < 0 { return nil }
    }

    deinit { if fd >= 0 { close(fd) } }

    func tryLock() -> Bool { return flock(fd, LOCK_EX | LOCK_NB) == 0 }
    func unlock() { _ = flock(fd, LOCK_UN) }

    /// Blocking acquire with a deadline, like Mutex.WaitOne(timeout).
    @discardableResult
    func lock(timeout: Double) -> Bool {
        let deadline = Date().addingTimeInterval(max(0, timeout))
        while Date() < deadline {
            if tryLock() { return true }
            usleep(50_000)
        }
        return tryLock()
    }

    static var forwarding: String { Prefs.dir.appendingPathComponent("forwarding.lock").path }

    // File contents identify the opening. Only an exclusive live lock makes it active.
    func beginSession() -> Bool {
        let token = Array(UUID().uuidString.utf8)
        return ftruncate(fd, 0) == 0 && token.withUnsafeBytes { buf in
            pwrite(fd, buf.baseAddress!, buf.count, 0) == buf.count
        }
    }

    static func session() -> String? {
        guard let probe = FileLock(path: forwarding),
              flock(probe.fd, LOCK_SH | LOCK_NB) != 0, errno == EWOULDBLOCK,
              let value = try? String(contentsOfFile: forwarding, encoding: .utf8),
              UUID(uuidString: value) != nil else { return nil }
        return value
    }

    static var reviewDesk: String { Prefs.dir.appendingPathComponent("review.lock").path }
    static var questionDesk: String { Prefs.dir.appendingPathComponent("question.lock").path }
    static var letterOpen: String { Prefs.dir.appendingPathComponent("letter.flag").path }
    static var questionOpen: String { Prefs.dir.appendingPathComponent("question.flag").path }

    /// True when another process currently holds the flag (i.e. a card is up).
    static func isOpen(_ path: String) -> Bool {
        guard let l = FileLock(path: path) else { return false }
        if l.tryLock() {
            l.unlock()
            return false
        }
        return true
    }
}

// MARK: - Styled controls

final class InkButton: NSButton {
    var fill: NSColor = NSColor(calibratedWhite: 0.2, alpha: 1)
    var textColor: NSColor = .white
    var closure: ((InkButton) -> Void)?

    override init(frame frameRect: NSRect) {
        super.init(frame: frameRect)
        target = self
        action = #selector(fire)
    }

    required init?(coder: NSCoder) { fatalError("not used") }

    @objc private func fire() { closure?(self) }

    override func draw(_ dirtyRect: NSRect) {
        let r = bounds.insetBy(dx: 1, dy: 1)
        let active = isEnabled
        (active ? fill : NSColor(srgb: 0xEADFCD)).setFill()
        r.fill()
        NSColor(calibratedRed: 0.157, green: 0.098, blue: 0.2, alpha: 1).setStroke()
        let path = NSBezierPath(rect: r)
        path.lineWidth = 2
        path.stroke()
        let style = NSMutableParagraphStyle()
        style.alignment = .center
        style.lineBreakMode = .byTruncatingTail
        let attrs: [NSAttributedString.Key: Any] = [
            .font: NSFont.systemFont(ofSize: font?.pointSize ?? 12, weight: .bold),
            .foregroundColor: active ? textColor : NSColor(srgb: 0x705541),
            .paragraphStyle: style,
        ]
        let text = title as NSString
        let h = text.size(withAttributes: attrs).height
        text.draw(in: NSRect(x: 4, y: (r.height - h) / 2, width: r.width - 8, height: h), withAttributes: attrs)
    }

    override func hitTest(_ point: NSPoint) -> NSView? {
        return isEnabled ? super.hitTest(point) : nil
    }
}

// MARK: - Shell

final class FlippedView: NSView {
    override var isFlipped: Bool { return true }
}

class LetterCard: NSWindow {
    let zoomBaseW: CGFloat
    let zoomBaseH: CGFloat
    var zoom: CGFloat = 1
    var stamp: NSImage?
    var content: NSView!

    init(width: CGFloat, height: CGFloat, title: String) {
        zoomBaseW = width
        zoomBaseH = height
        let screen = NSScreen.main?.visibleFrame ?? NSRect(x: 0, y: 0, width: 1440, height: 900)
        var w = min(width, screen.width - 10)
        var h = min(height, screen.height - 10)
        w = max(w, 320); h = max(h, 200)
        super.init(contentRect: NSRect(x: 0, y: 0, width: w, height: h),
                   styleMask: [.borderless], backing: .buffered, defer: false)
        // Swift owns the card through runModal. AppKit's legacy close-time
        // release would over-release it during the window animation.
        isReleasedWhenClosed = false
        animationBehavior = .none
        self.title = title
        isOpaque = false
        backgroundColor = .clear
        level = .floating
        collectionBehavior = [.canJoinAllSpaces, .fullScreenAuxiliary]
        hasShadow = true
        isMovableByWindowBackground = true
        content = CardView(frame: NSRect(x: 0, y: 0, width: w, height: h))
        contentView = content
        (content as? CardView)?.owner = self
    }

    override func cancelOperation(_ sender: Any?) { close() }
    override var canBecomeKey: Bool { return true }

    /// Position next to the library, or at the screen edge when it is closed.
    func place(anchor: NSRect?) {
        let screen = NSScreen.main?.visibleFrame ?? NSRect(x: 0, y: 0, width: 1440, height: 900)
        var x: CGFloat
        var y: CGFloat
        if let a = anchor {
            x = a.minX - frame.width - 6
            if x < screen.minX { x = a.maxX + 6 }
            if x + frame.width > screen.maxX { x = screen.maxX - frame.width - 8 }
            y = a.midY - frame.height / 2
        } else {
            x = screen.maxX - frame.width - 24
            y = screen.maxY - frame.height - 24
        }
        x = max(screen.minX, min(x, screen.maxX - frame.width))
        y = max(screen.minY, min(y, screen.maxY - frame.height))
        setFrameOrigin(NSPoint(x: x, y: y))
    }

    func scaled(_ n: CGFloat) -> CGFloat { return (n * zoom).rounded() }

    /// Views laid out in base coordinates; rescaled whenever the zoom changes.
    private var tracked: [(view: NSView, rect: NSRect)] = []
    private var trackedFonts: [ObjectIdentifier: NSFont] = [:]

    func track(_ view: NSView) {
        tracked.removeAll { $0.view === view }
        tracked.append((view: view, rect: view.frame))
    }

    func zoomed(_ base: NSFont) -> NSFont {
        return NSFont(descriptor: base.fontDescriptor, size: base.pointSize * zoom) ?? base
    }

    func trackFont(_ view: NSView, _ base: NSFont) {
        trackedFonts[ObjectIdentifier(view)] = base
        (view as? NSTextField)?.font = zoomed(base)
    }

    func rescaleTracked() {
        let s = zoom
        for entry in tracked {
            if let base = trackedFonts[ObjectIdentifier(entry.view)] {
                (entry.view as? NSTextField)?.font = zoomed(base)
            }
            entry.view.frame = NSRect(x: (entry.rect.minX * s).rounded(),
                                      y: (entry.rect.minY * s).rounded(),
                                      width: (entry.rect.width * s).rounded(),
                                      height: (entry.rect.height * s).rounded())
        }
    }

    func applyZoom(_ percent: Int, anchor: NSRect?) {
        let screen = NSScreen.main?.visibleFrame ?? NSRect(x: 0, y: 0, width: 1440, height: 900)
        zoom = min(CGFloat(percent) / 100,
                   min((screen.width - 12) / zoomBaseW, (screen.height - 12) / zoomBaseH))
        let size = NSSize(width: (zoomBaseW * zoom).rounded(), height: (zoomBaseH * zoom).rounded())
        setContentSize(size)
        rescaleTracked()
        (contentView as? CardView)?.refresh()
        place(anchor: anchor)
    }

    /// Offscreen render of the card, used to check the letter's layout without
    /// a window server. Same drawing path the user sees.
    func snapshot(_ path: String) {
        guard let view = contentView else { return }
        view.layoutSubtreeIfNeeded()
        view.displayIfNeeded()
        guard let rep = view.bitmapImageRepForCachingDisplay(in: view.bounds) else { return }
        view.cacheDisplay(in: view.bounds, to: rep)
        if let data = rep.representation(using: .png, properties: [:]) {
            try? data.write(to: URL(fileURLWithPath: path))
            print("wrote \(path) \(rep.pixelsWide)x\(rep.pixelsHigh)")
        }
    }

}

final class CardView: NSView {
    weak var owner: LetterCard?
    var drawBody: ((NSRect) -> Void)?

    override var isFlipped: Bool { return true }

    func refresh() {
        needsDisplay = true
        subviews.forEach { $0.needsDisplay = true }
    }

    override func draw(_ dirtyRect: NSRect) {
        guard let card = owner else { return }
        let s = card.zoom
        func box(_ color: UInt32, _ x: CGFloat, _ y: CGFloat, _ w: CGFloat, _ h: CGFloat) {
            NSColor(srgb: color).setFill()
            NSRect(x: x * s, y: y * s, width: w * s, height: h * s).fill()
        }
        let W = card.zoomBaseW, H = card.zoomBaseH
        box(letterInk, 0, 0, W, H)
        box(letterAmber, 3, 3, W - 6, H - 6)
        box(letterWine, 6, 6, W - 12, H - 12)
        box(letterCream, 10, 10, W - 20, H - 20)
        box(letterInk, 10, 10, W - 20, 76)
        box(letterWine, 10, 86, W - 20, 4)
        for i in 0..<4 {
            let x: CGFloat = i % 2 == 0 ? 8 : W - 9
            let y: CGFloat = i < 2 ? 8 : H - 9
            for j in -6...6 {
                let w = 6 - abs(j)
                box(letterInk, x - CGFloat(w), y + CGFloat(j), CGFloat(2 * w + 1), 1)
            }
            box(letterAmber, x - 2, y - 2, 5, 5)
        }
        if let stamp = card.stamp {
            stamp.draw(in: NSRect(x: 17 * s, y: 13 * s, width: 76 * s, height: 71 * s))
        }
        drawBody?(NSRect(x: 0, y: 0, width: W, height: H))
    }
}

extension NSColor {
    convenience init(srgb hex: UInt32) {
        self.init(srgbRed: CGFloat((hex >> 16) & 255) / 255,
                  green: CGFloat((hex >> 8) & 255) / 255,
                  blue: CGFloat(hex & 255) / 255, alpha: 1)
    }
}

// MARK: - Approval letter

final class ApprovalCard: LetterCard {
    private let command: String
    private let reason: String
    private let surface: String
    private let limit: Int
    private let demo: Bool
    private let assessment: RiskAssessment
    private let started = Date()
    private var countdown: NSTextField!
    private var accept: InkButton!
    private var timer: Timer?
    var approved = false
    private(set) var session = false
    private let allowSession: Bool
    private var sessionButton: InkButton?

    init(anchor: NSRect?, command: String, description: String, surface: String, seconds: Int, demo: Bool, allowSession: Bool = false) {
        self.allowSession = demo || allowSession
        self.command = command
        self.reason = description
        self.surface = surface
        self.limit = seconds
        self.demo = demo
        self.assessment = RiskAnalyzer.assess(command, description, surface)
        let h: CGFloat = 470
        let w: CGFloat = 560
        super.init(width: w, height: h, title: demo ? "Moonleaf · Sample letter" : "Hermes-chan · Approval request")
        build()
        applyZoom(Options().size, anchor: anchor)
    }


    private func build() {
        stamp = LetterCard.stampImage()
        let s: CGFloat = 1
        addLabel(demo ? "SAMPLE  /  No live request" : "MOONLEAF   /   HERMES", NSRect(x: 108 * s, y: 18 * s, width: 216 * s, height: 22 * s),
                 color: letterAmber, size: 13, bold: true)
        addLabel("Allow this action?",
                 NSRect(x: 107 * s, y: 40 * s, width: 213 * s, height: 36 * s),
                 color: letterCream, size: 22, bold: true)
        addLabel(assessment.levelText, NSRect(x: 354 * s, y: 20 * s, width: 103 * s, height: 24 * s),
                 color: assessment.lamp, size: 15, bold: true)
        addLabel(assessment.reason, NSRect(x: 322 * s, y: 46 * s, width: 151 * s, height: 29 * s),
                 color: letterCream, size: 12, bold: false)

        addLabel("REQUEST  /  " + LetterCard.plain(surface),
                 NSRect(x: 24 * s, y: 95 * s, width: 396 * s, height: 26 * s),
                 color: letterWine, size: 14, bold: true)
        countdown = addLabel("\(max(0, limit)) s left", NSRect(x: 418 * s, y: 95 * s, width: 117 * s, height: 26 * s),
                             color: letterWine, size: 14, bold: true, mono: true, align: .right)

        let text = LetterCard.requestText(command, reason, surface, assessment, demo)
        let scroll = NSScrollView(frame: NSRect(x: 24 * s, y: 124 * s, width: 512 * s, height: 246 * s))
        scroll.hasVerticalScroller = true
        scroll.borderType = .lineBorder
        scroll.drawsBackground = true
        scroll.backgroundColor = NSColor(srgb: 0xFFFBEB)
        let tv = NSTextView(frame: NSRect(x: 0, y: 0, width: 500 * s, height: 246 * s))
        tv.isEditable = false
        tv.isSelectable = true
        tv.drawsBackground = true
        tv.backgroundColor = NSColor(srgb: 0xFFFBEB)
        tv.textColor = NSColor(srgb: letterInk)
        // Consolas 15 px in the Windows card; 13 pt is the closest match here.
        tv.font = NSFont.monospacedSystemFont(ofSize: 13 * s, weight: .regular)
        tv.string = text
        tv.textContainerInset = NSSize(width: 6, height: 6)
        // A pixel stationery card has no business running the system spell
        // checker (which also misbehaves under some macOS builds).
        tv.isContinuousSpellCheckingEnabled = false
        tv.isGrammarCheckingEnabled = false
        tv.isAutomaticSpellingCorrectionEnabled = false
        tv.isAutomaticTextReplacementEnabled = false
        tv.isAutomaticQuoteSubstitutionEnabled = false
        tv.isAutomaticDashSubstitutionEnabled = false
        tv.isAutomaticDataDetectionEnabled = false
        tv.isAutomaticLinkDetectionEnabled = false
        scroll.documentView = tv
        content.addSubview(scroll)
        controls.append((scroll, NSRect(x: 24, y: 124, width: 512, height: 246)))

        let deny = addButton("Deny", NSRect(x: 24 * s, y: 409 * s, width: 112 * s, height: 39 * s),
                             fill: NSColor(srgb: letterWine)) { [weak self] _ in
            self?.approved = false
            self?.close()
        }
        _ = deny
        accept = addButton("Approve once", NSRect(x: 371 * s, y: 409 * s, width: 165 * s, height: 39 * s),
                           fill: NSColor(srgb: 0x19625F)) { [weak self] _ in
            guard let self else { return }
            let elapsed = Date().timeIntervalSince(self.started)
            guard elapsed >= 1.2, elapsed < Double(self.limit) else { return }
            self.approved = true
            self.close()
        }
        accept.isEnabled = false

        let review = addButton("This session", NSRect(x: 146 * s, y: 409 * s, width: 215 * s, height: 39 * s),
                               fill: NSColor(srgb: 0x434360)) { [weak self] button in
            guard let self, self.allowSession, button.isEnabled else { return }
            let elapsed = Date().timeIntervalSince(self.started)
            guard elapsed >= 1.2, elapsed < Double(self.limit) else { return }
            self.session = true
            self.close()
        }
        review.isEnabled = false
        if allowSession {
            sessionButton = review
            addLabel("Read the full command before deciding.",
                     NSRect(x: 24 * s, y: 371 * s, width: 345 * s, height: 30 * s),
                     color: letterWine, size: 14, bold: false)
        } else {
            let scope = "Hermes allows one run only."
            review.setAccessibilityHelp(scope)
            addLabel(scope, NSRect(x: 24 * s, y: 371 * s, width: 216 * s, height: 30 * s),
                     color: letterWine, size: 14, bold: true)
            addButton("Open Hermes", NSRect(x: 246 * s, y: 371 * s, width: 128 * s, height: 31 * s),
                      fill: NSColor(srgb: 0x434360)) { button in
                if !focusHermesApp() { button.title = "Open manually" }
            }
        }
        _ = addButton("Copy request", NSRect(x: 382 * s, y: 371 * s, width: 154 * s, height: 31 * s),
                      fill: NSColor(srgb: 0x374865)) { button in
            let pb = NSPasteboard.general
            pb.clearContents()
            pb.setString(text, forType: .string)
            button.title = "Copied"
        }

        addButton("−", NSRect(x: (zoomBaseW - 85) * s, y: 32 * s, width: 32 * s, height: 32 * s),
                  fill: NSColor(srgb: letterWine)) { [weak self] _ in self?.zoomBy(-1) }
        addButton("+", NSRect(x: (zoomBaseW - 50) * s, y: 32 * s, width: 32 * s, height: 32 * s),
                  fill: NSColor(srgb: letterWine)) { [weak self] _ in self?.zoomBy(1) }
    }

    // Keep original bounds and fonts so zoom can relayout.
    private var controls: [(NSView, NSRect)] = []
    private var baseFonts: [ObjectIdentifier: NSFont] = [:]   // see LetterCard.zoomed

    @discardableResult
    private func addLabel(_ text: String, _ rect: NSRect, color: UInt32, size: CGFloat, bold: Bool,
                          mono: Bool = false, align: NSTextAlignment = .left) -> NSTextField {
        let label = NSTextField(labelWithString: text)
        label.frame = rect
        label.textColor = NSColor(srgb: color)
        let base = mono
            ? NSFont.monospacedSystemFont(ofSize: size, weight: bold ? .bold : .regular)
            : NSFont.systemFont(ofSize: size, weight: bold ? .bold : .regular)
        baseFonts[ObjectIdentifier(label)] = base
        label.font = zoomed(base)
        label.alignment = align
        label.lineBreakMode = .byTruncatingTail
        label.drawsBackground = false
        label.isBezeled = false
        content.addSubview(label)
        controls.append((label, NSRect(x: rect.minX, y: rect.minY, width: rect.width, height: rect.height)))
        return label
    }

    @discardableResult
    private func addButton(_ title: String, _ rect: NSRect, fill: NSColor,
                           action: @escaping (InkButton) -> Void) -> InkButton {
        let b = InkButton(frame: rect)
        b.title = title
        b.fill = fill
        let base = NSFont.systemFont(ofSize: 12, weight: .bold)
        baseFonts[ObjectIdentifier(b)] = base
        b.font = zoomed(base)
        b.isBordered = false
        b.closure = action
        content.addSubview(b)
        controls.append((b, NSRect(x: rect.minX, y: rect.minY, width: rect.width, height: rect.height)))
        return b
    }

    private func zoomBy(_ delta: Int) {
        let prefs = Options()
        let idx = Options.sizes.firstIndex(of: prefs.size) ?? 2
        let next = Options.sizes[max(0, min(Options.sizes.count - 1, idx + delta))]
        prefs.size = next
        prefs.save()
        applyZoom(next, anchor: nil)
    }

    private func relayout() {
        let base = zoom / 1.0
        for (view, rect) in controls {
            view.frame = NSRect(x: rect.minX * base, y: rect.minY * base,
                                width: rect.width * base, height: rect.height * base)
            if let size = baseFonts[ObjectIdentifier(view)] {
                (view as? NSControl)?.font = zoomed(size)
            }
        }
    }

    override func applyZoom(_ percent: Int, anchor: NSRect?) {
        super.applyZoom(percent, anchor: anchor)
        relayout()
    }

    func runModal() {
        startCountdown()
        NSApp.activate(ignoringOtherApps: true)
        makeKeyAndOrderFront(nil)
        NSApp.runModal(for: self)
    }

    private func startCountdown() {
        timer = Timer.scheduledTimer(withTimeInterval: 0.2, repeats: true) { [weak self] _ in
            guard let self else { return }
            let elapsed = Date().timeIntervalSince(self.started)
            let left = self.limit - Int(elapsed)
            self.countdown.stringValue = "\(max(0, left)) s left"
            if left <= 0 {
                self.approved = false
                self.close()
            } else if elapsed >= 1.2 {
                self.accept.isEnabled = true
                self.sessionButton?.isEnabled = true
            }
        }
        if let t = timer { RunLoop.main.add(t, forMode: .common) }
    }

    override func close() {
        timer?.invalidate()
        timer = nil
        if NSApp.modalWindow === self { NSApp.stopModal() }
        super.close()
    }
}

extension LetterCard {
    static func plain(_ value: String) -> String {
        // Escape control and bidi characters exactly as the Windows letter does.
        var out = ""
        for scalar in value.replacingOccurrences(of: "\r\n", with: "\n").unicodeScalars {
            if scalar == "\n" { out.append("\n"); continue }
            if CharacterSet.controlCharacters.contains(scalar)
                || scalar.value == 0x2028 || scalar.value == 0x2029
                || (scalar.value >= 0x202A && scalar.value <= 0x202E)
                || (scalar.value >= 0x2066 && scalar.value <= 0x2069) {
                out += String(format: "\\u%04X", scalar.value)
            } else {
                out.unicodeScalars.append(scalar)
            }
        }
        return out
    }

    static func requestText(_ command: String, _ description: String, _ surface: String,
                            _ risk: RiskAssessment, _ demo: Bool) -> String {
        return (demo ? "SAMPLE APPROVAL" : "APPROVAL REQUEST") + " / " + plain(surface)
            + "\nRISK / " + risk.levelText + " (estimate)\n" + risk.summary
            + "\n\nCOMMAND / CODE\n" + plain(command)
            + "\n\nREASON\n" + plain(description)
    }

    /// The little portrait stamp is the real Approval pose, cropped like Windows.
    static func stampImage() -> NSImage? {
        let art = Library()
        art.prepare()
        art.Draw(.approval, 6, 6)
        return art.cropImage(x: 52 + Library.X, y: 42 + Library.Y, w: 76, h: 71)
    }
}

extension Library {
    func cropImage(x: Int, y: Int, w: Int, h: Int) -> NSImage? {
        var pixels = [UInt32](repeating: 0xFF000000, count: w * h)
        for j in 0..<h {
            for i in 0..<w {
                let sx = x + i, sy = y + j
                if sx >= 0 && sx < Library.W && sy >= 0 && sy < Library.H {
                    pixels[j * w + i] = px[sy * Library.W + sx]
                }
            }
        }
        guard let ctx = CGContext(data: &pixels, width: w, height: h, bitsPerComponent: 8,
                                  bytesPerRow: w * 4, space: CGColorSpaceCreateDeviceRGB(),
                                  bitmapInfo: CGImageAlphaInfo.premultipliedFirst.rawValue | CGBitmapInfo.byteOrder32Little.rawValue) else { return nil }
        guard let cg = ctx.makeImage() else { return nil }
        return NSImage(cgImage: cg, size: NSSize(width: w, height: h))
    }
}
