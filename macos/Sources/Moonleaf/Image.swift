// Image.swift
// Nearest-neighbour expansion of the 224x180 frame, exactly like Library.Bitmap
// on Windows, plus PNG export for the verification harness.

import Foundation
import CoreGraphics
import ImageIO
import UniformTypeIdentifiers

extension Library {
    /// Draw the room once and keep it as the plate the animation restores from.
    func prepare() {
        Room()
        room = px
        lastTheme = -1
    }

    /// Integer nearest-neighbour scale, then an ARGB image with straight alpha.
    /// With `crt`, the scaled buffer gets the same subtle display filter as the
    /// Windows client: 1px seam softening, faint scanlines and aperture grille.
    func bitmap(scale: Int, crt: Bool = false) -> CGImage? {
        let s = max(1, scale)
        let w = Library.W * s, h = Library.H * s
        var buf = [UInt32](repeating: 0, count: w * h)
        for y in 0..<Library.H {
            let src = y * Library.W
            for dy in 0..<s {
                let dst = (y * s + dy) * w
                for x in 0..<Library.W {
                    let c = px[src + x]
                    if c == 0 { continue }
                    let base = dst + x * s
                    for dx in 0..<s { buf[base + dx] = c }
                }
            }
        }
        if crt && s >= 2 { applyCrtFilter(&buf, width: w, height: h, scale: s) }
        let data = buf.withUnsafeBytes { Data($0) }
        guard let provider = CGDataProvider(data: data as CFData) else { return nil }
        return CGImage(width: w, height: h, bitsPerComponent: 8, bitsPerPixel: 32,
                       bytesPerRow: w * 4, space: CGColorSpaceCreateDeviceRGB(),
                       bitmapInfo: CGBitmapInfo.byteOrder32Little.union(CGBitmapInfo(rawValue: CGImageAlphaInfo.premultipliedFirst.rawValue)),
                       provider: provider, decode: nil, shouldInterpolate: false, intent: .defaultIntent)
    }

    private func applyCrtFilter(_ buf: inout [UInt32], width w: Int, height h: Int, scale s: Int) {
        func mix(_ a: UInt32, _ b: UInt32) -> UInt32 {
            let ar = Int((a >> 16) & 255), ag = Int((a >> 8) & 255), ab = Int(a & 255)
            let br = Int((b >> 16) & 255), bg = Int((b >> 8) & 255), bb = Int(b & 255)
            let r = (ar * 210 + br * 46 + 128) >> 8
            let g = (ag * 210 + bg * 46 + 128) >> 8
            let bl = (ab * 210 + bb * 46 + 128) >> 8
            return (a & 0xFF000000) | (UInt32(r) << 16) | (UInt32(g) << 8) | UInt32(bl)
        }
        for ax in 0..<(Library.W - 1) {
            let xl = (ax + 1) * s - 1, xr = xl + 1
            for y in 0..<h {
                let i = y * w
                let a = buf[i + xl], b = buf[i + xr]
                if (a >> 24) == 0 || (b >> 24) == 0 { continue }
                buf[i + xl] = mix(a, b)
                buf[i + xr] = mix(b, a)
            }
        }
        for ay in 0..<(Library.H - 1) {
            let yl = (ay + 1) * s - 1, yr = yl + 1
            let top = yl * w, bottom = yr * w
            for x in 0..<w {
                let a = buf[top + x], b = buf[bottom + x]
                if (a >> 24) == 0 || (b >> 24) == 0 { continue }
                buf[top + x] = mix(a, b)
                buf[bottom + x] = mix(b, a)
            }
        }
        for y in 0..<h {
            let row = y * w
            let rowGain = (y & 1) == 1 ? 220 : 256
            for x in 0..<w {
                let c = buf[row + x]
                if (c >> 24) == 0 { continue }
                let gain = (rowGain * ((x % 3) == 0 ? 261 : 253) + 128) >> 8
                let r = min(255, (Int((c >> 16) & 255) * gain + 128) >> 8)
                let g = min(255, (Int((c >> 8) & 255) * gain + 128) >> 8)
                let b = min(255, (Int(c & 255) * gain + 128) >> 8)
                buf[row + x] = (c & 0xFF000000) | (UInt32(r) << 16) | (UInt32(g) << 8) | UInt32(b)
            }
        }
    }

    func writePNG(_ url: URL, scale: Int) -> Bool {
        guard let image = bitmap(scale: scale),
              let dest = CGImageDestinationCreateWithURL(url as CFURL, UTType.png.identifier as CFString, 1, nil)
        else { return false }
        CGImageDestinationAddImage(dest, image, nil)
        return CGImageDestinationFinalize(dest)
    }
}

enum MoodNames {
    static let order: [String: Mood] = [
        "idle": .idle, "reading": .reading, "researching": .researching, "thinking": .thinking,
        "downloading": .downloading, "writing": .writing, "composing": .composing,
        "approval": .approval, "complete": .complete, "error": .error, "resting": .resting,
        "tea": .tea, "pet": .pet, "hello": .hello, "art": .art, "study": .study,
        "pointer": .pointer, "typing": .typing, "processing": .processing, "permission": .permission, "delegating": .delegating, "traveling": .traveling, "incoming": .incoming, "compressing": .compressing,
    ]

    static func parse(_ name: String) -> Mood? {
        return order[name.lowercased()]
    }
}
