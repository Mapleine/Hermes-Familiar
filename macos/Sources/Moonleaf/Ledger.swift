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
        block(0,0,384,296,ink)
        block(6,6,372,284,gold)
        block(9,9,366,278,0xffefce)
        block(9,9,366,58,ink)
        for (y, line) in ["     g     ","    ggg    ","     g     "," rrr   rrr ","rgggr rgggr","rggggrggggr","rggggrggggr","rggggrggggr","rrrrr rrrrr","     r     "].enumerated() {
            for (x,c) in line.enumerated() where c != " " {
                block(24+x*3,22+y*3,3,3,c == "g" ? gold : 0xed7264)
            }
        }
        func label(_ s: String, _ x: Int, _ y: Int, _ w: Int, _ size: CGFloat, _ color: NSColor, right: Bool = false) {
            let style = NSMutableParagraphStyle()
            style.alignment = right ? .right : .left
            style.lineBreakMode = .byTruncatingMiddle
            (s as NSString).draw(in: NSRect(x:x,y:y,width:w,height:24), withAttributes:
                [.font: NSFont.monospacedSystemFont(ofSize:size,weight:.medium), .foregroundColor:color,.paragraphStyle:style])
        }
        label("Moonleaf Ledger",70,19,290,17,.white)
        label("Latest session  •  click to refresh",70,42,300,12,.white)
        for (i,row) in rows.enumerated() {
            let y = 81+i*34
            block(23,y+24,338,1,0xe5c49d)
            label(row.0,23,y,115,13,.black)
            label(row.1,139,y,222,13,.black,right:true)
        }
    }
    var refresh: (() -> Void)?
    override func mouseDown(with event: NSEvent) { refresh?() }
}
