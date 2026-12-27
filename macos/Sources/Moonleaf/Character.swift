// Character.swift
// Port of src/Hermes.cs — Hermes-chan herself. Every curve, ring and highlight
// is the original integer geometry, so her face and outfit are unchanged.

import Foundation

extension Library {
    static let fringe = [-8, -8, -8, -8, -8, -10, -10, -10, -11, -10, -10, -10, -10, -10, -10, -10, -9, -9, -7, -7, -7, -7, -7, -9, -8, -8, -8, -9, -9, -10, -10, -10, -10, -10, -11, -10, -10, -10, -10, -10, -8, -8, -8]
    enum Reaction { case standard, hearts, stars, dizzy, wink, happy, wide, squeeze }

    // Choose the accent from the actual scene before a pose borrows another mood.
    func ReactionAt(_ scene: Mood) -> Reaction {
        let k = t % 32
        if scene == .incoming { return astraReaction() }
        if scene == .thinking && variant == 3 && (0..<17).contains(t % 24) { return .wide }
        if scene == .researching && variant == 3 && (0..<15).contains(t % 24) { return .squeeze }
        if scene == .thinking && variant == 4 && (16..<23).contains(t % 48) { return .squeeze }
        if scene == .thinking && variant == 4 && (27..<37).contains(t % 48) { return .stars }
        if scene == .thinking && variant == 5 && (18..<27).contains(t % 48) { return .wide }
        if scene == .thinking && variant == 5 && (27..<38).contains(t % 48) { return .happy }
        if scene == .thinking && variant == 2 && (29..<36).contains(t % 48) { return .wide }
        if scene == .researching && variant == 4 && (12..<20).contains(t % 48) { return .wide }
        if scene == .writing && variant == 1 && (32..<39).contains(t % 48) { return .squeeze }
        if scene == .reading && variant == 2 && (30..<39).contains(t % 48) { return .stars }
        if scene == .pet && variant == 2 && (26..<35).contains(t % 48) { return .hearts }
        if scene == .tea && variant == 1 && (14..<21).contains(t % 48) { return .happy }
        if scene == .composing && variant == 2 && (17..<23).contains(t % 48) { return .squeeze }
        if (scene == .error) {
            if (variant == 0 && k >= 15 && k < 26) { return .wink }
            if (variant == 1 && k >= 7 && k < 23) { return .dizzy }
        }
        if (scene == .hello && variant == 1 && t % 24 >= 8 && t % 24 < 17) { return .wink }
        if (scene == .pet && variant == 0 && k >= 8 && k < 19) { return .hearts }
        if (scene == .tea && variant == 2 && k >= 2 && k < 10) { return .hearts }
        if (scene == .complete && k >= 5 && k < 15) {
            if (variant == 1) { return .stars }
            if (variant == 2) { return .hearts }
        }
        if (scene == .thinking && variant == 1 && t % 24 >= 9 && t % 24 < 18) { return .stars }
        if scene == .downloading && variant == 0 && (32..<43).contains(t % 48) { return .hearts }
        if (scene == .downloading && variant == 2 && t % 48 >= 32 && t % 48 < 40) { return .stars }
        if (scene == .delegating && t >= 19 && t < 25) { return .stars }
        if (scene == .idle && variant == 7) {
            if (t % 48 >= 39) { return .happy }
            if (t % 48 >= 23 && t % 48 < 29) { return .stars }
        }
        if scene == .idle && variant == 8 && t % 48 >= 42 { return .hearts }
        if scene == .idle && variant == 9 && t % 48 >= 40 { return .wink }
        if scene == .traveling && t % 48 >= 28 && t % 48 < 38 { return .happy }
        if scene == .delegating && t >= 58 && (t - 22) % 36 >= 29 { return .wink }
        return .standard
    }

    func HeartEye(_ x: Int, _ y: Int, _ s: Int) {
        // Two rounded lobes, a cherry-red edge and a soft pink tip.
        for i in 0 ... 5 {
            R(x - 5 + i, y + i, 11 - 2 * i, 1, 0x842944)
        }
        E(x - 3, y - 1, 3, 3, 0x842944)
        E(x + 3, y - 1, 3, 3, 0x842944)
        E(x - 3, y - 1, 2, 2, 0xf43367)
        E(x + 3, y - 1, 2, 2, 0xf43367)
        R(x - 3, y - 1, 7, 3, 0xf43367)
        R(x - 4, y + 1, 9, 1, 0xff597a)
        R(x - 2, y + 2, 5, 1, 0xff8292)
        R(x - 1, y + 3, 3, 1, 0xffa495)
        P(x, y + 4, 0xffcfa6)
        R(x - 4, y - 2, 2, 2, white)
        P(x + 3, y - 2, 0xffced3)
        if (t % 8 < 5) {
            Star(x + 7 * s, y - 4, t % 8 < 2 ? 1 : 2, gold)
        }
    }

    func SwirlEye(_ x: Int, _ y: Int, _ s: Int) {
        // Two counter-rotating coils. Leave skin showing between turns.
        for i in 0 ... 60 {
            let angle = Double(i) * Double.pi / 20 + Double(t % 16) * Double.pi / 8
            let radius = 0.5 + Double(i) * 0.094
            let a = csRound(radius * cos(angle))
            let b = csRound(radius * sin(angle))
            if (i < 26) {
                P(x + a * s, y + b, ink)
            } else {
                R(x + a * s, y + b, 2, 2, ink)
            }
        }
        if (s > 0) {
            let drop = y + 2 + t % 8 / 2
            D(x + 9, drop - 1, 2, 4, 0x4492b0)
            E(x + 9, drop, 2, 2, 0x7cdef1)
            P(x + 8, drop, white)
        }
    }

