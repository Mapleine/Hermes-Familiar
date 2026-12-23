// Activity.swift
// Port of src/Activity.cs — the read-only log tail and the mood state machine,
// plus a macOS-native replacement for the Windows named-event signal bridge.
//
// Security shape is unchanged from Windows: the tail only ever looks at a
// bounded prefix of each record, keeps nothing, and the plugin bridge carries
// one byte per fixed event name — no text, paths or commands can cross it.

import Foundation

struct MoodCue: RawRepresentable {
    // Keep byte indices in sync with the macOS moonleaf-cues plugin.
    static let names = ["Thinking", "Downloading", "Writing", "Reading", "Researching",
                        "Composing", "Painting", "PixelArt", "Sculpting",
                        "Reflecting", "Learning", "Remembering", "Delegating", "DelegationEnd", "Traveling"]
    let rawValue: Int
    init(rawValue: Int) { self.rawValue = rawValue }
}

enum RegexCache {
    private static var cache: [String: NSRegularExpression] = [:]
    private static let lock = NSLock()

    static func get(_ pattern: String, _ ignoreCase: Bool = false) -> NSRegularExpression? {
        let key = (ignoreCase ? "i:" : "s:") + pattern
        lock.lock()
        defer { lock.unlock() }
        if let hit = cache[key] { return hit }
        guard let re = try? NSRegularExpression(pattern: pattern,
                                                options: ignoreCase ? [.caseInsensitive] : []) else {
            return nil
        }
        cache[key] = re
        return re
    }

    static func test(_ pattern: String, _ text: String, _ ignoreCase: Bool = false) -> Bool {
        guard let re = get(pattern, ignoreCase) else { return false }
        let range = NSRange(text.startIndex..., in: text)
        return re.firstMatch(in: text, options: [], range: range) != nil
    }
}

final class Activity {
    var last: Mood = .idle
    var count = 0, requests = 0, completions = 0, artPose = 0, studyPose = 0
    var lastTime: Double = -100, until: Double = 0, busy: Double = 0
    private var pending: [String: Double] = [:]

    private var childLease: Double = 0
    private var loggedCalls = 0
    private var lastStart: Double = 0
    private var reviewUntil = 0.0, quietUntil = 0.0, thinkingSince = 0.0, finishThinking = 0.0
    private var ended = Set<String>(), quietReviews = Set<String>()
    private var foreground: String?

    func ignorePulse(_ now: Double) -> Bool {
        now < quietUntil || (foreground == nil && !quietReviews.isEmpty && now < reviewUntil)
    }

    private func finish(_ session: String, _ outcome: Mood, _ now: Double) {
        if ended.count >= 128 { ended.removeAll() }
        ended.insert(session)
        if let foreground, foreground != session { return }
        foreground = nil
        loggedCalls = 0
        quietUntil = now + 6
        cue(outcome, now)
        busy = 0
    }

    func setChildren(_ active: Bool, _ now: Double) {
        childLease = active ? now + 10 : 0
        loggedCalls = 0
    }

    func delegating(_ now: Double) -> Bool {
        if now - lastStart > 1800 { loggedCalls = 0 }
        return now < childLease || loggedCalls > 0
    }

    var waiting: Bool { return !pending.isEmpty }

    static let logRe = #"^\d{4}-\d\d-\d\d \d\d:\d\d:\d\d[,.]\d+ (?:INFO|WARNING|ERROR|CRITICAL) (?:\[([^\]]{1,160})\] )?([a-z_.]+): (.*)$"#
    static let toolRe = #"^[Tt]ool ([a-zA-Z0-9_.:-]+) (completed|failed|returned error|cancelled|started|timed out)\b"#
    static let requestRe = #"request_id=([a-zA-Z0-9_.:-]+)"#

