// main.swift
// Entry point. Headless modes (--png / --sheet / --digest / --cue) exist so the
// port can be verified against the reference renders without a display.

import Foundation
import AppKit
import CoreGraphics
import ImageIO
import AVFoundation
import UniformTypeIdentifiers

func flagValue(_ name: String) -> String? {
    let args = CommandLine.arguments
    guard let i = args.firstIndex(of: name), i + 1 < args.count else { return nil }
    return args[i + 1]
}

func intValue(_ name: String, _ fallback: Int) -> Int {
    return Int(flagValue(name) ?? "") ?? fallback
}

func renderOne(_ mood: Mood, _ variant: Int, _ theme: Int, _ frame: Int, ambient: Int,
               lampOn: Bool, daylight: Int, timeMode: Int = 0, weatherMode: Int = 0) -> Library {
    let art = Library()
    art.theme = theme
    art.variant = variant
    art.lampOn = lampOn
    art.daylight = daylight
    art.timeMode = timeMode
    art.weatherMode = weatherMode
    art.prepare()
    art.shift = 0
    art.Draw(mood, frame, ambient)
    return art
}

func writeImage(_ art: Library, _ path: String, scale: Int) -> Bool {
    return art.writePNG(URL(fileURLWithPath: path), scale: scale)
}

func fnv(_ pixels: [UInt32]) -> UInt64 {
    var h: UInt64 = 0xcbf29ce484222325
    for p in pixels {
        h ^= UInt64(p)
        h = h &* 0x100000001b3
    }
    return h
}

func sheet(_ path: String, scale: Int, theme: Int) -> Bool {
    var cells: [(Mood, Int)] = []
    for m in Mood.allCases {
        for v in 0..<Library.poseCount(m) { cells.append((m, v)) }
    }
    let cols = 5
    let cw = Library.W * scale, ch = Library.H * scale
    let rows = (cells.count + cols - 1) / cols
    let w = cols * cw, h = rows * ch
    var buf = [UInt32](repeating: 0xFF1A1426, count: w * h)

    for (i, cell) in cells.enumerated() {
        let art = renderOne(cell.0, cell.1, theme, 7, ambient: 7, lampOn: true,
                            daylight: Library.lightAt(Date()))
        let ox = (i % cols) * cw, oy = (i / cols) * ch
        for y in 0..<Library.H {
            for dy in 0..<scale {
                let dst = (oy + y * scale + dy) * w + ox
                for x in 0..<Library.W {
                    let c = art.px[y * Library.W + x]
                    if c == 0 { continue }
                    for dx in 0..<scale { buf[dst + x * scale + dx] = c }
                }
            }
        }
    }

    guard let ctx = CGContext(data: &buf, width: w, height: h, bitsPerComponent: 8,
                              bytesPerRow: w * 4, space: CGColorSpaceCreateDeviceRGB(),
                              bitmapInfo: CGImageAlphaInfo.premultipliedFirst.rawValue
                                        | CGBitmapInfo.byteOrder32Little.rawValue),
          let img = ctx.makeImage(),
          let dest = CGImageDestinationCreateWithURL(URL(fileURLWithPath: path) as CFURL,
                                                     UTType.png.identifier as CFString, 1, nil) else { return false }
    CGImageDestinationAddImage(dest, img, nil)
    return CGImageDestinationFinalize(dest)
}

let args = CommandLine.arguments

#if FAMILIAR_TEST
if args.contains("--controls") { testControls(); exit(0) }
#endif

if args.contains("--desk-check") {
    guard let r = Desk.exchange([:]) else { print("Desk unavailable"); exit(1) }
    print("Desk connected, running=\(r.running), letters=\(r.letters.count), grants=\(r.grants.count), mood=\(r.state.mood ?? "idle")")
    exit(0)
}
if let kind = flagValue("--snapshot") {
    snapshotCard(kind, to: flagValue("--to") ?? "out/card.png")
    exit(0)
}

if let cmd = flagValue("--risk") {
    let r = RiskAnalyzer.assess(cmd, "verification probe", "terminal")
    print("\(r.levelText)  lamp=0x\(String(r.lamp, radix: 16))  \(r.reason)")
    print(r.summary)
    exit(0)
}

