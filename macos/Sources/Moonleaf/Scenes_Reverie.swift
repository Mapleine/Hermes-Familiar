// Scenes_Reverie.swift
// Port of src/Reverie.cs and src/Study.cs: medal, counting sheep, star chart,
// abacus sums, windowsill garden, bubble wand, deep-reflection study and the
// constellation pillow.

import Foundation

extension Library {
    private static let cxStars = [116, 126, 137, 148, 141, 126, 116]
    private static let cyStars = [54, 39, 50, 37, 59, 62, 54]

    private static let digits: [[Character]] = [
        Array("111101101101111"), Array("010110010010111"), Array("111001111100111"),
        Array("111001111001111"), Array("101101111001001"), Array("111100111001111"),
        Array("111100111101111"), Array("111001010010010"), Array("111101111101111"),
        Array("111101111001111"),
    ]

    func Medal(_ x: Int, _ y: Int) {
        for s in stride(from: -1, through: 1, by: 2) {
            L(x - 3, y - 10, x + s * 9 - 3, y - 18, ink, 7)
            L(x - 2, y - 10, x + s * 9 - 2, y - 18, 0xAB2542, 5)
            L(x, y - 9, x + s * 9, y - 17, 0xFF7778, 2)
        }

        B(x - 5, y - 11, 11, 5, 0xFFCE56)
        O(x, y, 11, 11, 0xA65923)
        O(x, y - 1, 10, 10, 0xFFDA59, 0xFFF1A9)
        O(x, y - 1, 8, 8, 0xFFBF35, 0xC17819)
        for i in -1...1 {
            for s in -1...1 {
                D(x + s * 9, y + i * 3, 1, 1, 0xFFFAAF)
            }
        }
        R(x - 1, y - 6, 3, 11, 0x8B401D)
        L(x - 4, y - 3, x - 1, y - 6, 0x8B401D, 2)
        R(x - 4, y + 3, 9, 2, 0x8B401D)
        R(x - 1, y - 6, 1, 9, white)
        Star(x + 6 + Wave(16, 2), y - 7, 2 + t % 3, white)
    }

