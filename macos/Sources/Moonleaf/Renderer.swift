// Renderer.swift
// Port of src/Library.cs drawing primitives + a .NET-compatible Random.
// All geometry is integer rasterisation into a 224x180 buffer, exactly as the
// Windows original does, so the artwork is reproduced pixel-for-pixel.

import Foundation

/// Byte-compatible port of System.Random's subtractive generator (netfx 4.x),
/// needed because shelf spines and floor grain are seeded deterministically.
final class DotNetRandom {
    private var seedArray = [Int](repeating: 0, count: 56)
    private var inext = 0
    private var inextp = 21
    private static let MBIG = 2_147_483_647

    init(_ seed: Int) {
        let subtraction: Int = (seed == Int(Int32.min)) ? Int(Int32.max) : abs(seed)
        var mj = 161_803_398 - subtraction
        seedArray[55] = mj
        var mk = 1
        for i in 1..<55 {
            let ii = (21 * i) % 55
            seedArray[ii] = mk
            mk = mj &- mk
            if mk < 0 { mk += DotNetRandom.MBIG }
            mj = seedArray[ii]
        }
        for _ in 1..<5 {
            for i in 1..<56 {
                seedArray[i] = seedArray[i] &- seedArray[1 + (i + 30) % 55]
                if seedArray[i] < 0 { seedArray[i] += DotNetRandom.MBIG }
            }
        }
    }

    private func internalSample() -> Int {
        var locINext = inext
        var locINextp = inextp
        locINext += 1
        if locINext >= 56 { locINext = 1 }
        locINextp += 1
        if locINextp >= 56 { locINextp = 1 }
        var retVal = seedArray[locINext] &- seedArray[locINextp]
        if retVal == DotNetRandom.MBIG { retVal -= 1 }
        if retVal < 0 { retVal = retVal &+ 0x7FFFFFFF }
        seedArray[locINext] = retVal
        inext = locINext
        inextp = locINextp
        return retVal
    }

    /// Sample(): uniform in [0, 1)
    private func sample() -> Double {
        return Double(internalSample()) * 4.6566128752457969E-10
    }

    /// Next(min, max): max exclusive, min inclusive.
    func next(_ minValue: Int, _ maxValue: Int) -> Int {
        let range = maxValue - minValue
        if range <= Int(Int32.max) {
            return Int(sample() * Double(range)) + minValue
        }
        return minValue
    }

    func next(_ maxValue: Int) -> Int { return next(0, maxValue) }
}

/// Packed ARGB, matching C# `c | 0xff000000`.
@inline(__always) func C(_ c: Int) -> UInt32 { return UInt32(truncatingIfNeeded: c) | 0xFF00_0000 }

/// C# Math.Round: banker's rounding (to even).
@inline(__always) func csRound(_ v: Double) -> Int {
    if v.isNaN || v.isInfinite { return 0 }
    return Int(v.rounded(.toNearestOrEven))
}

enum Mood: Int, CaseIterable {
    case idle, reading, researching, thinking, downloading, writing, composing,
         approval, complete, error, resting, tea, pet, hello, art, study, pointer, typing, processing, permission, delegating, traveling, incoming, compressing
    var computer: Bool { rawValue >= Mood.pointer.rawValue && rawValue <= Mood.permission.rawValue }
}

final class Library {
    static let W = 224, H = 180, X = 24, Y = 28

    var shift = 0
    var px = [UInt32](repeating: 0, count: W * H)
    var skylight = [UInt32](repeating: 0, count: W * H)
    var room: [UInt32] = []

    // Canonical Moonleaf ink ramps.
    let ink = 0x281932, dk = 0x42233C, wood = 0x753747, oak = 0xAF5450, honey = 0xE78A58,
        gold = 0xFFBD60, light = 0xFFEDAC, paper = 0xFFF2D6, tan = 0xE3A36D, red = 0xC03955,
        pink = 0xFF7580, mint = 0x7CE1BB, leaf = 0x38918A, pine = 0x235261, white = 0xFFFDF1,
        sky = 0x62528F, navy = 0x302657

    var t = 0
    var astraCount = 0, astraResult = ""

    // Presentation state shared with Palette.swift / Sky.swift (src/Atelier.cs, src/Sky.cs).
    var theme = 0, daylight = 0, weather = 0, variant = 0, station = 0
    var lampOn = true, playing = false, playingRibbon = false
    var timeMode = 0, weatherMode = 0
    var previewClock: Date? = nil
    var lastTheme = -1
    var inks: [UInt32: UInt32] = [:]
    var tintKeys = [UInt32](repeating: 0xFFFF_FFFF, count: 1024)
    var tintVals = [UInt32](repeating: 0, count: 1024)
    var handsDrawn = 0

    public init() {}

    // MARK: - Primitives (src/Library.cs)

