// SceneExtras.swift
// Ports of props from src/Encore.cs and src/Atelier.cs that the pose
// dispatcher needs: headphones, glasses, lens, sparkle flare, falling pages,
// cake, fish, the typewriter and the butterfly.

import Foundation

extension Library {
    func Headphones(_ x: Int, _ y: Int) {
        for s in stride(from: -1, through: 1, by: 2) {
            for layer in 0..<3 {
                var last = x
                for j in 0...41 {
                    let k = csRound(32 * (1 - pow(Double(41 - j) / 41.0, 2)).squareRoot())
                    let xx = x + s * k, yy = y - 41 + j
                    let r = 2 - layer
                    L(last - r, yy - 1 - r, xx - r, yy - r,
                      layer == 0 ? ink : layer == 1 ? pine : j < 24 ? mint : gold, 2 * r + 1)
                    last = xx
                }
            }

            let a = x + 31 * s
            O(a, y + 3, 8, 12, shade)
            O(a + s, y + 3, 7, 10, plum)
            O(a + 2 * s, y + 3, 5, 8, leaf, gold)
            D(a + s * 2, y + 3, 3, 5, pine)
            Star(a + s * 2, y + 3, 2, light)
            R(a - 2, y + 12, 4, 2, mint)
        }

        L(x + 32, y + 14, x + 33, y + 23, ink, 2)
        L(x + 33, y + 23, 116, 111, ink, 2)
    }

    func Glasses(_ x: Int, _ y: Int) {
        for s in stride(from: -1, through: 1, by: 2) {
            let a = x + 11 * s
            for i in 0..<70 {
                let angle = Double(i) * Double.pi / 35
                P(a + csRound(cos(angle) * 9), y + csRound(sin(angle) * 9), i < 35 ? oak : dk)
            }
            R(a - 6, y + 7, 5, 1, gold)
            L(a - 7, y - 4, a - 4, y - 7, white)
            R(a + s * 9 - 1, y - 2, 3, 2, gold)
        }
        R(x - 2, y - 2, 5, 2, wood)
    }

    func Flare(_ x: Int, _ y: Int, _ c: Int) {
        for i in 0..<5 {
            let j = (t + 5 * i) % 25
            Star(x + (i * 13) % 31 - 15, y - j, 1 + j % 3, c)
        }
    }

    func Lens(_ ax: Int, _ ay: Int) {
        L(ax + 7, ay + 9, ax + 13, ay + 17, ink, 4)
        L(ax + 8, ay + 9, ax + 14, ay + 17, honey, 2)
        E(ax, ay, 13, 13, ink)
        E(ax, ay, 12, 12, gold)
        E(ax, ay, 10, 10, pine)
        E(ax, ay, 9, 9, 0xC8F6E7)
        E(ax - 1, ay, 6, 8, dk)
        E(ax - 1, ay + 2, 5, 5, 0xC56241)
        E(ax - 1, ay, 4, 5, dk)
        E(ax - 1, ay + 5, 3, 1, gold)
        E(ax - 3, ay - 4, 2, 2, white)
        L(ax + 5, ay - 5, ax + 7, ay - 2, white, 2)
        Star(ax + 9, ay - 9, 2, white)
    }

    func FallingPages() {
        for i in 0..<6 {
            let k = (t + 5 * i) % 30
            let xx = 40 + (i * 37) % 104 + Wave(13, 5)
            let yy = 27 + 2 * k
            if xx > 59 && xx < 114 && yy > 54 { continue }
            let a = (k % 8) - 4
            F(tan, [xx - 6, yy - a, xx + 5, yy + a, xx + 4, yy + a + 8, xx - 7, yy - a + 8])
            for j in 1..<8 {
                L(xx - 5, yy - a + j, xx + 4, yy + a + j, paper)
            }
            L(xx - 3, yy - a + 3, xx + 2, yy + a + 3, honey)
        }
    }

    func Cake(_ x: Int, _ y: Int) {
        O(x, y + 1, 14, 3, lace)
        E(x, y, 12, 2, silk)
        B(x - 10, y - 9, 21, 11, 0xfaa35e, 0x80394a)
        R(x - 9, y - 6, 19, 4, silk)
        R(x - 9, y - 5, 19, 2, 0xe95470)
        R(x - 9, y, 19, 1, 0xffdc90)
        for i in -2 ... 2 {
            let a = x + 4 * i
            E(a, y - 8, 2, 2, 0xf493a0)
            E(a, y - 9, 2, 2, white)
            P(a - 1, y - 4, 0xffac8f)
        }
        // Heart-shaped berry with a leafy cap and three seed glints.
        E(x, y - 14, 5, 4, 0x922742)
        D(x, y - 13, 5, 5, 0x922742)
        E(x, y - 14, 4, 3, 0xd92e50)
        D(x, y - 13, 4, 4, 0xd92e50)
        E(x - 2, y - 15, 2, 1, 0xff667c)
        L(x - 3, y - 18, x + 2, y - 16, 0x44844d, 2)
        L(x + 3, y - 18, x - 1, y - 16, 0x91c95e, 2)
        P(x - 2, y - 14, silk)
        P(x + 2, y - 14, light)
        P(x, y - 11, light)
    }
    func Fish(_ x: Int, _ y: Int) {
        F(ink, [x + 1, y, x + 9, y - 5, x + 9, y + 5])
        F(honey, [x + 3, y, x + 8, y - 3, x + 8, y + 3])
        O(x - 1, y, 6, 4, honey)
        P(x - 4, y - 1, ink)
        R(x - 2, y, 4, 1, light)
    }

