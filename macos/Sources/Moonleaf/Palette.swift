// Palette.swift
// Port of src/Atelier.cs palette, wardrobe and timber systems plus the Tint pass.
// Colours are drawn in the canonical Moonleaf ramp, then remapped by Tint, so the
// eight palettes and Follow the sky behave exactly as on Windows.

import Foundation

// Character swatches reserved by the original (src/Hermes.cs, src/Atelier.cs).
let hair = 0x221D39, shade = 0x15142B, plum = 0x3E355C, lilac = 0x71608C, shine = 0xB5A4C7
let skin = 0xFFDFBD, peach = 0xF8AC8C, rose = 0xCE696E, silk = 0xFFF3DD, lace = 0xE1B4AE
let ribbon = 0x010101, ribbonLight = 0x010102, ribbonShade = 0x010103, jacket = 0x010104
let vest = 0x010105, jewel = 0x010106, blouse = 0x010107, hem = 0x010108
let lining = 0x01010b
let glaze = 0x010109, glazeLight = 0x01010A
let deskWood = 0x010110, deskOak = 0x010111, deskGrain = 0x010112, deskTop = 0x010113

extension Library {
    static let automaticTheme = 8

    static let themeTitles = [
        "Moonleaf", "Rosewood", "Periwinkle", "Antique", "Seabreeze",
        "Honeydew", "Starlight", "Patisserie", "Follow the sky",
    ]

    static let colors: [[Int]] = [
        [0x281932, 0x42233C, 0x753747, 0xAF5450, 0xE78A58, 0xFFBD60, 0xFFEDAC, 0xC03955,
         0xFF7580, 0x235261, 0x38918A, 0x7CE1BB, 0x842B51, 0xCB6950,
         0x964357, 0x278087, 0xE38753, 0x73508A, 0xBC5052, 0x456C89, 0x6A944F,
         0xE3A36D, 0xFFDC98, 0x24616B, 0xC45443, 0xFF984C, 0xFFD362],
        [0x301D31, 0x502D39, 0x79373B, 0xA9574C, 0xD88B68, 0xFFDA9F, 0xFFF4DD, 0xBF7886,
         0xF3B8B6, 0x3B4953, 0x608781, 0xF4EACD, 0x8E485E, 0xBD6A55,
         0x89455A, 0x4E847C, 0xBF8059, 0x866280, 0xBB6064, 0x586E8A, 0x8B995C,
         0xC58B67, 0xF9E4C2, 0x6D3947, 0xB9625E, 0xF3A374, 0xFFDDA2],
        [0x282540, 0x494061, 0x997463, 0xD5AB7D, 0xFFDFA9, 0xF3CD8E, 0xFFF1D3, 0x9986CF,
         0xE5CCFF, 0x3E547E, 0x70A9CE, 0xBDECFF, 0x645385, 0xE6BC92,
         0x8A6593, 0x49898D, 0xD8996C, 0x7563AB, 0xCD7680, 0x4C7EAB, 0x778E62,
         0xD4AB8D, 0xFFEFD1, 0x515384, 0xC57A69, 0xF8BA80, 0xFFE7B2],
        [0x211723, 0x39202A, 0x512628, 0x793C31, 0xAA6140, 0xD4A354, 0xFFDC91, 0x8C2841,
         0xD16B63, 0x243638, 0x427567, 0xABCCA2, 0x581D33, 0x89432E,
         0x752C42, 0x386157, 0xA5653B, 0x644565, 0x993E3A, 0x445973, 0x747743,
         0xB78149, 0xECD299, 0x49302A, 0x9A4127, 0xE48637, 0xFFCF68],
        [0x1D3041, 0x304953, 0x82938C, 0xC4CEC2, 0xFFF2D6, 0xF4AE81, 0xFFEDD1, 0x298988,
         0x71D0BD, 0x25485B, 0x4CA4A1, 0xAFF2DC, 0x195564, 0xDDE3CC,
         0xB86966, 0x408E87, 0xCA9361, 0x816787, 0xD87566, 0x537FA2, 0x7C9E70,
         0xD1AB89, 0xFFEBCC, 0x246172, 0xC5695A, 0xF7A379, 0xFFDFA6],
        [0x2C2530, 0x4A3731, 0x875333, 0xC58A45, 0xF4C474, 0xFFD47B, 0xFFF1CA, 0x80985F,
         0xCBDC8C, 0x435346, 0x829C76, 0xFFF0C6, 0x4C654C, 0xD9A155,
         0x974E4C, 0x50897B, 0xC17F44, 0x756081, 0xC56855, 0x577695, 0x739352,
         0xC9955F, 0xFFE9B6, 0x48654F, 0xBE672C, 0xFFB849, 0xFFEA96],
        [0x151932, 0x232748, 0x243960, 0x3E5986, 0x708ABB, 0xC7DCF2, 0xFFDAA0, 0x364F83,
         0x85A4D7, 0x273654, 0x5186A7, 0x96DFE0, 0x232E55, 0x4E6894,
         0x8C536B, 0x396E79, 0xBD7950, 0x645B92, 0xB85961, 0x436498, 0x607E74,
         0xB28867, 0xFFD998, 0x293659, 0xC25B2E, 0xFF982E, 0xFFD560],
        [0x321F2A, 0x51302C, 0xA58166, 0xEFD5A8, 0xFFF3CF, 0xF6BF7A, 0xFFEDCE, 0xD5627A,
         0xFFB4B5, 0x553231, 0x905540, 0xFFE2BC, 0x923D5A, 0xF7DFB7,
         0x88414F, 0x53877E, 0xCD885B, 0x955E80, 0xDA6876, 0x587A99, 0x809E6E,
         0xCB9072, 0xFFE9CD, 0x6B3934, 0xD87769, 0xFFB188, 0xFFDC92],
    ]

