import AppKit

struct DeskReply: Decodable {
  struct Letter: Decodable {
    let id, digest, scope, session, command, reason: String
    let allowed: Bool
  }
  struct State: Decodable {
    let mood, activity, backend, approval: String?
    let stamp: Int64?
    let count: Int?
    let elapsed_ms: Double?
  }
  let delegating: Bool?
  let letters: [Letter]
  let grants: [[String]]
  let state: State
  let running, changed: Bool
}

final class Desk: NSObject {
  static let home = FileManager.default.homeDirectoryForCurrentUser.appendingPathComponent(
    ".hermes/moonleaf-desk")
  static func exchange(_ request: [String: Any], directory: URL = home) -> DeskReply? {
    var info = stat()
    guard lstat(directory.path, &info) == 0, info.st_uid == getuid(),
      info.st_mode & 0o170077 == 0o040000,
      let paths = try? FileManager.default.contentsOfDirectory(
        at: directory, includingPropertiesForKeys: [.contentModificationDateKey]),
      var data = try? JSONSerialization.data(withJSONObject: request)
    else { return nil }
    data.append(10)
    func date(_ url: URL) -> Date {
      (try? url.resourceValues(forKeys: [.contentModificationDateKey]).contentModificationDate)
        ?? .distantPast
    }
    for path in paths.filter({ $0.pathExtension == "sock" }).sorted(by: { date($0) > date($1) }) {
      guard lstat(path.path, &info) == 0, info.st_uid == getuid(),
            info.st_mode & 0o170000 == 0o140000 else { continue }
      var addr = sockaddr_un()
      addr.sun_family = sa_family_t(AF_UNIX)
      let bytes = Array(path.path.utf8) + [UInt8(0)]
      guard bytes.count <= MemoryLayout.size(ofValue: addr.sun_path) else { continue }
      withUnsafeMutableBytes(of: &addr.sun_path) { $0.copyBytes(from: bytes) }
      let fd = socket(AF_UNIX, SOCK_STREAM, 0)
      guard fd >= 0 else { continue }
      defer { close(fd) }
      var one: Int32 = 1
      var timeout = timeval(tv_sec: 1, tv_usec: 0)
      setsockopt(fd, SOL_SOCKET, SO_NOSIGPIPE, &one, 4)
      for key in [SO_RCVTIMEO, SO_SNDTIMEO] {
        setsockopt(fd, SOL_SOCKET, key, &timeout, socklen_t(MemoryLayout<timeval>.size))
      }
      let ok = withUnsafePointer(to: &addr) { p in
        p.withMemoryRebound(to: sockaddr.self, capacity: 1) {
          connect(fd, $0, socklen_t(MemoryLayout<sockaddr_un>.size))
        }
      }
      guard ok == 0 else { continue }
      guard data.withUnsafeBytes({ send(fd, $0.baseAddress, data.count, 0) }) == data.count else {
        return nil
      }
      var reply = Data()
      var buf = [UInt8](repeating: 0, count: 8192)
      while reply.count < 1_048_576 {
        let n = recv(fd, &buf, 8192, 0)
        guard n > 0 else { return nil }
        reply.append(contentsOf: buf.prefix(n))
        if reply.last == 10 { return try? JSONDecoder().decode(DeskReply.self, from: reply) }
      }
      return nil
    }
    return nil
  }

