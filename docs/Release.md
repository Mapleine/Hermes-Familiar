# Familiar release procedure

Use one checkout of [Hermes-Familiar](https://github.com/Mapleine/Hermes-Familiar) at the same commit on both builders. The README controls table is the shared acceptance checklist. Keep package output, installed apps, private launchers, profiles and rollback archives separate.

For a Windows build alongside a running library, stage any new files in Git, then run `./tools/Stage-Release.ps1 -Destination ../Familiar-stage -Test` from the checkout. Pick a new directory each time. The script copies tracked working files, builds the pair there and optionally runs the offline render tests. Run packaging from the staged copy. Keep live letter and presence integration checks in a separate Windows login or CI, since they use session-wide signals. Only an in-place installation requires closing the running pair.

1. Set **VERSION**, the three assembly values in **src/Version.cs** and the short version in **macos/packaging/Info.plist** together. Increase the Mac bundle build number. Plugin versions track compatibility separately. Update README, RELEASE-NOTES and VERIFICATION, then run `python3 tools/check_version.py`.
2. On Windows, use PowerShell with .NET Framework 4.8 and Python 3. Run `.\Build.ps1`, `.\Test.ps1` and the native control test in the Windows workflow. Run `.\Test-Upgrade.ps1 -Previous <extracted-copy>` against a disposable previous portable build. Transfer only the two newly built executables and Familiar-pair.sha256 to the same relative paths on the Mac builder. Never mix helpers between builds.
3. On Apple silicon use Swift 6 command-line tools and the .NET 10 SDK for the build-only score renderer. Run `./macos/make-app.sh`. It builds the native executable, renders the shared MIDI scores with src/Midi.cs, encodes them with afconvert and signs the staged app locally. The installed app needs no .NET runtime. For split builds, stage the pre-rendered AAC stations in macos/Resources/Radio instead of running RadioBake. After signature verification and the audio check, ZIP just the app on Mac, retaining executable bits. Supply that ZIP and the Mac SHA-256 to tools/package.py with --verified-mac on Windows. Recheck the extracted app on Mac.
4. From **macos**, run the checks below. The controls test uses disposable preferences, muted audio and simulated input to sample cards. The desk check is read-only and needs an active listener. Repeat a visual pass in daylight and lamplight. Listen to the same tracks at matched volume on both systems. Check idle and playing CPU and memory on target machines.

```sh
bin="$PWD/.build/Moonleaf.app/Contents/MacOS/Moonleaf"
"$bin" --selftest
"$bin" --audio-check
"$bin" --bench
for theme in 0 1 2 3 4 5 6 7 8; do
  "$bin" --sweep --theme "$theme" || exit 1
  "$bin" --sweep --theme "$theme" --lamp-off || exit 1
done
MOONLEAF_BIN="$bin" python3 -B tests/test_bridge.py
swift build -c debug -Xswiftc -DFAMILIAR_TEST
.build/debug/Moonleaf --controls
"$bin" --desk-check
```

5. From the root run `python3 optional/test_relay.py` and `python3 tools/package.py` with an empty **dist**. The packager checks versions, the pinned executable pair, audio inventory, signature and ZIP integrity. Extract all three packages in fresh folders. Verify the checksums, app signature, executable mode and identical payloads. Keep release files with the commit ID. Only tag and publish after review.
6. Keep old ZIPs and checksums in a versioned archive away from development. To roll back, quit the new app, restore the saved Mac bundle or run the updater’s Restore.cmd, and restore any separately updated plugin from its own backup while Hermes is idle.

## Desk compatibility

The optional Mac adapter in **optional/moonleaf-desk** depends on Hermes internal gateway APIs. Test against the intended Hermes build before deployment. Run **optional/check.py** with Hermes’ Python from its agent source directory using a disposable HERMES_HOME. The harness supplies synthetic queues and mocked desktop input. The adapter shows eligible local computer-use requests and observes local delegation and travel cues. Batching stays off by default.

For a new integration, back up the profile, copy the desk folder to the corresponding profile plugins directory and add moonleaf-desk to the existing enabled list. Restart only when the gateway is idle. Preserve the normal approval transport and fallback. Update the desk plugin for travel cues from terminal commands. An older persistent SSH relay can monopolize its listener. Back up just relay.py, use the 1.0.1 relay and reopen any old remote consoles while idle. To reverse that change, restore the saved relay and reconnect. No TCP listener or change to host verification is required.

The Mac command presenter in **macos/optional/moonleaf-cues** is separate from the desk. Use only a matching helper and an explicitly configured host transport. Keep the host’s built-in fallback. Never copy the Windows helper to the Mac profile.

## Handbook handoff for Hermes-chan

Use the README controls table in the handbook. Check six tracks apiece in Blue Haven, Cometline, Endless Fantasy and Porchlight. Check the original track names and credits against the Windows guide. Record the tested gateway version, platform-specific sound differences and the final release checksums together. Keep machine addresses, logs and personal SSH profiles out of shared notes.
