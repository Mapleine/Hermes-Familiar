// Character.swift
// Port of src/Hermes.cs — Hermes-chan herself. Every curve, ring and highlight
// is the original integer geometry, so her face and outfit are unchanged.

import Foundation

extension Library {
    static let fringe = [-8, -8, -8, -8, -8, -10, -10, -10, -11, -10, -10, -10, -10, -10, -10, -10, -9, -9, -7, -7, -7, -7, -7, -9, -8, -8, -8, -9, -9, -10, -10, -10, -10, -10, -11, -10, -10, -10, -10, -10, -8, -8, -8]
    func Eye(_ x: Int, _ y: Int, _ s: Int, _ m: Mood, _ gaze: Int, _ blink: Bool) {
        if m == .error {
            L(x + 4 * s, y - 4, x - 3 * s, y, ink, 2)
            L(x - 3 * s, y, x + 4 * s, y + 4, ink, 2)
            R(x + s * 5, y + 4, 2, 4, 0x61BCD1)
            P(x + s * 5, y + 5, white)
            return
        }

        if m == .complete || m == .hello || m == .pet || (m == .idle && variant == 6 && t % 48 >= 40) {
            L(x - 4, y + 1, x - 1, y - 2, ink, 2)
            L(x, y - 2, x + 4, y + 1, ink, 2)
            P(x + 6 * s, y, ink)
            return
        }

        if blink || m == .resting {
            L(x - 4, y + 1, x - 1, y + 2, ink)
            L(x, y + 2, x + 4, y + 1, ink)
            R(x - 3, y + 1, 7, 1, ink)
            L(x + 3 * s, y + 1, x + 6 * s, y, ink)
            return
        }

        let v = m == .reading || m == .writing ? 2 : m == .thinking ? -1 : 0
        E(x, y + 1, 5, 6, white)
        E(x + gaze, y + v, 4, 6, ink)
        E(x + gaze, y + 1 + v, 3, 5, 0x813C49)
        E(x + gaze, y + 3 + v, 3, 3, 0xDA7145)
        E(x + gaze, y + 4 + v, 2, 1, gold)
        E(x + gaze, y + v, 2, 3, 0x41223C)
        R(x - 4, y - 5 + max(0, v), 9, 2, ink)
        R(x - 3, y - 6 + max(0, v), 7, 1, ink)
        L(x + 3 * s, y - 4 + max(0, v), x + 6 * s, y - 4 + max(0, v), shade, 2)
        L(x + 4 * s, y - 4 + max(0, v), x + 7 * s, y - 6 + max(0, v), shade)
        R(x - 2 + gaze, y - 3 + v, 3, 3, white)
        P(x - 1 + gaze, y + v, light)
        R(x + 2 + gaze, y + 2 + v, 2, 2, white)
    }

    func Bow(_ x: Int, _ y: Int, _ s: Int) {
        F(ink, [x, y, x + 7 * s, y - 7, x + 10 * s, y - 6, x + 9 * s, y + 3, x + 5 * s, y + 4,
                x + 9 * s, y + 11, x + 4 * s, y + 10, x, y + 14, x - 1 * s, y + 3])
        F(ribbon, [x, y, x + 7 * s, y - 5, x + 9 * s, y - 5, x + 8 * s, y + 2, x, y + 2,
                   x + 7 * s, y + 9, x + 4 * s, y + 8, x + s, y + 11])
        L(x + 2 * s, y - 1, x + 7 * s, y - 4, ribbonLight)
        L(x + 2 * s, y, x + 6 * s, y, ribbonShade)
    }