  private var busy = false, next = Date.distantPast, until = Date.distantPast
  private var previous: Int64?, recent: Mood?
  private var alert: NSAlert?, current: DeskReply.Letter?
  private var pending: [String: Any]?
  private var reply: DeskReply?
  private var result = ""
  var delegating: Bool { reply?.delegating == true }
  // A delayed snapshot can still report the previous tool after the log ended.
  // Drop that afterglow permanently while preserving live permission prompts.
  func clearFinishedTool() {
    recent = nil
    until = .distantPast
  }
  var mood: Mood? {
    if current != nil { return .permission }
    if let r = reply, r.running { return MoodNames.parse(r.state.mood ?? "") ?? .processing }
    return Date() < until ? recent : nil
  }
  private var enabled = false
  private var epoch = 0
  func setEnabled(_ value: Bool) {
    if enabled == value { return }
    enabled = value
    epoch += 1
    pending = nil
    next = .distantPast
    recent = nil
    previous = nil
    update(nil)
  }
  func poll() {
    guard enabled else { return }
    let generation = epoch
    guard !busy, pending != nil || Date() >= next else { return }
    busy = true
    let request = pending ?? [:]
    pending = nil
    DispatchQueue.global(qos: .utility).async {
      let r = Desk.exchange(request)
      DispatchQueue.main.async {
        self.busy = false
        guard generation == self.epoch && self.enabled else { return }
        self.next = Date().addingTimeInterval(r == nil ? 3 : 0.65)
        if !request.isEmpty {
          self.result = r?.changed == true ? "Updated" : "Unconfirmed — check Hermes"
        }
        self.update(r)
        if self.pending != nil { self.poll() }
      }
    }
  }
  private func update(_ r: DeskReply?) {
    if let state = r?.state, let stamp = state.stamp, stamp != previous {
      if reply != nil {
        recent = MoodNames.parse(state.mood == "Error" ? "error" : state.activity ?? "complete")
        until = Date().addingTimeInterval(recent == .traveling ? 8 : 3)
      }
      previous = stamp
    }
    reply = r
    guard pending == nil else { return }
    let card = r?.letters.first
    guard card?.digest != current?.digest else { return }
    alert?.window.orderOut(nil)
    current = card
    alert = nil
    guard let card else { return }
    let a = NSAlert()
    a.messageText = "Hermes · " + card.scope
    a.informativeText =
      "Session " + card.session + "\n" + LetterCard.plain(card.reason)
      + (card.allowed ? "\nThis session covers this action and delivery mode across windows." : "")
    let scroll = NSScrollView(frame: NSRect(x: 0, y: 0, width: 410, height: 120))
    let text = NSTextView(frame: scroll.bounds)
    text.isContinuousSpellCheckingEnabled = false
    text.isGrammarCheckingEnabled = false
    text.isAutomaticSpellingCorrectionEnabled = false
    text.isEditable = false
    text.isVerticallyResizable = true
    text.font = .monospacedSystemFont(ofSize: 13, weight: .regular)
    text.string = LetterCard.plain(card.command)
    scroll.documentView = text
    scroll.hasVerticalScroller = true
    a.accessoryView = scroll
    for title in ["Deny", "Approve once"] + (card.allowed ? ["This session"] : []) {
      let b = a.addButton(withTitle: title)
      b.keyEquivalent = ""
      b.target = self
      b.action = #selector(answer(_:))
    }
    alert = a
    a.layout()
    // Never accept on Return, or on a click meant for a just-retired card.
    a.window.defaultButtonCell = nil
    for button in a.buttons { button.keyEquivalent = "" }
    for button in a.buttons.dropFirst() { button.isEnabled = false }
    DispatchQueue.main.asyncAfter(deadline: .now() + 1.2) { [weak self, weak a] in
      guard let a, self?.alert === a else { return }
      for button in a.buttons.dropFirst() { button.isEnabled = true }
    }
    a.window.animationBehavior = .none
    a.window.level = .floating
    a.window.center()
    a.window.orderFrontRegardless()
  }
  @objc private func answer(_ b: NSButton) {
    guard enabled, b.isEnabled, let card = current, let index = alert?.buttons.firstIndex(of: b), pending == nil else {
      return
    }
    guard index < 2 || (index == 2 && card.allowed) else { return }
    pending = ["id": card.id, "digest": card.digest, "choice": ["deny", "once", "session"][index]]
    alert?.window.orderOut(nil)
    current = nil
    alert = nil
    poll()
  }
  @objc private func revoke(_ item: NSMenuItem) {
    guard enabled, let row = item.representedObject as? [String], reply?.grants.contains(row) == true,
      pending == nil
    else { return }
    pending = ["revoke": row]
    poll()
  }
  func menuItem() -> NSMenuItem {
    let item = NSMenuItem(
      title: !enabled ? "Hermes · Disconnected" : reply == nil ? "Hermes · Waiting for desk" : "Hermes · Connected", action: nil,
      keyEquivalent: "")
    let menu = NSMenu()
    if let s = reply?.state, let backend = s.backend {
      menu.addItem(
        withTitle:
          "\(backend) · \(s.count ?? 1) action(s) · \(Int(s.elapsed_ms ?? 0)) ms · \(s.approval ?? "")",
        action: nil, keyEquivalent: "")
    }
    if !result.isEmpty { menu.addItem(withTitle: result, action: nil, keyEquivalent: "") }
    let rows = reply?.grants ?? []
    if rows.isEmpty { menu.addItem(withTitle: "No session grants", action: nil, keyEquivalent: "") }
    for row in rows where row.count == 2 {
      let button = menu.addItem(
        withTitle: "Revoke " + row[1] + " · " + row[0], action: #selector(revoke(_:)),
        keyEquivalent: "")
      button.target = self
      button.representedObject = row
    }
    item.submenu = menu
    return item
  }
}