    func Moonboy(_ x: Int) {
        let k = t % 48
        let step = k % 16
        let cx = x + Wave(16, 2)
        let y = 92 + Wave(8, 1) - (k >= 39 ? 2 : 0)
        let tap = step < 3 ? 2 : 0
        Sleeve(cx - 13, y + 15, x - 22, 105)
        Sleeve(cx + 13, y + 15 - tap, x + 22, 105)

        // Lilac handheld seen from behind, with a cartridge and a swinging charm.
        E(x, 119, 19, 2, deskWood)
        B(cx - 8, y - 1, 17, 8, 0x70608e)
        R(cx - 6, y, 13, 1, 0xc9b9e1)
        for i in 0 ... 2 {
            let tone = i == 0 ? ink : i == 1 ? 0x7761b4 : 0xc9acff
            R(cx - 11, y + 1 + i, 23, 26 - 2 * i, tone)
            R(cx - 13 + i, y + 3, 27 - 2 * i, 22, tone)
        }
        R(cx - 10, y + 3, 21, 1, 0xf4ddff)
        R(cx - 11, y + 4, 1, 10, 0xf4ddff)
        B(cx - 8, y + 5, 17, 9, 0x564484, 0x8a6ec1)
        E(cx - 1, y + 9, 3, 3, 0xffdd63)
        E(cx, y + 8, 2, 2, 0x564484)
        Star(cx + 4, y + 8, 1, white)
        R(cx - 7, y + 16, 15, 1, 0x9574be)
        R(cx - 2, y + 17, 5, 1, 0x78639f)
        for j in 0 ... 3 {
            R(cx + j * 2, y + 21 - j / 2, 1, 3, 0x725796)
        }
        R(cx - 9, y + 6, 1, 2, step < 4 ? white : mint)
        let charm = cx + 21 + Wave(12, 2)
        L(cx + 13, y + 8, charm, y + 15, plum, 2)
        L(cx + 13, y + 8, charm, y + 15, gold)
        D(charm, y + 17, 4, 4, ink)
        Star(charm, y + 17, 3, gold)
        Paw(cx - 12, y + 16 + Wave(8, 1))
        Paw(cx + 12, y + 15 - tap)

        // A magnified LCD in a thought bubble. Each press sends the rabbit
        // over one gap, collecting the third star just as Hermes cheers.
        let dark = 0x234249
        let green = 0x609664
        let lcd = 0xd6f59c
        O(120, 54, 2, 2, silk)
        O(125, 49, 3, 3, silk)
        for i in 0 ... 2 {
            let tone = i == 0 ? ink : i == 1 ? silk : dark
            R(120 + i, 12 + i, 44 - 2 * i, 33 - 2 * i, tone)
            R(117 + i, 15 + i, 50 - 2 * i, 27 - 2 * i, tone)
            R(118 + i, 13 + i, 48 - 2 * i, 31 - 2 * i, tone)
        }
        R(121, 16, 42, 25, lcd)
        R(121, 16, 42, 1, 0xa2d879)
        if variant == 8 { PancakePaws(k, dark, green, lcd); return }
        if variant == 9 { PearlDive(k, dark, green, lcd); return }
        for j in 0 ... 2 {
            D(146 + j * 6, 20, 2, 2, k >= j * 16 + 7 ? dark : 0xa2d879)
        }
        for i in 0 ... 41 {
            let tile = (i + step * 2) % 32
            if (tile < 22) {
                R(121 + i, 37, 1, 4, green)
                P(121 + i, 37, dark)
                if (tile % 4 == 0) {
                    P(121 + i, 39, lcd)
                }
            }
        }
        let h = max(0, 8 - (step - 8) * (step - 8) / 4)
        let a = 133
        let b = 33 - h
        E(a, b, 4, 3, dark)
        E(a + 2, b - 2, 3, 3, dark)
        R(a, b - 7, 2, 5, dark)
        R(a + 3, b - 7, 2, 4, dark)
        R(a - 6, b - 1, 3, 3, green)
        P(a + 3, b - 3, lcd)
        R(a - 3, b + 3, 3, 1, dark)
        R(a + 2, b + 3, 3, 1, dark)
        if (step < 7) {
            Star(151 - step * 2, 27, 3, dark)
        } else {
            Star(141, 24 - (step - 7) / 2, 1, green)
            if (step >= 12) {
                Star(183 - step * 2, 27, 3, dark)
            }
        }
        if (k >= 39) {
            Heart(49, 56 - k + 39, pink)
            Star(60, 44, 2, gold)
        }
    }

    func Stargazer(_ x: Int, _ y: Int, _ sway: Int) {
        // All three sections pivot on the near eye. The palm follows the barrel.
        let rise = 14 - sway
        let grip = y - rise / 2 + 6
        Hand(66, 108, 63, 106)
        Sleeve(x + 32, grip, x + 22, 104)
        O(x + 11, y, 6, 7, plum)
        E(x + 11, y - 1, 5, 5, lilac)
        E(x + 12, y, 5, 6, plum)
        L(x + 7, y, x + 9, y - 4, shine)
        for i in 0 ... 42 {
            let a = x + 12 + i
            let c = y - (rise * i + 21) / 42
            let r = i < 10 ? 4 : i < 23 ? 6 : 8
            let ring = i == 3 || i == 10 || i == 23 || i == 38
            let top = c - r
            R(a, top, 1, 2 * r + 1, ink)
            R(a, top + 1, 1, 2 * r - 1, i < 23 ? pine : wood)
            R(a, top + 2, 1, r, i < 23 ? leaf : oak)
            P(a, top + 2, i < 23 ? mint : honey)
            if (ring) {
                O(a, c, 3, r + 1, honey, ink)
                E(a, c - 1, 2, r - 1, gold)
                R(a - 1, c - r + 2, 2, 2, light)
            }
        }
        let end = y - rise
        O(x + 54, end, 7, 10, honey)
        E(x + 55, end - 1, 6, 9, gold)
        O(x + 56, end, 5, 8, pine)
        E(x + 57, end - 1, 3, 6, leaf)
        E(x + 57, end - 3, 2, 3, mint)
        Star(x + 57, end - 4, 2, white)
        Paw(x + 32, grip)
        Flare(128, 48, gold)
        Tome(72, 116, 28, 6, leaf)
    }

