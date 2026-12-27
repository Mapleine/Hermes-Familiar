// Room.swift
// Port of src/Observatory.cs (walls, shelves, window, radio) and the Room()
// composition from src/Library.cs, plus the shared props in src/Actions.cs.

import Foundation

extension Library {
    static func hitsRadio(_ x: Int, _ y: Int) -> Bool {
        return (x >= -19 && x <= 20 && y >= 81 && y <= 115) || (x >= -21 && x <= -10 && y >= 64 && y <= 83)
    }

    func Observatory() {
        // A high clerestory, two carved pilasters and gathered velvet.
        E(88, 44, 73, 64, ink)
        E(88, 44, 71, 62, wood)
        E(88, 44, 70, 61, honey)
        E(88, 44, 69, 60, oak)
        E(88, 44, 66, 57, dk)
        E(88, 44, 64, 55, gold)
        E(88, 44, 63, 54, ink)
        E(88, 44, 62, 53, 0x012345)
        R(26, 44, 125, 58, 0x012345)
        // Solid window sill and wood backing extend under the desk and both shelves.
        R(17, 96, 143, 17, ink)
        R(20, 97, 137, 4, wood)
        R(20, 97, 137, 1, honey)
        R(20, 102, 137, 5, dk)
        R(20, 103, 137, 1, wood)
        for s in stride(from: -1, through: 1, by: 2) {
            let c = 88 + 28 * s
            R(c - 2, -3, 5, 83, ink)
            R(c - 1, -2, 3, 80, wood)
            R(c - 1, -1, 1, 80, honey)
            D(c, 12, 4, 6, dk)
            D(c, 12, 2, 4, gold)
            for i in 1...6 {
                let theta = Double(i) * 0.184
                let u = 88 + s * csRound(68 * sin(theta))
                let v = 44 - csRound(59 * cos(theta))
                D(u, v, 2, 2, ink)
                D(u, v, 1, 1, gold)
            }
        }

        R(49, 12, 79, 4, dk)
        R(49, 13, 79, 1, honey)
        R(26, 61, 125, 4, ink)
        R(26, 62, 125, 2, oak)
        for s in stride(from: -1, through: 1, by: 2) {
            let p = 88 + 28 * s
            D(p, 14, 6, 6, ink)
            D(p, 14, 4, 4, honey)
            D(p, 14, 2, 2, leaf)
            P(p, 13, mint)
        }

        D(88, -17, 9, 10, ink)
        D(88, -17, 7, 9, oak)
        D(88, -17, 6, 8, gold)
        D(88, -17, 5, 6, dk)
        D(88, -17, 4, 5, leaf)
        D(88, -18, 2, 3, mint)
        P(87, -19, white)
        Case(-5, -1)
        Case(145, 1)
        for s in stride(from: -1, through: 1, by: 2) {
            let x = 88 + s * 53
            // Trace the lining and folds from the same curved hem, one row at a time.
            for row in 0 ... 106 {
                let edge = row < 63 ? -21 + (row * (row + 62) + 180) / 360 : -(row - 63) / 6
                let back = min(9, row - 16)
                let width = back - edge
                let start = x + edge * s
                for i in 0 ... width {
                    let fold = i * 12 / width
                    let cloth = fold < 5 || (fold >= 8 && fold < 10) ? red : 0x842b51
                    let color = i == 0 || i == width ? ink : i <= 2 ? lining : cloth
                    P(start + s * i, row, color)
                }
            }
            D(x - 18 * s, 3, 4, 5, ink)
            D(x - 18 * s, 3, 3, 4, gold)
            D(x - 18 * s, 3, 1, 2, leaf)
            B(x - 5, 59, 13, 6, honey)
            R(x - 4, 60, 11, 1, gold)
            D(x + 1, 62, 4, 5, dk)
            D(x + 1, 62, 2, 3, gold)
            L(x + 1, 62, x - 3 * s, 71, gold)
            D(x - 3 * s, 72, 2, 4, light)
            let bx = s < 0 ? 9 : 149
            Tome(bx, 31, 19, 5, s < 0 ? red : leaf)
            Tome(bx + 2, 26, 15, 5, s < 0 ? leaf : red)
            // A little constellation suspended from each corner
            L(x - 9 * s, 17, x - 9 * s, 28, honey)
            D(x - 9 * s, 29, 3, 5, ink)
            D(x - 9 * s, 29, 2, 4, gold)
            P(x - 9 * s, 28, light)
        }
    }

