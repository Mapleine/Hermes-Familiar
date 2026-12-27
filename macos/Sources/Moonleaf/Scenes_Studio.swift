// Scenes_Studio.swift
// Port of src/Winter.cs (telephone, blossoms, bouquet, sleigh),
// src/Downloads.cs (the three download routines) and src/Studio.cs.

import Foundation

extension Library {
    func Telephone(_ x: Int, _ y: Int) {
        let cherry = 0xD33149, gloss = 0xFF8880, dark = 0x85203D
        let h = y + Wave(16, 1)
        Hand(70, 109, 63, 106)
        Sleeve(x + 30, h + 8, 113, 106)
        // Curled cord from the earpiece to the back of the dial.
        for i in 0...33 {
            let a = 121 - i * i / 40
            let b = h + 14 + i * 4 / 5 + (i % 4 < 2 ? 1 : -1)
            E(a, b, 1, 1, ink)
            P(a, b, 0x98637E)
        }

        B(72, 110, 34, 9, dark)
        B(74, 101, 30, 15, cherry)
        for s in stride(from: -1, through: 1, by: 2) {
            B(86 + s * 11, 97, 5, 7, cherry)
        }
        R(76, 102, 26, 2, gloss)
        O(89, 109, 9, 7, paper, dark)
        for j in 0..<10 {
            let q = Double(j) * Double.pi / 5
            E(89 + csRound(7 * cos(q)), 109 + csRound(5 * sin(q)), 1, 1, ink)
        }

        E(89, 109, 3, 2, cherry)
        // The handset curves from her ear to her cheek.
        L(x + 27, h - 7, x + 29, h + 6, ink, 7)
        L(x + 29, h + 6, x + 18, h + 14, ink, 7)
        L(x + 28, h - 6, x + 30, h + 7, cherry, 5)
        L(x + 30, h + 7, x + 19, h + 15, cherry, 5)
        L(x + 31, h - 4, x + 32, h + 6, gloss)
        O(x + 26, h - 4, 6, 8, cherry)
        E(x + 24, h - 5, 3, 6, dark)
        R(x + 26, h - 10, 4, 2, gloss)
        O(x + 18, h + 14, 7, 5, cherry)
        E(x + 16, h + 13, 4, 3, dark)
        R(x + 19, h + 11, 4, 1, gloss)
        Paw(x + 32, h + 8)
        if t % 16 < 9 {
            L(x + 35, h - 8, x + 39, h - 11, light, 2)
            L(x + 36, h - 4, x + 42, h - 4, light, 2)
        }
    }

    func Blossom(_ x: Int, _ y: Int, _ c: Int, _ hi: Int) {
        for pass in 0..<2 {
            for j in 0..<6 {
                let q = Double(j) * Double.pi / 3
                let a = x + csRound(4 * cos(q)), b = y + csRound(4 * sin(q))
                E(a, b, 4 - pass, 4 - pass, pass == 0 ? ink : c)
                if pass == 1 { E(a - 1, b - 1, 1, 1, hi) }
            }
        }

        O(x, y, 3, 3, 0xFFB336, 0x9E482D)
        E(x - 1, y - 1, 1, 1, 0xFFFA9A)
    }

    func Bouquet(_ u: Int) {
        Sleeve(75, 109, 62, 106)
        Sleeve(101, 109, 112, 106)
        let a = 88 + u
        F(ink, [61, 95, 115, 95, 95, 118, 81, 118])
        F(paper, [64, 96, 112, 96, 94, 116, 82, 116])
        for s in stride(from: -1, through: 1, by: 2) {
            F(0x235943, [88, 108, a + 31 * s, 88, a + 24 * s, 102])
            L(88, 108, a + 28 * s, 92, 0x8ADE78, 2)
            Blossom(a + s * 21, 96, 0xE64974, 0xFFB8B9)
            Blossom(a + s * 10, 91, 0xFFB45E, white)
        }

        Blossom(a, 99, 0xFD7296, white)
        Bow(88, 109, -1)
        Bow(88, 109, 1)
        D(88, 109, 3, 3, gold)
        Paw(74, 109)
        Paw(102, 109)
    }