    func AtlasGlobe() {
        // Turn the map behind a stationary brass meridian.
        O(84, 116, 12, 3, oak)
        E(84, 115, 10, 2, honey)
        R(79, 114, 10, 1, gold)
        R(82, 109, 5, 6, oak)
        R(83, 110, 2, 5, honey)
        O(84, 98, 16, 16, gold, oak)
        O(84, 98, 14, 14, 0x3878a9)
        for j in -12 ... 12 {
            for i in -12 ... 12 {
                let rr = i * i + j * j
                if (rr <= 152) {
                    let a = (i - j / 3 + 68 - t % 48) % 48
                    let b = j + i / 4
                    let west = (a - 9) * (a - 9) + (b + 5) * (b + 5) * 2 < 32 || (a - 11) * (a - 11) * 2 + (b - 1) * (b - 1) < 23
                    let east = (a - 26) * (a - 26) + (b + 5) * (b + 5) * 3 < 56 || (a - 25) * (a - 25) * 2 + b * b < 22
                    let islands = (a - 33) * (a - 33) + (b - 6) * (b - 6) * 2 < 11 || (a - 43) * (a - 43) + (b - 2) * (b - 2) < 18
                    let land = west || east || islands
                    let shadow = rr > 120 || i + j > 9
                    let ocean = shadow ? 0x398db9 : j < -2 ? 0x79dbe2 : 0x53bfd9
                    let coast = shadow ? 0x428b72 : b < -3 ? 0xbeea80 : 0x84cb69
                    P(84 + i, 98 + j, land ? coast : ocean)
                }
            }
        }
        L(75, 94, 79, 90, 0xc1ffea)
        P(76, 94, white)
        R(80, 90, 2, 1, white)
        O(77, 83, 2, 2, gold, oak)
        L(69, 102, 72, 108, honey)
        L(90, 112, 94, 109, light)
    }

    func StarPillow(_ x: Int) {
        // The original low lilac oval and three small embroidered stars.
        O(x, 112, 26, 7, lilac)
        E(x, 111, 25, 6, 0x9d84bd)
        E(x, 110, 23, 5, 0xcab2df)
        R(x - 10, 106, 21, 1, 0xe2cced)
        for s in stride(from: -1, through: 1, by: 2) {
            L(x + 22 * s, 109, x + 18 * s, 107, 0xf5ddff)
            L(x + 22 * s, 114, x + 17 * s, 115, 0xe6cbfa)
            R(x + 8 * s - 2, 116, 5, 1, 0xe6cbfa)
            P(x + 7 * s, 109, silk)
            P(x + 11 * s, 112, silk)
        }
        for j in -1 ... 1 {
            D(x + 15 * j, 111, 3, 3, 0xaa7399)
            Star(x + 15 * j, 110, 2, 0xffe480)
        }
    }

