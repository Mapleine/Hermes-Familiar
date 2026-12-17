// Scenes_Reverie.swift
// Port of src/Reverie.cs and src/Study.cs: medal, dream icons, star chart,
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

    func DreamIcon(_ x: Int, _ y: Int) {
        switch (dream + t / 16) % 5 {
        case 0:
            B(x - 11, y - 5, 23, 10, 0x339677)
            for i in stride(from: -9, through: 6, by: 5) {
                B(x + i, y - 3, 4, 5, 0x242642)
            }
            for i in stride(from: -9, to: 10, by: 2) {
                R(x + i, y + 3, 1, 3, 0xE69C35)
            }
        case 1:
            B(x - 6, y - 8, 13, 17, white)
            F(0x85BBDE, [x + 1, y - 8, x + 6, y - 3, x + 1, y - 3])
            for j in 0..<3 {
                R(x - 4, y - 2 + j * 3, 8 - j, 1, 0x52628B)
            }
        case 2:
            O(x - 5, y - 3, 5, 5, 0xFFC13D)
            E(x - 5, y - 3, 2, 2, paper)
            L(x - 2, y, x + 5, y + 7, ink, 3)
            L(x - 2, y, x + 5, y + 7, 0xFFAC32, 2)
            L(x + 5, y + 6, x + 8, y + 3, 0x9B5421, 2)
        case 3:
            B(x - 8, y - 8, 17, 17, 0x5467B5)
            B(x - 5, y - 7, 10, 5, 0xBBDFF9)
            R(x + 1, y - 6, 2, 3, ink)
            B(x - 5, y, 11, 8, white)
            R(x - 3, y + 2, 7, 1, 0xD45C80)
            R(x - 3, y + 4, 5, 1, 0x6489B4)
        default:
            B(x - 10, y - 7, 21, 14, 0x273053)
            L(x - 7, y - 3, x - 4, y, 0x7AF3C1, 2)
            L(x - 4, y, x - 7, y + 3, 0x7AF3C1, 2)
            if t % 6 < 4 { R(x, y + 3, 6, 1, white) }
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
            O(112, y, 6, 6, 0x7EDECB)
            E(112, y, 4, 4, pine)
            F(ink, [101, y, 91, y - 5, 90, y - 2, 100, y + 6])
            L(92, y - 3, 101, y + 3, 0x78D9C7, 2)
            B(98, y - 6, 13, 13, 0x31998C)
            R(99, y - 4, 11, 2, 0x85F6DB)
            D(104, y + 2, 2, 2, light)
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
        E(80, 104 - h / 2, 4, 2, leaf)
        E(88, 102 - h / 2, 4, 2, 0x76CE6C)
        if h > 7 {
            Flower(a, 103 - h, 0xFF83A5)
        } else {
            D(a, 103 - h, 2, 3, 0xF69C9B)
        }
        if f > 15 && f < 28 { Star(77, 89 + Wave(8, 2), 2, light) }
        B(77, 106, 15, 11, 0xCD6849)
        B(75, 104, 19, 5, 0xFFAB65)
        Heart(84, 112, white)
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
        B(71, 102, 12, 15, 0x488BBD)
        B(72, 100, 10, 5, mint)
        D(76, 110, 3, 3, white)
        L(a + 3, 102, a, y + 14, 0xFFBF56, 2)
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
              0xFFCB6C)
        }
    }

    // MARK: - Study.cs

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
            let age = k - i * 4
            if age < 0 || age >= 33 { continue }
            if i > 0 && age < 29 {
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
