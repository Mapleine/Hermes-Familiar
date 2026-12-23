// Commands.swift
// The two child-process helpers the Moonleaf plugin launches: --letter and
// --question. Both read their redacted fields from the inherited stdin pipe and
// answer on stdout, exactly as the Windows build does.

import Foundation
import AppKit
import ImageIO
import UniformTypeIdentifiers

enum Cmd {
    static func decodeBase64(_ s: String) -> String? {
        guard let d = Data(base64Encoded: s), let t = String(data: d, encoding: .utf8) else { return nil }
        return t
    }

    static func readLine() -> String? {
        guard let line = Swift.readLine(strippingNewline: true) else { return nil }
        return line
    }

    static func isToken(_ s: String, _ n: Int) -> Bool {
        return s.count == n && s.allSatisfy { $0.isASCII && ($0.isLetter || $0.isNumber || $0 == "_" || $0 == "-" || $0 == "." || $0 == ":") }
    }

    static func deny(_ id: String, _ digest: String) {
        print("\(id) \(digest) deny")
    }

    static func showLive(_ card: LetterCard, session: String, run: () -> Void) -> Bool {
        guard FileLock.session() == session else { return false }
        let watch = Timer(timeInterval: 0.2, repeats: true) { [weak card] timer in
            guard FileLock.session() == session else {
                timer.invalidate()
                card?.close()
                return
            }
        }
        RunLoop.main.add(watch, forMode: .common)
        defer { watch.invalidate() }
        run()
        return FileLock.session() == session
    }

    static func letter(demo: Bool, allowSession: Bool) -> Int32 {
        guard !demo else {
            let app = NSApplication.shared
            app.setActivationPolicy(.accessory)
            let card = ApprovalCard(anchor: nil, command: "rm -rf ~/Library/Caches/Example",
                                    description: "Sample request, no live approval is granted.",
                                    surface: "terminal", seconds: 120, demo: true)
            card.runModal()
            return 0
        }

        guard let id = readLine(), let digest = readLine(), let tRaw = readLine(),
              isToken(id, 32), isToken(digest, 64), let timeout = Int(tRaw), timeout >= 3 else {
            return 2
        }
        guard let cB64 = readLine(), let rB64 = readLine(), let sB64 = readLine(),
              let command = decodeBase64(cB64), let reason = decodeBase64(rB64),
              let surface = decodeBase64(sB64) else { return 2 }

        guard let opening = FileLock.session() else { return 2 }
        let started = Date()
        let budget = Int(timeout) - 1
        guard let desk = FileLock(path: FileLock.reviewDesk) else {
            deny(id, digest)
            return 0
        }
        guard desk.lock(timeout: Double(budget)) else {
            deny(id, digest)
            return 0
        }

        var approved = false, session = false
        if Date().timeIntervalSince(started) < Double(budget) {
            let app = NSApplication.shared
            app.setActivationPolicy(.accessory)
            let remaining = max(3, budget - Int(Date().timeIntervalSince(started)))
            let flag = FileLock(path: FileLock.letterOpen)
            _ = flag?.tryLock()
            let card = ApprovalCard(anchor: nil, command: command, description: reason,
                                    surface: surface, seconds: remaining, demo: false, allowSession: allowSession)
            guard showLive(card, session: opening, run: card.runModal) else { return 2 }
            session = allowSession && card.session
            approved = card.approved && Date().timeIntervalSince(started) < Double(budget)
            flag?.unlock()
        }

        print(Decision.approval(requestID: id, digest: digest, approved: approved,
                                elapsed: Date().timeIntervalSince(started), limit: budget, session: session, allowSession: allowSession))
        fflush(stdout)
        desk.unlock()
        return 0
    }