    func CountingSheep(_ x: Int) {
        StarPillow(x)
        // A tiny lamb vaults over a crescent, landing in a puff of stardust.
        let k = t % 32
        // Leave the cutout transparent to the changing sky.
        for j in -10 ... 10 {
            for i in -10 ... 10 {
                let radius = i * i + j * j
                let cutout = (i - 4) * (i - 4) + (j + 4) * (j + 4)
                if (radius <= 105 && cutout > 76) {
                    P(90 + i, 35 + j, radius > 78 ? gold : 0xffeb94)
                }
            }
        }
        Star(96, 29, 2, white)
        let jump = min(k, 24)
        let a0 = 51 + jump * 3
        let d = jump - 12
        let b0 = 12 + d * d / 6
        if (k < 25) {
            for s in stride(from: -1, through: 1, by: 2) {
                R(a0 + s * 4, b0 + 4, 2, 4, dk)
                E(a0 + 4 * s, b0, 5, 5, plum)
                E(a0 + 4 * s, b0, 4, 4, silk)
            }
            E(a0, b0 - 1, 6, 7, plum)
            E(a0, b0 - 1, 5, 6, silk)
            E(a0, b0 + 3, 5, 2, lace)
            E(a0, b0 + 1, 5, 3, silk)
            O(a0 + 7, b0, 5, 4, plum)
            E(a0 + 6, b0 - 4, 4, 2, white)
            E(a0 + 3, b0 - 1, 2, 1, rose)
            P(a0 + 8, b0 - 1, white)
            P(a0 + 10, b0 + 1, pink)
            Star(a0 - 13, b0 + Wave(8, 2), 1, mint)
        } else {
            Heart(124, 35 - (k - 25) * 2, pink)
            Star(113, 32, 2, gold)
            Star(135, 30, 2, white)
        }
    }
    func StarChart() {
        let f = t % 36
        for i in 0..<6 {
            let x = Library.cxStars[i], y = Library.cyStars[i]
            let p = max(0, min(4, f - i * 4))
            if p > 0 {
                let a = x + (Library.cxStars[i + 1] - x) * p / 4
                let b = y + (Library.cyStars[i + 1] - y) * p / 4
                L(x, y, a, b, 0x443768, 2)
                L(x, y, a, b, 0x96FFF4)
                if p < 4 { Star(a, b, 2, white) }
            }
        }

        for i in 0..<6 {
            let x = Library.cxStars[i], y = Library.cyStars[i]
            let r = f >= i * 4 ? 3 : 1
            D(x, y, r + 1, r + 1, navy)
            Star(x, y, r, f >= i * 4 ? 0xFFDA68 : lilac)
        }

        if f >= 23 { Star(133, 51, min(6, 36 - f), white) }
        L(72, 110, 59 + Wave(14, 2), 91, ink, 3)
        L(73, 110, 60 + Wave(14, 2), 91, honey)
        Star(61 + Wave(14, 2), 91, 3, light)
        Paw(73, 110)
    }

    func Sums() {
        let f = t % 24
        let x = 118, y = 48 + Wave(24, 2), a = 1 + t / 24 % 4, b = 5 - (1 + t / 24 % 4) / 2
        B(x - 3, y - 4, 36, 18, 0x253659, 0xFFC96D)
        for j in 0..<3 {
            if j == 2 && f < 10 { continue }
            let d = Library.digits[j == 0 ? a : j == 1 ? b : a + b]
            for i in 0..<15 where d[i] == "1" {
                R(x + j * 12 + (i % 3) * 2, y + i / 3 * 2, 2, 2, j == 2 ? 0xFFD771 : 0x87F3CF)
            }
        }

        R(x + 7, y + 4, 4, 1, white)
        R(x + 8, y + 2, 1, 5, white)
        R(x + 19, y + 3, 4, 1, white)
        R(x + 19, y + 6, 4, 1, white)
        if f >= 10 { Star(x + 31, y - 3, 2 + f % 3, light) }
    }

