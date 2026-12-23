import AppKit
import SQLite3

enum Ledger {
    static func rows(_ path: String) -> [(String, String)] {
        let missing = [("No usage yet", "Open a Hermes session")]
        var db: OpaquePointer?
        defer { sqlite3_close(db) }
        guard sqlite3_open_v2(path, &db, SQLITE_OPEN_READONLY, nil) == SQLITE_OK else { return missing }
        let query = """
            SELECT model, actual_cost_usd, estimated_cost_usd, cache_read_tokens,
                   input_tokens, output_tokens, api_call_count, model_config
            FROM sessions WHERE api_call_count > 0 AND hidden = 0 AND archived = 0
            ORDER BY coalesce(last_activity_at, started_at) DESC LIMIT 1
            """
        var stmt: OpaquePointer?
        defer { sqlite3_finalize(stmt) }
        guard sqlite3_prepare_v2(db, query, -1, &stmt, nil) == SQLITE_OK,
              sqlite3_step(stmt) == SQLITE_ROW else { return missing }
        func field(_ i: Int32) -> String? {
            guard let p = sqlite3_column_text(stmt, i) else { return nil }
            return String(cString: p)
        }
        let config = (try? JSONSerialization.jsonObject(with: Data((field(7) ?? "{}").utf8))) as? [String: Any]
        func tokens(_ n: Int?) -> String { n?.formatted() ?? "—" }
        let prompt = (config?["_usage_anchor"] as? [String: Any])?["prompt_tokens"] as? Int
        let limit = (config?["_context_route"] as? [String: Any])?["context_length"] as? Int
        let actual = field(1).flatMap { Double($0) }
        let cost = actual ?? field(2).flatMap { Double($0) }
        let cache = field(3).flatMap { Int($0) }
        return [("Model", field(0) ?? "—"),
                (actual == nil && cost != nil ? "Est. API cost" : "API cost", cost.map { String(format: "$%.4f", $0) } ?? "Unknown"),
                ("Prompt / limit", tokens(prompt) + " / " + tokens(limit)),
                ("Cache reads", cache.map { $0 > 0 ? tokens($0) + " tokens" : "No hits" } ?? "—"),
                ("Input / output", tokens(Int(field(4) ?? "")) + " / " + tokens(Int(field(5) ?? ""))),
                ("API calls", field(6) ?? "—")]
    }
}

final class LedgerPage: NSView {
    override var isFlipped: Bool { true }
    var rows: [(String, String)] = [] { didSet { needsDisplay = true } }

    override func draw(_ dirtyRect: NSRect) {
        func block(_ x: Int, _ y: Int, _ w: Int, _ h: Int, _ rgb: Int) {
            NSColor(srgbRed: CGFloat(rgb >> 16)/255, green: CGFloat((rgb >> 8)&255)/255,
                    blue: CGFloat(rgb&255)/255, alpha: 1).setFill()
            NSRect(x: x, y: y, width: w, height: h).fill()
        }
        let ink = 0x392439, gold = 0xffcd76
        let w = Int(bounds.width), h = Int(bounds.height)
        let pitch = max(38, (h - 98) / 6)
        let font = min(23, min(CGFloat(w)/29, CGFloat(pitch)/2.4))
        let divider = Int(font * 9.0) + 24
        block(0,0,w,h,ink)
        block(6,6,w-12,h-12,gold)
        block(9,9,w-18,h-18,0xffefce)
        block(9,9,w-18,66,ink)
        for (y, line) in ["     g     ","    ggg    ","     g     "," rrr   rrr ","rgggr rgggr","rggggrggggr","rggggrggggr","rggggrggggr","rrrrr rrrrr","     r     "].enumerated() {
            for (x,c) in line.enumerated() where c != " " {
                block(24+x*3,22+y*3,3,3,c == "g" ? gold : 0xed7264)
            }
        }
        func label(_ s: String, _ x: Int, _ y: Int, _ w: Int, _ size: CGFloat, _ color: NSColor, right: Bool = false) {
            let style = NSMutableParagraphStyle()
            style.alignment = right ? .right : .left
            style.lineBreakMode = .byTruncatingMiddle
            (s as NSString).draw(in: NSRect(x:x,y:y,width:w,height:32), withAttributes:
                [.font: NSFont.systemFont(ofSize:size,weight:right ? .medium : .regular), .foregroundColor:color,.paragraphStyle:style])
        }
        label("Moonleaf Ledger",70,15,w-92,21,.white)
        label("Latest session  •  click to refresh",70,44,w-92,14,.white)
        for (i,row) in rows.enumerated() {
            let top = 80+i*pitch
            let y = top + (pitch - Int(font*1.25))/2
            block(23,top+pitch-1,w-46,1,0xe5c49d)
            label(row.0,23,y,divider-27,font,.black)
            label(row.1,divider,y,w-divider-23,font,.black,right:true)
        }
    }
    var refresh: (() -> Void)?
    override func mouseDown(with event: NSEvent) { refresh?() }
}
