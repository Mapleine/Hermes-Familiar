import Foundation

final class AstraInbox {
    private(set) var count = 0
    private(set) var outcome = ""

    private let root: URL
    private let connected: Date

    init(
        root: URL = FileManager.default.urls(for: .cachesDirectory, in: .userDomainMask)[0]
            .appendingPathComponent("MoonleafMini/Astra-v1", isDirectory: true),
        connected: Date = Date()
    ) {
        self.root = root
        self.connected = connected
    }

    private enum Kind: String {
        case run, done, failed, cancelled

        var priority: Int {
            switch self {
            case .failed: return 3
            case .cancelled: return 2
            case .done: return 1
            case .run: return 0
            }
        }
    }

    private static func parse(_ name: String) -> (id: String, kind: Kind)? {
        guard let dot = name.lastIndex(of: ".") else { return nil }
        let id = name[..<dot]
        let ext = name[name.index(after: dot)...]
        guard id.utf8.count == 32,
              id.utf8.allSatisfy({ ($0 >= 48 && $0 <= 57) || ($0 >= 97 && $0 <= 102) }),
              let kind = Kind(rawValue: String(ext))
        else { return nil }
        return (String(id), kind)
    }

    func poll(_ now: Date) {
        var active = Set<String>()
        var finished = Set<String>()
        var best: (date: Date, kind: Kind)?

        let keys: Set<URLResourceKey> = [
            .fileSizeKey, .isRegularFileKey, .isSymbolicLinkKey, .contentModificationDateKey
        ]
        guard (try? root.resourceValues(forKeys: [.isSymbolicLinkKey]).isSymbolicLink) == false,
              let enumerator = FileManager.default.enumerator(
            at: root,
            includingPropertiesForKeys: Array(keys),
            options: [.skipsSubdirectoryDescendants]
        ) else {
            count = 0
            outcome = ""
            return
        }

        var seen = 0
        while seen < 256, let item = enumerator.nextObject() {
            seen += 1
            guard let url = item as? URL,
                  let (id, kind) = Self.parse(url.lastPathComponent),
                  let values = try? url.resourceValues(forKeys: keys),
                  values.isSymbolicLink == false,
                  values.isRegularFile == true, values.fileSize == 0,
                  let mtime = values.contentModificationDate
            else { continue }

            let age = now.timeIntervalSince(mtime)
            guard age >= 0 else { continue }

            switch kind {
            case .run:
                if age < 12 { active.insert(id) }
            case .done, .failed, .cancelled:
                guard age < 2.5 else { continue }
                finished.insert(id)
                guard mtime >= connected else { continue }
                if let current = best {
                    if mtime > current.date ||
                        (mtime == current.date && kind.priority > current.kind.priority) {
                        best = (date: mtime, kind: kind)
                    }
                } else {
                    best = (date: mtime, kind: kind)
                }
            }
        }

        active.subtract(finished)
        count = active.count
        outcome = count == 0 ? (best?.kind.rawValue ?? "") : ""
    }
}

func testAstraInbox() throws {
    let fm = FileManager.default
    let root = fm.temporaryDirectory
        .appendingPathComponent("AstraInbox-\(UUID().uuidString)", isDirectory: true)
    try fm.createDirectory(at: root, withIntermediateDirectories: true)
    defer { try? fm.removeItem(at: root) }

    let now = Date(timeIntervalSinceReferenceDate: 10_000)
    let box = AstraInbox(root: root, connected: now.addingTimeInterval(-2))
    let a = String(repeating: "a", count: 32)
    let b = String(repeating: "b", count: 32)
    let c = String(repeating: "c", count: 32)
    let d = "0123456789abcdef0123456789abcdef"
    let f = String(repeating: "f", count: 32)

    func touch(_ name: String, age: TimeInterval) throws {
        let url = root.appendingPathComponent(name)
        try Data().write(to: url)
        try fm.setAttributes(
            [.modificationDate: now.addingTimeInterval(-age)],
            ofItemAtPath: url.path
        )
    }

    try touch("\(a).run", age: 1)
    try touch("\(b).run", age: 11.9)
    try touch("\(c).run", age: 1)
    try touch("\(c).failed", age: 0.5)
    try touch("\(d).done", age: 0.5)
    try touch("not-an-id.run", age: 1)
    try touch("\(f).run", age: -1)
    try fm.createSymbolicLink(
        at: root.appendingPathComponent("\(String(repeating: "e", count: 32)).run"),
        withDestinationURL: root.appendingPathComponent("\(a).run")
    )

    box.poll(now)
    precondition(box.count == 2 && box.outcome == "")

    try fm.removeItem(at: root.appendingPathComponent("\(a).run"))
    try fm.removeItem(at: root.appendingPathComponent("\(b).run"))
    try touch("\(b).run", age: 12)
    box.poll(now)
    precondition(box.count == 0 && box.outcome == "failed")

    let late = AstraInbox(root: root, connected: now.addingTimeInterval(-0.2))
    late.poll(now)
    precondition(late.count == 0 && late.outcome == "")

    let missing = AstraInbox(root: root.appendingPathComponent("missing"), connected: now)
    missing.poll(now)
    precondition(missing.count == 0 && missing.outcome == "")
}
