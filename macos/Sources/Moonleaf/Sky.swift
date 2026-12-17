// Sky.swift
// Port of src/Sky.cs — the window: time of day, seasons, weather layers.
// The sky is drawn only inside the glass pixels, preserved from the room plate.

import Foundation

extension Library {
    static let seasonal = 0, clear = 1, drizzle = 2, snow = 3, rain = 4, breeze = 5,
               wind = 6, overcast = 7, twinkle = 8, cloudy = 9

    static let skyTitles = [
        "Seasonal", "Clear", "Light rain", "Snow", "Moderate rain",
        "Light wind", "Moderate wind", "Overcast", "Twinkling snow", "Cloudy",
    ]
    static let lightTitles = ["Local clock", "Dawn", "Day", "Sunset", "Night"]

    static func loadWeather(_ saved: Int, _ legacy: Bool) -> Int {
        if legacy && saved >= 4 && saved <= 6 { return seasonal }
        if legacy && saved == 2 { return rain }
        return saved >= 0 && saved < cloudy ? saved : seasonal
    }

    static func lightAt(_ time: Date) -> Int {
        let c = Calendar.current.dateComponents([.hour, .minute], from: time)
        let mins = (c.hour ?? 0) * 60 + (c.minute ?? 0)
        return mins < 330 || mins >= 1170 ? 4 : mins < 480 ? 1 : mins < 1020 ? 2 : 3
    }

    static let fronts = [clear, cloudy, drizzle, clear, breeze, overcast, rain, cloudy, clear, wind, breeze, clear]

    func forecast(_ local: Date) -> Int {
        if weatherMode != Library.seasonal { return weatherMode }
        let cal = Calendar.current
        let mins = Int(local.timeIntervalSince1970 / 60)
        let slot = mins / 20
        let month = cal.component(.month, from: local)
        let doy = cal.ordinality(of: .day, in: .year, for: local) ?? 1
        if month % 12 >= 3 { return Library.fronts[((slot + doy) % Library.fronts.count + Library.fronts.count) % Library.fronts.count] }
        let night = (timeMode == 0 ? Library.lightAt(local) : timeMode) == 4
        let phase = ((slot % 6) + 6) % 6
        return phase == 1 || phase == 5 ? Library.cloudy : phase == 3 ? Library.overcast : night ? Library.twinkle : Library.snow
    }