    func Room() {
        Observatory()
        let rnd = DotNetRandom(54)
        // An oversized leather-bound book forms the floor
        B(-12, 121, 200, 25, dk)
        B(-14, 138, 204, 7, deskWood)
        R(-11, 144, 198, 2, ink)
        R(-12, 140, 200, 2, red)
        R(-10, 140, 196, 1, deskGrain)
        B(-10, 125, 196, 14, tan)
        R(-7, 126, 190, 10, 0xFFDC98)
        for i in 0..<75 {
            R(rnd.next(-7, 160), rnd.next(127, 137), rnd.next(3, 23), 1, i % 3 == 0 ? paper : tan)
        }
        for s in stride(from: -1, through: 1, by: 2) {
            let x = s == 1 ? 171 : -4
            B(x, 123, 10, 18, deskWood)
            R(x + 1, 125, 8, 12, deskOak)
            R(x + 2, 125, 1, 13, deskGrain)
            D(x + 5, 132, 3, 5, dk)
            D(x + 5, 132, 2, 3, gold)
        }

        F(ink, [122, 125, 134, 125, 134, 151, 128, 147, 122, 151])
        F(red, [123, 126, 133, 126, 133, 149, 128, 145, 123, 149])
        R(124, 130, 1, 16, pink)
        D(128, 140, 2, 3, gold)
        Rail(-17, 119, 210, deskWood, deskOak, deskGrain)
        B(-19, 116, 214, 6, deskWood)
        R(-17, 117, 210, 1, deskGrain)
        R(-15, 119, 206, 1, deskOak)
        F(ink, [-19, 116, -10, 107, 186, 107, 194, 116])
        F(deskOak, [-16, 115, -9, 108, 185, 108, 191, 115])
        R(-11, 111, 197, 4, deskTop)
        for _ in 0..<13 {
            R(rnd.next(-10, 164), rnd.next(110, 116), rnd.next(3, 18), 1, deskGrain)
        }
        B(65, 124, 46, 16, dk)
        B(67, 125, 42, 14, pine, gold)
        R(69, 127, 38, 10, 0x24616B)
        for s in stride(from: -1, through: 1, by: 2) {
            L(88 + s * 7, 132, 88 + s * 16, 132, honey)
            D(88 + s * 16, 132, 2, 2, gold)
            P(88 + s * 10, 130, light)
            P(88 + s * 10, 134, light)
        }

        D(88, 132, 8, 9, ink)
        D(88, 132, 7, 8, gold)
        D(88, 132, 6, 7, dk)
        Star(88, 132, 4, light)
        for i in 0..<2 {
            let x = i == 0 ? -12 : 186
            Twig(x, 118, i == 0 ? -1 : 1, 4)
            Flower(x, 119, i == 0 ? pink : light)
        }

        // brass reading lamp
        shift = 4
        E(29, 111, 12, 2, wood)
        O(29, 109, 10, 2, honey)
        O(29, 107, 6, 2, gold)
        B(27, 85, 5, 23, honey)
        R(28, 89, 1, 16, light)
        O(29, 100, 4, 4, oak)
        D(29, 99, 2, 3, gold)
        O(29, 88, 6, 6, light)
        L(40, 87, 40, 97, dk)
        D(40, 97, 1, 2, gold)
        D(29, 72, 3, 5, ink)
        D(29, 72, 2, 4, gold)
        F(ink, [22, 73, 36, 73, 45, 88, 45, 90, 13, 90, 13, 88])
        F(0xC45443, [23, 74, 35, 74, 43, 88, 15, 88])
        F(0xFF984C, [24, 75, 34, 75, 39, 87, 18, 87])
        F(0xFFD362, [27, 75, 31, 75, 34, 87, 23, 87])
        R(16, 88, 27, 1, light)
        R(23, 74, 13, 1, gold)
        Star(28, 82, 2, white)
        shift = 0
        DeskGarden()
        room = px
    }