    static func studyKind(_ name: String) -> Int {
        if RegexCache.test(#"(?:^|[_.:-])(?:reflect|reflection|self_reflect|background_review|review_memory)(?:$|[_.:-])"#, name) { return 0 }
        if RegexCache.test(#"(?:^|[_.:-])(?:learn|learning|skill_manage|skill_create|skill_update)(?:$|[_.:-])"#, name) { return 1 }
        if RegexCache.test(#"(?:^|[_.:-])(?:memory|remember|memorize)(?:$|[_.:-])"#, name) { return 2 }
        return -1
    }

    static func artKind(_ name: String) -> Int {
        if RegexCache.test(#"(?:^|[_.:-])(?:forge_model3d|model3d|blender|generate_3d|mesh_generate)(?:$|[_.:-])"#, name) { return 2 }
        if RegexCache.test(#"(?:^|[_.:-])(?:forge_sprite|forge_tileset|pixelize|pixel_art|sprite_generate)(?:$|[_.:-])"#, name) { return 1 }
        if RegexCache.test(#"(?:^|[_.:-])(?:image_gen(?:erate|eration)?|generate_image|edit_image|image_edit|comfyui|model_forge_image|illustrate|draw_image)(?:$|[_.:-])"#, name) { return 0 }
        return -1
    }

    static func category(_ name: String) -> Mood {
        let n = name.lowercased()
        if RegexCache.test(#"(?:^|[_.:-])(?:ssh|scp|sftp|rsync|network|remote_exec|remote_shell|port_forward|tunnel)(?:$|[_.:-])"#, n) { return .traveling }
        if n == "delegate_task" || n == "spawn_agent" || n == "subagent" { return .delegating }
        if n == "computer_use" || n == "computer_use_run_steps" { return .processing }
        if studyKind(n) >= 0 { return .study }
        if artKind(n) >= 0 { return .art }
        if RegexCache.test("rookery_|music|midi|utau|musescore|synthv|lilypond|compose_song|suno|udio_generate|synthesiz.*song", n) { return .composing }
        if RegexCache.test("download|fetch_file|save_url|pull_artifact", n) { return .downloading }
        if RegexCache.test("search|research|browse|web_|lookup|find_|grep|explore", n) { return .researching }
        if RegexCache.test("read|view|list|inspect|extract|vision|describe|open_file|preview|recall", n) { return .reading }
        if RegexCache.test("writ|edit|patch|replace|append|creat|skill_manage|save_|update", n) { return .writing }
        return .thinking
    }

    func cue(_ m: Mood, _ now: Double, start: Bool = false, pose: Int = 0) {
        count += 1
        lastTime = now
        finishThinking = 0
        if m == .complete && last == .thinking && now < busy {
            finishThinking = min(now + 1.5, thinkingSince + 1.5)
        }
        if m == .idle {
            last = m
            until = 0
            busy = 0
            return
        }

        if m == .art { artPose = pose }
        if m == .study { studyPose = pose }
        if m == .complete { completions += 1 }
        if m.computer { busy = now + 4; until = now + 3; last = m; return }
        busy = m == .complete ? 0 : now + 90
        // A generic completion often follows a more specific tool-start event.
        if (last == .composing || last == .art) && now < until && (m == .writing || m == .thinking) { return }
        if last == .traveling && now < until && m == .writing { return }
        if m == .thinking && now < until && last != .complete && last != .approval && last != .idle { return }
        if m == .thinking { thinkingSince = now }
        last = m
        if m == .compressing { until = now + 90; return }
        if m == .traveling { until = now + 8; return }
        until = max(now, finishThinking) + (m == .study ? (start ? 60 : 6)
                        : m == .art ? (start ? 90 : 5)
                        : m == .composing ? 28
                        : m == .complete ? 4
                        : m == .error ? 4.5
                        : start ? 25
                        : m == .downloading ? 6.5 : 3.6)
    }

    func line(_ line: String, _ now: Double) {
        guard let re = RegexCache.get(Activity.logRe) else { return }
        let ns = line as NSString
        let match = re.firstMatch(in: line, options: [], range: NSRange(location: 0, length: ns.length))
        guard let m = match else { return }
        let session = m.range(at: 1).location == NSNotFound ? "" : ns.substring(with: m.range(at: 1))
        let source = ns.substring(with: m.range(at: 2))
        var v = ns.substring(with: m.range(at: 3))
        if v.hasSuffix("\r") { v.removeLast() }

        let start = source == "agent.turn_context" && v.hasPrefix("conversation turn:")
        let end = (source == "agent.conversation_loop" || source == "agent.turn_finalizer") && v.hasPrefix("Turn ended: reason=")
        let review = v.hasSuffix(" origin=background_review")
        if start && !review {
            foreground = session
            ended.remove(session)
            quietReviews.remove(session)
            quietUntil = 0
            until = 0
            busy = 0
        } else if ended.contains(session) && source != "approval.gate" {
            if start && review && quietReviews.count < 128 {
                quietReviews.insert(session)
                reviewUntil = now + 180
            }
            if end && review && quietReviews.remove(session) != nil && foreground == nil {
                quietUntil = max(quietUntil, now + 1)
            }
            return
        }
        if source == "agent.conversation_compression" {
            if v.hasPrefix("context compression started:") { cue(.compressing, now) }
            else if last == .compressing && (v.hasPrefix("context compression done:") || v.hasPrefix("context compression failed:")) {
                until = now
                cue(.thinking, now)
            }
        } else if source == "approval.gate" {
            var id = ""
            if let rre = RegexCache.get(Activity.requestRe),
               let rm = rre.firstMatch(in: v, options: [], range: NSRange(v.startIndex..., in: v)) {
                id = (v as NSString).substring(with: rm.range(at: 1))
            }
            if v.hasPrefix("Approval prompt handed") || v.hasPrefix("Approval wait started") {
                requests += 1
                if pending.count < 64 { pending[id] = now + 900 }
                cue(.approval, now)
            } else if v.hasPrefix("Approval wait ended") || v.hasPrefix("Approval wait interrupted") {
                pending.removeValue(forKey: id)
                let denied = v.contains("interrupted") || v.contains("resolved=False") || v.contains("choice=deny")
                cue(denied ? .error : .thinking, now)
            }
        } else if start {
            if review {
                cue(.study, now, start: true)
            } else {
                if last == .study { until = now }
                cue(.thinking, now)
            }
        } else if source == "agent.conversation_loop" && v.hasPrefix("API call #") {
            cue(.thinking, now)
        } else if end {
            // A background review shares its parent's session ID. It never earns
            // a second completion jingle or ends a new foreground turn.
            if review {
                if last == .study { until = min(until, now + 2); busy = 0 }
                return
            }
            let reason = String(v.dropFirst("Turn ended: reason=".count).split(separator: " ").first ?? "")
            if reason.contains("interrupt") || reason.contains("cancel") {
                finish(session, .idle, now)
            } else if reason.contains("error") || reason.contains("failed") || reason.contains("timeout")
                        || reason.contains("max_iterations") || reason.contains("length") {
                finish(session, .error, now)
            } else if reason.hasPrefix("text_response") || reason == "success" || reason == "completed" {
                finish(session, .complete, now)
            } else {
                finish(session, .idle, now)
            }
        } else if source == "agent.tool_executor" {
            guard let tre = RegexCache.get(Activity.toolRe) else { return }
            let ns2 = v as NSString
            guard let hit = tre.firstMatch(in: v, options: [], range: NSRange(location: 0, length: ns2.length)) else { return }
            let status = ns2.substring(with: hit.range(at: 2))
            let name = ns2.substring(with: hit.range(at: 1)).lowercased()
            var cat = Activity.category(name)
            if cat == .delegating {
                if now < childLease { return }
                if status == "started" {
                    lastStart = now
                    loggedCalls += 1
                    count += 1
                    lastTime = now
                    return
                }
                loggedCalls = max(0, loggedCalls - 1)
                cat = .thinking
            }
            if status == "cancelled" {
                cue(.idle, now)
            } else if status == "completed" || status == "started" {
                if last == .art && status == "completed" &&
                    RegexCache.test(#"^(terminal|shell|bash|powershell|execute_code|run_python|write_file|edit_file|patch|apply_patch)$"#, name) {
                    until = min(until, now + 5)
                }
                cue(cat, now, start: status == "started",
                    pose: cat == .study ? Activity.studyKind(name) : Activity.artKind(name))
            } else {
                cue(.error, now)
            }
        } else if source == "tools.web_tools" && (v.hasPrefix("Web search") || v.hasPrefix("Extracting")) {
            cue(.researching, now, start: true)
        } else if source == "tools.vision_tools" && v.hasPrefix("vision_analyze") {
            cue(.reading, now, start: true)
        } else if source == "run_agent" && v.hasPrefix("Interrupt requested") {
            finish(session, .idle, now)
        }
    }

    func get(_ now: Double) -> Mood {
        if !pending.isEmpty {
            for (id, expiry) in pending where expiry <= now { pending.removeValue(forKey: id) }
            if !pending.isEmpty { return .approval }
        }
        if delegating(now) { return .delegating }
        if now < finishThinking { return .thinking }
        if now < until && last != .approval { return last }
        return now < busy ? .thinking : .idle
    }
}

/// Poll a short-lived, read-only file handle. Compares the preceding 24 bytes at
/// each cursor to catch log rotation even when the new file grew larger.
final class Tail {
    let path: String
    var connected = false
    private var cursor: Int64 = 0
    private var first = true
    private var partial = ""
    private var overflow = false
    private var mark = [UInt8](repeating: 0, count: 24)
    private var markSize = 0
    private var buffer = [UInt8](repeating: 0, count: 262144)

    init(_ path: String) { self.path = path }

    func poll(_ a: Activity, _ now: Double) {
        // O_RDONLY with no locks: we never write, never block the writer.
        let fd = open(path, O_RDONLY)
        if fd < 0 {
            connected = false
            first = false
            return
        }
        defer { close(fd) }

        let end = lseek(fd, 0, SEEK_END)
        if end < 0 {
            connected = false
            return
        }
        if first {
            cursor = end
            first = false
        }

        var changed = end < cursor
        if !changed && markSize > 0 {
            if lseek(fd, cursor - Int64(markSize), SEEK_SET) >= 0 {
                var probe = [UInt8](repeating: 0, count: markSize)
                let got = read(fd, &probe, markSize)
                if got != markSize || probe != Array(mark[0..<markSize]) { changed = true }
            }
        }

        if changed {
            cursor = 0
            partial = ""
            overflow = false
        }
        if end - cursor > 262_144 {
            cursor = end - 262_144
            overflow = true
            partial = ""
        }

        if lseek(fd, cursor, SEEK_SET) < 0 {
            connected = false
            return
        }
        let want = Int(min(Int64(buffer.count), end - cursor))
        if want <= 0 {
            markSize = 0
            connected = true
            return
        }
        let n = read(fd, &buffer, want)
        guard n > 0 else {
            connected = true
            return
        }
        cursor += Int64(n)

        var begin = 0
        for i in 0...n {
            if i < n && buffer[i] != 10 { continue }
            if !overflow && partial.count < 512 {
                let slice = buffer[begin..<min(i, begin + (512 - partial.count))]
                partial += String(decoding: slice, as: UTF8.self)
            }
            if i < n {
                if !overflow {
                    var text = partial
                    if text.hasSuffix("\r") { text.removeLast() }
                    a.line(text, now)
                }
                partial = ""
                overflow = false
            }
            begin = i + 1
        }

        markSize = Int(min(Int64(cursor), Int64(mark.count)))
        if markSize > 0 && lseek(fd, cursor - Int64(markSize), SEEK_SET) >= 0 {
            var tmp = [UInt8](repeating: 0, count: markSize)
            let got = read(fd, &tmp, markSize)
            markSize = max(0, got)
            for i in 0..<markSize { mark[i] = tmp[i] }
        }
        connected = true
    }
}

/// macOS signal bridge: a datagram socket carrying one byte per fixed event.
/// The Windows build uses named events; the payload here is likewise just an
/// index into a fixed name table, so no free text can cross the boundary.
final class Signals {
    static let socketPath = Prefs.dir.appendingPathComponent("cues.sock").path

    private var fd: Int32 = -1

    init() {
        fd = socket(AF_UNIX, SOCK_DGRAM, 0)
        guard fd >= 0 else { return }
        unlink(Self.socketPath)
        var addr = sockaddr_un()
        addr.sun_family = sa_family_t(AF_UNIX)
        let path = Self.socketPath
        withUnsafeMutablePointer(to: &addr.sun_path) { ptr in
            ptr.withMemoryRebound(to: CChar.self, capacity: 104) { dst in
                _ = path.utf8CString.withUnsafeBufferPointer { src in
                    memcpy(dst, src.baseAddress!, min(src.count, 104))
                }
            }
        }
        let len = socklen_t(MemoryLayout<sockaddr_un>.size)
        let bound = withUnsafePointer(to: &addr) { p in
            p.withMemoryRebound(to: sockaddr.self, capacity: 1) { bind(fd, $0, len) }
        }
        if bound != 0 {
            close(fd)
            fd = -1
            return
        }
        _ = chmod(path, 0o600)
        // Non-blocking so the animation timer never stalls on the socket.
        _ = fcntl(fd, F_SETFL, O_NONBLOCK)
    }

    func poll(_ a: Activity, _ now: Double) {
        guard fd >= 0 else { return }
        var byte: UInt8 = 0
        while true {
            let n = recv(fd, &byte, 1, 0)
            if n <= 0 { break }
            let idx = Int(byte)
            guard idx >= 0 && idx < MoodCue.names.count else { continue }
            let name = MoodCue.names[idx]
            if a.ignorePulse(now) && name != "Delegating" && name != "DelegationEnd" { continue }
            switch name {
            case "Delegating", "DelegationEnd":
                a.setChildren(name == "Delegating", now)
            case "Reflecting", "Learning", "Remembering":
                let study = name == "Reflecting" ? 0 : name == "Learning" ? 1 : 2
                a.cue(.study, now, start: true, pose: study)
            case "Painting":
                a.cue(.art, now, start: true, pose: 0)
            case "PixelArt":
                a.cue(.art, now, start: true, pose: 1)
            case "Sculpting":
                a.cue(.art, now, start: true, pose: 2)
            default:
                let map: [String: Mood] = ["Traveling": .traveling, "Thinking": .thinking, "Downloading": .downloading,
                                           "Writing": .writing, "Reading": .reading,
                                           "Researching": .researching, "Composing": .composing]
                if let m = map[name] { a.cue(m, now, start: true) }
            }
        }
    }

    /// Publish a cue for local testing (`--cue Reading`).
    static func emit(_ index: Int) {
        let fd = socket(AF_UNIX, SOCK_DGRAM, 0)
        guard fd >= 0 else { return }
        defer { close(fd) }
        var addr = sockaddr_un()
        addr.sun_family = sa_family_t(AF_UNIX)
        let path = socketPath
        withUnsafeMutablePointer(to: &addr.sun_path) { ptr in
            ptr.withMemoryRebound(to: CChar.self, capacity: 104) { dst in
                _ = path.utf8CString.withUnsafeBufferPointer { src in
                    memcpy(dst, src.baseAddress!, min(src.count, 104))
                }
            }
        }
        var byte = UInt8(index)
        _ = withUnsafePointer(to: &addr) { p in
            p.withMemoryRebound(to: sockaddr.self, capacity: 1) { sendto(fd, &byte, 1, 0, $0, socklen_t(MemoryLayout<sockaddr_un>.size)) }
        }
    }
}