    /// y is the eye line.
    func Head(_ x: Int, _ y: Int, _ m: Mood, _ blink: Bool, _ gaze: Int) {
        O(x, y - 7, 32, 31, shade, ink)
        E(x, y - 9, 31, 28, hair)
        for s in stride(from: -1, through: 1, by: 2) {
            F(shade, [x + s * 31, y - 11, x + s * 34, y + 12, x + s * 37, y + 15, x + s * 39, y + 11,
                      x + s * 39, y + 18, x + s * 34, y + 24, x + s * 16, y + 24, x + s * 13, y - 6])
            E(x + s * 25, y + 12, 9, 12, hair)
            L(x + 32 * s, y + 4, x + 34 * s, y + 16, plum, 2)
            L(x + 34 * s, y + 17, x + 37 * s, y + 16, lilac)
        }

        E(x, y + 1, 25, 20, ink)
        E(x, y + 1, 24, 19, peach)
        E(x, y + 3, 23, 16, skin)
        for s in stride(from: -1, through: 1, by: 2) {
            O(x + s * 23, y + 5, 4, 5, peach)
            E(x + s * 22, y + 5, 3, 4, skin)
            E(x + s * 24, y + 6, 1, 2, rose)
            E(x + s * 16, y + 7, 5, 2, 0xFFAF97)
            R(x + s * 16 - 3, y + 7, 7, 1, 0xFF9589)
            for i in stride(from: -2, to: 4, by: 3) {
                L(x + s * 16 + i, y + 6, x + s * 16 + i - 1, y + 8, 0xF47F7D)
            }
            Eye(x + s * 11, y, s, m, gaze, blink)
        }

        if m == .approval || m == .downloading || m == .resting || (m == .idle && variant == 4 && t % 24 < 9) {
            O(x, y + 10, 2, 2, rose, 0x963C4B)
        } else if m == .error {
            L(x - 3, y + 12, x, y + 10, 0x60283E)
            L(x, y + 10, x + 3, y + 12, 0x60283E)
        } else if m == .hello || m == .complete || (m == .composing && t % 10 < 5) {
            E(x, y + 10, 3, 3, 0x60283E)
            R(x - 2, y + 11, 5, 2, 0xFF7D88)
            R(x - 3, y + 7, 7, 1, skin)
        } else {
            R(x - 1, y + 11, 3, 1, 0x9E4A4C)
            P(x - 2, y + 10, 0x60283E)
            P(x + 2, y + 10, 0x60283E)
        }

        // swept white hairband and glossy blunt fringe
        E(x, y - 22, 25, 14, plum)
        E(x, y - 20, 27, 13, hair)
        for j in -36 ... -10 {
            let a = Int(26.7 * max(0, 1 - pow(Double(j + 9) / 27.3, 2)).squareRoot())
            R(x - a, y + j, 2 * a + 1, 1, hair)
        }

        for s in stride(from: -1, through: 1, by: 2) {
            F(shade, [x + s * 20, y - 22, x + s * 30, y - 12, x + s * 27, y + 13, x + s * 25, y + 18,
                      x + s * 16, y + 21, x + s * 21, y + 12, x + s * 20, y - 6])
            F(hair, [x + s * 22, y - 23, x + s * 29, y - 12, x + s * 26, y + 12, x + s * 21, y + 17,
                     x + s * 23, y + 9])
            L(x + s * 27, y - 6, x + s * 25, y + 9, plum)
            L(x + s * 25, y + 10, x + s * 23, y + 14, lilac)
        }

        // collar of bangs
        E(x - 1, y - 17, 25, 9, shade)
        for i in -22...20 {
            let yy = Library.fringe[i + 22]
            R(x + i, y - 20, 1, 21 + yy, hair)
            P(x + i, y + yy + 1, shade)
        }

        for s in stride(from: -1, through: 1, by: 2) {
            L(x + s * 3, y - 35, x + s * 12, y - 32, plum, 2)
            L(x + s * 13, y - 31, x + s * 19, y - 25, plum)
            L(x + s * 20, y - 24, x + s * 24, y - 15, plum, 2)
            L(x + s * 7, y - 25, x + s * 10, y - 12, plum)
            L(x + s * 12, y - 19, x + s * 15, y - 9, plum)
        }

        for i in -23...22 {
            let a = y - 16 + (i * i) / 150
            let k = (i + 30) % 9
            if k != 4 {
                R(x + i, a - 1, 1, 3 + (k % 2), plum)
                if k < 3 || k > 5 { R(x + i, a, 1, k == 1 ? 3 : 2, lilac) }
            }
        }

        for i in stride(from: -21, to: 21, by: 9) {
            L(x + i, y - 15 + i * i / 150, x + i + 2, y - 17 + i * i / 150, shine)
            P(x + i + 2, y - 17 + i * i / 150, white)
        }

        for j in -36 ..< -9 {
            let a = Int(26 * (1 - pow(Double(j + 9) / 27.1, 2)).squareRoot())
            let b = Int(23 * (1 - pow(Double(j + 9) / 27.1, 2)).squareRoot())
            R(x + a - 2, y + j, 5, 1, lace)
            R(x + a - 2, y + j, 3, 1, white)
            R(x - b - 4, y + j, 3, 1, lace)
            R(x - b - 3, y + j, 2, 1, white)
        }

        R(x - 4, y - 36, 10, 1, paper)
        R(x - 2, y - 37, 6, 1, white)
        // asymmetrical garnet bow with a dangling star
        Bow(x + 26, y - 10, 1)
        Bow(x + 26, y - 10, -1)
        D(x + 26, y - 10, 5, 6, ink)
        D(x + 26, y - 10, 4, 5, gold)
        D(x + 26, y - 10, 2, 3, jewel)
        P(x + 25, y - 11, white)
        L(x + 30, y - 7, x + 30, y + 2, tan)
        Star(x + 30, y + 3, 3, gold)
        L(x - 26, y - 7, x - 20, y - 10, gold, 2)
        L(x - 26, y - 3, x - 21, y - 6, tan)
    }

