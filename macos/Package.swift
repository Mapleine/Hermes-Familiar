// swift-tools-version:6.0
import PackageDescription

let package = Package(
    name: "Moonleaf",
    platforms: [.macOS(.v13)],
    targets: [
        .executableTarget(
            name: "Moonleaf",
            path: "Sources/Moonleaf",
            swiftSettings: [
                // AppKit singletons and the render loop are main-thread by design;
                // Swift 5 mode keeps the port readable without changing behaviour.
                .swiftLanguageMode(.v5),
            ]
        )
    ]
)
