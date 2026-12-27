#if FAMILIAR_TEST
// Compile only into the dedicated test build. No live gateway, cues or preferences.
import AppKit

func testControls() {
    let app = NSApplication.shared
    app.setActivationPolicy(.accessory)
    app.finishLaunching()
    defer { try? FileManager.default.removeItem(at: Prefs.dir) }
    let controller = AppController()
    controller.applicationDidFinishLaunching(Notification(name: NSApplication.didFinishLaunchingNotification))

    func tap(_ x: Int, _ y: Int) {
        let scale = CGFloat(controller.options.units) / 2
        let point = NSPoint(x: (CGFloat(x + Library.X) + 0.5) * scale,
                            y: (CGFloat(Library.H - y - Library.Y) - 0.5) * scale)
        func event(_ type: NSEvent.EventType) -> NSEvent {
            NSEvent.mouseEvent(with: type, location: point, modifierFlags: [], timestamp: 0,
                               windowNumber: controller.window.windowNumber, context: nil,
                               eventNumber: 1, clickCount: 1, pressure: 0)!
        }
        controller.view.mouseDown(with: event(.leftMouseDown))
        controller.view.mouseUp(with: event(.leftMouseUp))
    }
    func following() -> Bool {
        let m = NSMenu()
        controller.menuNeedsUpdate(m)
        return m.item(withTitle: "Animations")!.submenu!.item(withTitle: "Follow Hermes")!.state == .on
    }
    func pump(_ seconds: Double) {
        RunLoop.main.run(until: Date().addingTimeInterval(seconds))
    }
    func waitUntil(_ timeout: Double, _ done: () -> Bool) -> Double {
        let start = Date()
        while !done() && Date().timeIntervalSince(start) < timeout {
            RunLoop.main.run(until: Date().addingTimeInterval(0.05))
        }
        return Date().timeIntervalSince(start)
    }

    let connectionMenu = NSMenu()
    controller.menuNeedsUpdate(connectionMenu)
    let link = connectionMenu.item(withTitle: "Connect to Hermes")!
    let firstOpening = FileLock.session()
    precondition(firstOpening != nil)
    NSApp.sendAction(link.action!, to: link.target, from: link)
    precondition(FileLock.session() == nil && !Options().letters)
    NSApp.sendAction(link.action!, to: link.target, from: link)
    precondition(FileLock.session() != nil && FileLock.session() != firstOpening && Options().letters)
    print("PASS forwarding disconnect and fresh opening")

    controller.testQuiet(1801)
    precondition(controller.testMood == .resting && controller.testVariant == 3)
    controller.testQuiet(1790)
    precondition(controller.testMood == .idle)
    print("PASS simulated quiet interval enters and leaves deep sleep")

    // Every room click must begin at the first frame of its pose, keep that
    // pose, and finish on its own within the intended 3.3 second reaction.
    func reaction(_ name: String, _ x: Int, _ y: Int, _ mood: Mood) {
        tap(x, y)
        precondition(controller.testPinned == mood, "\(name): pinned mood")
        precondition(controller.testMood == mood, "\(name): drawn mood")
        precondition(controller.testDrawnFrame == 0,
                     "\(name): started at frame \(controller.testDrawnFrame), not frame 0")
        let variant = controller.testVariant
        precondition(!following(), "\(name): Follow Hermes off while reacting")
        pump(2.8)
        precondition(controller.testPinned == mood && controller.testMood == mood,
                     "\(name): ended before 2.8 seconds")
        precondition(controller.testVariant == variant, "\(name): pose swapped during the reaction")
        let elapsed = 2.8 + waitUntil(2.0) { controller.testPinned == nil }
        precondition(controller.testPinned == nil, "\(name): did not return to Hermes")
        precondition(elapsed > 3.0 && elapsed < 4.5,
                     "\(name): returned after \(elapsed)s, outside the intended 3.3s reaction")
        precondition(following(), "\(name): Follow Hermes not restored")
        precondition(controller.testMood == .idle, "\(name): returned to \(controller.testMood), not idle")
        // A still-idle restart can tick once before this assertion under load.
        precondition(controller.testDrawnFrame < 5,
                     "\(name): idle scene did not restart near frame 0 (frame \(controller.testDrawnFrame))")
        print(String(format: "PASS %@ starts at frame 0 (pose %d) and returns to idle after %.2fs",
                     name, variant, elapsed))
    }

    reaction("Hermes-chan greeting", 88, 85, .hello)
    reaction("cat pats", 140, 95, .pet)
    reaction("teacup", 43, 112, .tea)

    // A second click restarts the gesture from the top and extends the reaction.
    tap(88, 85)
    precondition(controller.testPinned == .hello && controller.testDrawnFrame == 0)
    pump(1.0)
    precondition(controller.testDrawnFrame > 0, "greeting did not advance")
    tap(88, 85)
    precondition(controller.testPinned == .hello && controller.testMood == .hello)
    precondition(controller.testDrawnFrame == 0, "repeated greeting did not restart at frame 0")
    let restarted = controller.testVariant
    precondition(controller.testDrawnFrame == 0 && following() == false)
    pump(2.8)
    precondition(controller.testPinned == .hello, "second click did not extend the greeting")
    precondition(controller.testVariant == restarted, "pose changed after the repeated click")
    _ = waitUntil(2.0) { controller.testPinned == nil }
    precondition(controller.testPinned == nil && controller.testMood == .idle)
    print("PASS repeated clicks restart Hermes-chan greeting from frame 0 and extend it")

    // Clicking during an activity returns to that activity, not to idle.
    let stamp = Date().timeIntervalSinceReferenceDate
    controller.activity.cue(.reading, stamp, start: true)
    precondition(controller.activity.get(stamp + 1) == .reading)
    pump(0.4)
    precondition(controller.testMood == .reading, "activity scene not active before click")
    tap(88, 85)
    precondition(controller.testPinned == .hello && controller.testMood == .hello)
    precondition(controller.testDrawnFrame == 0, "greeting during activity did not start at frame 0")
    pump(2.8)
    precondition(controller.testPinned == .hello)
    _ = waitUntil(2.0) { controller.testPinned == nil }
    pump(0.4)
    precondition(controller.testPinned == nil, "greeting did not finish during activity")
    precondition(controller.testMood == .reading,
                 "returned to \(controller.testMood) instead of the active reading scene")
    controller.activity.last = .idle
    controller.activity.until = 0
    controller.activity.busy = 0
    pump(0.4)
    precondition(controller.testMood == .idle)
    print("PASS click reaction returns to the active Hermes activity")

    // Other clickable controls must not enter a pinned reaction or loop.
    let savedLamp = controller.art.lampOn
    tap(33, 82)
    precondition(controller.art.lampOn != savedLamp, "lamp did not toggle")
    precondition(controller.testPinned == nil && controller.testMood == .idle && following())
    tap(33, 82)
    precondition(controller.art.lampOn == savedLamp, "lamp did not toggle back")
    precondition(controller.testPinned == nil && controller.testMood == .idle && following())
    precondition(Options.normalizedUnits(5) == 4 && Options.normalizedUnits(3) == 2 &&
                 Options.normalizedUnits(2) == 2 && Options.normalizedUnits(10) == 10)
    tap(88, -17)
    precondition(Options().units == 6)
    precondition(controller.testPinned == nil && controller.testMood == .idle && following())
    tap(88, 132)
    precondition(Options().theme == 1)
    precondition(controller.testPinned == nil && controller.testMood == .idle && following())
    let menu = NSMenu()
    controller.menuNeedsUpdate(menu)
    let computer = menu.item(withTitle: "Animations")!.submenu!.item(withTitle: "Computer use")!.submenu!
    precondition(computer.items.map { $0.title } == ["Pointing", "Typing", "Processing", "Permission"])
    menu.performActionForItem(at: menu.indexOfItem(withTitle: "Always on top"))
    precondition(controller.window.level == .normal && !Options().keepOnTop)
    print("PASS lamp, whole-step sizes, palette, persistent window level, computer menu do not pin")

    // Menu previews share the reaction path and run for eight seconds.
    func preview(_ pose: String, _ title: String, mood: Mood, variant: Int) {
        let fresh = NSMenu()
        controller.menuNeedsUpdate(fresh)
        let animations = fresh.item(withTitle: "Animations")!.submenu!
        let item = animations.item(withTitle: pose)!.submenu!.item(withTitle: title)!
        NSApp.sendAction(item.action!, to: item.target, from: item)
        precondition(controller.testPinned == mood, "preview \(title) did not pin")
        precondition(controller.testMood == mood && controller.testVariant == variant,
                     "preview \(title) shows the wrong pose")
        precondition(controller.testChosenPose == variant)
        precondition(controller.testDrawnFrame == 0, "preview \(title) did not start at frame 0")
        precondition(!following())
        pump(2.8)
        precondition(controller.testPinned == mood, "preview \(title) ended too early")
        let elapsed = 2.8 + waitUntil(6.0) { controller.testPinned == nil }
        precondition(controller.testPinned == nil, "preview \(title) did not finish")
        precondition(elapsed > 7.5 && elapsed < 9.0,
                     "preview \(title) returned after \(elapsed)s, outside the intended 8s preview")
        precondition(following() && controller.testMood == .idle)
        precondition(controller.testChosenPose == nil)
        // Returning to a non-still idle pose can tick once before this check under load.
        precondition(controller.testDrawnFrame < 5,
                     "preview \(title) idle scene did not restart near frame 0 (frame \(controller.testDrawnFrame))")
        print(String(format: "PASS preview %@ starts at frame 0 and returns after %.2fs", title, elapsed))
    }
    preview("Cat pats", "Ribbon chase", mood: .pet, variant: 1)
    preview("Thinking", "Puzzle click", mood: .thinking, variant: 4)
    preview("Thinking", "Eureka kettle", mood: .thinking, variant: 5)
    preview("Cat pats", "Making biscuits", mood: .pet, variant: 4)

    // The added idle pose is listed under On the shelf and previews like the rest.
    let shelfMenu = NSMenu()
    controller.menuNeedsUpdate(shelfMenu)
    let shelfTitles = shelfMenu.item(withTitle: "Animations")!.submenu!
        .item(withTitle: "On the shelf")!.submenu!.items.map { $0.title }
    precondition(shelfTitles.count == 11 && shelfTitles.last == "Firefly lantern",
                 "On the shelf menu missing the lantern pose: \(shelfTitles)")
    preview("On the shelf", "Calico scarf", mood: .idle, variant: 6)
    preview("On the shelf", "Moonboy", mood: .idle, variant: 7)

    preview("On the shelf", "Pancake Paws", mood: .idle, variant: 8)
    preview("On the shelf", "Pearl Dive", mood: .idle, variant: 9)
    preview("Delegation", "Pip & the post chicks", mood: .delegating, variant: 1)
    preview("Network & SSH", "Bon voyage", mood: .traveling, variant: 0)
    preview("Resting", "Deep sleep", mood: .resting, variant: 3)
    precondition(!AppController.shouldSleep(1799.9) && AppController.shouldSleep(1800))
    preview("From Astra", "Star strings", mood: .incoming, variant: 0)
    precondition(Activity.category("ssh_exec") == .traveling)

    // The computer-use previews share the same path with a single pose.
    let computerMenu = NSMenu()
    controller.menuNeedsUpdate(computerMenu)
    let pointing = computerMenu.item(withTitle: "Animations")!.submenu!
        .item(withTitle: "Computer use")!.submenu!.item(withTitle: "Pointing")!
    NSApp.sendAction(pointing.action!, to: pointing.target, from: pointing)
    precondition(controller.testPinned == .pointer && controller.testMood == .pointer)
    precondition(controller.testVariant == 0 && controller.testChosenPose == 0)
    precondition(controller.testDrawnFrame == 0 && !following())
    pump(0.6)
    precondition(controller.testPinned == .pointer && controller.testDrawnFrame > 0)
    print("PASS computer use preview starts at frame 0")

    // Follow Hermes cancels a running preview immediately and restarts the scene.
    let followMenu = NSMenu()
    controller.menuNeedsUpdate(followMenu)
    let follow = followMenu.item(withTitle: "Animations")!.submenu!
        .item(withTitle: "Follow Hermes")!
    NSApp.sendAction(follow.action!, to: follow.target, from: follow)
    precondition(controller.testPinned == nil && following(), "Follow Hermes did not cancel preview")
    pump(0.4)
    precondition(controller.testMood == .idle && controller.testChosenPose == nil)
    print("PASS Follow Hermes cancels a preview and returns to automatic behavior")

    // A room click during a running preview takes over, then returns cleanly.
    let freshMenu = NSMenu()
    controller.menuNeedsUpdate(freshMenu)
    let catPose = freshMenu.item(withTitle: "Animations")!.submenu!
        .item(withTitle: "Cat pats")!.submenu!.item(withTitle: "Ribbon chase")!
    NSApp.sendAction(catPose.action!, to: catPose.target, from: catPose)
    pump(0.6)
    precondition(controller.testPinned == .pet && controller.testDrawnFrame > 0)
    tap(43, 112)
    precondition(controller.testPinned == .tea && controller.testMood == .tea)
    precondition(controller.testDrawnFrame == 0 && controller.testChosenPose == nil)
    _ = waitUntil(5.0) { controller.testPinned == nil }
    precondition(controller.testPinned == nil && controller.testMood == .idle && following())
    print("PASS room click interrupts a preview and still returns to idle")

    controller.options.volume = 0
    tap(9, 102)
    precondition(!controller.radio.isPlaying && controller.options.station == 2)
    precondition(controller.testPinned == nil && controller.testMood == .idle)
    tap(-5, 99)
    precondition(controller.radio.isPlaying)
    precondition(controller.testPinned == nil && controller.testMood == .idle)
    for station in [3, 0, 1, 2] {
        tap(9, 102)
        precondition(controller.radio.isPlaying && Options().station == station)
        precondition(controller.radio.label.hasPrefix(RadioChannel.names[station] + " · 01"))
    }
    controller.radio.previous()
    precondition(controller.radio.label.contains(" · 06"))
    controller.radio.next()
    precondition(controller.radio.label.contains(" · 01"))
    tap(-5, 99)
    precondition(!controller.radio.isPlaying)
    print("PASS muted player, power, tuning, wrap and stop")

    for (title, demo, allowed) in [("Approve once", false, false), ("This session", false, true),
                                   ("Deny", false, false), ("This session", true, false)] {
        autoreleasepool {
            let card = ApprovalCard(anchor: nil, command: "Sample", description: "No live request",
                                    surface: "Practice", seconds: 6, demo: demo, allowSession: allowed)
            let buttons = card.content.subviews.compactMap { $0 as? InkButton }
            let button = buttons.first { $0.title == title }!
            let session = buttons.first { $0.title == "This session" }!
            precondition(!session.isEnabled && (title == "Deny" || !button.isEnabled))
            precondition(buttons.contains { $0.title == "Open Hermes" } == !(demo || allowed))
            let timer = Timer(timeInterval: 1.65, repeats: false) { _ in button.performClick(nil) }
            RunLoop.main.add(timer, forMode: .modalPanel)
            card.runModal()
            precondition(session.isEnabled == (demo || allowed))
            precondition(card.approved == (title == "Approve once") && card.session == (title == "This session"))
        }
        pump(0.25)
        print("PASS sample " + title)
    }
}
#endif
