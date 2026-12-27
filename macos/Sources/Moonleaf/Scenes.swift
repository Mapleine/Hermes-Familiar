// Scenes.swift
// Port of src/Actions.cs Draw/Animate and src/Encore.cs Encore (the 82-scene
// pose dispatcher). Composition order — body, desk restore, radio, head, props —
// is preserved exactly so layering matches the Windows build.

import Foundation

extension Library {
    static let titles: [[String?]] = [
        ["Shelf watch", "Paper crane", "Butterfly"],
        ["Page turn", "Ancient scroll", "Starlight grimoire"],
        ["Magnifying glass", "World atlas", "Stargazer"],
        ["Star chart", "A bright idea", "Magic abacus"],
        ["Bunny Express", "Tea Transfer", "Starfall Hatchling"],
        ["Quill", "Typewriter", "Wax seal"],
        ["Piano", "Mixing desk", "Conductor"],
        ["Sealed letter", "Hourglass", "Library hotline"],
        ["Confetti", "Gold medal", "Bouquet"],
        ["Ink spill", "Paper avalanche", "Tangled yarn"],
        ["Desk nap", "Star pillow", "Counting sheep"],
        ["Tea", "Cookie break", "Strawberry cake"],
        ["Cat pats", "Ribbon chase", "Fish treat"],
        ["Wave", "Flying kiss", "Welcome bow"],
        ["Sunset easel", "Pixel sprout", "Crystal lathe"],
        ["Deep reflection", "Skill sparks", nil],
        ["Chasing the cursor"], ["Moonlight keys"], ["Counting stars"], ["Sealed with a star"], ["Summon Pip", "Pip & the post chicks"], ["Bon voyage"], ["Star strings"], ["Overclocked"],
    ]

    static let moodLabels = [
        "On the shelf", "Reading", "Researching", "Thinking", "Downloading", "Writing",
        "Composing", "Awaiting approval", "Turn complete", "Oops!", "Resting", "Tea break",
        "Cat pats", "Hello!", "Art studio", "Learning and reflection", "Pointing", "Typing", "Processing", "Permission", "Delegation", "Network & SSH", "From Astra", "Context compression",
    ]

    static let extras = [
            "Firefly lantern",
            "Pop-up castle",
            "Conspiracy board",
            "Loading spiral",
            "Orbital meteor mail",
            "Paper plane",
            "Disco ball",
            "The dramatic wait",
            "Crowning moment",
            "Rain cloud",
            "Out cold",
            "Strawberry parfait",
            "Cat portrait",
            "Peekaboo",
            "Chalk rainbow"
    ]

    static func poseCount(_ m: Mood) -> Int {
        baseCount(m) + (m == .thinking ? 3 : m == .pet || m == .researching ? 2 : m.rawValue < extras.count ? 1 : 0)
    }

    static func baseCount(_ m: Mood) -> Int {
        return m.computer || m == .traveling || m == .incoming || m == .compressing ? 1 : m == .idle ? 10 :
            m == .resting ? 4 : m == .study || m == .delegating ? 2 : 3
    }

    static func poseTitle(_ m: Int, _ v: Int) -> String {
        if m == Mood.thinking.rawValue && v >= 4 { return v == 4 ? "Puzzle click" : "Eureka kettle" }
        if m == Mood.researching.rawValue && v == 4 { return "Library Overload" }
        if m == Mood.pet.rawValue && v == 4 { return "Making biscuits" }
        if m < extras.count, let mood = Mood(rawValue: m), v == baseCount(mood) { return extras[m] }
        if m == Mood.resting.rawValue && v == 3 { return "Deep sleep" }
        if v < 3 { return titles[m][v] ?? "" }
        return v == 3 ? "Windowsill garden" : v == 4 ? "Bubble wand" : v == 5 ? "Memory index" : v == 6 ? "Calico scarf" : v == 7 ? "Moonboy" : v == 8 ? "Pancake Paws" : "Pearl Dive"
    }

    func InkSpillTap(_ x: Int, _ y: Int, _ u: Int) {
        // Lift out to the side, tap the hair above the pins, then hold the wink.
        let k = t % 32
        let lift = max(0, min(5, min(k - 6, 30 - k)))
        let tap = k < 12 ? 0 : k == 12 ? 2 : k == 13 ? 10 : k == 14 ? 8 : k <= 24 ? 6 : k == 25 ? 3 : 0
        let a = x - 24 - 2 * lift + tap
        let b = y + 10 + u * (5 - lift) / 5 - 4 * lift
        Sleeve(a, b, x - 20, 98, 4)
        Paw(a, b)
        if (k >= 13 && k < 19) {
            let age = k - 13
            let fx = a - 1 - age
            let fy = b - 7 - 2 * age
            Star(fx, fy, 6 - age, 0xffd251)
            Star(fx - 7 - age, fy + 4, 2, 0xff869a)
            Star(fx + 7, fy - 4, 2, white)
        }
    }

