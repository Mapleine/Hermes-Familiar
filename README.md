# Hermes Familiar 1.4.1

Hermes-chan tends Moonleaf Library, a little pixel-art companion for [Hermes Agent](https://github.com/NousResearch/hermes-agent). She turns pages while you read, plays music and keeps a calico company. All 57 scenes and four radio stations work without connecting to Hermes.

[**Download 1.4.1**](https://github.com/Mapleine/Hermes-Familiar/releases/tag/v1.4.1) · [Changes](RELEASE-NOTES.md) · [Verification](VERIFICATION.md) · [Build and release](docs/Release.md)

## Open the library

Extract the ZIP first. The combined edition contains separate Windows and macOS folders. Keep your previous version until you have checked the new one.

- **Windows** — Launch **Hermes-chan.exe** with the Radio and Weather folders beside it. The unsigned app uses .NET Framework 4.8. For an existing installation with letters, close Familiar and any open letters, then run the new package’s `Update-Familiar.ps1 -InstallDir "C:\path\to\library"` in PowerShell. It verifies the companion and helper together. Keep its timestamped backup and use **Restore.cmd** with the app closed to roll back. The [Windows guide](docs/Windows.md) covers the controls, optional integration and earlier recordings.
- **macOS** — Quit the earlier Moonleaf and back up its app bundle. Open **Moonleaf.app** on an Apple silicon Mac running macOS 13 or later. This build is ad-hoc signed for local use. It has no Developer ID or notarization. If macOS blocks it, use a trusted local build. Right-click the room or use the menu bar portrait. To roll back, quit and reopen the saved app. Preferences remain in the MoonleafMini folder under Application Support.

## Controls on both platforms

| Gesture | Result |
| --- | --- |
| Drag the room | Move the library |
| Click the upper diamond | Cycle from 2× to 5× in whole steps on Windows, or 1× to 5× on macOS, and wrap when the next size will not fit |
| Click the diamond on the desk front | Cycle the eight palettes. Choose Follow the sky separately in the menu |
| Click the lamp, cat or cup | Toggle the light, give pats or take a tea break |
| Click the green triangle or pause bars | Start or stop the selected station |
| Click the brass tuning wheel or the scale above it | Advance one station, keeping the current power state |
| Scroll over the radio | Tune in either direction. The last station wraps to the first |
| Right-click → Animations → Computer use | Preview Pointing, Typing, Processing or Permission. Follow Hermes returns to automatic behavior |
| Right-click menu → CRT pixel filter | Optional subtle CRT-style scanline and soft-edge display filter for the room (off by default) |
| Right-click → Always on top on Mac, or Library → Keep on top on Windows | Toggle the floating library. The choice survives relaunch |

Try **Animations → On the shelf → Moonboy** to watch Hermes help a little rabbit collect three stars on her handheld.

Choose **Animations → Delegation** to meet Pip. On Windows, select **Summon Pip** in that submenu. Eight green orbs summon a tiny helper who types and passes notes to Hermes. To follow background tasks automatically, reload Hermes with the updated **moonleaf-cues** plugin or the macOS **moonleaf-desk** integration. Pip stays until the last child finishes. Approvals take priority while she works.

The radio starts silent. While playing, retuning starts track 01. Each of the four stations loops five original pieces in filename order. **Cometline Sessions** is Hermes-chan’s guest mix. The same C# synthesizer voices the scores live on Windows and renders them at build time for Mac. Mac plays stereo AAC and uses its own volume control. Custom MIDI folders, the weather mixer and the Windows updater remain Windows features.

## Letters and privacy

Try **Sample approval letter** on Mac or **Letters and sounds → Try a sample letter** on Windows. Deny, Approve once and This session are practice choices. They have no effect on Hermes.

A live letter can offer **This session** only when Hermes permits it. Read the displayed scope first. For computer use, that choice covers the same action and delivery mode across windows in that session. The Mac Hermes submenu can revoke listed grants for future actions. Already authorized input may finish. For other eligible commands, the host supplies the matching patterns. Permanent approval is unavailable. A missing prompt, expired request or unconfirmed answer should be checked in Hermes.

**Native Mac desk** uses an owner-only local Unix socket. No SSH login or separate console is required. With the optional moonleaf-desk plugin enabled, the listener appears after eligible local activity. Use the built-in Hermes prompt while waiting. The first valid answer wins. The desk trusts other processes running as your account. The older moonleaf-cues plugin is a separate optional command presenter. Leave it disabled if you already use only the desk. See [the integration notes](docs/Release.md#desk-compatibility) before updating a plugin.

## Project layout

The Git tree holds Windows C# in **src**, Swift/AppKit in **macos**, shared original scores in **Radio**, Windows sound loops in **Weather**, and the release tools in **tools**. The two renderers draw the same original integer-coordinate artwork. The table above defines shared behavior. ZIPs go in **dist**. Store installation backups and historical bundles outside Git.

Created by Maple with Astra, Aster and Hermes-chan at Moonleaf Atelier. See [LICENSE](LICENSE) for software and [ASSET-LICENSE.md](ASSET-LICENSE.md) for creative assets.