    func Sleigh(_ local: Date) {
        // A twelve-second crossing every seven minutes, independent of frame rate.
        let cal = Calendar.current
        let comps = cal.dateComponents([.hour, .minute, .second], from: local)
        let hours = (comps.hour ?? 0) * 3600
        let minutes = (comps.minute ?? 0) * 60
        let seconds = Double(hours + minutes + (comps.second ?? 0))
        let p = seconds.truncatingRemainder(dividingBy: 420)
        if p >= 12 { return }
        let x = 10 + Int(p * 14), y = 32 + Int(2 * sin(p)), k = Int(p * 6)
        let fur = 0x914437, coat = 0xE12542, trim = 0xFFDC66
        for j in 0..<4 {
            Star(x - 16 - j * 6, y - 3 + (j * 5 + k / 3) % 7, 1 + (k + j) % 2, white)
        }
        let d = x + 27, h = y - 3 + (k % 4 < 2 ? 1 : -1)
        L(x + 9, y, d, h, trim)
        O(d, h, 6, 3, fur)
        L(d + 3, h, d + 6, h - 6, fur, 3)
        O(d + 7, h - 5, 4, 3, fur)
        P(d + 8, h - 6, white)
        E(d + 11, h - 5, 1, 1, coat)
        L(d + 5, h - 7, d + 2, h - 11, 0x653427, 2)
        R(d + 5, h - 12, 1, 5, 0x653427)
        for s in stride(from: -1, through: 1, by: 2) {
            L(d + s * 3, h + 2, d + s * (k % 4 < 2 ? 7 : 2), h + 5, ink, 2)
        }
        R(d + 3, h - 3, 3, 2, trim)
        O(x - 6, y - 4, 6, 6, 0x97503A)
        O(x + 2, y - 5, 5, 6, coat)
        E(x + 3, y - 10, 4, 4, white)
        R(x + 2, y - 12, 5, 3, 0xFFBD92)
        P(x + 5, y - 11, ink)
        F(coat, [x - 4, y - 14, x - 3, y - 17, x + 2, y - 18, x + 6, y - 13, x, y - 13])
        R(x - 1, y - 14, 8, 2, white)
        E(x - 5, y - 14, 1, 1, white)
        F(ink, [x - 13, y - 5, x + 11, y - 2, x + 7, y + 5, x - 9, y + 5])
        F(coat, [x - 11, y - 4, x + 9, y - 1, x + 6, y + 4, x - 8, y + 4])
        L(x - 12, y - 5, x + 10, y - 2, trim)
        R(x - 10, y + 6, 20, 1, trim)
        L(x + 9, y + 6, x + 12, y + 3, trim)
        D(x, y, 2, 2, trim)
    }

    // MARK: - Downloads.cs

    static let TransferFrames = 48

    func OverloadPose(_ x: inout Int, _ y: inout Int, _ gaze: inout Int, _ expression: inout Mood) {
        let k = t % Library.TransferFrames
        x = 74 - min(5, k / 6) - max(0, 4 - abs(k - 27))
        y += k < 18 ? 3 : k < 29 ? 0 : k < 35 ? -4 : 1
        gaze = 2
        expression = k < 15 ? .reading : k < 24 ? .idle : .downloading
    }

    func DownloadPose(_ x: inout Int, _ y: inout Int, _ gaze: inout Int, _ expression: inout Mood) {
        let k = t % Library.TransferFrames
        x = variant == 2 ? 71 : 74
        gaze = 2
        if variant == 2 && k >= 30 {
            y -= max(0, Wave(14, 4))
        }
        expression = k < 9 ? .reading : k < 33 ? .downloading : .complete
    }

    func Download() {
        let k = t % Library.TransferFrames, full = variant == 0 ? 35 : 31
        let fill = min(60, k * 60 / full)
        // Enamel inset, scalloped end caps, ten facets and a travelling glint.
        B(54, 18, 69, 13, gold)
        B(56, 20, 65, 9, navy)
        R(58, 21, 60, 1, plum)
        let mid = variant == 1 ? 0xE58335 : variant == 2 ? 0x9985EF : pink
        let hi = variant == 1 ? 0xFFDC72 : variant == 2 ? 0xF9C2FF : paper
        R(58, 22, fill, 5, mid)
        R(58, 22, fill, 2, hi)
        for i in 1..<10 { R(57 + 6 * i, 22, 1, 5, dk) }
        if fill > 0 { R(57 + fill, 22, 1, 5, white) }
        for s in stride(from: -1, through: 1, by: 2) {
            let a = 88 + s * 35
            D(a, 24, 7, 8, ink)
            D(a, 24, 6, 7, gold)
            D(a, 24, 4, 5, pine)
            D(a, 24, 3, 4, k < full ? mid : light)
            P(a - 1, 23, white)
            if k >= full { Star(a, 24, 3 + Wave(8, 1), white) }
        }
        if k >= full { Star(58 + (k - full) * 5 % 60, 21, 2, white) }
        if variant == 0 {
            BunnyExpress(k)
        } else if variant == 1 {
            TeaTransfer(k)
        } else {
            Hatchling(k)
        }
    }