    func SleepingLocks(_ x: Int, _ y: Int) {
        // The roots follow her breathing. The curled tips rest on the desk.
        for s in stride(from: -1, through: 1, by: 2) {
            let a = x + s * 26
            let tip = a + s * (s < 0 ? 16 : 14)
            F(shade, [a - 4 * s, y + 8, a + 5 * s, y, a + 7 * s, 105, a + 10 * s, 110, tip, 109, tip - 2 * s, 113, a + 7 * s, 115, a, 113, a - 5 * s, 108])
            F(hair, [a - 2 * s, y + 6, a + 4 * s, y, a + 6 * s, 106, a + 10 * s, 111, tip - 2 * s, 110, a + 9 * s, 113, a + 3 * s, 112, a - 2 * s, 107])
            L(a + 3 * s, y + 4, a + 4 * s, 105, plum)
            L(a + 4 * s, 105, a + 8 * s, 111, plum)
            L(a + 6 * s, 108, a + 8 * s, 110, lilac)
            R(a + 10 * s - 1, 111, 3, 1, plum)
            // A finer lock spills across the cuff.
            L(a - 4 * s, 105, a - 5 * s, 111, shade, 2)
            L(a - 5 * s, 111, a - 2 * s, 114, shade)
            L(a - 3 * s, 104, a - 4 * s, 109, plum)
        }
    }

    func Draw(_ m: Mood, _ frame: Int, _ ambient: Int) {
        Animate(m, frame, ambient)
        if m == .resting { Cup(47, 114) }
        tint()
    }

    func CatDJ(_ a: Int, _ x: Int, _ y: Int) {
        for s in stride(from: -1, through: 1, by: 2) {
            // Arched brass rail and padded teal cups echo her studio headset.
            for i in 0 ... 13 {
                let height = i * i / 24
                let u = x + i * s
                R(u, y - 17 + height, 1, 4, ink)
                R(u, y - 16 + height, 1, 2, i < 6 ? pine : gold)
                P(u, y - 16 + height, i < 5 ? mint : light)
            }
            let cup = x + 13 * s
            R(cup - 1, y - 10, 3, 7, ink)
            R(cup, y - 10, 1, 5, gold)
            O(cup - 2 * s, y, 4, 6, plum)
            O(cup + s, y, 4, 6, gold)
            E(cup + s, y, 3, 5, pine)
            E(cup + 2 * s, y - 1, 2, 3, leaf)
            D(cup + 2 * s, y, 1, 2, light)
            P(cup + s, y - 3, white)
        }
        let nx = x + 18 + Wave(12, 2)
        let ny = 83 - a % 10
        E(nx, ny, 2, 1, light)
        R(nx + 1, ny - 5, 1, 6, light)
        R(nx + 1, ny - 5, 4, 2, gold)
    }