    func Garden() {
        let f = t % 36
        let h = max(0, min(12, min(f - 7, 35 - f) * 2))
        Sleeve(73, 109, 63, 106)
        if f >= 17 && f < 30 {
            let ax = 99 + Wave(14, 2), ay = 76 + Wave(24, 1)
            Hand(ax + 13, ay + 17, 113, 106)
            Lens(ax, ay)
        } else {
            Hand(114, 99 + Wave(18, 2), 113, 107)
            let y = 96 + Wave(18, 2)
            // Porcelain can with a loop handle, flared rose and rolled lip.
            O(113, y, 6, 6, mint)
            E(113, y, 4, 4, pine)
            E(113, y, 3, 3, peach)
            F(ink, [100, y, 91, y - 6, 89, y - 3, 99, y + 6])
            L(91, y - 4, 100, y + 2, leaf, 2)
            L(91, y - 5, 100, y + 1, mint)
            L(88, y - 3, 91, y - 7, dk, 3)
            L(89, y - 3, 92, y - 7, gold)
            O(105, y + 1, 8, 7, pine)
            E(104, y + 1, 6, 6, 0x33afa0)
            R(99, y - 4, 12, 3, 0x67ddbc)
            R(100, y, 1, 4, 0xa8ffe2)
            O(105, y - 5, 7, 2, mint)
            R(100, y - 6, 10, 1, pine)
            R(100, y - 4, 6, 1, silk)
            R(101, y + 6, 9, 1, gold)
            D(105, y + 2, 3, 3, pine)
            Star(105, y + 2, 1, light)
            if f < 16 {
                for i in 0..<3 {
                    let p = (i * 4 + f * 2) % 12
                    D(90 - p / 3, y - 2 + p, 1, 2, 0x6ADCFB)
                    P(90 - p / 3, y - 3 + p, white)
                }
            }
        }

        let a = 84 + Wave(18, 1)
        L(84, 108, a, 104 - h, pine, 2)
        let stem = 103 - h / 2
        for s in stride(from: -1, through: 1, by: 2) {
            let u = 84 + 4 * s
            let v = stem - s
            E(u, v, 4, 2, pine)
            E(u, v - 1, 3, 1, 0x69c86c)
            L(u - s, v, u + 3 * s, v - 2, 0xb9ed75)
        }
        let bloom = 103 - h * 5 / 6
        if (h > 7) {
            // Two layers of scalloped petals open around a honey center.
            for s in stride(from: -1, through: 1, by: 2) {
                O(a + s * 3, bloom, 3, 3, 0xff8197, 0x953452)
                O(a, bloom + s * 3, 3, 3, 0xff8197, 0x953452)
            }
            for s in stride(from: -1, through: 1, by: 2) {
                E(a + s * 3, bloom, 2, 2, 0xff9fa5)
                E(a, bloom + s * 3, 2, 2, 0xffb8bd)
                R(a + s * 3 - 1, bloom - 1, 2, 1, silk)
            }
            O(a, bloom, 2, 2, gold, 0xc54859)
            P(a, bloom - 1, light)
        } else {
            O(a, bloom, 3, 3, 0xff8691, 0x9d3d54)
            L(a - 2, bloom, a, bloom + 2, 0xffc3bc)
            P(a - 1, bloom - 1, white)
        }
        if f > 15 && f < 28 { Star(77, 89 + Wave(8, 2), 2, light) }
        // A tapered terracotta pot with a glazed lip and a tiny painted heart.
        E(84, 116, 9, 1, deskWood)
        F(dk, [75, 106, 93, 106, 90, 116, 78, 116])
        F(0xa04748, [76, 107, 92, 107, 89, 115, 79, 115])
        F(0xe4764e, [77, 108, 90, 108, 88, 114, 79, 114])
        L(78, 109, 79, 112, 0xffae71)
        R(75, 104, 19, 4, dk)
        R(74, 105, 21, 2, dk)
        R(75, 105, 19, 2, 0xf99656)
        R(76, 105, 15, 1, 0xffce82)
        R(78, 105, 3, 1, silk)
        R(81, 110, 7, 2, silk)
        P(82, 109, silk)
        P(86, 109, silk)
        R(82, 112, 5, 1, silk)
        R(83, 113, 3, 1, silk)
        P(84, 114, silk)
        if f >= 17 && f < 30 {
            let bug = 79 + (f - 17) / 2
            O(bug, 85, 3, 2, 0xF43843)
            R(bug, 84, 1, 3, ink)
            P(bug - 2, 85, ink)
            P(bug + 2, 85, ink)
            E(bug + 3, 85, 1, 1, ink)
        }

        Paw(73, 109)
    }