if args.contains("--bench") {
    let art = Library()
    art.prepare()
    let n = 300
    var t0 = Date()
    for i in 0..<n { art.Draw(.idle, i % 48, i % 36) }
    let drawMS = Date().timeIntervalSince(t0) / Double(n) * 1000
    t0 = Date()
    for _ in 0..<n { _ = art.bitmap(scale: 4) }
    let bmpMS = Date().timeIntervalSince(t0) / Double(n) * 1000
    print(String(format: "draw %.2f ms, bitmap %.2f ms, total %.2f ms/frame", drawMS, bmpMS, drawMS + bmpMS))
    exit(0)
}

if args.contains("--audio-check") {
    var valid = true
    var total = 0
    for station in 0..<RadioChannel.names.count {
        let files = RadioChannel.tracks(station: station)
        var durs: [String] = []
        for f in files {
            if let p = try? AVAudioPlayer(contentsOf: f), p.duration > 0, p.numberOfChannels == 2 {
                durs.append(String(format: "%.1fs", p.duration))
            } else {
                valid = false
                durs.append("FAILED")
            }
        }
        valid = valid && files.count == 6
        total += files.count
        print("\(RadioChannel.names[station]): \(files.count) tracks \(durs.joined(separator: " "))")
    }
    print("\(total) tracks total")
    exit(valid && total == 24 ? 0 : 1)
}

if args.contains("--activity") {
    let path = flagValue("--activity") ?? (NSHomeDirectory() + "/.hermes/logs/agent.log")
    guard let text = try? String(contentsOfFile: path, encoding: .utf8) else {
        print("cannot read \(path)"); exit(2)
    }
    let a = Activity()
    var now = 0.0
    var seen: [Mood: Int] = [:]
    var lines = 0
    for raw in text.split(separator: "\n", omittingEmptySubsequences: false) {
        let line = String(raw)
        guard !line.isEmpty else { continue }
        now += 0.25
        a.line(line, now)
        lines += 1
        seen[a.get(now), default: 0] += 1
    }
    print("\(lines) log lines from \(path)")
    print("final mood: \(a.get(now))  requests: \(a.requests)  completions: \(a.completions)")
    for (m, n) in seen.sorted(by: { $0.value > $1.value }) { print("  \(m) \(n)") }
    exit(0)
}

if args.contains("--selftest") {
    exit(Selftest.run())
}

if args.contains("--letter") || args.contains("--letter-session") {
    exit(Cmd.letter(demo: args.contains("--sample"), allowSession: args.contains("--letter-session")))
}

if args.contains("--question") {
    exit(Cmd.question(demo: args.contains("--sample")))
}

if args.contains("--undelivered") {
    // The answer was submitted but the gateway had already moved on. Windows
    // shows a small notice; here it stays quiet rather than stealing focus.
    exit(0)
}

if args.contains("--cue") {
    let name = flagValue("--cue") ?? ""
    if let idx = MoodCue.names.firstIndex(where: { $0.lowercased() == name.lowercased() }) {
        Signals.emit(idx)
        exit(0)
    }
    FileHandle.standardError.write("unknown cue\n".data(using: .utf8)!)
    exit(2)
}

