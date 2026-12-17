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
        func expect(_ got: String, _ want: String, _ label: String) {
            if got != want { bad += 1; print("FAIL \(label): got \(got)") }
            else { print("ok   \(label)") }
        }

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