    func Overload(_ k: Int, _ x: Int, _ y: Int) {
        let bindings = [pine, red, 0x65529C, 0xB96537, leaf, 0x47639E, red, 0x59436E]
        let catchUp = min(6, max(0, k - 28))
        let sway = k < 14 ? 0 : Wave(10, min(14, k - 12)) * (6 - catchUp) / 6
        let left = 68 + 4 * catchUp, right = 128 - catchUp / 2
        let ly = 110 - 3 * catchUp, ry = 106 - 4 * catchUp
        Sleeve(left, ly, 58, 105)
        Sleeve(right, ry, 93, 103)
        E(108, 115, 20, 2, wood)
        for i in 0..<bindings.count {
            let age = k - 4 * i, w = 32 - i % 3 * 2
            if age < 0 { break }
            let a = 108 + (i % 2 == 0 ? -1 : 1) * (i % 3) + sway * i * i / 36
            var z = 116 - i * 8
            if age < 2 {
                let r = age == 0 ? 5 : w / 2
                R(a - r, z - 6, 2 * r, 2, light)
                Star(a + r, z - 6, 2, white)
                Star(a - r, z - 6, 2, mint)
                continue
            }
            if age == 2 { z -= 3 }
            let edge = a - w / 2, c = bindings[i]
            Tome(edge, z, w, 8, c)
            let spine = i % 2 == 0 ? edge : edge + w - 7
            B(spine, z - 8, 8, 8, c)
            R(spine + 2, z - 7, 1, 6, gold)
            R(spine + 5, z - 7, 1, 6, gold)
            R(edge + 9, z - 4, w - 18, 1, tan)
            if i % 3 == 1 { R(a - 2, z - 5, 2, 7, red) }
            if age < 6 { Star(a + w / 2 + 2, z - 5, 5 - age, light) }
        }
        Paw(left, ly)
        Paw(right, ry)
        if k >= 18 {
            for s in stride(from: -1, through: 1, by: 2) {
                L(x + 6 * s, y - 7, x + 15 * s, y - 4, dk, 2)
            }
            if k < 35 {
                let a = 109 + sway, z = 108 - 8 * min(7, k / 4)
                L(a + 18, z - 3, a + 21, z - 7, light, 2)
                L(a + 19, z + 1, a + 24, z - 1, white)
            }
        }
        if k >= 30 {
            let a = x - 25, z = y - 9 + min(13, k - 30)
            F(ink, [a, z - 9, a - 4, z, a + 4, z])
            O(a, z, 4, 5, 0x54A7E5)
            F(0x81E8FF, [a, z - 6, a - 3, z + 1, a + 2, z + 1])
            R(a - 2, z, 2, 3, white)
        }
        // A winged ribbon finds its place after the stack steadies.
        if k >= 24 {
            let fly = max(0, 38 - k)
            let tab = 102 + fly * 2
            let top = 51 - fly * 2
            for s in [-1, 1] {
                let tip = top - 3 - (fly > 0 ? Wave(8, 3) : 0)
                L(tab + s * 2, top, tab + s * 8, tip, white, 2)
                L(tab + s * 2, top + 1, tab + s * 6, tip + 3, paper)
            }
            R(tab - 2, top, 5, 10, red)
            R(tab - 1, top, 2, 8, pink)
            D(tab, top, 3, 4, gold)
            Star(tab, top, 2, white)
        }
    }

