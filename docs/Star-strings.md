# Star strings

**Animations → From Astra → Star strings** previews an incoming assignment on either platform. Choose **Follow Hermes** to resume live reactions. Automatic playback follows **Connect to Hermes** and the existing window visibility rules. The ordinary activity feed and outgoing child signals continue independently. This animation never sends a command, answers a question or grants approval.

## Local events

The sender and Familiar must run as the same user on the same host. The Windows one-shot helpers load their sibling `astra_events.py` even in isolated Python mode. The full helper checks its approval settings first. A Mac launcher can use the same standalone emitter around its own approved call. The Windows launchers themselves require the Windows Hermes CLI and profile. There is no network listener or implicit forwarding.

| Platform | Private marker directory |
| --- | --- |
| Windows | `%LOCALAPPDATA%\MoonleafMini\Astra-v1` |
| macOS | `~/Library/Caches/MoonleafMini/Astra-v1` |

1. Immediately before dispatch, create a new empty file named with 32 lowercase random hexadecimal digits and the suffix `.run`. Use a fresh ID for every call, even when jobs share a session.
2. Refresh modification time every three seconds. A run expires at 12 seconds. Active jobs can be picked up on reconnect.
3. Stop refreshing, touch the marker and atomically rename it in place to `.done`, `.failed` or `.cancelled`. Only an accepted wrapper result earns hearts. Timeouts and rejected output count as failures. An interrupted wrapper that cannot publish a terminal event ages out quietly. A background gateway may outlive the wrapper.
4. Each poll inspects at most 256 directory entries. Familiar reads only names and metadata. It ignores malformed entries, nonempty files, symbolic links, future timestamps and expired markers. A fresh terminal supersedes the corresponding run. While any run remains, the keyboard stays active. With no active jobs, the freshest ending since connection plays for up to 2.5 seconds. Exact timestamp ties favor failure, then cancellation, then success. A very short task may show only its ending.

The emitter prunes old matching empty files on subsequent launches. The directory carries no prompt, session ID, path, log or answer. Local programs can imitate a marker, so the animation is decorative and cannot be used to verify a task or authorize an action. Sender or reader failures leave worker execution and approval decisions independent.

## Checks

Run `Test.ps1` on Windows. On macOS run the built Moonleaf executable with `--selftest` and `--sweep`. For a single Mac render use `--png star.png --mood incoming --frame 9 --scale 2`.