    func DeskGarden() {
        for j in 0..<2 {
            let x = j == 0 ? 26 : 148
            D(x, 132, 9, 4, tan)
            D(x, 132, 7, 3, wood)
            D(x, 132, 3, 3, gold)
            P(x, 131, light)
        }
    }

    func RadioCabinet(_ a: Int) {
        // Wooden radio with a warm dial, striped grille and brass tuning wheel
        E(0, 113, 19, 2, deskWood)
        L(-12, 86, -19, 66, ink, 2)
        L(-12, 86, -19, 66, tan)
        O(-19, 66, 2, 2, gold)
        B(-14, 110, 7, 5, deskWood)
        B(9, 110, 7, 5, deskWood)
        B(-17, 84, 35, 29, ink)
        B(-19, 86, 39, 25, ink)
        R(-17, 86, 35, 25, deskOak)
        R(-18, 88, 37, 21, deskWood)
        R(-15, 85, 31, 2, deskGrain)
        R(-17, 87, 35, 1, gold)
        B(-16, 89, 33, 20, deskGrain)
        R(-14, 91, 29, 16, tan)
        B(-14, 91, 17, 16, dk)
        for i in 0..<5 {
            R(-13, 92 + 3 * i, 15, 1, deskOak)
            R(-12, 92 + 3 * i, 13, 1, i % 2 == 0 ? deskGrain : tan)
        }

        B(4, 91, 11, 6, playing ? mint : pine)
        for i in 0..<5 {
            R(5 + i * 2, 92, 1, 2, playing ? leaf : 0x627682)
        }
        R(5 + 2 * station, 92, 1, 4, playing ? red : honey)
        for dot in RadioChannel.names.indices {
            R(-9 + 5 * dot, 85, 2, 2, station == dot ? (playing ? mint : light) : wood)
        }
        O(9, 102, 4, 4, oak)
        E(9, 101, 3, 3, gold)
        L(9, 101, playing ? 11 : 7, 99, dk)
        R(-12, 109, 24, 1, oak)
        P(11, 86, light)
        E(-5, 99, 4, 4, ink)
        if playing {
            R(-7, 97, 2, 5, mint)
            R(-4, 97, 2, 5, mint)
        } else {
            for i in 0...4 {
                let inset = (i + 1) / 2
                R(-7 + i, 96 + inset, 1, 7 - 2 * inset, mint)
            }
        }
        P(-7, 98, white)
        if playing {
            for i in 0..<2 {
                let k = (a + 12 * i) % 25
                let x = -8 + 13 * i + Int(sin(0.3 * Double(k)) * 3)
                let y = 80 - k
                E(x, y, 3, 2, ink)
                E(x, y, 2, 1, i == 0 ? mint : light)
                R(x + 1, y - 7, 2, 8, i == 0 ? mint : light)
                L(x + 2, y - 7, x + 5, y - 5, pink, 2)
            }
        }
    }

    // MARK: - Props (src/Actions.cs)