    func BunnyExpress(_ k: Int) {
        // Float in, dip into the catch, then let the ears lead the reveal.
        let air = max(0, 22 - k)
        let x = 114 + (10 + Wave(20, 5)) * air / 22
        let bounce = max(0, 3 - abs(k - 25))
        let y = 99 - air * 3 / 2 - bounce
        let grip = 108 - min(8, air) - bounce
        let reach = min(10, air)
        let left = 99 - reach * 3
        let right = 129 - reach
        Sleeve(right, grip, 94, 104)
        Sleeve(left, grip, 55, 106)
        E(114, 115, 17 - air / 3, 2, wood)
        if air > 0 {
            let top = y - 19
            let span = min(18, 3 * air + 3)
            for s in [-1, 1] {
                L(x + 12 * s, y, x + span * s, top, paper)
                L(x + 7 * s, y, x + 5 * s, top, gold)
            }
            for i in 0...11 {
                let w = span - i * i * span / 144
                R(x - w, top - i, w * 2 + 1, 1, red)
                R(x - w + 1, top - i, w * 2 - 1, 1, pink)
                R(x - w / 3, top - i, 2 * (w / 3) + 1, 1, paper)
            }
            L(x - span, top, x + span, top, light)
            Star(x - span / 2, top - 6, 2, white)
        }
        if k >= 23 && k < 30 {
            for s in [-1, 1] {
                Star(x + s * (k - 7), 93 - (k - 23) * 2, 2, light)
            }
        }

        B(x - 14, y, 29, 16, wood)
        if k >= 27 {
            let lift = min(21, (k - 27) * 3) + max(0, 3 - abs(k - 34))
            let h = y + 13 - lift + Wave(12, 1)
            for s in [-1, 1] {
                let ear = x + s * (5 + Wave(10, 1))
                O(ear, h - 10, 3, 7, white, wood)
                E(ear, h - 11, 1, 4, pink)
            }
            O(x, h + 8, 6, 5, paper, wood)
            O(x, h, 10, 8, paper, wood)
            E(x, h - 1, 9, 6, white)
            for s in [-1, 1] {
                let eye = x + s * 4
                if k == 40 || k == 41 {
                    R(eye - 1, h, 3, 1, dk)
                } else {
                    R(eye - 1, h - 2, 2, 3, dk)
                    P(eye - 1, h - 2, white)
                }
                R(x + s * 7 - 1, h + 2, 3, 1, pink)
            }
            R(x - 1, h + 1, 3, 1, rose)
            P(x, h + 2, wood)
            if k >= 37 {
                Heart(x + 12, 72 - (k - 37), pink)
            }
        }
        B(x - 14, y + 2, 29, 14, honey)
        R(x - 13, y + 3, 27, 9, gold)
        R(x - 3, y + 3, 7, 12, red)
        R(x - 2, y + 3, 4, 12, pink)
        B(x - 15, y, 31, 5, light, wood)
        D(x, y + 6, 5, 5, red)
        Star(x, y + 6, 3, white)
        if k >= 34 {
            for s in [-1, 1] {
                O(x + 7 * s, y + 1, 3, 2, paper, wood)
            }
        }
        Paw(left, grip)
        Paw(right, grip)
    }

    func Teapot(_ x: Int, _ y: Int) {
        // Ring handle, swept spout and foot in the cup's glazed diamond pattern.
        O(x + 14, y - 2, 9, 9, white)
        O(x + 15, y - 2, 5, 6, dk, gold)
        F(ink, [x - 9, y + 6, x - 19, y + 1, x - 22, y - 7, x - 26, y - 11,
                x - 18, y - 11, x - 14, y - 5, x - 8, y - 4])
        F(glaze, [x - 10, y + 4, x - 18, y, x - 21, y - 8, x - 23, y - 10,
                  x - 19, y - 10, x - 15, y - 4, x - 8, y - 3])
        L(x - 19, y - 7, x - 15, y - 2, glazeLight)
        R(x - 25, y - 11, 8, 2, gold)
        O(x, y + 10, 10, 2, gold)
        O(x, y, 15, 11, glaze)
        E(x, y - 2, 13, 7, glazeLight)
        E(x + 2, y, 11, 8, glaze)
        R(x - 10, y - 5, 2, 5, white)
        R(x - 8, y + 6, 17, 1, gold)
        O(x, y - 10, 10, 3, gold)
        E(x, y - 10, 8, 2, dk)
        D(x, y, 6, 6, pine)
        D(x, y, 5, 5, gold)
        D(x, y, 3, 4, 0xFFF4CC)
    }

