// Scenes.swift
// Port of src/Actions.cs Draw/Animate and src/Encore.cs Encore (the 50-scene
// pose dispatcher). Composition order — body, desk restore, radio, head, props —
// is preserved exactly so layering matches the Windows build.

import Foundation

extension Library {
    static let titles: [[String?]] = [
        ["Shelf watch", "Paper crane", "Butterfly"],
        ["Page turn", "Ancient scroll", "Starlight grimoire"],
        ["Magnifying glass", "World atlas", "Stargazer"],
        ["Star chart", "A bright idea", "Magic abacus"],
        ["Library Overload", "Tea Transfer", "Starfall Hatchling"],
        ["Quill", "Typewriter", "Wax seal"],
        ["Piano", "Mixing desk", "Conductor"],
        ["Sealed letter", "Hourglass", "Library hotline"],
        ["Confetti", "Gold medal", "Bouquet"],
        ["Ink spill", "Paper avalanche", "Tangled yarn"],
        ["Desk nap", "Star pillow", "Digital dreams"],
        ["Tea", "Cookie break", "Strawberry cake"],
        ["Cat pats", "Ribbon chase", "Fish treat"],
        ["Wave", "Flying kiss", "Welcome bow"],
        ["Sunset easel", "Pixel sprout", "Crystal lathe"],
        ["Deep reflection", "Skill sparks", nil],
        ["Chasing the cursor"], ["Moonlight keys"], ["Counting stars"], ["Sealed with a star"],
    ]

    static let moodLabels = [
        "On the shelf", "Reading", "Researching", "Thinking", "Downloading", "Writing",
        "Composing", "Awaiting approval", "Turn complete", "Oops!", "Resting", "Tea break",
        "Cat pats", "Hello!", "Art studio", "Learning and reflection", "Pointing", "Typing", "Processing", "Permission",
    ]

    static func poseCount(_ m: Mood) -> Int {
        return m.computer ? 1 : m == .idle ? 7 : m == .study ? 2 : 3
    }

    static func poseTitle(_ m: Int, _ v: Int) -> String {
        if v < 3 { return titles[m][v] ?? "" }
        return v == 3 ? "Windowsill garden" : v == 4 ? "Bubble wand" : v == 5 ? "Memory index" : "Calico scarf"
    }

    func SleepingLocks(_ x: Int) {
        // Lay the ends over the outer sleeve seams after the nap props.
        for s in stride(from: -1, through: 1, by: 2) {
            let root = x + s * 27
            let bend = x + s * 30
            let tip = x + s * 40
            F(shade, [root - 3 * s, 101, root + 4 * s, 96, bend + 3 * s, 108, tip, 112, tip - 5 * s, 116, bend, 116, root - 3 * s, 110])
            F(hair, [root - 2 * s, 101, root + 2 * s, 97, bend + 2 * s, 109, tip - s, 112, bend, 114, root - 2 * s, 109])
            L(root, 100, root + s, 108, plum, 2)
            L(root + s, 108, bend + 2 * s, 112, plum, 2)
            L(bend + 2 * s, 112, tip - 3 * s, 112, lilac)
            P(root + s, 106, lilac)
        }
    }

    func Draw(_ m: Mood, _ frame: Int, _ ambient: Int) {
        Animate(m, frame, ambient)
        if m == .resting { SleepingLocks(variant == 0 ? 79 : 84) }
        tint()
    }

    func CatDJ(_ a: Int, _ x: Int, _ y: Int) {
        for s in stride(from: -1, through: 1, by: 2) {
            L(x, y - 14, x + 9 * s, y - 12, ink, 3)
            L(x + 9 * s, y - 12, x + 13 * s, y - 4, ink, 3)
            L(x, y - 13, x + 9 * s, y - 11, gold)
            L(x + 9 * s, y - 11, x + 13 * s, y - 3, gold)
            O(x + 13 * s, y, 4, 6, pine)
            R(x + 13 * s - 1, y - 3, 3, 6, mint)
        }

        let nx = x + 18 + Wave(12, 2)
        let ny = 83 - a % 10
        E(nx, ny, 2, 1, light)
        R(nx + 1, ny - 5, 1, 6, light)
        R(nx + 1, ny - 5, 4, 2, gold)
    }