    func P(_ x0: Int, _ y0: Int, _ c: Int) {
        let x = x0 + Library.X + shift
        let y = y0 + Library.Y
        if x >= 0 && x < Library.W && y >= 0 && y < Library.H {
            px[y * Library.W + x] = C(c)
        }
    }

    func R(_ x0: Int, _ y0: Int, _ w: Int, _ h: Int, _ c: Int) {
        let x = x0 + Library.X + shift
        let y = y0 + Library.Y
        let colour = C(c)
        let jStart = max(0, y), jEnd = min(y + h, Library.H)
        let iStart = max(0, x), iEnd = min(x + w, Library.W)
        if jStart >= jEnd || iStart >= iEnd { return }
        for j in jStart..<jEnd {
            let base = j * Library.W
            for i in iStart..<iEnd { px[base + i] = colour }
        }
    }

    func L(_ x0: Int, _ y0: Int, _ u: Int, _ v: Int, _ c: Int, _ size: Int = 1) {
        var x = x0, y = y0
        let a = abs(u - x0), b = -abs(v - y0)
        let sx = x < u ? 1 : -1, sy = y < v ? 1 : -1
        var e = a + b
        while true {
            R(x, y, size, size, c)
            if x == u && y == v { break }
            let f = 2 * e
            if f >= b { e += b; x += sx }
            if f <= a { e += a; y += sy }
        }
    }

    func E(_ x: Int, _ y: Int, _ a: Int, _ b: Int, _ c: Int) {
        let d = (Double(b) + 0.28)
        for j in -b...b {
            let w = Int(a <= 0 ? 0 : Double(a) * (1 - Double(j * j) / (d * d)).squareRoot() + 0.36)
            R(x - w, y + j, 2 * w + 1, 1, c)
        }
    }

    func O(_ x: Int, _ y: Int, _ a: Int, _ b: Int, _ c: Int, _ line: Int = -1) {
        let outline = line < 0 ? ink : line
        E(x, y, a, b, outline)
        E(x, y, a - 1, b - 1, c)
    }

    func B(_ x: Int, _ y: Int, _ w: Int, _ h: Int, _ c: Int, _ line: Int = -1) {
        R(x, y, w, h, line < 0 ? ink : line)
        R(x + 1, y + 1, w - 2, h - 2, c)
    }

    func D(_ x: Int, _ y: Int, _ w: Int, _ h: Int, _ c: Int) {
        if h == 0 { return }
        for j in -h...h {
            let k = w * (h - abs(j)) / h
            R(x - k, y + j, k * 2 + 1, 1, c)
        }
    }

    /// Scanline polygon fill plus outline, straight from the original.
    func F(_ c: Int, _ q: [Int]) {
        let n = q.count
        if n < 6 { return }
        var lo = Library.H, hi = -Library.Y
        var i = 1
        while i < n { lo = min(q[i], lo); hi = max(q[i], hi); i += 2 }

        var z = [Int](repeating: 0, count: n / 2)
        for y in lo...hi {
            var m = 0
            var k = 0
            while k < n {
                let jn = (k + 2) % n
                let a = q[k + 1], b = q[jn + 1]
                if (a <= y && y < b) || (b <= y && y < a) {
                    z[m] = q[k] + (y - a) * (q[jn] - q[k]) / (b - a)
                    m += 1
                }
                k += 2
            }
            if m > 1 { z[0..<m].sort() }
            var s = 0
            while s + 1 < m {
                R(z[s], y, z[s + 1] - z[s] + 1, 1, c)
                s += 2
            }
        }

        var k = 0
        while k < n {
            L(q[k], q[k + 1], q[(k + 2) % n], q[(k + 3) % n], c)
            k += 2
        }
    }

    func Star(_ x: Int, _ y: Int, _ s: Int, _ c: Int) {
        D(x, y, s / 2 + 1, s / 2 + 1, c)
        R(x - s, y, 2 * s + 1, 1, c)
        R(x, y - s - 1, 1, 2 * s + 3, c)
        P(x, y, white)
    }

    func Heart(_ x: Int, _ y: Int, _ c: Int) {
        // Two round lobes with a two-step notch and a tapered point.
        for s in stride(from: -1, through: 1, by: 2) {
            R(x + 2 * s - 1, y - 4, 3, 1, ink)
            R(x + 2 * s - 2, y - 3, 5, 4, ink)
            R(x + 5 * s, y - 2, 1, 2, ink)
        }
        for i in 0 ... 4 {
            R(x - 4 + i, y + i, 9 - 2 * i, 1, ink)
        }
        for s in stride(from: -1, through: 1, by: 2) {
            R(x + 2 * s - 1, y - 3, 3, 3, c)
            R(x + 4 * s, y - 2, 1, 2, c)
        }
        P(x, y - 1, c)
        for i in 0 ... 3 {
            R(x - 3 + i, y + i, 7 - 2 * i, 1, c)
        }
        P(x - 2, y - 2, white)
    }