    func TeaLid(_ lid: Int, _ top: Int) {
        O(lid, top, 10, 3, glaze)
        R(lid - 8, top + 1, 17, 1, gold)
        O(lid, top - 4, 3, 3, gold)
    }

    func TeaTransfer(_ k: Int) {
        let x = 105, y = 104 - max(0, 5 - k)
        if k < 3 {
            Hand(84 + k * 5, 109 - k * 5, 57, 106)
            Hand(114 + k * 3, 109 - k * 2, 96, 105)
            Star(x, 104, 3 + k * 3, light)
            return
        }
        let lift = min(6, max(0, min(k - 2, 32 - k)))
        let lid = x - 5 * lift, top = y - 12 + lift + min(2, lift)
        Sleeve(lid - 4, top - 3, 57, 106)
        Sleeve(x + 19, y, 96, 105)
        E(x, 115, 18, 2, wood)
        Teapot(x, y)
        let level = max(0, min(7, (k - 5) * 7 / 26))
        for i in 0..<level {
            let d = 2 - min(2, abs(3 - i) / 2)
            R(x - d, y + 3 - i, 2 * d + 1, 1, 0xDE7428)
        }
        if k >= 7 && k < 30 {
            // Droplets merge into an amber ribbon under the right-hand jewel.
            let end = min(94, 38 + (k - 7) * 8)
            if end >= 34 {
                for z in 34...end {
                    let a = 123 - (z - 34) * 18 / 60 + csRound(sin(Double(z + k * 2) * 0.22))
                    if (z + 80 - 4 * k) % 15 < 4 { continue }
                    R(a - 2, z, 5, 1, 0x9E4027)
                    R(a - 1, z, 3, 1, 0xFF952C)
                    P(a - 1, z, 0xFFEC88)
                }
            }
            if end == 94 {
                E(x, y - 10, 7, 1, 0xFFAE3C)
                Star(x + 5 * Wave(8, 1), y - 12, 2, white)
            }
        }
        if k < 9 { Star(x + 12, y - 8, 9 - k, light) }
        TeaLid(lid, top)
        Paw(lid - 5, top - 4)
        Paw(x + 19, y)
        if k >= 31 {
            for j in 0..<2 {
                for i in 0..<min(17, (k - 28) * 3) {
                    P(x + 5 + j * 4 + csRound(2 * sin(Double(k + i) * 0.52 + Double(j))),
                      y - 15 - i, white)
                }
            }
            if k >= 34 { Heart(x + 12, 71 - (k - 34) / 2, pink) }
        }
    }

