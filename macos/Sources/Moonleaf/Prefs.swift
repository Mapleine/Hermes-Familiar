// Prefs.swift
// Mirrors the Windows preference files (%LOCALAPPDATA%\MoonleafMini\window.txt
// and sound.txt) in ~/Library/Application Support/MoonleafMini/.

import Foundation

enum Prefs {
    static let dir: URL = {
        #if FAMILIAR_TEST
        let base = URL(fileURLWithPath: "/tmp/Moonleaf-" + UUID().uuidString)
        #else
        let base = FileManager.default.homeDirectoryForCurrentUser
            .appendingPathComponent("Library/Application Support/MoonleafMini", isDirectory: true)
        #endif
        try? FileManager.default.createDirectory(at: base, withIntermediateDirectories: true,
                                                 attributes: [.posixPermissions: 0o700])
        return base
    }()

    static var windowFile: URL { return dir.appendingPathComponent("window.txt") }
    static var soundFile: URL { return dir.appendingPathComponent("sound.txt") }

    static func readLines(_ url: URL) -> [String] {
        guard let text = try? String(contentsOf: url, encoding: .utf8) else { return [] }
        return text.components(separatedBy: .newlines)
    }

    static func writeLines(_ url: URL, _ lines: [String]) {
        let text = lines.joined(separator: "\n") + "\n"
        try? text.write(to: url, atomically: true, encoding: .utf8)
    }
}

final class Options {
    /// Letter zoom percentages (Windows: "Letter size" in the menu).
    static let sizes = [100, 125, 150, 175, 200, 225, 250]

    var theme = 0
    var size = 150          // letter zoom, percent
    var units = 4           // library scale units (2, 4, 6, 8, 10) == 1.0x ... 5.0x
    static let libraryScales = [2, 4, 6, 8, 10]
    var tune = 0          // chime choice
    var folder = ""
    var station = 1
    var volume = 50
    var chimeVolume = 35
    var jingleVolume = 60
    var letters = true
    var keepOnTop = true
    var crt = false

    init() { load() }

    /// Library scale in half-units per art pixel (Windows scale units).
    var pixelScale: Int { return max(2, min(10, units)) }

    static func normalizedUnits(_ value: Int) -> Int {
        let clamped = max(2, min(10, value))
        if libraryScales.contains(clamped) { return clamped }
        return max(2, (clamped / 2) * 2)
    }

    func load() {
        let w = Prefs.readLines(Prefs.windowFile)
        if w.count > 3 { keepOnTop = Bool(w[3].lowercased()) ?? true }
        if w.count >= 12, let u = Int(w[11]) { units = Options.normalizedUnits(u) }
        else if w.count >= 3, let u = Int(w[2]) { units = Options.normalizedUnits(u * 2) }
        if w.count >= 13 { crt = (w[12] == "True" || w[12].lowercased() == "true") }

        let v = Prefs.readLines(Prefs.soundFile)
        guard v.count >= 4 else { return }
        theme = max(0, min(8, Int(v[0]) ?? 0))
        size = Options.sizes.contains(Int(v[1]) ?? 150) ? (Int(v[1]) ?? 150) : 150
        tune = max(0, min(4, Int(v[2]) ?? 0))
        volume = max(10, min(100, Int(v[3]) ?? 50))
        if v.count >= 5 { folder = v[4] }
        if v.count >= 7 {
            station = max(0, min(3, Int(v[5]) ?? 0))
            station = v.count > 9 && v[9] == "radio-v2" ? min(station, RadioChannel.names.count - 1) : [1, 0, 0, 2][station]
            chimeVolume = max(0, min(100, Int(v[6]) ?? 35))
        }
        if v.count >= 8 { jingleVolume = max(0, min(100, Int(v[7]) ?? 60)) }
        if v.count >= 9 { letters = (v[8] == "True" || v[8] == "true") }
    }

    func save() {
        Prefs.writeLines(Prefs.soundFile, [
            String(theme), String(size), String(tune), String(volume), folder,
            String(station), String(chimeVolume), String(jingleVolume), letters ? "True" : "False", "radio-v2",
        ])
    }
}