    // The regular eye, lash and blink shapes come from v1.3.0.
    func Eye(_ x: Int, _ y: Int, _ s: Int, _ m: Mood, _ gaze: Int, _ blink: Bool, _ reaction: Reaction) {
        if (reaction == .hearts) {
            HeartEye(x, y, s)
            return
        }
        if (reaction == .dizzy) {
            SwirlEye(x, y, s)
            return
        }
        if reaction == .wink && s < 0 {
            L(x - 5, y - 3, x + 3, y, ink, 2)
            L(x + 3, y, x - 5, y + 3, ink, 2)
            return
        }
        if (reaction == .standard || reaction == .happy) {
            if (m == .error) {
                L(x + 4 * s, y - 4, x - 3 * s, y, ink, 2)
                L(x - 3 * s, y, x + 4 * s, y + 4, ink, 2)
                R(x + s * 5, y + 4, 2, 4, 0x61bcd1)
                P(x + s * 5, y + 5, white)
                return
            }

            if (m == .complete || m == .hello || m == .pet) {
                L(x - 4, y + 1, x - 1, y - 2, ink, 2)
                L(x, y - 2, x + 4, y + 1, ink, 2)
                P(x + 6 * s, y, ink)
                return
            }

            if (blink || m == .resting) {
                L(x - 4, y + 1, x - 1, y + 2, ink)
                L(x, y + 2, x + 4, y + 1, ink)
                R(x - 3, y + 1, 7, 1, ink)
                L(x + 3 * s, y + 1, x + 6 * s, y, ink)
                return
            }

        }

        let v = m == .reading || m == .writing ? 2 : m == .thinking ? -1 : 0
        E(x, y + 1, 5, 6, white)
        E(x + gaze, y + v, 4, 6, ink)
        E(x + gaze, y + 1 + v, 3, 5, 0x813c49)
        E(x + gaze, y + 3 + v, 3, 3, 0xda7145)
        E(x + gaze, y + 4 + v, 2, 1, gold)
        E(x + gaze, y + v, 2, 3, 0x41223c)
        R(x - 4, y - 5 + max(0, v), 9, 2, ink)
        R(x - 3, y - 6 + max(0, v), 7, 1, ink)
        L(x + 3 * s, y - 4 + max(0, v), x + 6 * s, y - 4 + max(0, v), shade, 2)
        L(x + 4 * s, y - 4 + max(0, v), x + 7 * s, y - 6 + max(0, v), shade)
        if (reaction == .stars) {
            // A single four-point glint replaces both ordinary reflections.
            let r = t % 6 < 3 ? 3 : 2
            let a = x + gaze
            let b = y + v
            D(a, b, 2, 2, 0xffc64f)
            R(a - r, b, r * 2 + 1, 1, 0xffed84)
            R(a, b - r - 1, 1, r * 2 + 3, 0xffed84)
            D(a, b, 1, 1, white)
            P(a + 2, b + 3, white)
            return
        }
        R(x - 2 + gaze, y - 3 + v, 3, 3, white)
        P(x - 1 + gaze, y + v, light)
        R(x + 2 + gaze, y + 2 + v, 2, 2, white)
    }

    func Bow(_ x: Int, _ y: Int, _ s: Int) {
        F(ribbonShade, [x, y, x + 7 * s, y - 6, x + 10 * s, y - 5, x + 9 * s, y + 3, x + 5 * s, y + 4, x + 9 * s, y + 11, x + 4 * s, y + 10, x, y + 13, x, y + 3])
        F(ribbon, [x, y, x + 7 * s, y - 5, x + 9 * s, y - 4, x + 8 * s, y + 2, x, y + 2, x + 7 * s, y + 9, x + 4 * s, y + 8, x + s, y + 11])
        L(x + 3 * s, y + 5, x + 5 * s, y + 7, ribbonLight)
        L(x + 2 * s, y - 1, x + 7 * s, y - 4, ribbonLight)
        L(x + 2 * s, y, x + 6 * s, y, ribbonShade)
    }

    /// y is the eye line.
    func Head(_ x: Int, _ y: Int, _ m: Mood, _ blink: Bool, _ gaze: Int, _ reaction: Reaction) {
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
            if (reaction == .wide) {
                O(x+s*11,y,5,6,white,navy)
            } else if (reaction == .squeeze) {
                L(x+s*16,y-3,x+s*8,y,ink,2)
                L(x+s*16,y+3,x+s*8,y,ink,2)
            } else { Eye(x + s * 11, y, s, m, gaze, blink, reaction) }
        }

        if (reaction == .dizzy) {
            O(x, y + 11, 2, 2, rose, 0x963c4b)
        } else if (m == .approval || m == .downloading && reaction != .stars || m == .resting || m == .idle && variant == 4 && t % 24 < 9) {
            O(x, y + 10, 2, 2, rose, 0x963c4b)
        } else if m == .error && reaction == .standard {
            L(x - 3, y + 12, x, y + 10, 0x60283e)
            L(x, y + 10, x + 3, y + 12, 0x60283e)
        } else if (reaction == .hearts || reaction == .stars || m == .hello || m == .complete || m == .composing && t % 10 < 5) {
            O(x, y + 10, 3, 3, 0xf58291, 0x963c4b)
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
        let steps = max(8, abs(x - Int(ax)) + abs(y - Int(ay)))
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