    func Animate(_ m: Mood, _ frame: Int, _ ambient: Int) {
        handsDrawn = 0
        t = frame
        // A frame can never be drawn without the room plate it restores from.
        if room.count != Library.W * Library.H {
            Room()
            room = px
        }
        px = room
        let f = ambient % 36
        SkyScene(ambient)
        if !lampOn { skylight = px }
        Star(22, 14, f % 18 < 6 ? 2 : 1, gold)
        Star(154, 14, f % 16 > 9 ? 3 : 1, gold)
        if !lampOn {
            shadeLamp()
        } else if f % 14 < 7 {
            R(29, 86, 8, 1, light)
        }

        let rest = m == .resting, done = m == .complete, err = m == .error
        let pet = m == .pet, tea = m == .tea
        let b = Wave(rest ? 18 : 24, 1), u = Wave(12, 2)
        var x = 88 + (err ? Wave(4, 2) : pet ? 7 : m == .thinking ? -4 : m == .researching ? Wave(24, 3)
                       : rest ? -4 : m == .composing ? Wave(14, 3) : 0)
        var y = 76 + b + (rest ? 17 : done ? -max(0, Wave(14, 7)) : m == .reading ? 3
                          : m == .writing ? 2 : err ? 3 : m == .composing ? Wave(7, 2) : 0)
        if m == .hello && variant == 2 { y += max(0, Wave(20, 10)) }
        var gaze = pet ? 1 : m == .reading ? (t % 16 / 6) - 1 : m == .thinking ? -1
            : (m == .researching || m == .approval) ? 1 : (m == .idle && t % 40 > 29) ? -1 : 0
        if m == .thinking {
            gaze = variant == 2 ? Wave(24, 1) : 1
            y += Wave(28, 2)
            x += Wave(32, 2)
        }

        if m == .idle && variant >= 2 { gaze = 1 }
        if m == .idle && variant == 6 { gaze = t % 48 >= 36 ? 1 : 0; if t % 48 >= 36 { x += 1 } }
        if m == .art {
            gaze = variant == 2 ? Wave(32, 1) : 1
            x -= variant == 2 ? 0 : 6
            y += Wave(16, 1)
        }
        if m == .study || (m == .idle && variant == 5) {
            y += variant == 0 ? 2 + max(0, Wave(48, 2)) : 1
            gaze = variant == 0 ? 0 : variant == 1 ? Wave(32, 1) : 1
        }
        if rest && variant == 0 {
            x -= 5
            y += 2 - max(0, Wave(22, 3))
        }

        var expression = m
        if m == .downloading { DownloadPose(&x, &y, &gaze, &expression) }
        Body(x, 90 + (done ? y - 76 : 0))
        let row = Library.W * (109 + Library.Y)
        if row < px.count {
            px.replaceSubrange(row..<px.count, with: room[row..<px.count])
        }
        RadioCabinet(ambient)
        if m.computer { gaze = 1 }
        Head(x, y, expression, ambient % 31 < 2 || ambient % 83 == 10, gaze)
        if !rest {
            Bow(x, y + 24, 1)
            Bow(x, y + 24, -1)
            D(x, y + 24, 4, 5, ink)
            D(x, y + 24, 3, 4, gold)
            D(x, y + 24, 2, 2, jewel)
        }

        Cat(pet, rest, playing && !pet && !rest && ((ambient / 80) % 3 == 1 || m == .composing), ambient, m.computer)
        if !tea { Cup(rest ? 29 : 47, 114) }
        if m == .composing { Headphones(x, y) }
        if m == .reading || m == .writing || (m == .researching && variant != 2)
            || (m == .composing && variant == 2) || (m == .thinking && variant == 2)
            || (m == .approval && variant == 0) {
            Glasses(x, y)
        }
        if m.computer { Computer(m); return }
        if m == .art {
            Studio(x, y)
            return
        }
        if m == .study || (m == .idle && variant == 5) {
            Study(x, y)
            return
        }
        if m == .downloading {
            Download(x, y)
            return
        }
        if variant > 0 && Encore(m, x, y, b, u) { return }

        if m == .reading {
            Sleeve(65, 104, 63, 108)
            Sleeve(111, 104, 113, 108)
            Book(88, 111 + b, true)
        } else if m == .writing {
            Sheet(86, 114, false)
            Hand(68, 110, 63, 106)
            let dx = 76 + t % 6 * 4
            Hand(dx + 7, 103 + t % 24 / 6 * 2, 111, 108)
            Feather(dx, 108 + t % 24 / 6 * 2)
            O(119, 113, 6, 5, pine)
            B(115, 106, 9, 4, ink)
            R(116, 107, 7, 1, mint)
            D(119, 113, 2, 2, gold)
        } else if m == .researching {
            Sheet(86, 113, false)
            Hand(67, 110, 63, 106)
            let ax = x + 11 + Wave(24, 3), ay = y + Wave(12, 2)
            Hand(ax + 13, ay + 17, 113, 106)
            Lens(ax, ay)
        } else if m == .composing {
            Keyboard()
            Hand(73 + Wave(11, 6), 104 + Wave(6, 3), 64, 105)
            Hand(101 + Wave(14, 6), 104 + Wave(8, 3), 112, 105)
            for i in 0..<3 {
                let j = (t + i * 8) % 24
                Note((i == 1 ? 44 : 123) + i * 3 + Wave(16, 3), 81 - j * 2,
                     i == 0 ? pink : i == 1 ? gold : mint)
            }
        } else if m == .thinking {
            Hand(x + 4, y + 16 + u / 2, 107, 106)
            Sleeve(73, 110, 63, 106)
            StarChart()
            Tome(78, 116, 25, 6, red)
        } else if m == .approval {
            Sleeve(75, 105, 62, 106)
            Sleeve(101, 105, 114, 106)
            B(73, 95 + b, 30, 20, tan)
            B(75, 96 + b, 26, 17, paper, honey)
            L(75, 97 + b, 88, 106 + b, oak)
            L(100, 97 + b, 88, 106 + b, oak)
            O(88, 106 + b, 4, 4, red)
            D(88, 106 + b, 2, 2, gold)
            Paw(74, 108 + b)
            Paw(102, 108 + b)
            Bubble(132, 54 + u, m)
        } else if done {
            Hand(55 + u, y + 5, 64, 100)
            Hand(121 - u, y + 5, 112, 100)
            Tome(75, 116, 27, 6, leaf)
            for i in 0..<16 {
                let j = (t * 2 + i * 23) % 60
                let xx = 34 + (i * 47) % 109
                if i % 4 == 0 {
                    Star(xx, 29 + j, 3, light)
                } else {
                    R(xx, 19 + j, 2, 3, i % 3 == 0 ? mint : i % 3 == 1 ? pink : gold)
                }
            }

            Heart(88, 32 + u, pink)
            if playingRibbon {
                let cy = 44 + Wave(14, 2)
                Bow(132, cy, 1)
                Bow(132, cy, -1)
                O(132, cy, 7, 6, 0xFFD6D7)
                R(129, cy - 1, 1, 2, ink)
                R(135, cy - 1, 1, 2, ink)
                R(128, cy + 1, 2, 1, pink)
                R(135, cy + 1, 2, 1, pink)
                P(132, cy + 2, red)
                Heart(142, cy - 10, pink)
            }
        } else if err {
            Hand(x - 24, y + 10 + u, 62, 106)
            Hand(x + 24, y + 10 - u, 114, 106)
            Bubble(134, 52 - u, m)
            Sheet(87, 114, false)
            E(96, 111, 9, 3, ink)
            E(88, 113, 4, 2, ink)
            O(107, 111, 5, 5, pine)
            B(101, 108, 5, 7, ink)
        } else if rest {
            // Her cheek sinks onto a half-read book. A sleepy bubble pops into a heart.
            Tome(59, 118, 44, 6, red)
            Tome(60, 112, 41, 6, pine)
            R(68, 111, 3, 10, pink)
            Hand(72, 111, 60, 109)
            Hand(89, 112, 108, 110)
            let age = t % 22, r = 2 + age / 3
            let bx = x + 4 + r, by = y + 11 - r / 2
            if age < 17 {
                O(bx, by, r, r, 0xB4E0EE, 0x6489AD)
                E(bx - 2, by - 2, 1, 1, white)
                P(bx + 2, by + 1, white)
            } else {
                Heart(x + 14, by - (age - 17) * 3, pink)
                Star(x + 5, by - 4, 1, white)
                Star(x + 23, by, 2, light)
            }
        } else if tea {
            let yy = 98 + max(0, Wave(24, 9))
            Hand(77, yy - 3, 64, 108)
            Hand(98, yy - 3, 111, 108)
            Cup(87, yy)
        } else if pet {
            Hand(74, 110, 66, 106)
            Hand(146 + Wave(10, 4), 86 + Wave(5, 1), 115, 103)
        } else if m == .hello {
            Hand(70, 110, 63, 106)
            Hand(119 + Wave(6, 5), 81 + u, 111, 105)
            Heart(131, 58 - t % 12, pink)
            Heart(49, 69 - t % 12, pink)
        } else {
            Hand(74, 109 + b, 64, 106)
            Hand(102, 109 + b, 111, 106)
            Tome(77, 116, 23, 6, red)
            R(94, 112, 2, 6, pink)
        }
    }