    static let linings = [0xe18391, 0xd99b9b, 0xbba7ec, 0xca7881, 0xf6ada1, 0xb8ca89, 0x92badf, 0xf69da6]
    static let wardrobes: [[Int]] = [
        [0xC03955, 0xFF7580, 0x802745, 0x235261, 0x38918A, 0x7CE1BB, 0xFFF3DD, 0xE1B4AE],
        [0xB66478, 0xF6A9A6, 0x73384D, 0x49415D, 0x966071, 0xFFDFAD, 0xFFF6DF, 0xE4B9AC],
        [0x8974CE, 0xE2BAFF, 0x493F84, 0x344674, 0x7086BE, 0x8FEAFF, 0xFFF1EF, 0xCABBD6],
        [0x962946, 0xE57B70, 0x5B1732, 0x462535, 0x883544, 0xD9AC52, 0xFFE8CD, 0xCFA182],
        [0xDB756C, 0xFFB48F, 0x8C4053, 0x1D4455, 0x318985, 0xFFDC99, 0xFFF9E9, 0xB7CFCF],
        [0x718B43, 0xC1DA7D, 0x40573F, 0x435442, 0x869C67, 0xFFBE62, 0xFFF3D6, 0xE2BB87],
        [0x4271B1, 0x99C3ED, 0x243668, 0x26345E, 0x46588E, 0xFFBD54, 0xFFF3E2, 0xB5BDD8],
        [0xE04769, 0xFF9B9F, 0x9B3454, 0x563334, 0xA86259, 0xA9EFCB, 0xFFF4DC, 0xECAFA1],
    ]

    static let timber: [[Int]] = [
        [0x753747, 0xAF5450, 0xE78A58, 0xCB6950],
        [0x744338, 0xB37253, 0xE7AE7B, 0xC78A61],
        [0x997463, 0xD5AB7D, 0xFFDFA9, 0xE6BC92],
        [0x583127, 0x895438, 0xC88C57, 0xA26945],
        [0x99795E, 0xD1B392, 0xFFEBC7, 0xE6CAA8],
        [0x885733, 0xC78E54, 0xF3CE8A, 0xD9A86A],
        [0x644338, 0x94654C, 0xD6A578, 0xB8825B],
        [0x94634B, 0xD4A77A, 0xFFDFAC, 0xE7BA8D],
    ]

    static func loadTheme(_ saved: Int, _ legacy: Bool) -> Int {
        let legacyMap = [0, 5, 2, 1, 3, 5, Library.automaticTheme, 4, 2, 4, 6]
        if legacy { return saved >= 0 && saved < legacyMap.count ? legacyMap[saved] : 0 }
        return saved >= 0 && saved < themeTitles.count ? saved : 0
    }

