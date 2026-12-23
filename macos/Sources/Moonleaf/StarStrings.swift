extension Library {
    // A double tug, a little gasp and then a much smaller typing rhythm.
    func astraLift() -> Int {
        if astraResult != "" { return 0 }
        if t < 6 { return 0 }
        if t < 18 { return [3, 11, 20, 24, 21, 18, 20, 21, 16, 9, 4, 1][t - 6] }
        return 0
    }

    func astraReaction() -> Reaction {
        if astraResult == "done" { return t < 9 ? .hearts : .happy }
        if astraResult != "" { return .standard }
        if t >= 7 && t <= 14 { return .stars }
        return t >= 18 && (t - 18) % 40 >= 35 ? .wink : .standard
    }

    func astraStar(_ x: Int, _ y: Int) {
        // Wing tips beat faster than the star bobs.
        for s in [-1, 1] {
            let a = x + 12 * s, b = y - 4 + Wave(6, 3)
            for j in 0..<3 {
                let tip = a + (9 - j * 2) * s
                L(a, y + j, tip, b + 4 * j, ink, 4)
                L(a + 1, y + j + 1, tip + 1, b + 4 * j + 1, j == 2 ? 0xd6baff : silk, 2)
            }
        }
        for j in 0..<3 {
            let r = 16 - 2 * j, d = 8 - j
            F(j == 0 ? ink : j == 1 ? 0x9358d9 : 0xe4bbff, [
              x,y-r, x+d-2,y-5, x+r,y-3, x+d,y+4, x+r-5,y+r-2,
              x,y+d+1, x-r+5,y+r-2, x-d,y+4, x-r,y-3, x-d+2,y-5])
        }
        D(x, y - 6, 2, 4, white)
        for s in [-1, 1] {
            let a = x + 4 * s
            E(a + s, y + 4, 2, 1, pink)
            if t % 32 < 29 { O(a, y + 1, 1, 2, ink) } else { L(a - 1, y + 1, a + 1, y + 1, ink) }
            L(x, y + 4, x + s, y + 3, dk)
        }
    }

    func starStrings(_ x: Int) {
        let lift = astraLift()
        let working = astraResult == ""
        let fly = working ? max(0, 6 - t) : max(0, t - 9)
        let cy = 13 + Wave(18, 2) - min(21, fly * fly) - lift / 5
        let tilt = working && t >= 18 ? Wave(8, 3) : 0
        let reach = working ? min(6, t) : max(0, 6 - t)
        // Strings and key presses share a phase. The knots follow the paws.
        for s in [-1, 1] {
            let a = x + s * (16 + lift / 2 + Wave(16, 2))
            let b = 108 - lift + tilt * s
            Sleeve(a, b, x + s * 20, 104)
            let tip = x + s * 39, top = cy + 6 + tilt * s
            if fly >= 5 { continue }
            L(x, cy + 6, tip, top, ink, 3)
            L(x, cy + 7, tip, top + 1, gold)
            D(tip, top, 3, 4, ink)
            D(tip, top, 2, 3, light)
            if (reach > 0) {
                let end = top + (b - top) * reach / 6
                let bend = min(end, min(85, b - 10))
                L(tip, top, tip, bend, light)
                if end > bend { L(tip, bend, a, end, light) }
                Star(tip, top + (bend - top) * (t % 12) / 12, 2, gold)
            }
        }
        if fly < 5 { astraStar(x, cy) } else if fly <= 7 { Star(x, cy + 3, 8 - fly, light) }
        // A tiny violet keyboard. Each additional assignment adds a lit key.
        B(x - 26, 107, 53, 14, 0x8258bb)
        B(x - 25, 107, 51, 11, navy)
        for i in -5...5 {
            let a = x + 4 * i
            R(a - 1, 109, 3, 3, (t / 2) % 11 == i + 5 ? mint : 0xb9a2fa)
            R(a - 1, 113, 3, 2, silk)
        }
        let keys = min(9, max(1, astraCount))
        for i in 0..<keys {
            D(x + (2 * i - keys + 1) * 2, 118, 1, 1, light)
        }
        for s in [-1, 1] {
            let a = x + s * (16 + lift / 2 + Wave(16, 2))
            let b = 108 - lift + tilt * s
            Paw(a, b)
            if reach == 6 { Star(a - s * 4, b - 3, 2, gold) }
        }
        if astraResult == "done" { Heart(x + 33, 82 - t * 2, pink) }
        if astraResult == "failed" { D(x + 26, 58 + t % 8, 2, 4, 0x6fe7ff) }
        if astraResult == "cancelled" { Star(x + 32, 77 - t, 2, mint) }
    }
}
