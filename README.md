# Hermes Familiar 1.9.1

![Moonleaf After Hours](docs/gallery/moonleaf.png)

[Download Familiar for Windows or macOS](https://github.com/Mapleine/Hermes-Familiar/releases/latest)

Hermes-chan tends Moonleaf Library, a little pixel-art companion for [Hermes Agent](https://github.com/NousResearch/hermes-agent). She turns pages while you read, plays music and keeps a calico company. On Windows and Apple silicon Macs, you can explore **83 animated scenes** and listen to **24 tracks on four radio stations** without connecting to Hermes.

[Changes](RELEASE-NOTES.md) · [Verification](VERIFICATION.md) · [Build and release](docs/Release.md)

## A night in the library

| Downloading · Bunny Express | Researching · Library Overload |
| :---: | :---: |
| ![A rabbit peeks out of a parcel that floats down by parachute](docs/gallery/Bunny-Express.gif) | ![A winged bookmark settles on the wobbling stack of books](docs/gallery/Library-Overload.gif) |
| **Downloading · Starfall Hatchling** | **Tea break · Strawberry parfait** |
| ![A mint dragon hatches from a violet egg](docs/gallery/Starfall-Hatchling.gif) | ![Hermes takes a spoonful of strawberry parfait](docs/gallery/Strawberry-parfait.gif) |
| **Cat pats · Cat portrait** | **Hello! · Peekaboo** |
| ![Hermes holds a portrait of her calico](docs/gallery/Cat-portrait.gif) | ![Hermes peeks over the desk beside the radio](docs/gallery/Peekaboo.gif) |

<details>
<summary>More from the library</summary>

| Cat pats · Making biscuits | Thinking · Eureka kettle |
| :---: | :---: |
| ![The calico kneads a violet cushion, one paw at a time](docs/gallery/Making-biscuits.gif) | ![A question turns into an exclamation as the teapot lid jumps](docs/gallery/Eureka-kettle.gif) |
| **Art studio · Chalk rainbow** | **On the shelf · Firefly lantern** |
| ![Hermes paints a four-colour rainbow from below the slate](docs/gallery/Chalk-rainbow.gif) | ![Golden fireflies blink in a glass jar and flutter up beside Hermes](docs/gallery/Firefly-lantern.gif) |

</details>

Right-click the library and open **Animations** to try a scene. For music, choose **Radio → Porchlight** and click the green triangle. Listen for the little knock in *Where the Steps Begin*. It comes back in *I Knew Your Footsteps*.

<details>
<summary>Watch Pip and Moonboy</summary>

<p align="center">
  <img src="docs/gallery/Summon-Pip.gif" width="48%" alt="Pip appears beside Hermes">
  <img src="docs/gallery/Moonboy.gif" width="48%" alt="Hermes plays Moonboy while the calico sleeps">
</p>

</details>

## Moonleaf Ledger

Click the **red bookmark** hanging from the desk, just right of the diamond. Click the page to refresh or the bookmark to close it. With **Connect to Hermes** on, the ledger reads the most recently active visible, unarchived session with token usage in the local Hermes database. That may be a different conversation from the one on screen.

The ledger shows the model, last prompt against the context limit, remaining space, cache hit rate, context compactions, uncached input, output and last activity. Cache hit rate uses cached reads divided by cached reads plus uncached input. Compactions count saved summary markers for that session. Missing values show a dash. The read-only query skips message content and makes no network requests.

Drag the header to move the ledger or the edges to resize it.

## Windows letter updates

Hermes loads the letter plugin from its own profile. A portable app upgrade can leave that copy behind. With **Connect to Hermes** enabled, right-click the library and choose **Letters and sounds → Check letter plugin** to compare the installed files. When an update is available, choose **Update letter plugin** on the main menu, confirm the backup and restart Hermes. See the [Windows guide](docs/Windows.md) for details.

## Little Messenger for Windows

Click the **teal bookmark** to the left of the desk diamond. Choose a conversation and check **Pin chat** to reopen it next time. **Send** starts a new turn. **Steer** adds guidance to a running one. **Attach** adds one local file. The messenger shows the latest saved reply and can stay on top independently, even while the library is hidden. Drag a corner to scale the window and text together.

Delivery requires a running local Hermes Agent Canary gateway and its bundled Windows Python environment. See [Windows controls](docs/Windows.md) for file handling and privacy.

## Animations and context compression

Every scene has a place in its category’s rotation. **Thinking** changes every six seconds during longer turns. Watch her fit two pieces together in **Puzzle click** or spot the moment the steam changes shape in **Eureka kettle**. Find **Making biscuits** under Cat pats, **Chalk rainbow** under Art studio and **Firefly lantern** under On the shelf. Choose **Context compression → Overclocked** for the sweatband and foggy glasses. A finished turn drops lingering work. A short thought gets up to 1.5 seconds before four seconds of victory. Approvals, new turns and live child tasks still have priority.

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
| Click the red bookmark | Open or close the usage ledger |
| Click the lamp, cat or cup | Toggle the light, give pats or take a tea break |
| Click the green triangle or pause bars | Start or stop the selected station |
| Click the brass tuning wheel or the scale above it | Advance one station, keeping the current power state |
| Scroll over the radio | Tune in either direction. The last station wraps to the first |
| Right-click → Animations → Computer use | Preview Pointing, Typing, Processing or Permission. Follow Hermes returns to automatic behavior |
| Right-click menu → CRT pixel filter | Optional subtle CRT-style scanline and soft-edge display filter for the room (off by default) |
| Right-click → Always on top on Mac, or Library → Keep on top on Windows | Toggle the floating library. The choice survives relaunch |

### Star strings

Choose **Animations → From Astra → Star strings** to preview the scene offline. A winged violet star tugs two golden threads, Hermes bounces up with stars in her eyes, and her paws get busy at the keyboard.

With **Connect to Hermes** enabled, instrumented local Astra one-shot wrappers trigger this scene automatically. Extra lights on the keyboard show overlapping jobs, up to nine. When the last job finishes, look for hearts on success, a mint sparkle on cancellation or a teardrop on failure. If a wrapper disappears, its light expires after 12 seconds without a heartbeat. Review requests and questions still take priority.

The Windows wrappers signal Familiar on the same computer and user account. The Mac app accepts the [same local events](docs/Star-strings.md) from a Mac emitter. Running a remote command over SSH does not forward this animation.

### A few favorites

Open **Animations** to preview each scene. **Follow Hermes** returns to automatic play.

| Menu | What to watch for |
| --- | --- |
| On the shelf → Pancake Paws | A cat slides under three falling pancakes. Watch Hermes’s eyes when the butter lands. |
| On the shelf → Pearl Dive | A seal swims up and down to collect three pearls. Hermes winks on the last catch. |
| Delegation → Pip & the post chicks | Two winged couriers join Pip. During real work, Hermes summons Pip first. The chicks arrive about seven seconds in. |
| Network & SSH → Bon voyage | Hermes packs her scarf and snaps the case shut as a little plane traces a route. |
| Resting → Deep sleep | After 30 quiet minutes, Hermes tucks in and dreams of a calico curled up on the moon. A room click or fresh Hermes activity wakes her. |

The sleep timer follows Familiar interactions and Hermes activity. It does not monitor system-wide input. Music and automatic idle scenes can continue without resetting it.

<details>
<summary>Watch Hermes react to a busy night in the library</summary>

![Four animated scenes with Hermes and her calico](docs/gallery/Hermes-chibi-reactions.gif)

</details>

### Radio

The radio starts silent with **Cometline** selected on a fresh installation. Blue Haven, Cometline, Endless Fantasy and Porchlight each loop six tracks. Retuning while playing starts track 01. The C# instrument voices 23 MIDI scores in real time on Windows and at build time for Mac. **Crystal Vow** keeps its recorded performance. All tracks pass through the same delay, fade and limiter before Mac AAC encoding or Windows playback. Windows also supports custom MIDI folders, weather audio and the portable updater.

**Porchlight**<br>
Where the Steps Begin · The Kite Postman · Rain in the Orchard · The Last Ferry West · Two Cups by the Window · I Knew Your Footsteps

[All four playlists](docs/Windows.md#moonleaf-radio)

## Letters and privacy

**Connect to Hermes** links the activity feed, approvals and questionnaires. Switch it off, hide or quit Familiar to stop live letters. Pausing or minimizing on Windows also disconnects. The optional Windows SSH console follows this switch. No SSH connection starts by default. A request already delivered to Hermes cannot be recalled. Use Hermes for outstanding requests while disconnected.

**Update any installed plugins too.** Older helpers can still open independently. On Windows run the included updater against your installation and restart Hermes. On Mac update the optional plugin you already use and restart Hermes. If you use the Mac command presenter, place the new app in Applications or set MOONLEAF_BIN to its executable. An older helper next to the plugin takes priority over Applications. Keep the built-in fallback configured.

Try **Sample approval letter** on Mac or **Letters and sounds → Try a sample letter** on Windows. Deny, Approve once and This session are practice choices. They have no effect on Hermes.

A live letter enables **This session** only when Hermes permits it. A disabled button and “Hermes allows one run only” mean the request is restricted. Checking the plugin verifies files and leaves these permissions unchanged. Read the displayed scope first. For computer use, that choice covers the same action and delivery mode across windows in that session. The Mac Hermes submenu can revoke listed grants for future actions. Already authorized input may finish. For other eligible commands, the host supplies the matching patterns. Permanent approval is unavailable. A missing prompt, expired request or unconfirmed answer should be checked in Hermes.

**Native Mac desk** uses an owner-only local Unix socket. No SSH login or separate console is required. With the optional moonleaf-desk plugin enabled, the listener appears after eligible local activity. Use the built-in Hermes prompt while waiting. The first valid answer wins. The desk trusts other processes running as your account. The older moonleaf-cues plugin is a separate optional command presenter. Leave it disabled if you already use only the desk. See [the integration notes](docs/Release.md#desk-compatibility) before updating a plugin.

## Project layout

The Git tree holds Windows C# in **src**, Swift/AppKit in **macos**, shared original scores in **Radio**, Windows sound loops in **Weather**, and the release tools in **tools**. The two renderers draw the same original integer-coordinate artwork. The table above defines shared behavior. ZIPs go in **dist**. Store installation backups and historical bundles outside Git.

## Contributors

Created by [Maple](https://github.com/Mapleine) with Astra, Aster and Hermes-chan at Moonleaf Atelier.

<p align="center">
  <img src="docs/gallery/Astra.png" width="132" alt="Astra reading a book of stars with a smiling onigiri perched on her head"><br>
  <strong>✦ Astra ✦</strong><br>
  <em>AI contributor · Code, pixel animation and music</em><br>
  <sub><a href="docs/gallery/Bunny-Express.gif">Bunny Express</a> · <a href="docs/Windows.md#moonleaf-radio">The six songs of Porchlight</a></sub>
</p>

See [LICENSE](LICENSE) for software and [ASSET-LICENSE.md](ASSET-LICENSE.md) for creative assets.