    static func question(demo: Bool) -> Int32 {
        guard !demo else {
            let app = NSApplication.shared
            app.setActivationPolicy(.accessory)
            let page = QuestionPage(title: "Which palette should the library wear tonight?",
                                    choices: ["Moonleaf", "Starlight", "Patisserie"], multi: false)
            let card = try! QuestionCard(anchor: nil, seconds: 0, pages: [page])
            card.runModal()
            return 0
        }

        guard let nonce = readLine(), isToken(nonce, 32), let tRaw = readLine(),
              let timeout = Int(tRaw), timeout >= 2, timeout <= 3600,
              let cRaw = readLine(), let count = Int(cRaw), count >= 1, count <= 5 else {
            return 2
        }

        var pages: [QuestionPage] = []
        for _ in 0..<count {
            guard let titleB64 = readLine(), let title = decodeBase64(titleB64),
                  let multiRaw = readLine(), let nRaw = readLine(), let n = Int(nRaw),
                  n >= 0, n <= 4 else { return 2 }
            var choices: [String] = []
            for _ in 0..<n {
                guard let cB64 = readLine(), let c = decodeBase64(cB64) else { return 2 }
                choices.append(c)
            }
            pages.append(QuestionPage(title: title, choices: choices, multi: multiRaw == "1"))
        }

        guard let opening = FileLock.session() else { return 2 }
        let started = Date()
        guard let desk = FileLock(path: FileLock.questionDesk), desk.lock(timeout: Double(timeout) - 1) else {
            return 0
        }

        var submitted = false
        if Date().timeIntervalSince(started) < Double(timeout) {
            let app = NSApplication.shared
            app.setActivationPolicy(.accessory)
            let remaining = max(2, timeout - Int(Date().timeIntervalSince(started)))
            let flag = FileLock(path: FileLock.questionOpen)
            _ = flag?.tryLock()
            if let card = try? QuestionCard(anchor: nil, seconds: remaining, pages: pages) {
                guard showLive(card, session: opening, run: card.runModal) else { return 2 }
                submitted = card.submitted
            }
            flag?.unlock()
        }

        if submitted {
            var out = nonce + "\n"
            for page in pages { out += page.encode() + "\n" }
            FileHandle.standardOutput.write(out.data(using: .ascii) ?? Data())
        }
        fflush(stdout)
        desk.unlock()
        return 0
    }
}

/// Build a sample card and render it to PNG (no window server needed).
func snapshotCard(_ kind: String, to path: String) {
    let app = NSApplication.shared
    app.setActivationPolicy(.accessory)
    if kind == "window" {
        snapshotWindow(to: path)
        return
    }
    if kind == "question" {
        let pages = [QuestionPage(title: "Which libation should the library keep?",
                                  choices: ["Rosewood tea", "Moonleaf cocoa", "Cold brew"], multi: true),
                     QuestionPage(title: "Anything else the librarian should know?",
                                  choices: [], multi: false)]
        pages[0].mask = 3
        if let card = try? QuestionCard(anchor: nil, seconds: 45, pages: pages) {
            card.snapshot(path)
        }
        return
    }
    let card = ApprovalCard(anchor: nil, command: "rm -rf ~/Library/Caches/moonleaf/*",
                            description: "Clear the stale render cache before rebuilding",
                            surface: "terminal", seconds: 45, demo: false)
    card.snapshot(path)
}

/// Render the companion window's layer offscreen, the same path the desktop
/// sees, so the scaled frame can be checked without screen capture.
func snapshotWindow(to path: String) {
    let art = Library()
    art.prepare()
    art.timeMode = 4
    art.Draw(.reading, 8, 8)
    let scale = 4
    let size = NSSize(width: Library.W * scale, height: Library.H * scale)
    let view = PixelView(frame: NSRect(origin: .zero, size: size))
    view.wantsLayer = true
    view.show(art.bitmap(scale: 1))
    view.layer?.frame = CGRect(origin: .zero, size: size)
    view.layer?.layoutIfNeeded()
    guard let ctx = CGContext(data: nil, width: Int(size.width), height: Int(size.height),
                              bitsPerComponent: 8, bytesPerRow: 0,
                              space: CGColorSpaceCreateDeviceRGB(),
                              bitmapInfo: CGImageAlphaInfo.premultipliedFirst.rawValue
                                        | CGBitmapInfo.byteOrder32Little.rawValue) else { return }
    view.layer?.render(in: ctx)
    guard let img = ctx.makeImage(),
          let dest = CGImageDestinationCreateWithURL(URL(fileURLWithPath: path) as CFURL,
                                                     UTType.png.identifier as CFString, 1, nil)
    else { return }
    CGImageDestinationAddImage(dest, img, nil)
    if CGImageDestinationFinalize(dest) { print("wrote \(path) \(Int(size.width))x\(Int(size.height))") }
}