    static func themeAt(_ choice: Int, _ time: Int) -> Int {
        return choice == automaticTheme
            ? (time == 1 ? 2 : time == 2 ? 5 : time == 3 ? 1 : 6)
            : loadTheme(choice, false)
    }

    static func tone(_ option: Int, _ slot: Int) -> Int {
        return colors[themeAt(option, lightAt(Date()))][slot]
    }

    /// Percent-darkened variant used when the lamp is off. Three 256-entry
    /// tables replace the per-pixel arithmetic; the maths is the same.
    static let dimTable: [UInt32] = {
        var t = [UInt32](repeating: 0, count: 768)
        for i in 0..<256 {
            t[i] = UInt32(Int(i) * 82 / 100 + 4) << 16
            t[256 + i] = UInt32(Int(i) * 77 / 100 + 4) << 8
            t[512 + i] = UInt32(Int(i) * 85 / 100 + 13)
        }
        return t
    }()

    static func dim(_ c: UInt32) -> UInt32 {
        return (c & 0xFF00_0000) | dimTable[Int((c >> 16) & 255)]
            | dimTable[256 + Int((c >> 8) & 255)]
            | dimTable[512 + Int(c & 255)]
    }

    func isGlass(_ index: Int) -> Bool {
        return room[index] == C(0x012345)
    }

    /// Remap the canonical ramp to the active palette, then apply lamp shading.
    func tint() {
        let selected = Library.themeAt(theme, daylight)
        if lastTheme != selected {
            inks.removeAll(keepingCapacity: true)
            if selected != 0 {
                for j in 0..<Library.colors[0].count {
                    inks[C(Library.colors[0][j])] = C(Library.colors[selected][j])
                }
            }
            for i in 0..<8 { inks[C(ribbon + i)] = C(Library.wardrobes[selected][i]) }
            for i in 0..<4 { inks[C(deskWood + i)] = C(Library.timber[selected][i]) }
            inks[C(lining)] = C(Library.linings[selected])
            inks[C(glaze)] = C(selected == 5 ? 0xFFE6B4 : Library.colors[selected][10])
            inks[C(glazeLight)] = C(selected == 5 ? white : Library.colors[selected][11])
            lastTheme = selected
            for i in tintKeys.indices { tintKeys[i] = 0xFFFF_FFFF }
            for (k, v) in inks {
                var h = Int((k ^ (k >> 13)) & 1023)
                while tintKeys[h] != 0xFFFF_FFFF && tintKeys[h] != k { h = (h + 1) & 1023 }
                tintKeys[h] = k
                tintVals[h] = v
            }
        }

        let dark = !lampOn
        // Flat open-addressed table: the palette holds a few dozen colours, so
        // one or two probes replace a hashed dictionary hit on every pixel.
        for j in 0..<px.count {
            let raw = px[j]
            if raw == 0 { continue }
            var h = Int((raw ^ (raw >> 13)) & 1023)
            while true {
                let k = tintKeys[h]
                if k == 0xFFFF_FFFF { break }
                if k == raw { px[j] = tintVals[h]; break }
                h = (h + 1) & 1023
            }
            if dark && (!isGlass(j) || raw != skylight[j]) { px[j] = Library.dim(px[j]) }
        }
    }

    /// The brass lamp's unlit silhouette.
    func shadeLamp() {
        F(0x874256, [27, 74, 39, 74, 47, 88, 19, 88])
        F(0xAB5962, [29, 75, 37, 75, 43, 87, 22, 87])
        R(20, 88, 27, 1, wood)
        // Cool frosted glass and a dark filament beneath the shade.
        R(28, 91, 11, 1, 0x92859e)
        R(29, 92, 9, 1, 0xcec6db)
        R(30, 93, 7, 1, 0xe1dcea)
        R(31, 94, 5, 1, 0x92859e)
        P(30, 92, white)
        P(32, 91, plum)
        P(34, 91, plum)
        P(33, 92, plum)
        D(33, 82, 2, 3, honey)
        P(33, 81, light)
    }
}