    func Typewriter() {
        // The keyboard faces her, the carriage and enamel rear plate face us.
        let k = t % 20
        let dx = k < 16 ? k - 7 : 8 - (k - 16) * 4
        B(63, 95, 51, 16, dk)
        R(65, 96, 47, 9, pine)
        for r in 0..<2 {
            for j in 0..<10 {
                E(68 + 4 * j + r, 97 + r * 3, 1, 1, k % 10 == j ? gold : silk)
            }
        }
        Hand(69 + Wave(12, 4), 96 + Wave(6, 2), 60, 107)
        Hand(107 + Wave(10, 3), 96 - Wave(6, 2), 115, 107)
        B(62, 104, 53, 15, pine)
        R(64, 105, 49, 3, leaf)
        R(64, 115, 49, 2, dk)
        let x = 88 + dx
        B(x - 24, 101, 49, 6, plum)
        R(x - 21, 102, 43, 1, lilac)
        for s in stride(from: -1, through: 1, by: 2) {
            B(x + s * 24 - 2, 100, 5, 8, dk)
            R(x + s * 24 - 1, 102, 3, 2, oak)
        }

        L(x + 18, 101, x + 24, 94, ink, 2)
        R(x + 23, 94, 6, 2, gold)
        B(x - 13, 94 - (t / 20) % 4, 27, 12 + (t / 20) % 4, tan)
        R(x - 12, 95 - (t / 20) % 4, 25, 9 + (t / 20) % 4, paper)
        R(x - 12, 101, 25, 3, 0xFFDC98)
        L(x + 8, 95 - (t / 20) % 4, x + 12, 99 - (t / 20) % 4, tan)
        B(x - 21, 104, 43, 4, oak)
        R(x - 20, 105, 41, 1, honey)
        for i in 0..<3 {
            R(66, 110 + i * 2, 9, 1, leaf)
            R(102, 110 + i * 2, 9, 1, leaf)
        }

        B(79, 109, 19, 7, dk, gold)
        R(82, 112, 13, 1, honey)
        D(88, 112, 4, 3, dk)
        Star(88, 112, 2, light)
        if k >= 16 { Star(x + 26, 89, 2, gold) }
    }

    func Butterfly() {
        // A four-lobed swallowtail, with the thorax stationary through each wingbeat.
        let f = t % 40
        let x = 110 + csRound(22 * pow(sin(Double(f) * Double.pi / 40), 2))
        let y = 94 - csRound(34 * pow(sin(Double(f) * Double.pi / 40), 2)) + Wave(10, 2)
        let sizes = [12, 9, 5, 3, 6, 11, 13, 12]
        let a = sizes[t % 8]
        for s in stride(from: -1, through: 1, by: 2) {
            let u = s * a
            F(ink, [x, y - 1, x + u / 2, y - 9, x + u, y - 12, x + u, y - 5,
                    x + u * 3 / 4, y, x + u / 3, y + 2, x, y + 1])
            F(0x5684D4, [x + s, y - 1, x + u / 2, y - 7, x + u - s, y - 10, x + u - s, y - 5,
                         x + u * 2 / 3, y - 1, x + 2 * s, y])
            F(0x6CE5ED, [x + 2 * s, y - 2, x + u - s * 2, y - 8, x + u - s * 2, y - 5, x + u / 2, y - 2])
            E(x + u * 2 / 3, y + 4, max(1, a / 3), 5, ink)
            E(x + u * 2 / 3, y + 4, max(1, a / 3 - 1), 4, 0xA88BE3)
            L(x + u * 2 / 3, y + 7, x + u * 3 / 4, y + 10, ink)
            P(x + u * 3 / 4, y + 10, light)
            L(x + s, y, x + u * 2 / 3, y + 2, dk)
            if a > 6 {
                D(x + u * 2 / 3, y + 4, 1, 2, gold)
                R(x + u - 2 * s, y - 8, 2, 2, white)
                P(x + u - s, y - 4, light)
            }

            L(x, y - 3, x + 3 * s, y - 7, ink)
            P(x + 3 * s, y - 7, gold)
        }

        E(x, y + 1, 1, 5, ink)
        E(x, y - 3, 1, 1, dk)
        R(x, y, 1, 4, honey)
        if t % 10 < 5 { Star(x + 16, y - 6, 1, white) }
    }
}