    func Bubbles(_ x: Int, _ y: Int) {
        let f = t % 24
        let a = x + 7 + max(0, min(15, min(f - 6, 24 - f) * 3))
        Hand(71, 110, 63, 107)
        Hand(a + 3, 103, 112, 107)
        // Round glass, a meniscus, and a small bubble caught in the soap.
        O(77, 110, 7, 7, 0x5582b7)
        E(77, 109, 6, 5, 0xacedea)
        E(77, 112, 5, 3, 0x3277ae)
        E(77, 110, 5, 2, 0x63cef0)
        R(73, 110, 7, 1, 0xc1fbf4)
        R(73, 106, 2, 3, white)
        P(72, 108, white)
        O(78, 112, 2, 2, 0x499bd0, 0xc1fbf4)
        P(77, 111, white)
        P(81, 108, white)
        P(74, 113, mint)
        B(73, 101, 9, 4, pine)
        R(74, 102, 6, 2, mint)
        O(77, 101, 5, 2, mint)
        R(74, 100, 7, 1, white)
        R(74, 101, 7, 1, pine)
        L(a + 3, 102, a, y + 14, 0x7042ac, 2)
        for i in -1...1 {
            let p = f + i * 24
            if p < 0 || p >= 32 { continue }
            let r = 3 + (p / 5) % 5
            let bx = x + 7 + p * 2 + Int(4 * sin(Double(p) * 0.4))
            let by = y + 10 - 2 * p
            if p > 6 && p < 22 {
                let q = p - 6
                O(x + 8 + q * 2, y + 10 - q * 2, 2, 2, 0xC9FAFF, 0x82E4FF)
            }

            if p >= 29 {
                Star(bx, by, 32 - p, white)
                continue
            }

            for j in 0..<48 {
                let q = Double(j) * Double.pi / 24
                P(bx + csRound(Double(r) * cos(q)), by + csRound(Double(r) * sin(q)),
                  j < 12 ? 0xFF91C1 : j < 24 ? 0x77FFF1 : j < 38 ? white : 0x84CEFF)
            }

            R(bx - r / 2, by - r / 2, 2, 2, white)
        }

        for j in 0..<32 {
            P(a + csRound(4 * cos(Double(j) * 0.2)), y + 10 + csRound(4 * sin(Double(j) * 0.2)),
              0x773dba)
        }
    }

    // MARK: - Calico scarf (idle variant 6)