    @discardableResult
    func Encore(_ m: Mood, _ x: Int, _ y: Int, _ b: Int, _ u: Int) -> Bool {
        let alt = variant == 2
        let v = Wave(16, 5), w = Wave(10, 3), k = t % 24
        switch m {
        case .reading:
            if !alt {
                Sleeve(65, 105, 62, 107)
                Sleeve(111, 105, 114, 107)
                let d = 21 + u
                B(88 - d, 96, 2 * d, 20, tan)
                R(89 - d, 97, 2 * d - 2, 17, paper)
                for i in 0..<4 {
                    R(74, 98 + (3 * i + t / 3) % 14, 17 + (i * 11) % 12, 1, oak)
                }
                D(98, 106, 4, 5, red)
                D(98, 106, 2, 3, gold)
                for s in stride(from: -1, through: 1, by: 2) {
                    let a = 88 + s * d
                    B(a - 3, 92, 7, 27, honey)
                    R(a - 2, 94, 3, 23, light)
                    R(a - 2, 96, 5, 2, red)
                    Paw(a, 108)
                }
            } else {
                Sleeve(65, 110, 62, 106)
                Sleeve(111, 110, 114, 106)
                Book(88, 111 + b, true)
                Flare(62, 94, light)
                Flare(112, 85, mint)
                D(88, 101 + u, 7, 8, ink)
                D(88, 101 + u, 6, 7, pine)
                Star(88, 101 + u, 4, gold)
            }

        case .researching:
            if !alt {
                Hand(66, 109, 63, 105)
                Sleeve(103 + u, 96, 110, 105)
                B(73, 113, 23, 5, wood)
                O(84, 111, 9, 3, gold)
                R(82, 102, 5, 10, oak)
                O(84, 99, 15, 15, honey)
                O(84, 99, 13, 13, 0x419AB8)
                E(84, 99, 11, 11, 0x60CCDB)
                for i in 0..<5 {
                    let a = (i * 9 + t) % 25 - 12, c = (i * 7) % 14 - 7
                    if a * a + c * c < 80 {
                        E(84 + a, 99 + c, 4, 2, leaf)
                        E(85 + a, 100 + c, 2, 3, 0x86BF67)
                    }
                }

                L(70, 109, 98, 89, gold, 2)
                Paw(99 + u, 96)
            } else {
                let ey = y - 9 + u
                Hand(66, 108, 63, 106)
                Hand(116, ey + 15, 110, 105)
                for i in 0..<3 {
                    let a = x + 10 + 12 * i, c = y - 4 * i
                    L(a - 4, c - 5, a + 11, c - 10 + u, ink, 12)
                    L(a - 3, c - 4, a + 12, c - 9 + u, i % 2 == 0 ? oak : pine, 10)
                    L(a - 2, c - 3, a + 13, c - 8 + u, gold, 2)
                }

                O(x + 50, ey - 3, 7, 10, gold)
                O(x + 51, ey - 3, 5, 8, pine)
                E(x + 52, ey - 5, 3, 4, leaf)
                Star(x + 53, ey - 6, 2, white)
                Flare(128, 54, gold)
                Tome(72, 116, 28, 6, leaf)
            }

        case .thinking:
            if !alt {
                Hand(74, 109, 63, 106)
                Hand(113, 91 + u, 111, 106)
                let a = 132, c = 57 + w
                O(a, c, 10, 10, 0xFFB541)
                E(a, c - 1, 8, 7, t % 24 < 9 ? 0xF3C893 : 0xFFF9B4)
                E(a - 4, c - 4, 2, 2, white)
                if t % 24 >= 9 { Star(a, c - 2, 3, white) }
                L(a - 3, c, a, c + 5, honey)
                L(a + 3, c, a, c + 5, honey)
                B(a - 4, c + 7, 9, 6, plum)
                R(a - 3, c + 9, 7, 1, white)
                if t % 24 >= 9 {
                    for i in -2...2 {
                        let theta = Double(i) * 0.8
                        L(a + Int(13 * sin(theta)), c - Int(13 * cos(theta)),
                          a + Int(17 * sin(theta)), c - Int(17 * cos(theta)), gold, 2)
                    }
                }
            } else {
                Hand(67, 109, 63, 106)
                Sums()
                B(68, 93, 40, 24, wood)
                B(71, 95, 34, 19, dk)
                for i in 0..<3 {
                    let c = 99 + i * 6
                    R(71, c, 34, 1, honey)
                    for j in 0..<4 {
                        O(74 + j * 5 + ((t / 3 + i * 7) % 8 > j + 3 ? 0 : 11), c, 2, 2,
                          i == 1 ? mint : gold, oak)
                    }
                }
                Hand(95 + v, 98 + (t / 4 % 3) * 6, 113, 107)
            }

        case .writing:
            if !alt {
                Typewriter()
            } else {
                Sheet(86, 113, false)
                Hand(69, 110, 63, 107)
                let press = 96 + abs(v) * 2
                Hand(100, press - 7, 113, 105)
                B(92, press - 11, 7, 13, wood)
                O(95, press - 12, 5, 4, red)
                B(87, press, 17, 6, honey)
                R(88, press + 4, 15, 1, red)
                if abs(v) < 4 {
                    E(95, 111, 5, 3, red)
                    D(95, 111, 2, 2, gold)
                    Star(108, 93 - w, 2, light)
                }
            }

        case .composing:
            if !alt {
                B(59, 101, 59, 18, plum)
                R(61, 103, 55, 14, shade)
                for i in 0..<7 {
                    let h = 2 + (t * 3 + 5 * i) % 11
                    R(78 + i * 3, 116 - h, 2, h, i % 2 == 0 ? mint : pink)
                }
                for s in stride(from: -1, through: 1, by: 2) {
                    let a = 88 + s * 20
                    O(a, 110, 8, 7, plum, lilac)
                    E(a, 110, 4, 4, s < 0 ? leaf : red)
                    P(a + u, 108, white)
                    Hand(a + v, 103 + s * u, 88 + s * 25, 105)
                }
            } else {
                Sheet(88, 114, true)
                Hand(65, 90 + w, 64, 106)
                Hand(110 + v, 92 - w, 111, 106)
                L(110 + v, 92 - w, 126 + 2 * v, 65 - 2 * w, dk, 3)
                L(111 + v, 92 - w, 127 + 2 * v, 65 - 2 * w, paper)
                Star(127 + 2 * v, 65 - 2 * w, 3, light)
            }

            Note(43 + u, 63 - w, pink)
            Note(128 + v, 46 + w, mint)

        case .approval:
            if !alt {
                Hand(73, 107, 63, 106)
                Hand(104, 107, 112, 106)
                F(ink, [78, 92, 98, 92, 79, 114, 97, 114])
                F(light, [80, 93, 96, 93, 80, 113, 96, 113])
                for j in 0..<7 {
                    if j > k / 4 { R(81 + j, 94 + j, 15 - 2 * j, 1, honey) }
                    if j < k / 4 { R(81 + j, 112 - j, 15 - 2 * j, 1, honey) }
                }
                R(88, 100, 1, 13, honey)
                B(76, 90, 25, 5, wood)
                B(76, 113, 25, 5, wood)
            } else {
                Telephone(x, y)
            }
            Bubble(133, 53 + u, m)

        case .complete:
            if !alt {
                Hand(72, 103, 63, 106)
                Hand(104, 103, 113, 106)
                Medal(88, 104 + u)
                Flare(60, 80, gold)
                Flare(113, 78, light)
            } else {
                Bouquet(u)
                Heart(50, 56 + v, pink)
                Heart(129, 53 - v, pink)
            }

        case .error:
            Hand(62, 91 + w, 63, 106)
            Hand(114, 91 - w, 111, 106)
            if !alt {
                FallingPages()
                Sheet(85, 113, false)
                Tome(95, 115, 24, 5, red)
            } else {
                for i in 0..<6 {
                    L(63, 94 + w + i * 2, 115, 104 - w - i * 2, i % 2 == 0 ? pink : red)
                }
                O(92 + v, 108, 9, 9, red)
                for i in stride(from: -4, through: 4, by: 3) {
                    L(86 + v, 108 + i, 96 + v, 105 + i, pink)
                }
                L(115, 99, 139, 109, red, 2)
            }
            Bubble(132, 55 + u, m)

        case .resting:
            Hand(77, 112, 64, 110)
            Hand(94, 112, 105, 110)
            if !alt {
                Constellation(x)
                O(86, 112, 26, 7, lilac)
                E(86, 110, 23, 5, 0xCAB2DF)
                for j in -1...1 { Star(86 + 15 * j, 110, 2, light) }
            } else {
                E(132, 55 + u, 15, 12, paper)
                E(118, 68 + u, 4, 3, paper)
                E(111, 74 + u, 1, 1, paper)
                DreamIcon(132, 54 + u)
                Heart(141, 40 + u, pink)
            }

            for j in 0..<2 {
                let p = (t + j * 9) % 18
                let a = 54 - p / 2, c = 83 - p
                R(a, c, 6, 2, paper)
                L(a + 5, c, a, c + 6, paper)
                R(a, c + 6, 6, 2, paper)
            }

        case .tea:
            Cup(46, 114)
            Hand(70, 109, 63, 106)
            Hand(100, 96 + v, 112, 107)
            if !alt {
                O(94, 92 + v, 8, 8, 0xEAB276, 0x753C27)
                E(94, 91 + v, 6, 5, 0xFFCF8A)
                for i in 0..<5 {
                    E(90 + i * 2, 90 + v + i % 2 * 5, 1, 1, 0x653326)
                }
            } else {
                Cake(82, 114)
                L(98, 97 + v, 88, 91 + v, paper, 2)
                E(88, 91 + v, 3, 2, 0xFB7992)
            }

        case .pet:
            Hand(72, 110, 64, 106)
            Hand(118, 89 + u, 110, 106)
            if !alt {
                L(118, 90 + u, 132 + v, 58 + w, gold, 2)
                L(132 + v, 58 + w, 139 + v, 76 + w, pink)
                Bow(139 + v, 74 + w, 1)
                Bow(139 + v, 74 + w, -1)
            } else {
                Fish(124 + u, 91 + b)
            }

        case .hello:
            if !alt {
                Hand(70, 107, 63, 106)
                Hand(92 + k, 90, 112, 105)
                Heart(98 + k, 83 - k, pink)
                Heart(106 + k, 90 - k / 2, red)
            } else {
                Hand(77, 107 + b, 63, 106)
                Hand(97, 107 + b, 113, 106)
                Star(52, 62 + u, 3, gold)
                Star(124, 62 - u, 3, gold)
            }

        case .idle:
            if variant == 3 {
                Garden()
                break
            }
            if variant == 4 {
                Bubbles(x, y)
                break
            }
            if variant == 6 {
                Scarf(x, y)
                break
            }
            Hand(72, 110, 63, 106)
            Hand(105, 103 + u, 112, 106)
            let px0 = 110 + v, py0 = 95 + w
            if alt {
                Butterfly()
            } else {
                F(0xA3DEE6, [px0 - 15, py0 - 3, px0 + 9, py0 + 6, px0 + 8, py0 - 9,
                             px0 + 15, py0 - 6, px0 + 8, py0 - 5, px0 + 3, py0 + 8])
                F(tan, [px0 - 5, py0, px0 - 10, py0 - 12 + v, px0 + 5, py0 + 5])
                F(paper, [px0 - 3, py0 + 6, px0 - 9, py0 - 7 + v, px0 + 4, py0 + 2])
            }

        default:
            break
        }

        return true
    }
}