// The author's own render sweep (test.cs): every scene must keep exactly two
// hands drawn, must never leave a hole in the desk band, must animate, and all
// All scenes must be distinct. Run with --sweep.
func sweep() -> Int32 {
    let art = Library()
    art.prepare()
    art.theme = intValue("--theme", 0)
    var failures: [String] = []
    var seen = Set<Int32>()
    var frames = 0

    for m in Mood.allCases {
        for v in 0..<Library.poseCount(m) {
            var unique = Set<Int32>()
            for k in 0..<48 {
                art.variant = v
                art.lampOn = !args.contains("--lamp-off")
                art.timeMode = 1 + k % 4
                art.weatherMode = 1 + k % (Library.skyTitles.count - 1)
                art.Draw(m, k, k)
                frames += 1
                if art.handsDrawn != 2 {
                    failures.append("hands \(art.handsDrawn) \(m) v\(v) f\(k)")
                }
                var hole = false
                for y in 91..<118 {
                    for x in 23...153 where art.px[(y + Library.Y) * Library.W + x + Library.X] >> 24 != 255 {
                        hole = true
                        break
                    }
                    if hole { break }
                }
                if hole { failures.append("transparent desk \(m) v\(v) f\(k)") }

                var hash: Int32 = 23
                for pixel in art.px { hash = hash &* 31 &+ Int32(bitPattern: pixel) }
                unique.insert(hash)
                if k == 3 { seen.insert(hash) }
            }
            if unique.count < 20 { failures.append("too few frames \(m) v\(v): \(unique.count)") }
        }
    }

    art.theme = 0
    art.lampOn = true
    // Memory index sleeve stays clear of both cuffs.
    art.variant = 5
    art.Draw(.idle, 5, 5)
    let sleeve = art.px[(Library.Y + 97) * Library.W + Library.X + 117] & 0xFFFFFF
    if sleeve != 0xFFF2D6 { failures.append(String(format: "memory sleeve %06x", sleeve)) }

    let radio = (Library.Y + 113) * Library.W + Library.X
    let shadow = art.px[radio]
    art.variant = 3
    for k in 0..<48 {
        art.Draw(.hello, k, 5)
        if art.px[radio] != shadow { failures.append("Peekaboo radio shadow \(k)") }
        art.Draw(.tea, k, 5)
        if art.px[(Library.Y + 103) * Library.W + Library.X + 115] & 0xFFFFFF != 0xFFEDAC {
            failures.append("Parfait sleeve \(k)")
        }
        art.Draw(.pet, k, 5)
        for edge in [76, 114] {
            if art.px[(Library.Y + 104) * Library.W + Library.X + edge] & 0xFFFFFF != 0xE78A58 {
                failures.append("Portrait frame \(k)")
            }
        }
    }

    // Progress meter tips fill exactly on schedule.
    for v in 0..<3 {
        for k in 0..<48 {
            art.variant = v
            art.Draw(.downloading, k, 5)
            let tip = art.px[(Library.Y + 26) * Library.W + Library.X + 117] & 0xFFFFFF
            let full = v == 0 ? 35 : 31
            if (tip == 0xFFFDF1) != (k >= full) {
                failures.append("meter v\(v) f\(k) tip \(String(format: "%06x", tip))")
            }
        }
    }

    if Library.lightAt(Calendar.current.date(from: DateComponents(year: 2026, month: 12, day: 13, hour: 13))!) != 2
        || Library.lightAt(Calendar.current.date(from: DateComponents(year: 2026, month: 12, day: 13, hour: 0))!) != 4 {
        failures.append("day/night thresholds")
    }
    if seen.count != 83 { failures.append("distinct scenes \(seen.count) of 83") }

    print("\(frames) renders, \(seen.count) distinct scenes, \(failures.count) failures")
    for f in failures.prefix(20) { print("  FAIL \(f)") }
    return failures.isEmpty ? 0 : 1
}

if args.contains("--sweep") {
    exit(sweep())
}

if args.contains("--digest") {
    let theme = intValue("--theme", 0)
    var count = 0
    for m in Mood.allCases {
        let poses = Library.poseCount(m)
        for v in 0..<poses {
            let art = renderOne(m, v, theme, 7, ambient: 7, lampOn: true, daylight: 2)
            print(String(format: "%@ %d %016llx", String(describing: m), v, fnv(art.px)))
            count += 1
        }
    }
    FileHandle.standardError.write("\(count) scenes\n".data(using: .utf8)!)
    exit(0)
}

if args.contains("--sheet") {
    let out = flagValue("--sheet") ?? "sheet.png"
    let ok = sheet(out, scale: intValue("--scale", 2), theme: intValue("--theme", 0))
    exit(ok ? 0 : 1)
}

if args.contains("--png") {
    let out = flagValue("--png") ?? "frame.png"
    let mood = MoodNames.parse(flagValue("--mood") ?? "idle") ?? .idle
    let variation = intValue("--variant", 0)
    let theme = intValue("--theme", 0)
    let frame = intValue("--frame", 7)
    let lamp = !args.contains("--lamp-off")
    let art = renderOne(mood, variation, theme, frame, ambient: frame, lampOn: lamp,
                        daylight: intValue("--daylight", Library.lightAt(Date())),
                        timeMode: intValue("--time", 0),
                        weatherMode: intValue("--weather", 0))
    exit(writeImage(art, out, scale: intValue("--scale", 4)) ? 0 : 1)
}

// Default: the companion.
let app = NSApplication.shared
let controller = AppController()
app.delegate = controller
app.run()