    func Body(_ x: Int, _ y: Int) {
        O(x, y + 17, 22, 18, jacket)
        O(x, y + 18, 18, 16, vest)
        for s in stride(from: -1, through: 1, by: 2) {
            F(ink, [x, y + 6, x + 12 * s, y, x + 18 * s, y + 7, x + 8 * s, y + 15, x, y + 11])
            F(blouse, [x + s, y + 7, x + 12 * s, y + 2, x + 16 * s, y + 7, x + 8 * s, y + 13, x + s, y + 10])
            Bow(x, y + 10, s)
        }

        D(x, y + 10, 4, 5, dk)
        D(x, y + 10, 3, 4, gold)
        D(x, y + 10, 1, 2, jewel)
    }

    func Hand(_ x: Int, _ y: Int, _ bx: Int, _ by: Int) {
        Sleeve(x, y, bx, by)
        Paw(x, y)
    }

    func Sleeve(_ x: Int, _ y: Int, _ bx: Int, _ by: Int) {
        // A single taper from the shoulder through a gently flexed elbow.
        let sign = bx < 88 ? -1 : 1
        let ax = Double(bx - 3 * sign), ay = Double(by - 3)
        let steps = max(8, abs(x - bx) + abs(y - by))
        for layer in 0..<3 {
            for i in 0...steps {
                let k = Double(i) / Double(steps)
                let curve = 4 * k * (1 - k)
                let u = csRound(ax + (Double(x) - ax) * k + Double(sign) * curve * 2)
                let v = csRound(ay + (Double(y) - ay) * k + curve * 2)
                let r = (k < 0.56 ? 6 : 5) - layer
                E(u, v - (layer == 2 ? 1 : 0), r, r, layer == 0 ? ink : layer == 1 ? hem : blouse)
            }
        }

        let cx = x + csRound((ax - Double(x)) * 0.18)
        let cy = y + csRound((ay - Double(y)) * 0.18)
        E(cx, cy, 5, 4, jacket)
        R(cx - 3, cy + 3, 6, 1, gold)
    }

    func Paw(_ x: Int, _ y: Int) {
        handsDrawn += 1
        O(x, y, 5, 4, peach)
        E(x, y - 1, 4, 2, skin)
        R(x - 2, y - 3, 4, 1, silk)
        P(x + 2, y + 1, rose)
        P(x - 1, y + 1, rose)
    }
}
