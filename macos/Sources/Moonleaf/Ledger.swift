import AppKit
import SQLite3

struct Ledger {
    var notice: String?
    var model: String?
    var updated: String?
    var prompt: Int?
    var limit: Int?
    var input: Int?
    var output: Int?
    var cache: Int?
    var compactions: Int?

    var capacity: Double? {
        guard let prompt, let limit, limit > 0 else { return nil }
        return Double(prompt)/Double(limit)
    }
    var hits: Double? {
        guard let cache, let input, cache > 0 || input > 0 else { return nil }
        return Double(cache)/(Double(cache)+Double(input))
    }

    static func read(_ path: String) -> Ledger {
        let missing = Ledger(notice: "No usage yet. Open a Hermes session.")
        var db: OpaquePointer?
        defer { sqlite3_close(db) }
        guard sqlite3_open_v2(path, &db, SQLITE_OPEN_READONLY, nil) == SQLITE_OK else { return missing }
        func query(_ summaries: String) -> String {
            """
            SELECT model, cache_read_tokens, input_tokens, output_tokens, model_config,
                   coalesce(last_activity_at,started_at), \(summaries)
            FROM sessions WHERE hidden=0 AND archived=0 AND (input_tokens>0 OR cache_read_tokens>0 OR output_tokens>0)
            ORDER BY coalesce(last_activity_at,started_at) DESC LIMIT 1
            """
        }
        let count = "(SELECT count(*) FROM messages WHERE session_id=sessions.id AND _compressed_summary=1)"
        var stmt: OpaquePointer?
        defer { sqlite3_finalize(stmt) }
        guard sqlite3_prepare_v2(db, query(count), -1, &stmt, nil) == SQLITE_OK ||
              sqlite3_prepare_v2(db, query("NULL"), -1, &stmt, nil) == SQLITE_OK,
              sqlite3_step(stmt) == SQLITE_ROW else { return missing }
        func field(_ i: Int32) -> String? {
            guard let p = sqlite3_column_text(stmt, i) else { return nil }
            return String(cString: p)
        }
        func valid(_ n: Int?) -> Int? { n.flatMap { $0 >= 0 ? $0 : nil } }
        func number(_ i: Int32) -> Int? { valid(field(i).flatMap { Int($0) }) }
        let config = (try? JSONSerialization.jsonObject(with: Data((field(4) ?? "{}").utf8))) as? [String: Any]
        let prompt = valid((config?["_usage_anchor"] as? [String: Any])?["prompt_tokens"] as? Int)
        let limit = valid((config?["_context_route"] as? [String: Any])?["context_length"] as? Int)
        var updated: String?
        if let seconds = Double(field(5) ?? ""), (0..<253402214400).contains(seconds) {
            updated = Date(timeIntervalSince1970: seconds).formatted(date: .abbreviated, time: .shortened)
        }
        return Ledger(model: field(0), updated: updated, prompt: prompt, limit: limit == 0 ? nil : limit,
                      input: number(2), output: number(3), cache: number(1), compactions: number(6))
    }
}