    func Animate(_ m: Mood, _ frame: Int, _ ambient: Int) {
        handsDrawn = 0
        t = frame + (m == .delegating && variant == 1 ? 58 : 0)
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
        var x = 88 + (err ? Wave(4, 2) : pet ? (variant == 0 ? 13 : 7) : m == .thinking ? -4 : m == .researching ? Wave(24, 3)
                       : m == .composing ? Wave(14, 3) : 0)
        var y = 76 + b + (rest ? 17 : done ? -max(0, Wave(14, 7)) : m == .reading ? 3
                          : m == .writing ? 2 : err ? 3 : m == .composing ? Wave(7, 2) : 0)
        if err && variant == 0 {
            let tick = t % 32
            if tick >= 7 && tick <= 28 { x = 88 }
            if tick == 13 || tick == 14 { x += 2; y += tick == 13 ? 4 : 2 }
        }
        if m == .hello && variant == 2 { y += max(0, Wave(20, 10)) }
        var gaze = pet ? 1 : m == .reading ? (t % 16 / 6) - 1 : m == .thinking ? -1
            : (m == .researching || m == .approval) ? 1 : (m == .idle && t % 40 > 29) ? -1 : 0
        if m == .thinking {
            gaze = variant == 2 ? Wave(24, 1) : 1
            y += Wave(28, 2)
            x += Wave(32, 2)
        }

        if m == .idle && variant >= 2 { gaze = 1 }
        if m == .idle && variant >= 7 {
            x += Wave(24, 2)
            y += t % 48 >= 39 ? -2 : 1
            gaze = 0
        }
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
        if m == .traveling { gaze = t % 48 < 16 ? -1 : 1 }
        var expression = m
        if m == .incoming {
            y -= astraLift() / 4
            expression = astraResult == "failed" ? .error : astraResult.isEmpty && t < 7 ? .approval : .writing
        }
        if m == .delegating {
            x -= 7
            gaze = t < 18 ? 0 : 1
            expression = t < 24 ? .thinking : (t - 22) % 36 < 25 ? .writing : .hello
        }
        if m == .compressing { y += Wave(4, 1) }
        if tea && variant == 3 { x -= 7 }
        if m == .researching && variant == 4 { OverloadPose(&x, &y, &gaze, &expression) }
        if m == .downloading && variant < 3 { DownloadPose(&x, &y, &gaze, &expression) }
        let extraPose = variant >= Library.baseCount(m) && variant < Library.poseCount(m)
        let peek = extraPose && m == .hello
        let phase = t%24
        if (extraPose && rest) {
            // Both hands and the sleeper stay behind the desk.
            Paw(72,119)
            Paw(101,119)
            let desk = Library.W * (109 + Library.Y)
            px.replaceSubrange(desk..<px.count, with: room[desk..<px.count])
            RadioCabinet(ambient)
            Cat(false,true,false,ambient,false)
            Snores()
            return
        }
        if (extraPose && m == .approval && phase < 8) { expression = .reading }
        if (pet && variant == 4 && phase < 15) { expression = .reading }
        if (extraPose && m == .approval) { gaze = phase < 8 ? 1 : 0 }
        if (variant == 3 && m == .thinking && phase >= 17) { expression = .complete }
        if (variant == 3 && m == .researching && phase >= 15 && phase <= 19) {
            y += 6-3*abs(phase-17)
            expression = .complete
        }
        if m == .thinking && variant >= 4 {
            let j = t % 48
            gaze = variant == 5 ? 1 : j < 10 ? -1 : j < 18 ? 1 : 0
            y -= max(0, 5 - abs(j-28)*2)
        }
        if (peek) {
            let edge = min(phase,23-phase)
            y = edge < 3 ? 153 : edge == 3 ? 128 : edge == 4 ? 95 : edge == 5 ? 70 : 76+b
        }
        Body(x, 90 + (done || peek ? y - 76 : 0))
        let row = Library.W * (109 + Library.Y)
        if row < px.count {
            px.replaceSubrange(row..<px.count, with: room[row..<px.count])
        }
        if m.computer { gaze = 1 }
        let reaction = ReactionAt(m)
        if reaction == .happy { expression = .complete }
        Head(x, y, expression, ambient % 31 < 2 || ambient % 83 == 10, gaze, reaction)
        if peek { px.replaceSubrange(row..<px.count, with: room[row..<px.count]) }
        RadioCabinet(ambient)
        if !rest && (!peek || y < 91) {
            Bow(x, y + 24, 1)
            Bow(x, y + 24, -1)
            D(x, y + 24, 4, 5, ink)
            D(x, y + 24, 3, 4, gold)
            D(x, y + 24, 2, 2, jewel)
        }

        Cat(pet, rest, playing && !pet && !rest && ((ambient / 80) % 3 == 1 || m == .composing), ambient, m.computer || m == .compressing)
        if !tea && !rest { Cup(47, 114) }
        if m == .delegating {
            Summon(x)
            if variant == 1 || t >= 58 { Couriers() }
            return
        }
        if m == .compressing { Overclock(x, y); return }
        if m == .researching && variant == 4 { Overload(t % 48, x, y); return }
        if extraPose { ExtraScene(m, x, y); return }
        if m == .incoming { starStrings(x); return }
        if m == .traveling { BonVoyage(); return }
        if rest && variant == 3 { DeepSleep(x, y); return }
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
            Download()
            return
        }
        if variant > 0 && Encore(m, x, y, b, u) {
            if rest { SleepingLocks(x, y) }
            return
        }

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
            InkSpillTap(x, y, u)
            Hand(x + 24, y + 10 - u, 114, 106)
            Bubble(134, 52 - u, m)
            Sheet(87, 114, false)
            E(96, 111, 9, 3, ink)
            E(88, 113, 4, 2, ink)
            O(107, 111, 5, 5, pine)
            B(101, 108, 5, 7, ink)
        } else if rest {
            // Center the book stack and folded arms under her chin.
            Tome(x - 22, 118, 45, 6, red)
            Tome(x - 20, 112, 41, 6, pine)
            R(x - 12, 111, 3, 9, pink)
            Hand(x - 9, 111, x - 20, 112)
            Hand(x + 9, 111, x + 20, 112)
            SleepingLocks(x, y)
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
            Hand(80, 110, 76, 106)
            // Bend the elbow and turn the cuff as she strokes the calico's ear.
            let patX = 143 + Wave(10, 2)
            let patY = 92 + Wave(10, 1)
            Sleeve(patX, patY, 124, 101, 5)
            L(patX - 7, patY - 1, patX, patY + 5, pine, 3)
            L(patX - 7, patY - 1, patX, patY + 5, mint)
            D(patX - 5, patY + 2, 1, 2, gold)
            Paw(patX, patY)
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

    func Hourglass(_ x: Int, _ y: Int, _ beat: Int) {
        // Turned brass posts frame two curved glass bulbs.
        for s in stride(from: -1, through: 1, by: 2) {
            let post = x + s * 10
            R(post - 1, y - 10, 3, 20, dk)
            R(post, y - 9, 1, 19, gold)
            O(post, y - 7, 2, 2, honey)
            O(post, y + 7, 2, 2, honey)
            P(post, y - 8, light)
            P(post, y + 6, light)
        }
        // A flat layer drains into a peaked heap, which rises faster at first.
        let level = beat / 3
        let height = level == 0 ? 0 : min(7, level + 2)
        for i in 0 ... 9 {
            let r = min(8, 2 + i)
            for s in stride(from: -1, through: 1, by: 2) {
                let row = y + s * i
                R(x - r, row, 2 * r + 1, 1, pine)
                R(x - r + 1, row, 2 * r - 1, 1, 0x99c4cf)
                R(x - r + 2, row, 2 * r - 3, 1, 0xd5f3e7)
                if (i >= 4 && i <= 7) {
                    P(x - r + 1, row, white)
                }
            }
            if (i > 0 && i <= 8 - level) {
                R(x - r + 2, y - i, 2 * r - 3, 1, i == 8 - level ? gold : honey)
            }
            if (i >= 9 - height) {
                let pile = min(r - 2, 2 * (i + height - 9))
                R(x - pile, y + i, 2 * pile + 1, 1, gold)
                if (pile > 1) {
                    R(x - pile + 1, y + i, 2 * pile - 2, 1, honey)
                }
            }
        }
        R(x, y, 1, 9 - height, honey)
        P(x, y + beat % (9 - height), light)
        for s in stride(from: -1, through: 1, by: 2) {
            let rim = y + 11 * s
            B(x - 12, rim - 2, 25, 5, wood)
            R(x - 10, rim - 1, 21, 1, gold)
            R(x - 8, rim - 1, 5, 1, light)
            R(x - 10, rim + 1, 21, 1, oak)
            D(x, rim, 2, 2, gold)
            P(x, rim, white)
        }
    }

    func TangledYarn(_ x: Int, _ tug: Int) {
        // Slack loops follow the wrists and gather at the ball on the desk.
        for s in stride(from: -1, through: 1, by: 2) {
            let wrist = 88 + 26 * s
            let h = 95 - s * tug
            L(wrist - 4, h, wrist + 5, h - s * 2, ribbonShade, 2)
            L(wrist - 4, h, wrist + 5, h - s * 2, ribbonLight)
            L(wrist - 4, h + 3, wrist + 4, h + 3 - s, ribbon)
            L(wrist, h + 3, x, 110, ribbon, 2)
            L(wrist, h + 3, x, 110, ribbonLight)
            L(wrist, h, 88, 106 + s, ribbon)
        }
        L(x + 5, 112, 117, 114, ribbonShade, 2)
        L(117, 114, 126, 111, ribbonShade, 2)
        L(126, 111, 140, 112, ribbon, 2)
        E(x, 115, 11, 1, deskWood)
        O(x, 107, 10, 10, ribbonShade)
        E(x - 1, 106, 8, 8, ribbon)
        for j in 0 ... 2 {
            L(x - 5 + 3 * j, 101, x + 3 + 2 * j, 106 - j, ribbonLight)
            L(x - 7 + 3 * j, 109 + j, x - 3 + 3 * j, 115, ribbonShade)
        }
        L(x - 7, 108, x + 5, 102, ribbonShade, 3)
        L(x - 7, 108, x + 5, 102, ribbonLight)
        L(x - 6, 110, x + 6, 104, ribbon)
        L(x - 5, 112, x + 7, 106, ribbonLight)
        R(x - 5, 103, 2, 1, silk)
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
                LensShine(x, y, t % 48)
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
                AtlasGlobe()
                Paw(99 + u, 96)
            } else {
                Stargazer(x, y, u)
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
                Hourglass(88, 104, k)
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
                TangledYarn(90 + v, w)
            }
            Bubble(132, 55 + u, m)

        case .resting:
            Hand(x - 9, 112, x - 20, 112)
            Hand(x + 9, 112, x + 20, 112)
            if !alt {
                Constellation(x)
                StarPillow(x)
            } else {
                CountingSheep(x)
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
            if variant >= 7 {
                Moonboy(x)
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
