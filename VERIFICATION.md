# Hermes Familiar 1.4.1 · verification

The release workflow builds the Windows pair and the Apple silicon app from one commit. It checks direct computer menu actions, shared fringe geometry, native scene sweeps, the Mac approval contract, audio inventory, signature and ZIP integrity. See the [workflow runs](https://github.com/Mapleine/Hermes-Familiar/actions) for results. Measurements below refer to the earlier candidate.

---

# Hermes Familiar 1.4.0 · verification

Tested 17 December 2026. Results describe this release candidate. Test measurements include initialization and exercise different workloads.

| Target | Evidence |
| --- | --- |
| Windows | [Native Windows run](https://github.com/Mapleine/Hermes-Familiar/actions/runs/50007412913) compiled the WinForms app and helper, exercised four stations and 20 scores, and checked 54 scenes across 2,592 renders. The control test passed both diamonds, lamp, tuning, wheel, computer submenu, weather and exit. It recorded 56,762,368 bytes peak working set |
| Mac | The Apple silicon release passed 18 sweeps of 2,592 frames each, including every palette and both lamp states. The sheet was visually reviewed. The microbenchmark measured 0.88 ms per draw plus 4× bitmap conversion on this machine |
| AppKit | The isolated debug harness clicked both diamonds including at half scale, toggled window level and reloaded preferences. It tested power, stopped and live tuning, wraparound and previous/next with player volume zero. Repeated sample approval, session and denial clicks closed cleanly. Peak resident set size during this exercise was 140,279,808 bytes |
| Audio | Each of four stations loaded five stereo AAC files in the Mac bundle. The source is the Windows Orchestra at 24 kHz using 1,200-frame blocks and the default Windows gain |
| Letters | The helper denied an unattended request. Malformed input, mismatched IDs, unauthorized session choices, timeout, stale requests and question encoding were tested. The host contract checks used synthetic requests. Desk tests covered a temporary Unix socket, grant and revocation, delivery-mode isolation and alternating SSH and native polls. Native status checks also succeeded against the live desk without answering any real requests |

The supplied Windows pair was cross-compiled with Roslyn and .NET Framework 4.8 references. Windows CI built the same application source with the Framework compiler. Those binaries can differ. Windows is unsigned. macOS is ad-hoc signed for local use. The audio checks do not establish perceptual equality through different speakers. Full interactive listening, sustained idle profiling, real desktop dispatch, in-place workstation upgrades and public signing remain outside these results.

For reproduction and the final release checklist see [Release](docs/Release.md). Historic 1.3 evidence remains in Git.
