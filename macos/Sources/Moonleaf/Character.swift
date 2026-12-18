// Character.swift
// Port of src/Hermes.cs — Hermes-chan herself. Every curve, ring and highlight
// is the original integer geometry, so her face and outfit are unchanged.

import Foundation

extension Library {
    static let fringe = [-8, -8, -8, -8, -8, -10, -10, -10, -11, -10, -10, -10, -10, -10, -10, -10, -9, -9, -7, -7, -7, -7, -7, -9, -8, -8, -8, -9, -9, -10, -10, -10, -10, -10, -11, -10, -10, -10, -10, -10, -8, -8, -8]
    func Eye(_ x: Int, _ y: Int, _ s: Int, _ m: Mood, _ gaze: Int, _ blink: Bool) {
        let beat = t % 24
        let focus = m == .reading || m == .writing || m == .study || m == .typing
        let dream = m == .thinking || m == .art || m == .composing
        let alert = m == .permission || m == .approval || m == .processing || m == .pointer
        let wonder = m == .hello || m == .downloading || m == .complete
        if (m == .error && variant == 2) {
            // Kawaii struggle for Tangled yarn: squeezed > < eyes that wobble
            // with effort and a little tear instead of wide bug eyes.
            let squeeze = Wave(10, 1)
            L(x + 4 * s, y - 3 + squeeze, x + 2 * s, y - 1 + squeeze, ink, 2)
            L(x + 1 * s, y - 1 + squeeze, x - 1 * s, y, ink, 2)
            L(x - 1 * s, y, x + 1 * s, y + 1 + squeeze, ink, 2)
            L(x + 2 * s, y + 1 + squeeze, x + 4 * s, y + 3 + squeeze, ink, 2)
            P(x + 5 * s, y + 4 + squeeze, ink)
            let bead = y + 2 + (t % 12) / 3
            E(x + s * 6, bead, 1, 2, 0x61BCD1)
            P(x + s * 6, bead - 1, white)
            return
        }
        if (m == .error) {
            if (beat < 6) {
                O(x, y, 5, 6, white)
                E(x + s, y, 1, 3, ink)
            } else {
                L(x + 4 * s, y - 4, x - 3 * s, y, ink, 2)
                L(x - 3 * s, y, x + 4 * s, y + 4, ink, 2)
            }
            let tear = y + 4 + t % 6
            E(x + s * 6, tear, 1, 2, 0x61bcd1)
            P(x + s * 6, tear - 1, white)
            return
        }

        let wink = m == .hello && beat >= 8 && (s > 0 || beat >= 15)
        let smile = m == .complete && beat < 17 || m == .pet && beat >= 7
        let scarfGlance = m == .idle && variant == 6 && (t % 48) >= 40
        if (wink || smile || scarfGlance || m == .tea && beat >= 9 && beat < 19) {
            L(x - 4, y + 1, x - 1, y - 2, ink, 2)
            L(x, y - 2, x + 4, y + 1, ink, 2)
            P(x + 6 * s, y, ink)
            R(x + s * 5 - 2, y + 6, 5, 1, rose)
            P(x + s * 5 - 2, y + 6, silk)
            return
        }

        if (blink || m == .resting || dream && beat >= 18 && beat < 22) {
            let lid = y + (m == .resting ? Wave(18, 1) : 0)
            R(x - 3, lid + 2, 7, 1, ink)
            L(x - 4, lid, x - 3, lid + 1, ink)
            L(x + 4, lid, x + 3, lid + 1, ink)
            L(x + 3 * s, lid + 1, x + 6 * s, lid, ink)
            return
        }

        let v = focus ? 2 : dream || m == .hello ? -1 : 0
        let look = alert && beat >= 14 ? 0 : focus && beat >= 16 ? -1 : gaze
        E(x, y + 1, 5, 6, white)
        E(x + look, y + v, 4, 6, ink)
        E(x + look, y + 1 + v, 3, 5, 0x813C49)
        E(x + look, y + 3 + v, 3, 3, 0xDA7145)
        E(x + look, y + 4 + v, 2, 1, gold)
        E(x + look, y + v, 2, 3, 0x41223C)
        R(x - 4, y - 5 + max(0, v), 9, 2, ink)
        R(x - 3, y - 6 + max(0, v), 7, 1, ink)
        L(x + 3 * s, y - 4 + max(0, v), x + 6 * s, y - 4 + max(0, v), shade, 2)
        L(x + 4 * s, y - 4 + max(0, v), x + 7 * s, y - 6 + max(0, v), shade)
        R(x - 2 + look, y - 3 + v, 3, 3, white)
        P(x - 1 + look, y + v, light)
        R(x + 2 + look, y + 2 + v, 2, 2, white)
        if (focus || m == .researching) {
            let low = beat < 15 ? 2 : 0
            R(x - 5, y - 6, 11, 2 + low, skin)
            R(x - 4, y - 5 + low, 9, 2, shade)
            L(x - 4 * s, y - 3 + low, x + 4 * s, y - 6 + low, ink, 2)
        }
        if (wonder || dream || alert && beat < 6) {
            Star(x + look, y + 1 + v, beat < 12 ? 2 : 1, wonder ? light : white)
        }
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
            if (m == .resting) {
                continue
            }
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

        let phase = t % 24
        let nibble = m == .tea && phase >= 9 && phase < 19
        let intent = m == .reading || m == .study || m == .writing || m == .researching || m == .typing
        let listen = m == .approval || m == .permission || m == .pointer || m == .processing
        let sing = m == .composing && t % 10 < 5 || m == .complete && phase < 14
        if (m == .error && variant == 2) {
            let wob = Wave(8, 1)
            // tiny trembling pout for the Tangled yarn tangle
            R(x - 2 + wob, y + 11, 2, 1, 0x60283E)
            R(x + wob, y + 12, 2, 1, 0x60283E)
            P(x - 3 + wob, y + 11, 0x963C4B)
            P(x + 2 + wob, y + 11, 0x963C4B)
        } else if (m == .error) {
            O(x, y + 11, 4, phase < 6 ? 3 : 2, rose, 0x60283E)
            R(x - 2, y + 10, 5, 1, white)
        } else if (nibble || m == .pet && phase >= 7 || m == .complete && phase >= 14) {
            for s in stride(from: -1, through: 1, by: 2) {
                L(x, y + 10, x + 2 * s, y + 11, 0x60283e)
                P(x + 3 * s, y + 10, 0x60283e)
            }
        } else if (intent && phase < 16 || m == .resting && t % 18 < 7) {
            R(x - 2, y + 11, 5, 1, 0x963c4b)
        } else if (listen && phase < 14 || m == .downloading || m == .resting || m == .thinking && phase < 12 || m == .hello && phase >= 20 || m == .idle && variant == 4 && phase < 9) {
            O(x, y + 10, 2, 2, rose, 0x963c4b)
        } else if (sing || m == .hello || m == .tea && phase < 9) {
            E(x, y + 10, 3, 3, 0x60283e)
            R(x - 2, y + 11, 5, 2, 0xff7d88)
            R(x - 3, y + 7, 7, 1, skin)
        } else {
            R(x - 1, y + 11, 3, 1, 0x9e4a4c)
            P(x - 2, y + 10, 0x60283e)
            P(x + 2, y + 10, 0x60283e)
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

        // Nested arcs keep the crown as wide as the sides.
        for j in 1 ... 28 {
            let outer = Int(Double(798 - j * j).squareRoot())
            let inner = Int(Double(max(0, 587 - j * j)).squareRoot())
            for s in stride(from: -1, through: 1, by: 2) {
                // A pearl rim, a warm core and a reflected stripe from the lamp.
                for i in inner ... outer {
                    let radius2 = i * i + j * j
                    let stripe = s * i - j / 3
                    let glint = (stripe >= -24 && stripe <= -23) || stripe == -20
                    let baseTone = j < 8 ? 0xe3d5da : j < 15 ? 0xf5e6da : silk
                    var tone = radius2 < 596 ? 0xb59eb2 : radius2 < 644 ? 0xe2cfc6 : baseTone
                    if radius2 > 760 { tone = 0xe5d8de }
                    if glint && radius2 >= 596 { tone = 0xffffff }
                    P(x + s * i, y - 9 - j, tone)
                }
            }
        }
        // On the left the band bends down and tucks behind the gold barrette.
        for k in 0...5 {
            let jj = -k
            let xl = k == 0 ? -28 : k == 1 ? -27 : k == 2 ? -26 : k == 3 ? -24 : k == 4 ? -23 : -22
            let ww = k < 2 ? 5 : k < 4 ? 4 : k < 5 ? 3 : 2
            for q in 0..<ww {
                let i = -(xl + q)
                let radius2 = i * i + jj * jj
                let stripe = -i - jj / 3
                let glint = (stripe >= -24 && stripe <= -23) || stripe == -20
                var tone = radius2 < 596 ? 0xb59eb2 : radius2 < 644 ? 0xe2cfc6 : 0xe3d5da
                if radius2 > 760 { tone = 0xe5d8de }
                if glint && radius2 >= 596 { tone = 0xffffff }
                P(x + xl + q, y - 9 + k, tone)
            }
        }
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