final class LedgerPage: NSView {
    override var isFlipped: Bool { true }
    var data = Ledger() { didSet { needsDisplay = true } }
    var refresh: (() -> Void)?
    var library: (() -> Void)?
    private lazy var buttons = ["Refresh", "Library"].map { name -> NSButton in
        let button = NSButton(title: name, target: self, action: #selector(tapped(_:)))
        button.isBordered = false
        button.wantsLayer = true
        button.layer?.backgroundColor = NSColor(srgbRed: 0.29, green: 0.18, blue: 0.27, alpha: 1).cgColor
        button.layer?.cornerRadius = 6
        addSubview(button)
        return button
    }
    @objc private func tapped(_ sender: NSButton) {
        if sender === buttons[0] { refresh?() } else { library?() }
    }
    override func mouseDown(with event: NSEvent) {
        if convert(event.locationInWindow, from: nil).y < 84*scale { window?.performDrag(with: event) }
        else { refresh?() }
    }
    private var scale: CGFloat { max(0.76, min(1.8, bounds.width/620, bounds.height/602)) }
    override func layout() {
        super.layout()
        let z = scale
        let width = (bounds.width-50*z)/2
        for (i, button) in buttons.enumerated() {
            button.frame = NSRect(x: 20*z + CGFloat(i)*(width+10*z), y: bounds.height-64*z, width: width, height: 44*z)
            button.attributedTitle = NSAttributedString(string: button.title, attributes: [
                .foregroundColor: NSColor.white, .font: NSFont.systemFont(ofSize: 19*z, weight: .medium)])
        }
    }
    override func draw(_ dirtyRect: NSRect) {
        let z = scale, w = bounds.width, pad = 20*z, top = 86*z
        let row = (bounds.height-top-115*z)/6
        func color(_ rgb: Int) -> NSColor {
            NSColor(srgbRed: CGFloat(rgb >> 16)/255, green: CGFloat((rgb >> 8)&255)/255, blue: CGFloat(rgb&255)/255, alpha: 1)
        }
        let ink = color(0x352234), cream = color(0xfcefcd), secondary = color(0x61463d)
        func block(_ x: CGFloat, _ y: CGFloat, _ width: CGFloat, _ h: CGFloat, _ fill: NSColor) {
            fill.setFill()
            NSRect(x:x, y:y, width:width, height:h).fill()
        }
        func label(_ s: String, _ y: CGFloat, _ h: CGFloat, _ size: CGFloat, _ tint: NSColor,
                   right: Bool = false, bold: Bool = false, width: CGFloat? = nil, leading: CGFloat? = nil) {
            let style = NSMutableParagraphStyle()
            style.alignment = right ? .right : .left
            style.lineBreakMode = .byTruncatingTail
            let font = NSFont.systemFont(ofSize:size*z, weight:bold ? .semibold : .regular)
            let height = ceil(font.ascender - font.descender + font.leading)
            let x = leading ?? pad
            let available = width ?? (w - x - pad)
            (s as NSString).draw(in: NSRect(x:right ? w-pad-available : x, y:y+(h-height)/2, width:available, height:height+2),
                withAttributes:[.font:font, .foregroundColor:tint, .paragraphStyle:style])
        }
        func tokens(_ n: Int?) -> String {
            guard let n else { return "—" }
            return n.formatted(.number.notation(.compactName).precision(.significantDigits(1...4)))
        }
        func percent(_ ratio: Double?) -> String { ratio.map { String(format:"%.1f%%",100*$0) } ?? "—" }
        block(0,0,w,bounds.height,cream)
        block(5,5,w-10,top-5,ink)
        let model = data.model == "deepseek-v4.1-flash" ? "DeepSeek V4.1 Flash" : data.model
        label("✦  Moonleaf Ledger", 6, top/2, 25, cream, bold:true, leading:max(pad,78))
        label("Latest session" + (model.map { "  ·  "+$0 } ?? ""), top/2, top/2-3, 18, color(0xffdba4))
        if let notice = data.notice { label(notice, top, row*4, 20, ink); return }
        label("Context capacity",top,row,21,ink)
        label(percent(data.capacity),top,row,22,ink,right:true,bold:true)
        block(w/6,top+row-8*z,w*2/3,16*z,color(0xe1cfaa))
        if let ratio = data.capacity { block(w/6,top+row-8*z,w*2/3*min(1,ratio),16*z,color(0x895b7f)) }
        var remaining = "Usage unavailable"
        if let limit = data.limit, let prompt = data.prompt { remaining = tokens(max(0,limit-prompt))+" remaining" }
        label(tokens(data.prompt)+" / "+tokens(data.limit)+" tokens",top+row+8*z,row-8*z,18,secondary,width:w/2-pad)
        label(remaining,top+row+8*z,row-8*z,18,secondary,right:true,width:w/2-pad)
        let rows = [("Cache hit rate",percent(data.hits)), ("Context compactions",tokens(data.compactions)),
                    ("Uncached input",tokens(data.input)), ("Output generated",tokens(data.output))]
        for (i, pair) in rows.enumerated() {
            let y = top + CGFloat(i+2)*row
            block(pad,y,w-2*pad,1,color(0xd2b591))
            label(pair.0,y,row,21,ink,width:w*0.65)
            label(pair.1,y,row,22,ink,right:true,bold:true,width:w*0.3)
        }
        block(pad,top+6*row,w-2*pad,1,color(0xd2b591))
        label("Last updated  ·  "+(data.updated ?? "—"),top+6*row,51*z,18,secondary)
    }
}