    func SkyScene(_ a: Int) {
        let local = previewClock ?? Date()
        daylight = timeMode == 0 ? Library.lightAt(local) : timeMode
        weather = forecast(local)
        let month = Calendar.current.component(.month, from: local)
        let season = weatherMode == Library.seasonal ? (month % 12) / 3 : -1
        let snowy = season == 0 || weather == Library.snow || weather == Library.twinkle
        let wet = weather == Library.drizzle || weather == Library.rain
        let windy = weather == Library.wind || weather == Library.breeze
        let night = daylight == 4
        let heavy = weather == Library.overcast || weather == Library.rain
        let cloud = wet || weather == Library.snow || weather == Library.twinkle || weather == Library.cloudy || heavy
        var hi = night ? navy : daylight == 1 ? 0x9B76BF : daylight == 2 ? 0x3A92D6 : 0xB1538B
        var md = night ? 0x494487 : daylight == 1 ? 0xF697AC : daylight == 2 ? 0x66C7E9 : 0xF87B69
        let lo = night ? sky : daylight == 1 ? 0xFFCF95 : daylight == 2 ? 0xB2EEE3 : 0xFFB459
        if cloud && !night {
            hi = daylight == 2 ? 0x456BA0 : 0x725894
            md = daylight == 2 ? 0x7FAAC8 : 0xB981A1
        }

        R(20, -13, 138, 34, hi)
        R(20, 7, 138, 32, md)
        R(20, 27, 138, 82, lo)
        if heavy {
            R(20, -13, 138, 63, night ? 0x3E405F : 0x8594B3)
        } else if night {
            for i in 0..<87 {
                P(26 + (i * 71) % 125, -9 + (i * 19) % 59, i % 3 == 0 ? light : shine)
            }
            Star(72, 6, a % 31 < 7 ? 2 : 1, light)
            Star(125, 25, a % 32 >= 22 ? 3 : 1, white)
            E(94, 2, 8, 8, gold)
            E(94, 1, 7, 7, light)
            E(97, -1, 7, 7, hi)
            Star(104, 2, 2, white)
            if a % 136 < 28 {
                let j = a % 136
                L(124 - j * 2, 17 + j / 2, 138 - j * 2, 11 + j / 2, shine)
                Star(124 - j * 2, 17 + j / 2, 1, light)
            }
        } else {
            let sx = daylight == 1 ? 74 : daylight == 3 ? 102 : 88
            let sy = daylight == 2 ? 2 : 24
            E(sx, sy, 9, 9, gold)
            E(sx, sy, 7, 7, light)
            E(sx - 1, sy - 1, 5, 5, white)
            for s in stride(from: -1, through: 1, by: 2) {
                R(sx + s * 11 - 1, sy, 3, 1, light)
                P(sx + s * 8, sy - 8, light)
            }
        }

        let cloudCount = heavy ? 22 : cloud ? 10 : 4
        for i in 0..<cloudCount {
            let drift = windy ? a * (weather == Library.wind ? 2 : 1) : a / (2 + i % 3)
            let xx = 15 + ((drift + i * 43) % 154 + 154) % 154
            var yy = 3 + i * 11 % 35
            var c = night ? 0x736098 : cloud ? 0xBCBED6 : daylight == 2 ? white : 0xFFDAAC
            if heavy {
                yy = -7 + i * 13 % 44
                E(xx, yy, 25, 7, night ? 0x4A496B : 0x9EAAC2)
                E(xx - 4, yy - 3, 17, 6, night ? 0x56567C : 0xB5BFD2)
                R(xx - 15, yy + 4, 30, 1, night ? 0x68648C : 0xCAD1DE)
                continue
            }
            if night && !cloud { c = 0x514880 }
            E(xx, yy, 11, 1, c)
            E(xx - 3, yy - 2, 4, 3, c)
            E(xx + 3, yy - 1, 3, 2, c)
            R(xx - 10, yy + 1, 20, 1, night ? sky : cloud ? 0x989DBD : paper)
        }

        // Distant peaks and a village nestled among pines.
        let mountain = night ? 0x524477 : daylight == 2 ? 0x749BB6 : 0xBD7285
        let hill = night ? 0x372E5B : daylight == 2 ? 0x42818B : 0x805879
        for i in 0..<7 {
            let x = 24 + i * 22, y = 28 + (i * 7) % 14
            F(mountain, [x - 24, 54, x, y, x + 29, 54])
            if snowy {
                F(0xDCE4FA, [x - 7, y + 8, x, y, x + 11, y + 9, x + 3, y + 6, x + 1, y + 8, x - 2, y + 5])
            }
        }

        E(58, 64, 60, 20, hill)
        E(119, 64, 50, 23, hill)
        R(25, 58, 128, 48, hill)
        for i in 0..<13 {
            let x = 30 + i * 10, y = 43 + (i * 11) % 10
            R(x - 4, y, 10, 9, night ? plum : oak)
            F(ink, [x - 6, y, x + 1, y - 7, x + 7, y])
            F(snowy ? paper : red, [x - 4, y - 1, x + 1, y - 6, x + 5, y - 1])
            R(x - 1, y + 2, 2, 3, night ? gold : light)
            R(x + 3, y + 2, 1, 3, light)
        }

        for i in 0..<15 {
            let x = 28 + i * 9, y = 49 + i * 5 % 9
            for j in 0..<3 {
                let w = 3 + j, h = y + j * 4
                F(night ? navy : pine, [x - w, h + 7, x, h, x + w, h + 7])
                if snowy { L(x - w + 1, h + 6, x, h + 1, 0xD3E4EF) }
            }
        }

        if season > 0 { Decorations(season, night, a, wet || windy) }
        if weather == Library.snow || weather == Library.twinkle { Snowfall(a, weather == Library.twinkle) }
        if windy { Gusts(a, weather == Library.wind) }
        if wet {
            let drops = weather == Library.rain ? 74 : 36
            for i in 0..<drops {
                let x = 24 + ((i * 37 + 127 - a % 127) % 127 + 127) % 127
                let y = -11 + Int((Int64(i * 19) + Int64(weather == Library.rain ? 5 : 3) * Int64(a)) % 106)
                L(x, y, x - 1, y + (weather == Library.rain ? 4 : 2) + i % 2, night ? 0x9EB1E2 : 0xD4F5FF)
            }
        }

        if month == 12 { Sleigh(local) }
        // Restore every non-glass pixel. Actors and desk items are composited next.
        for index in 0..<room.count where room[index] != C(0x012345) {
            px[index] = room[index]
        }
    }