    func Hatchling(_ k: Int) {
        let x = 108 + (k >= 20 && k < 31 ? Wave(5, 2) : 0)
        let rise = min(8, max(0, k - 30))
        Sleeve(x - 12, 108, 58, 106)
        Sleeve(x + 12, 108, 97, 105)
        O(108, 114, 17, 3, gold)
        if k < 31 {
            for i in 0..<4 {
                let age = k - i * 6
                if age < 0 || age > 10 { continue }
                let a = 108 + (i % 2 == 0 ? 1 : -1) * (10 - age) * 2, z = 36 + age * 5
                L(a, z, a + (a - 108) / 4, z - 6, light)
                Star(a, z, 3, 0xFFCF52)
            }
            O(x, 100, 12, 15, 0x63469A, navy)
            E(x, 98, 10, 12, 0x9980D9)
            E(x + 2, 101, 9, 11, 0x7353B2)
            R(x - 7, 93, 2, 6, 0xFFDEFF)
            D(x, 100, 6, 8, navy)
            Star(x, 100, 4, k < 10 ? shine : light)
            if k >= 22 {
                L(x - 6, 87, x, 91, ink)
                L(x, 91, x - 3, 94, ink)
                if k >= 26 { L(x - 3, 94, x + 8, 100, light) }
            }
        } else {
            let y = 101 - rise * 3 + Wave(8, 2)
            for s in stride(from: -1, through: 1, by: 2) {
                let a = x + 19 * s, z = y - 2 + Wave(6, 6)
                F(pine, [x + 5 * s, y + 7, x + 11 * s, z, a, z - 3, a - s, z + 9,
                        x + 13 * s, z + 7, x + 10 * s, y + 12])
                F(0x58B8B7, [x + 6 * s, y + 7, x + 12 * s, z + 1, a - s, z - 1, a - 2 * s, z + 6,
                             x + 13 * s, z + 5, x + 10 * s, y + 10])
                L(x + 8 * s, y + 6, x + 13 * s, z + 3, 0xB0FFDE)
                F(pine, [x + 3 * s, y - 5, x + 9 * s, y - 13, x + 8 * s, y])
                F(gold, [x + 4 * s, y - 5, x + 8 * s, y - 10, x + 7 * s, y - 2])
            }
            O(x, y + 9, 7, 9, 0x42B6A7, pine)
            E(x, y + 11, 4, 5, light)
            O(x, y, 10, 8, mint, pine)
            E(x - 3, y - 5, 2, 1, paper)
            E(x, y + 3, 7, 4, 0xFFEFA9)
            for s in stride(from: -1, through: 1, by: 2) {
                E(x + 5 * s, y - 1, 1, 2, dk)
                R(x + 7 * s - 1, y + 2, 3, 1, pink)
                P(x + 5 * s, y - 2, white)
                P(x + 2 * s, y + 3, dk)
                O(x + 5 * s, y + 9, 3, 2, mint, pine)
                Star(x + 22 * s, 54 + (k - 31) * 2, 2, light)
            }
            D(x, y - 6, 2, 3, gold)
            R(x - 1, y + 5, 3, 1, 0x893C4A)
            if k >= 33 && k < 39 {
                for s in stride(from: -1, through: 1, by: 2) {
                    let age = k - 33
                    D(x + s * (9 + age * 2), 90 - age * 4 + age * age, 2, 3, 0xB69AEF)
                }
            }
            if k > 38 { Heart(x, y - 15 - (k - 38), pink) }
            // Broken half-shell stays cupped in both palms.
            F(ink, [x - 12, 102, x - 6, 107, x - 2, 103, x + 3, 108, x + 8, 103, x + 12, 105,
                    x + 8, 113, x, 116, x - 9, 113])
            F(0xB69AEF, [x - 10, 105, x - 6, 109, x - 2, 105, x + 3, 110, x + 8, 105, x + 10, 106,
                         x + 7, 112, x, 114, x - 8, 112])
        }
        Paw(x - 12, 108)
        Paw(x + 12, 108)
    }

    // MARK: - Studio.cs

