// Character.swift
// Port of src/Hermes.cs — Hermes-chan herself. Every curve, ring and highlight
// is the original integer geometry, so her face and outfit are unchanged.

import Foundation

extension Library {
    static let fringe = [-8, -8, -8, -8, -8, -10, -10, -10, -11, -10, -10, -10, -10, -10, -10, -10, -9, -9, -7, -7, -7, -7, -7, -9, -8, -8, -8, -9, -9, -10, -10, -10, -10, -10, -11, -10, -10, -10, -10, -10, -8, -8, -8]
    func Eye(_ x: Int, _ y: Int, _ s: Int, _ m: Mood, _ gaze: Int, _ blink: Bool) {
        let beat = t % 24
        let focus = m == .idle && variant == 7 || m == .reading || m == .writing || m == .study || m == .typing || m == .researching
        let dream = m == .thinking || m == .art || m == .composing
        let alert = m == .permission || m == .approval || m == .processing || m == .pointer
        let wonder = m == .hello || m == .downloading || m == .complete
        // Yarn stays scrunched up. The other mishaps alternate a wince with a watery glance.
        let yarn = m == .error && variant == 2
        if (yarn || m == .error && beat >= 8) {
            let lid = y + (yarn ? Wave(12, 1) : 0)
            // Two mirrored, straight diagonals, joined at the inner corner.
            for i in 0 ... 4 {
                let a = x + (2 * i - 4) * s
                R(a, lid - i - 1, 2, 2, ink)
                R(a, lid + i, 2, 2, ink)
            }
            if (!yarn || s < 0) {
                let drop = lid + 5 + (yarn ? (t % 12) / 4 : (beat - 8) / 4)
                let a = x + 5 * s
                E(a, drop, 2, 2, 0x5096ba)
                E(a, drop, 1, 2, 0x84e4fa)
                R(a - 1, drop - 1, 2, 1, white)
                P(a, drop + 1, 0xc6ffff)
            }
            return
        }

        let wink = m == .hello && beat >= 8 && (s > 0 || beat >= 15)
        let smile = m == .idle && variant == 7 && t % 48 >= 39 || m == .complete && beat < 17 || m == .pet && beat >= 7
        let scarfGlance = m == .idle && variant == 6 && (t % 48) >= 40
        if (wink || smile || scarfGlance || m == .tea && beat >= 9 && beat < 19) {
            for i in 0 ... 4 {
                R(x - i - 1, y - 3 + i, 3, 2, ink)
                R(x + i - 1, y - 3 + i, 3, 2, ink)
            }
            R(x + s * 5 - 2, y + 6, 5, 1, rose)
            P(x + s * 5 - 2, y + 6, silk)
            return
        }

        if (m == .resting) {
            R(x - 3, y + 1, 7, 2, ink)
            R(x - 4, y, 2, 2, ink)
            R(x + 3, y, 2, 2, ink)
            P(x + 5 * s, y, ink)
            P(x + 6 * s, y - 1, dk)
            P(x + 4 * s, y + 2, dk)
            return
        }
        if (blink || dream && beat >= 18 && beat < 22) {
            R(x - 3, y + 2, 7, 1, ink)
            L(x - 4, y, x - 3, y + 1, ink)
            L(x + 4, y, x + 3, y + 1, ink)
            L(x + 3 * s, y + 1, x + 6 * s, y, ink)
            return
        }

        // Keep the lash arched even when she looks down into a book.
        let low = focus && beat < 16 ? 1 : 0
        let look = alert && beat >= 14 ? 0 : focus && beat >= 16 ? -1 : gaze
        let iris = x + look
        let b = y + low - (dream || m == .hello ? 1 : 0)
        let lash = y - 5 + low
        E(x, y + 1, 5, 5, white)
        E(iris, b + 1, 4, 5, 0x582a42)
        E(iris, b + 2, 3, 4, 0x9e4750)
        E(iris, b + 4, 3, 2, 0xe87b45)
        R(iris - 1, b + 5, 3, 1, 0xffcb68)
        E(iris, b, 2, 3, 0x361d38)
        R(x - 3, lash, 7, 2, ink)
        R(x - 4, lash + 1, 9, 2, ink)
        R(x + 5 * s, lash + 1, 1, 4, ink)
        R(x + 4 * s, lash + 2, 1, 2, ink)
        P(x + 6 * s, lash + 1, ink)
        P(x + 7 * s, lash, ink)
        P(x + 6 * s, lash + 3, dk)
        if (wonder || dream || alert && beat < 6) {
            // Reserve the middle of the pupil for a single four-point reflection.
            let ray = beat < 12 ? 3 : 2
            R(iris - ray, b, 2 * ray + 1, 1, 0xffdf85)
            R(iris, b - ray, 1, 2 * ray + 1, 0xffdf85)
            D(iris, b, ray - 1, ray - 1, white)
            P(iris + 2, b + 2, white)
        } else {
            R(iris - 2, b - 2, 3, 2, white)
            R(iris - 2, b, 2, 1, white)
            R(iris + 2, b + 2, 1, 2, white)
            P(iris + 1, b + 3, light)
        }
        if (m == .error) {
            R(x - 3, y + 5, 7, 1, 0x84e4fa)
            R(x + 3 * s - 1, y + 4, 3, 1, white)
            L(x - 4 * s, y - 7, x - s, y - 8, 0x963c4b)
        }
    }

