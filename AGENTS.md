# Agent notes — Hermes Familiar / Moonleaf Library

Dual-renderer desktop companion: C# WinForms (.NET Framework 4.8) on Windows, Swift/AppKit
on macOS, drawn entirely in integer-coordinate pixel art (no art assets). The shared behavior
contract is the controls table in `README.md`; project workflow and art rulings live in the
`hermes-familiar` skill.

## Read only what the task needs

Tracked text is ~320k cl100k tokens (127 files); a single-platform task needs roughly half.

- Windows app: `src/*.cs` (~116k; `Window.cs`, `Actions.cs`, `Reverie.cs`, `Encore.cs`,
  `Hermes.cs` are the heavy ones). Root `*.cs` are harnesses/tools compiled against `src/`
  (`test.cs` ~10k runs the suite; `window_test.cs`, `gallery.cs`, `render.cs`, ...). `*.ps1`
  build/test/update/package.
- macOS app: `macos/Sources/Moonleaf/*.swift` (~124k; `Risk.swift` ~12k, `Scenes*.swift`
  ~8–10k each); `macos/tests/`, `macos/Package.swift`, `macos/make-app.sh`, `macos/optional/`.
- Shared Python: root `stations.py`, `score.py`, `porchlight.py`, `circuit.py`, `encores.py`, `weather_mix.py`,
  `gif.py`, `test_*.py`; `optional/` (Hermes plugins `moonleaf-cues`, `moonleaf-desk`, plus
  `MacDesk.py`, `Messenger.py`, `check.py`, `test_relay.py`).
- Docs on demand: `docs/Windows.md` (~6k: controls, optional integration, recordings),
  `docs/Release.md` (~1k), `README.md`, `RELEASE-NOTES.md`, `VERIFICATION.md`.
- Not text — never read as code: `*.exe`, `Radio/*.mid`, `Weather/*.wav`, `previews/`,
  `dist/`, `legacy-exports/`, `*.png`, `*.gif`.

## Rules

- Renderers are a pair: art/logic changes land in both `src/` and `macos/Sources/Moonleaf/`
  unless the change is explicitly platform-only. Pair by meaning: `Hermes.cs` ↔
  `Character.swift`, `Library.cs` ↔ `Renderer.swift`, `Actions.cs` ↔ `Room.swift`/`Scenes.swift`,
  `Encore.cs` ↔ mood `Scenes*.swift`, `Reverie.cs` ↔ `Scenes_Reverie.swift`/`Scenes_Studio.swift`,
  `Window.cs` ↔ `App.swift`, `Atelier.cs` ↔ `Palette.swift`; same-named pairs too (`Letter`,
  `Risk`, `Sky`, ...).
- Grep before opening a large file: `rg -n "symbol" src macos/Sources/Moonleaf`, then read
  the function, not the whole file.
- `optional/moonleaf-cues/` and `macos/optional/moonleaf-cues/` are separate, diverged copies;
  neither covers the other.
- On a single-platform task, don't "fix" the other renderer speculatively.
- Build/test: Windows `powershell -NoProfile -ExecutionPolicy Bypass -File Build.ps1` /
  `Test.ps1`; macOS `swift build` + selftest (see `hermes-familiar` skill). Never hand-edit
  generated binaries, `dist/` or release artifacts.

## Verification

- While editing: compile the changed side and run the single affected check. At the checkpoint:
  one full Windows `Test.ps1` and one Mac `--selftest` + `--sweep` + `--controls` run. After a
  fix, re-run only the suite its code can affect; docs/comments need no re-run.
- Mac `--controls` and `--audio-check` need the 24 AAC `.m4a` tracks in `<worktree>/.build/Radio`
  (source `Radio/` holds only `.mid`/WAV); stage them from a packaged app before treating the
  radio assertions as code failures.
- Approval transport/letter changes are security-sensitive: full matrix on both platforms plus
  fresh synthetic request probes.