    /// Knits a striped scarf for the calico: four gentle stitches scroll the
    /// fabric down, then she glances at the cat and sends up a little heart.
    func Scarf(_ x: Int, _ y: Int) {
        let k = t % 48
        let s = csRound(4 * sin(2 * Double.pi * Double(k % 8) / 8))
        let dip = max(0, s), lift = max(0, -s)

        // Paws: right dips while left lifts, pushing loops along the needles.
        let lx = 72, ly = 108 - lift
        let rx = 103, ry = 104 + dip
        Sleeve(lx, ly, 63, 106)
        Sleeve(rx, ry, 112, 106)

        // Yarn ball on the desk front, rocked by each tug. Three meridians
        // wound around a tilted ball give it the classic wrapped-thread look.
        let bx = 70 + Wave(24, 1), by = 112
        O(bx, by, 7, 7, mint, ink)
        for phi in [-0.95, 0.0, 0.95] {
            for i in 0...24 {
                let lat = -Double.pi / 2 + Double.pi * Double(i) / 24
                P(bx + csRound(5.4 * sin(phi) * cos(lat)), by + csRound(5.4 * sin(lat)), leaf)
            }
        }
        P(bx - 2, by - 4, white)
        P(bx - 3, by - 3, white)
        // The loose tail curls on the desk beside the ball.
        L(bx - 6, by + 4, bx - 9, by + 5, leaf)
        L(bx - 9, by + 5, bx - 11, by + 4, mint)
        P(bx - 11, by + 3, mint)

        // Loose strand climbing from the ball to the working row.
        L(bx + 5, by - 5, 79, 104 - dip / 2, mint)
        L(79, 104 - dip / 2, 81, 102, mint)

        // Scarf: 3-row stripes scroll down one pixel every four ticks.
        let fl = 80, fr = 96, ft = 100, fb = 115
        R(fl, ft, fr - fl + 1, fb - ft + 1, ink)
        for j in 1..<(fb - ft) {
            let yy = ft + j
            let lightBand = ((j - k / 4) % 6 + 6) % 6 < 3
            R(fl + 1, yy, fr - fl - 1, 1, lightBand ? paper : mint)
            for i in stride(from: 2, to: fr - fl - 1, by: 3) {
                P(fl + i, yy, lightBand ? tan : leaf)
            }
            P(fr - 1, yy, lightBand ? lace : leaf)
        }
        // Fringe: five strands sway under the cast-off edge.
        let bottom = ((fb - ft - 1 - k / 4) % 6 + 6) % 6 < 3 ? paper : mint
        for (i, fx) in [82, 85, 88, 91, 94].enumerated() {
            let sway = csRound(sin(Double(k + i * 5) * Double.pi / 12))
            R(fx + sway, fb + 1, 1, 2, bottom)
            P(fx + sway, fb + 3, bottom)
        }

        // Needles: two pale pins crossing over the top of the work, with a
        // pointed tip and a round gold knob at each far end.
        let a0x = 64, a0y = 114 - lift, a1x = 94, a1y = 99 + lift
        let b0x = 111, b0y = 110 + dip, b1x = 83, b1y = 101 - dip
        L(a0x, a0y, a1x, a1y, ink, 2)
        L(a0x, a0y, a1x, a1y, light, 1)
        P(a1x + 1, a1y - 1, light)
        L(b0x, b0y, b1x, b1y, ink, 2)
        L(b0x, b0y, b1x, b1y, light, 1)
        P(b1x - 1, b1y, light)
        O(61, 115 - lift, 2, 2, gold)
        O(114, 111 + dip, 2, 2, gold)

        Paw(lx, ly)
        Paw(rx, ry)

        // A sparkle as the needles click at the bottom of each stroke.
        if abs(s) >= 4 { Star(90, 101, 1, white) }

        // Glance at the calico: a heart drifts up over her ears.
        if k >= 38 {
            Heart(141, 78 - (k - 38), pink)
        }
    }

    // MARK: - Study.cs

    func LensShine(_ x: Int, _ y: Int, _ k: Int) {
        // A line of window light climbs both lenses as she tips her head.
        let sweep = min(17, min(k - 3, 36 - k) * 2)
        for s in stride(from: -1, through: 1, by: 2) {
            let a = x + 11 * s
            for v in -8...8 {
                for u in -8...8 {
                    let d = 10 - v + u / 2
                    if u * u + v * v > 67 || d > sweep { continue }
                    let edge = (u + 2 * v + k * 2 + 72) % 18
                    P(a + u, y + v, d == sweep ? mint
                      : edge < 4 ? 0xC0F5FF : v > 4 ? 0x9EDBEE : white)
                }
            }
            if k >= 11 && k <= 25 {
                Star(a + 6 * s, y - 5, 1 + max(0, Wave(12, 2)), white)
            }
        }
    }