    func Studio(_ x: Int, _ y: Int) {
        let tick = t % 48
        if variant == 0 {
            // Work down the canvas in alternating brush strokes.
            let pass = tick / 6, d = min(5, tick % 6) * 5
            var tip = 111 + ((pass & 1) == 0 ? d : 25 - d)
            B(121, 61, 6, 52, oak)
            for s in stride(from: -1, through: 1, by: 2) {
                L(122, 79, 122 + 12 * s, 112, ink, 4)
                L(123, 79, 123 + 12 * s, 112, honey, 2)
            }
            B(106, 68, 35, 35, tan)
            R(108, 70, 31, 31, paper)
            B(104, 101, 39, 4, honey)
            B(118, 65, 12, 5, wood)
            R(120, 66, 8, 1, gold)
            let bands = [0x675498, 0xB273AD, 0xFF9984, 0xFFCC81, 0x51BABA, 0x327699]
            for j in 0..<27 {
                for i in 0..<27 {
                    if j / 5 > pass || (j / 5 == pass && ((pass & 1) == 0 ? i : 26 - i) > d + 1) { continue }
                    var c = bands[min(5, j * 6 / 27)]
                    if (i - 16) * (i - 16) + (j - 12) * (j - 12) <= 25 { c = 0xFFF3AE }
                    if j >= 18 {
                        c = abs(i - 16) <= (j % 3) + 1 && j % 2 == 0 ? light : j < 22 ? 0x428FA8 : 0x336588
                    }
                    if j >= min(11 + i * 8 / 9, 14 + (26 - i) * 4 / 5) {
                        c = j < 17 ? 0x544678 : 0x253854
                    }
                    P(110 + i, 72 + j, c)
                }
            }
            if pass >= 6 { Star(135, 72, 2 + tick % 3, white) }
            O(73, 107, 13, 8, tan)
            E(73, 106, 12, 6, paper)
            E(69, 103, 3, 2, red)
            E(76, 103, 2, 2, gold)
            E(81, 107, 2, 2, leaf)
            E(74, 110, 3, 1, sky)
            Hand(62, 109, 58, 105)
            let ty = pass < 6 ? 74 + pass * 5 : 93 - (tick - 36) * 2
            if pass >= 6 { tip = 109 + Wave(12, 3) }
            let ax = tip - 12, ay = ty + 12
            Sleeve(ax, ay, 107, 106)
            L(ax - 5, ay + 5, tip, ty, ink, 3)
            L(ax - 4, ay + 6, tip, ty + 2, honey)
            L(tip - 4, ty + 4, tip, ty, light, 2)
            E(tip, ty, 2, 2, bands[min(5, pass)])
            Paw(ax, ay)
        } else if variant == 1 {
            Glasses(x, y)
            // A sprite grows on the floating magnified grid above her tablet.
            let oy = 49 + Wave(24, 2)
            B(112, oy, 35, 37, leaf)
            B(114, oy + 2, 31, 31, navy)
            R(117, oy + 34, 9, 1, mint)
            R(137, oy + 34, 4, 1, gold)
            let rows = [".........", ".mm......", ".mlm..mm.", "..ll.mlm.", "....ll...",
                        "..ggggg..", "..rooor..", "...ror...", "...rrr..."]
            var count = 0, cx = 0, cy = 0
            for j in stride(from: 8, through: 0, by: -1) {
                for i in 0..<9 {
                    let a = 116 + i * 3, b = oy + 4 + j * 3
                    R(a, b, 2, 2, 0x423B69)
                    let p = Array(rows[j])[i]
                    if p == "." { continue }
                    if count > tick * 3 / 4 { count += 1; continue }
                    count += 1
                    cx = a; cy = b
                    R(a, b, 3, 3, p == "m" ? mint : p == "l" ? leaf : p == "g" ? gold : p == "o" ? honey : red)
                }
            }
            if tick < 34 {
                Star(cx + 1, cy + 1, 2, white)
            } else {
                Star(115, oy, 2 + tick % 3, gold)
                Star(144, oy + 30, 2, mint)
            }
            B(64, 100, 42, 17, ink)
            B(65, 101, 40, 14, pine)
            R(68, 103, 27, 10, sky)
            for i in 0..<3 { R(98, 103 + i * 4, 4, 2, i == 0 ? pink : i == 1 ? gold : mint) }
            Hand(62, 108, 58, 105)
            let px = 82 + Wave(16, 9), py = 109 + Wave(8, 3)
            L(px, py, px + 16, py - 18, ink, 3)
            L(px + 1, py, px + 17, py - 18, mint)
            Hand(px + 10, py - 10, 108, 106)
        } else {
            // Rotate a faceted crystal around its vertical axis. Draw only front faces.
            O(88, 114, 19, 5, wood)
            O(88, 112, 19, 4, gold)
            E(88, 111, 16, 3, pine)
            E(88, 111, 11, 2, mint)
            let z = 99 + Wave(24, 2)
            let colors = [0x278798, 0x46CDD0, 0x99FFDB, 0xF5FFEE, 0x84D3EE, 0x7A89DA]
            for i in 0..<6 {
                let a = Double.pi * (Double(i) / 3 + Double(tick) / 24)
                let b = a + Double.pi / 3
                let left = 88 + csRound(cos(a) * 12), right = 88 + csRound(cos(b) * 12)
                if right <= left { continue }
                let yl = z - csRound(3 * sin(a)), yr = z - csRound(3 * sin(b))
                F(colors[i], [88, z - 13, left, yl, right, yr])
                F(colors[(i + 4) % 6], [88, z + 12, left, yl, right, yr])
                L(88, z - 13, left, yl, white)
                L(left, yl, right, yr, mint)
                L(left, yl, 88, z + 12, leaf)
                L(88, z - 13, right, yr, light)
            }
            for s in stride(from: -1, through: 1, by: 2) {
                let a = 88 + s * (22 + Wave(16, 3)), b = 101 + s * Wave(24, 6)
                Hand(a, b, 88 + s * 24, 107)
                Star(88 + s * 15, b - 10, 1 + (tick + (s + 1) * 2) % 4, s < 0 ? mint : light)
            }
        }
    }
}