    func Twig(_ x0: Int, _ y0: Int, _ dir: Int, _ count: Int) {
        var x = x0, y = y0
        for i in 0..<count {
            let s = (i % 2 == 0 ? 1 : -1) * dir
            L(x, y, x + s, y + 5, dk, 2)
            E(x + 3 * s, y + 2, 3, 2, ink)
            E(x + 3 * s, y + 2, 2, 1, i % 3 == 1 ? leaf : 0x649C65)
            L(x + s, y + 2, x + 4 * s, y + 1, i % 3 == 1 ? mint : 0xC1D66D)
            P(x + 5 * s, y, 0xB3CE77)
            x += s
            y += 4
        }
    }

    func Flower(_ x: Int, _ y: Int, _ c: Int) {
        E(x, y, 4, 3, dk)
        E(x, y, 3, 4, dk)
        for s in stride(from: -1, to: 2, by: 2) {
            E(x + s * 2, y, 1, 1, c)
            E(x, y + s * 2, 1, 1, c)
        }
        E(x, y, 1, 1, gold)
        P(x, y, light)
    }

    func Tome(_ x: Int, _ y: Int, _ w: Int, _ h: Int, _ c: Int) {
        B(x, y - h, w, h, c)
        R(x + 1, y - h + 1, w - 2, 1, honey)
        R(x + 2, y - h + 2, w - 5, h - 3, tan)
        R(x + 3, y - h + 2, w - 6, h - 4, paper)
        R(x + w - 4, y - h + 2, 3, h - 3, c)
    }

    func Rail(_ x: Int, _ y: Int, _ w: Int, _ timber: Int = -1, _ trim: Int = -1, _ grain: Int = -1) {
        let timber = timber < 0 ? wood : timber
        let trim = trim < 0 ? oak : trim
        let grain = grain < 0 ? honey : grain
        B(x, y, w, 7, timber)
        R(x + 1, y + 1, w - 2, 2, trim)
        R(x + 2, y + 1, w - 5, 1, grain)
        R(x + 3, y + 4, w - 6, 1, dk)
    }

    func Case(_ x: Int, _ side: Int) {
        B(x - 2, 38, 40, 85, wood)
        B(x, 40, 36, 77, dk)
        let colors = [0x964357, 0x278087, 0xE38753, 0x73508A, 0xBC5052, 0x456C89, 0x6A944F]
        let rnd = DotNetRandom(x + 18)
        for j in 0..<3 {
            let y = 61 + 24 * j
            var tx = x + 2
            while tx < x + 32 {
                let w = min(x + 35 - tx, rnd.next(4, 8))
                let h = rnd.next(11, 19)
                let c = colors[rnd.next(colors.count)]
                B(tx, y - h, w, h + 1, c)
                R(tx + 1, y - h + 2, 1, h - 3, 0xFFBC81)
                R(tx + 1, y - 3, w - 2, 1, gold)
                if w > 4 {
                    R(tx + 1, y - h + 3, w - 2, 1, tan)
                    R(tx + 2, y - h + 5, w - 4, 3, dk)
                    P(tx + 2, y - h + 6, gold)
                }
                tx += w
            }
            Rail(x - 2, y, 40)
        }

        for i in 0..<2 {
            let tx = x - 2 + i * 36
            B(tx, 38, 6, 76, wood)
            R(tx + 1, 39, 1, 71, oak)
            R(tx + 3, 42, 1, 65, dk)
            for j in 0..<3 {
                B(tx - 1, 40 + 24 * j, 8, 5, oak)
                R(tx, 41 + 24 * j, 6, 1, gold)
            }
        }

        Rail(x - 5, 34, 46)
        Rail(x - 3, 31, 42)
        let edge = side < 0 ? x : x + 35
        O(edge, 29, 3, 4, oak)
        D(edge, 27, 2, 4, gold)
        P(edge, 25, light)
        for i in 0..<5 {
            E(edge - i * side * 5, 34, 5, 3, pine)
            E(edge - i * side * 5, 32, 3, 2, 0x699C60)
            R(edge - i * side * 5, 31, 3, 1, 0xB9D779)
        }

        Twig(edge + side * 3, 34, side, 7)
        Twig(edge - side * 7, 35, -side, 3)
        Flower(edge - side * 2, 33, pink)
        Flower(edge - side * 13, 32, paper)
    }

    // MARK: - Animation helpers (src/Hermes.cs)

    func Wave(_ p: Int, _ a: Int) -> Int {
        guard p != 0 else { return 0 }
        return csRound(Double(a) * sin(2 * Double.pi * Double(t) / Double(p)))
    }
}
