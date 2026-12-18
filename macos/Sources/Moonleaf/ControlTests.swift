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
        let event = NSEvent.mouseEvent(with: .leftMouseUp, location: point, modifierFlags: [], timestamp: 0,
                                       windowNumber: controller.window.windowNumber, context: nil,
                                       eventNumber: 1, clickCount: 1, pressure: 0)!
        controller.view.mouseUp(with: event)
    }
    tap(43, 112)
    func following() -> Bool {
        let m=NSMenu()
        controller.menuNeedsUpdate(m)
        return m.item(withTitle: "Animations")!.submenu!.item(withTitle: "Follow Hermes")!.state == .on
    }
    precondition(!following())
    RunLoop.main.run(until: Date().addingTimeInterval(2.8))
    precondition(!following())
    RunLoop.main.run(until: Date().addingTimeInterval(1.2))
    precondition(following())
    print("PASS tea returns to Hermes between 2.8 and 4 seconds")
    precondition(Options.normalizedUnits(5) == 4 && Options.normalizedUnits(3) == 2 &&
                 Options.normalizedUnits(2) == 2 && Options.normalizedUnits(10) == 10)
    tap(88, -17)
    precondition(Options().units == 6)
    tap(88, 132)
    precondition(Options().theme == 1)
    let menu = NSMenu()
    controller.menuNeedsUpdate(menu)
    let computer = menu.item(withTitle: "Animations")!.submenu!.item(withTitle: "Computer use")!.submenu!
    precondition(computer.items.map { $0.title } == ["Pointing", "Typing", "Processing", "Permission"])
    menu.performActionForItem(at: menu.indexOfItem(withTitle: "Always on top"))
    precondition(controller.window.level == .normal && !Options().keepOnTop)
    print("PASS diamonds, whole-step sizes, persistent window level, computer menu")
    controller.options.volume = 0
    tap(9, 102)
    precondition(!controller.radio.isPlaying && controller.options.station == 1)
    tap(-5, 99)
    precondition(controller.radio.isPlaying)
    for station in [2, 3, 0, 1] {
        tap(9, 102)
        precondition(controller.radio.isPlaying && Options().station == station)
        precondition(controller.radio.label.hasPrefix(RadioChannel.names[station] + " · 01"))
    }
    controller.radio.previous()
    precondition(controller.radio.label.contains(" · 05"))
    controller.radio.next()
    precondition(controller.radio.label.contains(" · 01"))
    tap(-5, 99)
    precondition(!controller.radio.isPlaying)
    print("PASS muted player, power, tuning, wrap and stop")
    for title in ["Approve once", "This session", "Deny", "Approve once"] {
        autoreleasepool {
            let card = ApprovalCard(anchor: nil, command: "Sample", description: "No live request",
                                    surface: "Practice", seconds: 6, demo: true)
            let button = card.content.subviews.compactMap { $0 as? InkButton }.first { $0.title == title }!
            if title != "Deny" { precondition(!button.isEnabled) }
            let timer = Timer(timeInterval: 1.65, repeats: false) { _ in button.performClick(nil) }
            RunLoop.main.add(timer, forMode: .modalPanel)
            card.runModal()
            precondition(card.approved == (title == "Approve once") && card.session == (title == "This session"))
        }
        RunLoop.main.run(until: Date().addingTimeInterval(0.25))
        print("PASS sample " + title)
    }
}
#endif