    func Study(_ x: Int, _ y: Int) {
        Glasses(x, y)
        let k = t % 48
        if variant == 5 {
            // Lift an illustrated index card, then slip it behind the brass label.
            let lift = min(18, min(k, 47 - k) * 2)
            let a = 72 + max(0, min(33, (k - 9) * 2))
            let z = 105 - lift
            let handX = a - 10 - max(0, k - 41) * 5
            Sleeve(handX, z + 2, 63, 106)
            Sleeve(123, 107, 114, 102)
            B(92, 97, 29, 19, wood)
            for i in 0..<3 {
                B(94, 95 + 3 * i, 25, 10, paper)
                R(95 + i * 8, 94 + 3 * i, 6, 3, i == 0 ? pink : i == 1 ? mint : gold)
            }
            Tome(57, 115, 28, 6, leaf)
            Tome(58, 109, 26, 5, red)
            B(a - 10, z - 7, 22, 15, tan)
            R(a - 9, z - 6, 20, 12, paper)
            R(a - 7, z - 4, 6, 8, pine)
            Star(a - 4, z, 2, mint)
            for i in 0..<3 { R(a + 1, z - 3 + i * 3, 7 - i, 1, oak) }
            B(91, 104, 31, 14, oak)
            B(93, 106, 27, 10, wood, honey)
            B(99, 108, 14, 6, light, gold)
            R(102, 110, 8, 1, dk)
            Paw(handX, z + 3)
            Paw(122, 108)
            if k > 38 { Star(114, 102, 1 + (k - 39) % 3, gold) }
            return
        }

        LensShine(x, y, k)

        if variant == 0 {
            // Elbows planted on the desk, with alternating fingers over the knuckles.
            let h = y + 13 + max(0, Wave(48, 2))
            E(x, 114, 27, 3, wood)
            for s in stride(from: -1, through: 1, by: 2) {
                Sleeve(x + 8 * s, h + 4, x + 22 * s, 111)
                L(x + 17 * s, 108, x + 21 * s, 109, hem)
                P(x + 13 * s, h + 7, gold)
                Paw(x + 6 * s, h + 1)
            }
            E(x, h + 1, 8, 5, peach)
            for j in stride(from: 3, through: 0, by: -1) {
                let s = j % 2 == 0 ? 1 : -1, yy = h - 4 + j * 2
                L(x - 6 * s, yy + 1, x + 4 * s, yy, rose, 3)
                L(x - 6 * s, yy + 1, x + 4 * s, yy, j == 3 ? peach : skin, 2)
                R(x + 3 * s, yy, 2, 1, silk)
            }
            Tome(89, 117, 26, 5, pine)
            Tome(62, 116, 23, 5, red)
            D(x, 110, 2, 3, gold)
            P(x, 110, white)
        } else {
            Sleeve(66, 104, 62, 107)
            Sleeve(110, 104, 114, 107)
            Book(88, 113 + Wave(24, 1), true)
            for i in 0..<4 {
                let age = (t + 7 * i) % 28, side = i % 2 == 0 ? -1 : 1
                let xx = x + side * (29 + age / 3), yy = 104 - age
                D(xx, yy, 2, 3, ink)
                Star(xx, yy, age < 20 ? 2 : 1, i < 2 ? mint : gold)
            }
        }
    }

    func Constellation(_ x: Int) {
        let k = t % 48
        let ax = [46, 52, 70, 88, 106, 124, 130]
        let ay = [70, 47, 32, 25, 32, 47, 70]
        for i in 0..<ax.count {
            let age = (k - i * 4 + 48) % 48
            if i > 0 {
                L(ax[i - 1], ay[i - 1], ax[i], ay[i], age < 4 ? light : leaf)
            }
            Star(ax[i], ay[i], age < 5 ? 4 : age < 23 ? 2 : 1, i % 2 == 0 ? mint : gold)
        }
        if k >= 25 && k < 43 {
            let z = 25 + Wave(16, 2)
            D(x, z, 6, 8, ink)
            D(x, z, 5, 7, gold)
            D(x, z, 3, 5, pine)
            Star(x, z, 2, white)
        }
    }
}
