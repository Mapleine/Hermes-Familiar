import AVFoundation

enum RadioChannel {
    static let names = ["Cometline Sessions", "Moonleaf Radio", "Blue Harbor", "Astral Circuit"]

    static func tracks(station: Int) -> [URL] {
        guard names.indices.contains(station) else { return [] }
        let root = Bundle.main.bundleURL.pathExtension == "app"
            ? Bundle.main.resourceURL?.appendingPathComponent("Radio")
            : Bundle.main.executableURL?.resolvingSymlinksInPath().deletingLastPathComponent()
                .deletingLastPathComponent().deletingLastPathComponent().appendingPathComponent("Radio")
        guard let dir = root?.appendingPathComponent(names[station]),
              let files = try? FileManager.default.contentsOfDirectory(at: dir, includingPropertiesForKeys: nil)
        else { return [] }
        return files.filter { $0.pathExtension == "m4a" }.sorted { $0.lastPathComponent < $1.lastPathComponent }
    }
}

// Build-time renders use the Windows Orchestra and the same 1200-frame blocks.
// Keep one streaming player alive. A retired player's callback cannot advance its successor.
final class Radio: NSObject, AVAudioPlayerDelegate {
    private var player: AVAudioPlayer?
    private var tracks: [URL] = []
    private var index = 0
    private var station = 0
    private var volume: Float = 0.5
    var onChange: (() -> Void)?
    var isPlaying: Bool { player != nil }
    var label: String {
        guard tracks.indices.contains(index) else { return "Off" }
        return RadioChannel.names[station] + " · " + tracks[index].deletingPathExtension().lastPathComponent
    }

    func start(station: Int) {
        self.station = station
        tracks = RadioChannel.tracks(station: station)
        play(0)
    }

    private func play(_ first: Int) {
        player?.delegate = nil
        player?.stop()
        player = nil
        defer { onChange?() }
        for offset in tracks.indices {
            index = (first + offset + tracks.count) % tracks.count
            guard let p = try? AVAudioPlayer(contentsOf: tracks[index]) else { continue }
            p.volume = volume
            p.delegate = self
            if p.play() { player = p; return }
        }
    }

    func audioPlayerDidFinishPlaying(_ sender: AVAudioPlayer, successfully flag: Bool) {
        guard player === sender else { return }
        if flag { next() } else { stop() }
    }

    func audioPlayerDecodeErrorDidOccur(_ sender: AVAudioPlayer, error: Error?) {
        if player === sender { stop() }
    }

    func next() { if isPlaying { play(index + 1) } }
    func previous() { if isPlaying { play(index - 1) } }

    func stop() {
        player?.delegate = nil
        player?.stop()
        player = nil
        onChange?()
    }

    func setVolume(_ value: Float) {
        // Independent playback gain. Never change the system volume.
        volume = min(1, max(0, value))
        player?.volume = volume
    }

    func toggle(station: Int) {
        if isPlaying { stop() } else { start(station: station) }
    }
}
