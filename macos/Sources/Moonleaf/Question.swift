// Question.swift
// Port of src/Question.cs — clarification pages shown as a Moonleaf letter.

import Foundation
import AppKit

final class QuestionPage {
    let title: String
    let choices: [String]
    let multi: Bool
    var mask = 0
    var written = ""

    init(title: String, choices: [String], multi: Bool) {
        self.title = title
        self.choices = choices
        self.multi = multi
    }

    var answered: Bool { return mask != 0 || !written.trimmingCharacters(in: .whitespaces).isEmpty }

    func encode() -> String {
        if mask != 0 { return "pick \(mask)" }
        let data = written.trimmingCharacters(in: .whitespaces).data(using: .utf8) ?? Data()
        return "text " + data.base64EncodedString()
    }
}

final class QuestionCard: LetterCard {
    private let pages: [QuestionPage]
    private let limit: Int
    private var page = 0
    private var shown = Date.distantPast
    private var timer: Timer?
    private var bodyScroll: NSScrollView!
    private var pageLabel: NSTextField!
    private var accept: InkButton!
    private var previous: InkButton!
    private var reply: NSTextView!
    private var rows: [InkButton] = []
    var submitted = false

    init(anchor: NSRect?, seconds: Int, pages: [QuestionPage]) throws {
        self.pages = pages
        self.limit = seconds
        super.init(width: 560, height: 500, title: "Hermes-chan · A question for you")
        stamp = LetterCard.stampImage()
        addLabelFor("MOONLEAF   /   HERMES", NSRect(x: 108, y: 18, width: 216, height: 22),
                    color: letterAmber, size: 13, bold: true)
        addLabelFor("A question for you", NSRect(x: 107, y: 40, width: 213, height: 36),
                    color: letterCream, size: 22, bold: true)
        pageLabel = addLabelFor("", NSRect(x: 24, y: 95, width: 512, height: 26),
                                color: letterWine, size: 14, bold: true)

        bodyScroll = NSScrollView(frame: NSRect(x: 24, y: 124, width: 512, height: 299))
        bodyScroll.hasVerticalScroller = true
        bodyScroll.borderType = .noBorder
        bodyScroll.drawsBackground = true
        bodyScroll.backgroundColor = NSColor(srgb: letterCream)
        content.addSubview(bodyScroll)
        track(bodyScroll)

        let closeTitle = limit == 0 ? "Close sample" : "Use Hermes"
        _ = addButtonFor(closeTitle, NSRect(x: 24, y: 439, width: 142, height: 39),
                         fill: NSColor(srgb: letterWine)) { [weak self] _ in
            guard let self else { return }
            if self.limit > 0 { _ = focusHermesApp() }
            self.close()
        }
        previous = addButtonFor("Back", NSRect(x: 177, y: 439, width: 96, height: 39),
                                fill: NSColor(srgb: 0x434360)) { [weak self] _ in
            guard let self, self.page > 0 else { return }
            self.page -= 1
            self.showPage()
        }
        accept = addButtonFor("Send answer", NSRect(x: 346, y: 439, width: 190, height: 39),
                              fill: NSColor(srgb: 0x19625F)) { [weak self] _ in
            guard let self else { return }
            guard self.pages[self.page].answered else { return }
            if self.page + 1 < self.pages.count {
                self.page += 1
                self.showPage()
                return
            }
            for q in self.pages where !q.answered { return }
            self.submitted = self.limit == 0 || Date().timeIntervalSince(self.shown) < Double(self.limit)
            self.close()
        }
        showPage()
        applyZoom(Options().size, anchor: anchor)
        startClock()
    }

    @discardableResult
    private func addLabelFor(_ text: String, _ rect: NSRect, color: UInt32, size: CGFloat,
                             bold: Bool) -> NSTextField {
        let l = NSTextField(labelWithString: text)
        l.frame = rect
        l.textColor = NSColor(srgb: color)
        trackFont(l, NSFont.systemFont(ofSize: size, weight: bold ? .bold : .regular))
        l.lineBreakMode = .byTruncatingTail
        content.addSubview(l)
        track(l)
        return l
    }

    private func addButtonFor(_ title: String, _ rect: NSRect, fill: NSColor,
                              action: @escaping (InkButton) -> Void) -> InkButton {
        let b = InkButton(frame: rect)
        b.title = title
        b.fill = fill
        trackFont(b, NSFont.systemFont(ofSize: 12, weight: .bold))
        b.isBordered = false
        b.closure = action
        content.addSubview(b)
        track(b)
        return b
    }