    func Bow(_ x: Int, _ y: Int, _ s: Int) {
        F(ribbonShade, [x, y, x + 7 * s, y - 6, x + 10 * s, y - 5, x + 9 * s, y + 3, x + 5 * s, y + 4, x + 9 * s, y + 11, x + 4 * s, y + 10, x, y + 13, x, y + 3])
        F(ribbon, [x, y, x + 7 * s, y - 5, x + 9 * s, y - 4, x + 8 * s, y + 2, x, y + 2, x + 7 * s, y + 9, x + 4 * s, y + 8, x + s, y + 11])
        L(x + 3 * s, y + 5, x + 5 * s, y + 7, ribbonLight)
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
        let surprise = m == .approval || m == .error && variant != 2 && phase < 7 || m == .thinking && variant == 1 && phase >= 9 && phase < 15
        let cheer = m == .hello && phase >= 8 && phase < 15 || m == .complete && phase < 9 || m == .idle && variant == 7 && t % 48 >= 39 && t % 48 < 46
        if (surprise || cheer || m == .composing && t % 12 < 4) {
            // Unbroken pink fill with a dark cherry rim, narrow for surprise.
            let w = cheer ? 4 : 3
            E(x, y + 10, w, 3, 0x70263f)
            E(x, y + 10, w - 1, 2, 0xff799c)
            R(x - w + 2, y + 9, w * 2 - 3, 1, 0xe9587b)
        } else if (m == .error && variant == 2) {
            let lip = y + 11 + Wave(8, 1)
            for s in stride(from: -1, through: 1, by: 2) {
                P(x + 3 * s, lip + 1, 0x963c4b)
                R(x + (s < 0 ? -2 : 1), lip, 2, 1, 0x60283e)
            }
            P(x, lip + 1, 0x60283e)
        } else if (m == .error) {
            // A little folded pout after the initial gasp.
            let lip = y + (phase < 8 ? 11 : 10)
            R(x - 2, lip, 5, 1, 0x60283e)
            P(x - 3, lip + 1, 0x963c4b)
            P(x + 3, lip + 1, 0x963c4b)
            R(x - 1, lip + 1, 3, 1, 0xf69b8a)
        } else if (nibble || m == .pet && phase >= 7 || m == .complete && phase >= 14) {
            for s in stride(from: -1, through: 1, by: 2) {
                L(x, y + 10, x + 2 * s, y + 11, 0x60283e)
                P(x + 3 * s, y + 10, 0x60283e)
            }
        } else if (intent && phase < 16) {
            R(x - 1, y + 11, 3, 1, 0x963c4b)
            P(x + 2, y + 10, 0x60283e)
        } else if (listen && phase < 14 || m == .downloading || m == .thinking && phase < 12 || m == .idle && variant == 4 && phase < 9) {
            R(x - 1, y + 10, 3, 1, 0x963c4b)
            P(x + 2, y + 9, 0x60283e)
        } else if (sing || m == .hello || m == .tea && phase < 9) {
            R(x - 2, y + 11, 5, 1, 0x60283e)
            for s in stride(from: -1, through: 1, by: 2) {
                P(x + 3 * s, y + 10, 0x60283e)
                P(x + 4 * s, y + 9, 0x963c4b)
                R(x + 14 * s - 1, y + 6, 2, 1, silk)
            }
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
        // Twin enamel pins over the band, with a dark edge against the ivory.
        for i in 0 ... 1 {
            let a = x - 28 + i
            let b = y - 7 + 5 * i
            L(a - 1, b - 1, a + 6, b - 4, shade, 4)
            L(a, b, a + 7, b - 3, 0xe18c36, 2)
            L(a, b, a + 7, b - 3, 0xffe45e)
            R(a + 1, b - 1, 2, 1, 0xfffaac)
        }
    }

    func Body(_ x: Int, _ y: Int) {
        O(x, y + 17, 22, 18, jacket)
        O(x, y + 18, 18, 16, vest)
        for s in stride(from: -1, through: 1, by: 2) {
            F(ink, [x, y + 6, x + 12 * s, y, x + 18 * s, y + 7, x + 8 * s, y + 15, x, y + 11])
            F(blouse, [x + s, y + 7, x + 12 * s, y + 2, x + 16 * s, y + 7, x + 8 * s, y + 13, x + s, y + 10])
        }
    }

    func Hand(_ x: Int, _ y: Int, _ bx: Int, _ by: Int) {
        Sleeve(x, y, bx, by)
        Paw(x, y)
    }

    func Sleeve(_ x: Int, _ y: Int, _ bx: Int, _ by: Int, _ bend: Double = 2) {
        // A single taper from the shoulder through a gently flexed elbow.
        let sign = bx < 88 ? -1 : 1
        let ax = Double(bx - 3 * sign), ay = Double(by - 3)
        let steps = max(8, abs(x - bx) + abs(y - by))
        for layer in 0..<3 {
            for i in 0...steps {
                let k = Double(i) / Double(steps)
                let curve = 4 * k * (1 - k)
                let u = csRound(ax + (Double(x) - ax) * k + Double(sign) * curve * 2)
                let v = csRound(ay + (Double(y) - ay) * k + curve * bend)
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