    func Snowfall(_ a: Int, _ sparkle: Bool) {
        for i in 0..<63 {
            let x = 26 + i * 53 % 126 + Int(4 * sin(Double(a) * 0.09 + Double(i) * 0.7))
            let y = -12 + Int((Int64(i * 31) + Int64(1 + i % 3) * Int64(a) / 2) % 96)
            let phase = (a + 7 * i) % 29
            let c = !sparkle || phase < 9 ? white : phase < 19 ? 0xE1C7FF : 0xC0D3E7
            if sparkle && phase < 3 {
                Star(x, y, phase == 1 ? 2 : 1, c)
            } else if i % 5 == 0 {
                R(x, y, 2, 2, c)
            } else {
                P(x, y, c)
            }
        }
    }

    func Gusts(_ a: Int, _ brisk: Bool) {
        let speed = brisk ? 5 : 2
        let drift = Int(8 * sin(Double(a) * 0.13))
        let count = brisk ? 15 : 7
        for i in 0..<count {
            let x = 12 + Int((Int64(i * 47) + Int64(a) * Int64(speed + i % 2) + 12 + Int64(drift)) % 165)
            let y = 5 + i * 29 % 70 + Int(6 * sin(Double(i) + Double(a) * 0.22))
            let c = i % 3 == 0 ? honey : i % 3 == 1 ? mint : 0xA1CE72
            if i % 3 == 0 {
                L(x - 12, y + 2, x - 7, y, paper)
                R(x - 7, y, 6, 1, paper)
            }
            let tilt = (a + i) % 10 < 5 ? 1 : -1
            E(x, y, 2, 1, c)
            L(x - 3, y + tilt, x + 2, y - tilt, leaf)
            P(x + 1, y - tilt, c)
        }
    }

    func Decorations(_ season: Int, _ night: Bool, _ a: Int, _ active: Bool) {
        if season == 2 && !night {
            let k = a % 137
            if active || k >= 68 { return }
            let x = 21 + k * 2
            let y = 25 + Int(6 * sin(Double(k) * 0.16) + 3 * cos(Double(k) * 0.35))
            let wing = k % 2 == 0 ? 3 : 1
            for s in stride(from: -1, through: 1, by: 2) {
                L(x, y, x - 4, y + s * wing, 0xD0FCFF, 2)
                L(x + 1, y, x + 3, y + s * wing, white)
            }
            R(x - 6, y, 9, 1, navy)
            R(x - 4, y, 4, 1, leaf)
            E(x + 3, y, 1, 1, pine)
            P(x + 3, y - 1, mint)
            return
        }

        if season == 3 && night {
            for i in 0..<5 {
                let x = 10 + (i * 61 + a / (3 + i)) % 174
                let y = 23 + i * 7 + Int(2 * sin(Double(a) * 0.08 + Double(i)))
                for j in -2...2 {
                    let half = 20 - 4 * abs(j)
                    for u in (x - half)...(x + half) {
                        let idx = (y + j + Library.Y) * Library.W + u + Library.X
                        if idx < 0 || idx >= px.count { continue }
                        let c = px[idx]
                        px[idx] = C(Int(((c & 0xFEFEFE) >> 1) + 0x565575))
                    }
                }
            }
            return
        }

        let count = active ? 10 : 21
        for i in 0..<count {
            let x = 26 + i * 53 % 126 + Int(5 * sin(Double(a) * 0.075 + Double(i) * 0.7))
            let y0 = -8 + Int((Int64(i * 29) + Int64(2 + i % 3) * Int64(a) / 4) % 91)
            if season == 1 {
                var y = y0
                E(x, y, 2, 1, night ? white : 0xFF94B5)
                L(x - 1, y, x + (y % 6 < 3 ? 1 : -1), y - 2, night ? 0xE1EEFF : 0xFFDBED)
                P(x - 1, y + 1, night ? 0xD7C7F7 : rose)
                y = y0
            } else if season == 2 {
                let phase = (a + i * 7) % 31
                if phase >= 20 { continue }
                let y = 43 + Int(17 * cos(Double(a) * 0.04 + Double(i)))
                if phase < 12 { E(x, y, 2, 2, 0x918F50) }
                D(x, y, 1, 1, light)
                P(x, y, white)
            } else {
                let y = y0
                D(x, y, 2, 3, i % 2 == 0 ? honey : red)
                R(x - 3, y - 1, 7, 2, i % 2 == 0 ? gold : 0xFF8749)
                L(x, y, x + 1, y + 3, oak)
            }
        }
    }
}
