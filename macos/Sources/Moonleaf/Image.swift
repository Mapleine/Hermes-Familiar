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
    func bitmap(scale: Int) -> CGImage? {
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
        let data = buf.withUnsafeBytes { Data($0) }
        guard let provider = CGDataProvider(data: data as CFData) else { return nil }
        return CGImage(width: w, height: h, bitsPerComponent: 8, bitsPerPixel: 32,
                       bytesPerRow: w * 4, space: CGColorSpaceCreateDeviceRGB(),
                       bitmapInfo: CGBitmapInfo.byteOrder32Little.union(CGBitmapInfo(rawValue: CGImageAlphaInfo.premultipliedFirst.rawValue)),
                       provider: provider, decode: nil, shouldInterpolate: false, intent: .defaultIntent)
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
        "pointer": .pointer, "typing": .typing, "processing": .processing, "permission": .permission,
    ]

    static func parse(_ name: String) -> Mood? {
        return order[name.lowercased()]
    }
}