    private func showPage() {
        let q = pages[page]
        pageLabel.stringValue = "QUESTION  \(page + 1) / \(pages.count)     "
            + (q.choices.isEmpty ? "Write your reply"
               : q.multi ? "Choose one or more, or write a reply" : "Choose one, or write a reply")
        previous.isEnabled = page > 0
        accept.title = page + 1 < pages.count ? "Next" : (limit == 0 ? "Finish sample" : "Send to Hermes")
        accept.isEnabled = q.answered

        let width: CGFloat = 490
        let doc = FlippedView(frame: NSRect(x: 0, y: 0, width: width, height: 300))
        var top: CGFloat = 0

        let titleLabel = NSTextField(wrappingLabelWithString: LetterCard.plain(q.title))
        titleLabel.font = NSFont.systemFont(ofSize: 13, weight: .bold)
        titleLabel.textColor = NSColor(srgb: letterInk)
        titleLabel.frame = NSRect(x: 0, y: top, width: width - 24, height: 36)
        doc.addSubview(titleLabel)
        top += 42

        rows = []
        for (i, choice) in q.choices.enumerated() {
            let text = LetterCard.plain(choice)
            let b = InkButton(frame: NSRect(x: 0, y: top, width: width - 24, height: 32))
            b.isBordered = false
            b.fill = NSColor(srgb: 0xFFFBEB)
            b.textColor = NSColor(srgb: letterInk)
            b.font = NSFont.systemFont(ofSize: 12, weight: .regular)
            b.alignment = .left
            let checked = (q.mask & (1 << i)) != 0
            b.title = (checked ? "✓   " : "○   ") + text
            b.closure = { [weak self] button in
                guard let self else { return }
                self.reply.string = ""
                q.written = ""
                q.mask = q.multi ? q.mask ^ (1 << i) : (1 << i)
                for (k, row) in self.rows.enumerated() {
                    let on = (q.mask & (1 << k)) != 0
                    row.title = (on ? "✓   " : "○   ") + LetterCard.plain(q.choices[k])
                }
                self.accept.isEnabled = q.answered
                button.needsDisplay = true
            }
            doc.addSubview(b)
            rows.append(b)
            top += 37
        }

        let hint = NSTextField(labelWithString: q.choices.isEmpty ? "Your answer" : "Or type your own answer")
        hint.font = NSFont.systemFont(ofSize: 11, weight: .bold)
        hint.textColor = NSColor(srgb: letterWine)
        hint.frame = NSRect(x: 0, y: top, width: width - 24, height: 20)
        doc.addSubview(hint)
        top += 22

        let replyHeight: CGFloat = q.choices.isEmpty ? 100 : 52
        let scroll = NSScrollView(frame: NSRect(x: 0, y: top, width: width - 24, height: replyHeight))
        scroll.hasVerticalScroller = true
        scroll.borderType = .lineBorder
        scroll.drawsBackground = true
        scroll.backgroundColor = NSColor(srgb: 0xFFFBEB)
        let tv = NSTextView(frame: NSRect(x: 0, y: 0, width: width - 28, height: replyHeight))
        tv.isEditable = true
        tv.isRichText = false
        tv.font = NSFont.systemFont(ofSize: 12)
        tv.textColor = NSColor(srgb: letterInk)
        tv.backgroundColor = NSColor(srgb: 0xFFFBEB)
        tv.string = q.written
        tv.delegate = self
        tv.isContinuousSpellCheckingEnabled = false
        tv.isGrammarCheckingEnabled = false
        tv.isAutomaticSpellingCorrectionEnabled = false
        tv.isAutomaticTextReplacementEnabled = false
        tv.isAutomaticQuoteSubstitutionEnabled = false
        tv.isAutomaticDashSubstitutionEnabled = false
        tv.isAutomaticDataDetectionEnabled = false
        tv.isAutomaticLinkDetectionEnabled = false
        scroll.documentView = tv
        doc.addSubview(scroll)
        reply = tv
        top += replyHeight + 8

        doc.frame = NSRect(x: 0, y: 0, width: width, height: max(top, 290))
        bodyScroll.documentView = doc
    }

    private func startClock() {
        shown = Date()
        guard limit > 0 else { return }
        timer = Timer.scheduledTimer(withTimeInterval: 0.5, repeats: true) { [weak self] _ in
            guard let self else { return }
            if Date().timeIntervalSince(self.shown) >= Double(self.limit) { self.close() }
        }
        if let t = timer { RunLoop.main.add(t, forMode: .common) }
    }

    override func close() {
        timer?.invalidate()
        timer = nil
        if NSApp.modalWindow === self { NSApp.stopModal() }
        super.close()
    }

    func runModal() {
        NSApp.activate(ignoringOtherApps: true)
        makeKeyAndOrderFront(nil)
        NSApp.runModal(for: self)
    }
}

extension QuestionCard: NSTextViewDelegate {
    func textDidChange(_ notification: Notification) {
        guard let q = pages[safe: page] else { return }
        q.written = reply.string
        if !reply.string.isEmpty {
            q.mask = 0
            for row in rows { row.title = String(row.title.dropFirst(4)).isEmpty ? row.title : row.title }
            for (k, row) in rows.enumerated() {
                row.title = "○   " + LetterCard.plain(q.choices[k])
                row.needsDisplay = true
            }
        }
        accept.isEnabled = q.answered
    }
}

extension Array {
    subscript(safe index: Int) -> Element? {
        return index >= 0 && index < count ? self[index] : nil
    }
}
