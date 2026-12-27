# Familiar 1.9.1 verification

Windows passed 3,984 renders across 83 scenes, the tour and menu checks, all four stations, native controls, presence, Messenger, forwarding and both cue bridges. Three disposable upgrades from 1.9.0 passed full hash rollback.

On Apple silicon the release renderer passed self-test, all 24 radio tracks, the bridge test and 18 sweeps covering nine themes with the lamp on and off. Each sweep reported 3,984 renders, 83 distinct scenes and zero failures. The hosted controls test reported 2.988 seconds for a cat click against a 3.0 second lower bound. The unchanged controls suite passed on an M1 Pro with the 24 AAC files in place. The cat click measured 3.30 seconds there. The relay test passed on that Mac.

The six gallery loops each contain 48 frames. The render checks cover the radio shadow, the parfait glass and both sides of the portrait frame.

# Familiar 1.9.0 verification

## Porchlight

The Windows build passed 3,936 renders across 82 scenes and synthesized 24 tracks. Native controls covered four-station tuning and persistence. Messenger, forwarding and presence passed. Run the deep sleep fixture with no active Astra worker. A worker heartbeat correctly takes priority over sleep. Disposable portable, paired and missing-helper upgrades from 1.8.1 all rolled back to matching hashes.

On Apple silicon the release app passed self-test, 24 stereo AAC checks, the bridge and relay tests and all nine themes with both lamp settings. Each sweep reported 3,936 renders and 82 distinct scenes. The debug controls passed with all 24 tracks staged, including tuning, menu previews and sample approvals. The six new AAC files were encoded from the Windows synth renders.

Synthetic Canary requests covered both plugin copies, including mixed scopes, stale and withdrawn requests and rejected session replies. The Windows helper returned the bound session, once and deny replies in an isolated fixture. Windows cards were checked at 100–250% zoom. The Mac controls checked restricted, eligible and practice letters. No production requests were approved. The choices on a specific live prompt depend on Hermes.

The four gallery GIFs each contain 48 frames. The new station contains six original MIDI scores. The other 18 recordings and scores are unchanged.

## Familiar 1.8.1 verification

## Stability pass

Windows passed 3,936 renders across 82 scenes, regular pose distribution, usage calculations, native controls, presence transitions, and offline Messenger and forwarding checks. The macOS renderer passed selftest and 3,936 renders, and the debug `--controls` harness passed every menu, preview, radio and sample-letter check with the 18 AAC tracks staged in `.build/Radio`. Both plugin implementations passed the Canary pending-control tests in `test_questions.py`. A Windows synthetic gateway probe exercised the real helper buttons and withdrawal. A disposable copy of the older installed plugin verified backup, matching hashes, rollback on a locked manifest and protection for edited Python. No real action was approved.

## Original 1.8.0 release

The released build had 80 scenes. The Windows suite passed its 3,840 render checks (palette, hand-count, desk coverage and loop variety), the 150,000-sample pose picker, reminder timing and deduplication, restricted approval wording, all 18 score renders, weather and bridge checks. The native window and presence tests passed, including practice choices and sample letters. Offline Messenger, forwarding and cue-bridge tests passed.

The repo's `moonleaf-cues` helper and plugin were probed live against a running Windows library with synthetic practice requests only: `probe_letter_session.py` clicked **This session** and returned the bound session choice; a restricted `--letter` card showed no session button, displayed "Hermes allows one-time approval only." and returned the bound once choice; the plugin's `present()` delivered both session-capable and restricted synthetic requests. The installed profile plugin and helper under `%LOCALAPPDATA%/hermes/plugins/moonleaf-cues` were left unchanged.

On the MacBook Pro (`MacBook-Pro-16.local`, Apple silicon, macOS 26.7.4, Swift 6.3.3) the updated Swift renderer built in release and debug modes. `--selftest` passed. `--sweep` and `--sweep --lamp-off` each passed 3,840 renders with 80 distinct scenes; all nine palette selections passed both lamp settings. The debug `--controls` harness passed, including the new **Making biscuits** preview, after its On-the-shelf menu expectation was updated for the rare entry and its post-preview idle-frame check tolerated one timer tick under load. `--audio-check` passed all 18 tracks using the 1.7.0 AAC radio assets. The MacBook has no .NET SDK, so the build-time RadioBake step and full `.app` packaging were not run there; the macOS CI runner performs those.

All 80 sampled Windows and Mac poses at fixed day/clear/theme-0/frame-7 conditions matched pixel-for-pixel except for a fixed 1,232-pixel region on the desk front where Windows draws the Little Messenger bookmark. Live host-gateway approval delivery beyond the plugin probe, the Mac ledger UI and notarization were not tested.

# Familiar 1.7.0 verification

The current preview has 79 scenes. The Windows and Mac sweeps each passed 3,792 frames. Turn-boundary fixtures cover a short thought, victory, late tools, context compression and failures. The Windows selection test samples 150,000 choices. The Windows chat check used synthetic same-title sessions and excluded hidden, archived and tool rows. Offline Messenger tests cover Send, Steer, stale generations, target mismatches and file staging. No live messages were sent or steered.

The **Star strings** preview adds scene 63. Both native render sweeps passed 3,024 frames. The Windows tests and the Mac self-test cover overlapping jobs, stale entries, malformed markers and reconnects. The marker emitter is a separate component. See [its contract](docs/Star-strings.md).

Windows built the matched pair in a separate directory and rendered the ledger against a synthetic SQLite session with an estimated cost, prompt size, context limit and cache hits. The Apple silicon release build passed strict ad-hoc signature verification and the 18-track audio check with the unchanged 1.5.0 radio recordings. Live billing accuracy and the Mac ledger UI were not tested.

## Earlier verification records

# Familiar 1.5.0 verification

## Windows

The .NET Framework build produced the companion and paired helper. The render suite checks 62 scenes at 48 frames each, including hand counts, plus full playback synthesis for all 18 tracks. The native window and muted playback checks cover the station dial, switching, skipping, wrapping between MIDI and Crystal Vow, weather and sample letter controls.

The presence test drives a disposable window and the built helper. It checks deep sleep with a simulated idle interval, suppresses both letter types offline and interrupts both during a rapid hide and reopen. The synthetic gateway tests exercise single and multiple questions, Unicode, invalid and stale answers, approval binding and fallback. The updater test uses disposable portable, paired and missing-helper installs.

## Apple silicon

Swift 6.3.3 compiled the app on macOS 26.7.4. The Mac builder checked the local signature, 18 stereo AAC tracks, the decision self-test, the plugin bridge, lock lifetime, local relay and both lamp settings across nine palette selections. The isolated native control harness exercised the five new previews, muted tuning, stale connection state, simulated inactivity and practice approval controls.

All 240 sampled Windows and Mac frames matched exactly after correcting the seeded shelf layout and sleeve drawing on Mac. The comparison used 48 frames per new scene, fixed nighttime and clear skies at 2×. Different animation clocks and local weather can make live windows look different.

## Scope

The radio uses 17 supplied MIDI files and one stereo 24 kHz PCM conversion. The Mac audio was encoded from the Windows instrument at half gain. Level comparisons used measurements. Playback tests were muted. The Windows SSH client used a simulated peer. No real approval, live gateway reply, unattended half-hour wait, publishing, installation or notarization was part of these checks.
