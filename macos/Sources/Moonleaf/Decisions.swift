// Decisions.swift
// The answer contract, kept pure so it can be tested without a window.

import Foundation

enum Decision {
    /// Only an explicit approval, made inside the window, grants consent.
    static func approval(requestID: String, digest: String, approved: Bool,
                         elapsed: Double, limit: Int, session: Bool = false, allowSession: Bool = false) -> String {
        let inside = elapsed >= 1.2 && elapsed < Double(limit)
        if session && allowSession && inside { return "\(requestID) \(digest) session" }
        return approved && inside ? "\(requestID) \(digest) once" : "\(requestID) \(digest) deny"
    }
}

enum Selftest {
    static func run() -> Int32 {
        var bad = 0
        do { try testAstraInbox() }
        catch { print("FAIL Astra inbox: \(error)"); return 1 }
        func expect(_ got: String, _ want: String, _ label: String) {
            if got != want { bad += 1; print("FAIL \(label): got \(got)") }
            else { print("ok   \(label)") }
        }

        let activity = Activity()
        let log = "2026-12-13 10:30:33,012 INFO [demo] "
        activity.line(log + "agent.turn_context: conversation turn: session=demo", 1)
        activity.line(log + "agent.conversation_loop: Turn ended: reason=success", 1.1)
        expect(String(describing: activity.get(2)), "thinking", "short thought")
        expect(String(describing: activity.get(3)), "complete", "victory")
        activity.line(log + "agent.turn_context: conversation turn: session=demo origin=background_review", 4)
        activity.line(log + "agent.tool_executor: tool patch started", 5)
        expect(String(describing: activity.get(8)), "idle", "post-turn tool dropped")
        activity.line(log + "agent.turn_context: conversation turn: session=demo", 9)
        activity.line(log + "agent.conversation_compression: context compression started: session=demo", 10)
        expect(String(describing: activity.get(11)), "compressing", "compression")
        activity.line(log + "agent.turn_finalizer: Turn ended: reason=failed", 12)
        expect(String(describing: activity.get(18)), "idle", "failure settles")

        let id = String(repeating: "a", count: 32)
        let dg = String(repeating: "b", count: 64)
        expect(Decision.approval(requestID: id, digest: dg, approved: true, elapsed: 2.0, limit: 120),
               "\(id) \(dg) once", "approve inside window")
        expect(Decision.approval(requestID: id, digest: dg, approved: true, elapsed: 0.5, limit: 120),
               "\(id) \(dg) deny", "approve before grace period")
        expect(Decision.approval(requestID: id, digest: dg, approved: true, elapsed: 121, limit: 120),
               "\(id) \(dg) deny", "approve after expiry")
        expect(Decision.approval(requestID: id, digest: dg, approved: false, elapsed: 2, limit: 120),
               "\(id) \(dg) deny", "explicit deny")

        for allowed in [false, true] {
            let result = Decision.approval(requestID: id, digest: dg, approved: false, elapsed: 2, limit: 120,
                                           session: true, allowSession: allowed)
            expect(result, "\(id) \(dg) " + (allowed ? "session" : "deny"), "session permission")
        }
        // Question encoding, exactly as the plugin's _answers parses it.
        let page = QuestionPage(title: "Pick a palette", choices: ["A", "B", "C"], multi: false)
        page.mask = 2
        print("ENC " + page.encode())
        let typed = QuestionPage(title: "Anything else?", choices: [], multi: false)
        typed.written = "  use the rosewood one, please  "
        print("ENC " + typed.encode())
        let nonce = String(repeating: "c", count: 32)
        print("NONCE " + nonce)
        print(bad == 0 ? "selftest passed" : "selftest failed: \(bad)")
        return bad == 0 ? 0 : 1
    }
}