    func Cat(_ pet: Bool, _ asleep: Bool, _ dj: Bool, _ ambient: Int, _ compact: Bool) {
        let x = compact ? 165 : 149
        // The desk, paws and tail root stay put while the head bobs.
        let kneading = pet && variant == 4
        let nod = kneading ? -3 + Wave(6, 1) : dj ? Wave(8, 2) : asleep ? 2 : pet ? -2 : 0
        let y = 103 + nod
        let baseY = 106
        let dyT = asleep ? 0 : Wave(20, 3)
        E(x + (compact ? 3 : 5), baseY + 7, compact ? 14 : 17, 2, deskWood)
        E(x + 3, baseY + 6, compact ? 12 : 15, 1, dk)
        let tx0 = compact ? x + 9 : x + 12, tx1 = compact ? x + 15 : x + 21
        let tx2 = compact ? x + 16 : x + 24, tx3 = compact ? x + 13 : x + 21
        let ty1 = baseY - 5
        let ty2 = baseY - (compact ? 12 : 13) + dyT
        for k in 0 ... 1 {
            let c = k == 0 ? ink : tan
            let stroke = 6 - k * 2
            L(tx0 + k, baseY - 1 + k, tx1 + k, ty1 + k, c, stroke)
            L(tx1 + k, ty1 + k, tx2 + k, ty2 + k, c, stroke)
            L(tx2 + k, ty2 + k, tx3 + k, ty2 - 3 + k, c, stroke)
        }
        E(tx3 + 2, ty2 - 1, 2, 2, paper)
        let back = x + (compact ? 5 : 7)
        let width = compact ? 11 : 14
        O(back, baseY, width, 7, tan)
        E(back, baseY, width - 3, 6, paper)
        E(back + 5, baseY - 2, 4, 3, honey)
        E(x, baseY + 2, 9, 4, paper)
        F(ink, [x - 11, y, x - 11, y - 13, x - 4, y - 8, x + 4, y - 8, x + 11, y - 13, x + 11, y])
        F(tan, [x - 10, y, x - 10, y - 11, x - 1, y - 5, x + 10, y - 11, x + 10, y])
        O(x, y, 12, 7, paper)
        E(x - 6, y - 5, 4, 4, honey)
        E(x + 6, y - 5, 4, 4, wood)
        E(x, y - 5, 2, 3, paper)
        for s in stride(from: -1, through: 1, by: 2) {
            let a = x + 5 * s
            if (asleep || kneading || t % 29 < 3 || pet && variant == 0 || dj && nod > 0) {
                R(a - 2, y, 5, 1, ink)
                P(a + 2 * s, y - 1, ink)
            } else {
                R(a - 1, y - 1, 2, 4, ink)
                P(a - 1, y - 1, light)
            }
            L(x + 10 * s, y + 2, x + 15 * s, y + 1, tan)
            L(x + 10 * s, y + 3, x + 14 * s, y + 4, tan)
            R(a - 2, y + 3, 3, 1, peach)
            P(x + 9 * s, y - 9, peach)
            if (!kneading) {
                O(a, baseY + 6, 3, 2, paper)
                P(a + s, baseY + 7, tan)
            }
        }
        P(x, y + 2, dk)
        P(x - 1, y + 3, dk)
        P(x + 1, y + 3, dk)
        if (pet) {
            Heart(x + 9, y - 19 + Wave(12, 2), pink)
        }
        if (dj) {
            CatDJ(ambient, x, y)
        }
    }

    func Cup(_ x: Int, _ y: Int) {
        O(x + 7, y - 4, 4, 4, white)
        E(x + 7, y - 4, 2, 2, wood)
        O(x, y, 10, 2, lace)
        R(x - 7, y - 1, 15, 2, white)
        O(x, y - 5, 7, 6, glazeLight)
        B(x - 7, y - 9, 15, 6, glaze)
        R(x - 6, y - 7, 12, 5, glaze)
        R(x - 5, y - 6, 1, 4, glazeLight)
        O(x, y - 9, 7, 2, wood, gold)
        R(x - 5, y - 10, 8, 1, honey)
        D(x, y - 4, 2, 2, light)
        // Stagger the wisps and let each curl dissolve at the top.
        for i in 0..<2 {
            for j in 0..<10 {
                let age = (t + i * 8 + j) % 16
                if age >= 9 { continue }
                let drift = csRound(1.5 * sin(Double(t - j + i * 5) * 0.46))
                P(x - 3 + i * 6 + drift, y - 13 - j, j < 6 ? paper : lace)
            }
        }
    }

    func Book(_ x: Int, _ y: Int, _ turn: Bool) {
        for s in stride(from: -1, through: 1, by: 2) {
            F(ink, [x, y - 15, x + 21 * s, y - 20, x + 25 * s, y - 19, x + 23 * s, y - 1, x + 2 * s, y + 4, x, y + 4])
            F(red, [x + s, y - 14, x + 23 * s, y - 18, x + 22 * s, y - 2, x + s, y + 3])
            F(paper, [x, y - 15, x + 8 * s, y - 20, x + 22 * s, y - 21, x + 21 * s, y - 17, x, y - 12])
            L(x + s * 2, y - 13, x + s * 20, y - 18, tan)
            L(x + s * 3, y - 10, x + s * 21, y - 14, gold)
            L(x + 3 * s, y, x + 20 * s, y - 4, honey)
            D(x + s * 12, y - 8, 3, 3, dk)
            D(x + s * 12, y - 8, 2, 2, gold)
            Paw(x + 22 * s, y - 8)
        }

        B(x - 2, y - 14, 5, 19, wood)
        R(x - 1, y - 12, 3, 2, gold)
        R(x - 1, y, 3, 2, gold)
        if turn && t % 22 < 9 {
            let v = t % 22, dx = 20 - 5 * v, h = 19 + min(v, 8 - v) * 2
            let crest = x + dx / 2 + (4 - v) / 2
            F(tan, [x, y - 15, x + dx, y - h, crest, y - h - 3, x, y - 19])
            F(white, [x, y - 16, x + dx, y - h - 1, crest, y - h - 3, x, y - 19])
            L(x, y - 16, crest, y - h, lace)
            P(crest, y - h - 3, light)
        }
    }

    func Sheet(_ x: Int, _ y: Int, _ music: Bool) {
        F(dk, [x - 17, y - 9, x + 19, y - 9, x + 24, y + 3, x - 23, y + 3])
        F(paper, [x - 16, y - 8, x + 18, y - 8, x + 22, y + 2, x - 21, y + 2])
        for i in 0..<4 {
            let w = music ? 28 : (i <= t % 24 / 6 ? (i < t % 24 / 6 ? 25 : 4 + 4 * (t % 6)) : 0)
            R(x - 13, y - 6 + i * 2, w, 1, music ? tan : wood)
        }

        if music {
            for i in 0..<4 {
                E(x - 10 + i * 6, y - 2 - i % 3, 1, 1, ink)
                R(x - 9 + i * 6, y - 5 - i % 3, 1, 4, ink)
            }
        }
    }

    func Feather(_ x: Int, _ y: Int) {
        L(x, y, x + 18, y - 27, ink, 2)
        L(x + 2, y - 3, x + 18, y - 27, honey)
        F(ink, [x + 6, y - 11, x + 8, y - 22, x + 22, y - 32, x + 20, y - 21, x + 14, y - 13])
        F(mint, [x + 7, y - 12, x + 9, y - 21, x + 21, y - 30, x + 19, y - 22, x + 14, y - 15])
        L(x + 7, y - 12, x + 19, y - 27, white)
        L(x + 13, y - 17, x + 18, y - 21, leaf)
        L(x + 11, y - 15, x + 15, y - 17, pine)
        R(x + 5, y - 11, 5, 3, gold)
    }

    func Note(_ x: Int, _ y: Int, _ c: Int) {
        E(x, y, 3, 2, dk)
        E(x, y, 2, 1, c)
        R(x + 1, y - 10, 2, 10, c)
        L(x + 2, y - 10, x + 7, y - 8, c, 2)
        R(x + 6, y - 7, 2, 3, c)
    }

    func Bubble(_ x: Int, _ y: Int, _ m: Mood) {
        O(x, y, 13, 12, 0xFFD198)
        E(x, y - 1, 12, 10, paper)
        D(x - 7, y + 9, 3, 5, ink)
        D(x - 7, y + 8, 2, 5, paper)
        if m == .thinking {
            for j in 0..<3 {
                E(x - 6 + 6 * j, y + (t / 3 % 3 == j ? -2 : 1), 1, 1, wood)
            }
        } else if m == .approval {
            E(x, y - 4, 5, 4, red)
            E(x, y - 4, 2, 2, paper)
            R(x - 5, y - 3, 6, 4, paper)
            L(x + 3, y - 2, x - 1, y + 1, red, 3)
            R(x - 1, y + 5, 3, 3, red)
        } else if m == .error {
            R(x - 2, y - 8, 5, 8, red)
            R(x - 1, y, 3, 2, red)
            E(x, y + 5, 2, 2, red)
        } else {
            R(x - 2, y - 7, 5, 9, leaf)
            F(leaf, [x - 7, y - 1, x + 7, y - 1, x, y + 6])
            R(x - 6, y + 7, 13, 2, pine)
        }
    }

    func Keyboard() {
        B(60, 105, 58, 14, wood)
        for i in 0..<11 {
            let x = 62 + 5 * i
            let hit = (73 + Wave(11, 6) - 62) / 5 == i && Wave(6, 3) >= 0
                || (101 + Wave(14, 6) - 62) / 5 == i && Wave(8, 3) >= 0
            R(x, 107, 4, 10, hit ? gold : white)
            if i % 7 != 2 && i % 7 != 6 { R(x + 3, 107, 3, 6, ink) }
        }
    }
}
