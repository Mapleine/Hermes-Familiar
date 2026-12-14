# Hermes Familiar

A pixel-art desktop companion for [Hermes Agent](https://github.com/NousResearch/hermes-agent) on Windows.

<p align="center">
  <img src="previews/moonleaf.gif" width="448" alt="Hermes-chan reads a glowing book, has a bright idea, answers the phone and tends her flowers">
</p>

Meet **Hermes-chan**, the librarian of Moonleaf Library. When your agent researches a question, she gets out her magnifying glass. When it composes music, she puts on her headphones. Leave her to her own devices and you might catch her blowing bubbles or dreaming of more RAM.

**[Download Hermes Familiar for Windows](https://github.com/Mapleine/Hermes-Familiar/releases/latest/download/Hermes-Familiar-Windows.zip)** · [Browse releases](https://github.com/Mapleine/Hermes-Familiar/releases) · [Build from source](#rebuilding-and-verification)

- **44 animated scenes** respond to local activity, with five idle routines and a resident calico.
- **10 palettes** and a window that follows the time of day and the seasons.
- **Three radio stations** play 12 original MIDI pieces. Click the desk radio to listen.
- **Optional approval letters** let you review supported requests and approve once or deny.

## Getting started on Windows

Extract the portable ZIP, keep the Radio folder next to Hermes-chan.exe and double-click the executable. The app uses .NET Framework and is unsigned. It does not add a startup entry. You can tour the animations and listen to the radio without Hermes.

The companion watches the local Hermes log by default. For a different location, launch with `Hermes-chan.exe --log "path-to-agent.log"`. The portable build leaves the Hermes profile untouched.

### Optional Canary integration

The source package includes a plugin for tool-start cues and interactive approvals. Build the source first to create MoonleafLetter.exe. Back up the active profile configuration privately before editing. Copy the built `optional/moonleaf-cues` folder into the profile’s `plugins` directory. Add `moonleaf-cues` to the existing `plugins.enabled` list. To opt into interactive approvals on compatible versions, set `security.approval.transport` to `moonleaf` and `security.approval.transport_fallback` to `builtin`. These settings affect eligible requests across the profile. Restart Canary when convenient and check its log for registration. Keep personal settings, credentials and logs out of public repositories.

## Come play

Use **Close window** on the library taskbar button or **Alt+F4** to exit the companion and stop playback. Use **Hide in tray** in the companion menu to keep it running in the background.

| Gesture | What happens |
| --- | --- |
| Drag the library | Move between monitors |
| Click the walnut radio at the left end of the desk | Start the playlist or switch it off |
| Roll the mouse wheel over the radio | Tune the next or previous station |
| Click the diamond at the center of the desk front | Cycle the ten color palettes |
| Right-click → Palette | Choose a color scheme or Follow the sky |
| Right-click → Radio | Pick a station, see the track, skip forward or back, set the volume, or choose a MIDI folder |
| Right-click → Library size | Choose 2× (448 × 360), 3× (672 × 540), 4× (896 × 720), or 5× (1120 × 900) |
| Right-click → Letters | Set letter size, chime and chime volume |
| Tap the librarian, lamp or cat | Get a greeting, a snack break or a little cat interaction |
| Right-click → Preview a pose | Pick any of 44 scenes, grouped by activity |
| Right-click → Tour all animations | See each scene for 3½ seconds. A fresh cue ends the tour. |
| Right-click → Window sky or Weather | Choose a favorite, or return to Local clock and Seasonal |
| Right-click → Try a sample letter | Practice with harmless text. No result goes to Hermes. |
| Right-click → Show review reminders | Toggle the extra reminder for log-only approvals. This setting has no effect on direct approval requests. |
| Click the tray portrait or launch the app again | Restore the library |
| Right-click the tray portrait | Access the same menu, including Close the library |

The app remembers window and sky preferences in `%LOCALAPPDATA%\MoonleafMini\window.txt`. Pausing or hiding the mascot stops animation. When installed, the approval helper remains available even when the main library is closed.

## A change of colors

The original library is **Rosewood**. The other palettes are **Matcha grove**, **Blue porcelain**, **Sakura milk**, **Blackberry ink** **Harvest gold**, **Peacock tea**, **Lilac lemonade**, **Sea glass** and **Midnight festival**. Her wardrobe uses its own swatches and her smile stays pink. Letter accents follow the chosen palette.

**Follow the sky** gives you sakura at dawn, matcha by day, harvest gold at sunset and blackberry at night. The room follows the selected window sky. Letters use local time for this automatic setting.

## Moonleaf Radio

Click the radio once to tune in. The dial lights up and notes float out of the speaker. The radio starts off whenever the app opens. It continues through pauses, naps and tray mode, and stops when you click again, choose **Radio → Stop radio**, or close the library.

Choose a channel from the Radio menu or use the mouse wheel over the radio. If music is playing, changing the station starts its first track. If the radio is off, it remembers the station for next time. Each station loops independently. Watch the calico during a long listening session.

### 01 · Moonleaf · Town and tavern

| Track | Length | On the air |
| --- | --- | --- |
| 01 · Apricot Post | 1 min 06 s | A bouncy woodwind tune for the morning mail |
| 02 · Waltz of the Paper Birds | 1 min 12 s | Music box and flute trade a melody in three |
| 03 · Calico Cafe | 1 min 13 s | A lilting guitar, electric keys and little brushes |
| 04 · Lanterns on the Lake | 1 min 25 s | A slow six-eight lullaby over harp and strings |

### 02 · Skybound · Adventure and battle

| Track | Length | On the air |
| --- | --- | --- |
| 01 · Windmill Passport | 1 min 15 s | A first flight above the wheat fields |
| 02 · Brasswing Express | 1 min 09 s | A dash across the roofs of a moving train |
| 03 · Mothlight Ruins | 1 min 18 s | Lanterns bobbing in the dark |
| 04 · The Clockwork Orchard | 1 min 24 s | A little mechanical garden waking up |

### 03 · Neon Harbor · After-hours synth

| Track | Length | On the air |
| --- | --- | --- |
| 01 · Starboard Arcade | 1 min 18 s | Tokens and high scores by the sea |
| 02 · Blue Hour Tram | 1 min 35 s | A ride along the waterfront |
| 03 · Glass Elevator | 1 min 12 s | A race up the skyline |
| 04 · Last Ferry Home | 1 min 47 s | A quiet trip back across the bay |

These are original compositions. The default playlist is the **Radio** folder beside the executable. Keep them together when moving the app. To try your own collection, choose **Radio → Choose MIDI folder**. Files ending in `.mid` and `.midi` play in filename order and loop. Use leading numbers to set the order. Stop and restart the radio to rescan after adding songs. Selecting a built-in station switches away from the custom folder. Choose **01 Moonleaf** to return to the original playlist. The two other stations have their own subfolders in **Radio**. The separate MP3s are listening copies.

The built-in stereo synthesizer streams audio locally. It uses a small set of timbres, so a MIDI file may sound different from a full General MIDI module. It supports Standard MIDI formats 0 and 1 with beat-based timing, tempo changes, programs, sustain, velocity, volume, pan, expression and pitch bend. Unsupported or damaged files are skipped. It looks in the selected folder only, up to 4,096 files. Individual tracks are limited to 8 MiB, 256 tracks per file, 300,000 events and one hour. If playback stops, check the Radio menu for status and reselect a local folder.

## Music cues

Moonleaf automatically recognizes music tools, score formats and common music code in bounded excerpts from file edits, patches and command arguments. Only a fixed animation signal leaves the plugin. Generic writing and thinking events keep a composing cue on screen for up to 28 seconds. She cycles through the three performances every six seconds while composing. Other activities, errors and approvals can interrupt her.

For projects using opaque scripts, right-click and select **Music studio for this session**. This treats all ordinary thinking and writing as composing until you uncheck the menu item or exit the companion. It has no effect on radio playback or Hermes itself.

## The book of poses

![A selection of library palettes, outfits and activities](previews/palettes.png)


| Activity | First scene | Second scene | Third scene |
| --- | --- | --- | --- |
| Idle | Shelf watch | Paper crane | Butterfly |
| Reading | Page turn | Ancient scroll | Starlight grimoire |
| Researching | Magnifying glass | World atlas | Stargazer |
| Thinking | Star chart | A bright idea | Magic abacus |
| Downloading | Letter chute | Parcel post | Bottled starlight |
| Writing | Quill | Typewriter | Wax seal |
| Composing | Piano | Mixing desk | Conductor |
| Awaiting approval | Sealed letter | Hourglass | Library hotline |
| Turn complete | Confetti | Gold medal | Bouquet |
| Error | Ink spill | Paper avalanche | Tangled yarn |
| Resting | Desk nap | Star pillow | Digital dreams |
| Tea break | Tea | Cookie break | Strawberry cake |
| Cat pats | Cat pats | Ribbon chase | Fish treat |
| Greeting | Wave | Flying kiss | Welcome bow |

Idle also includes **Windowsill garden** and **Bubble wand**. Open **Preview a pose → Idle** to see all five. In **Resting → Digital dreams**, she starts with a randomly chosen RAM module, document, key, floppy disk or terminal and cycles through the others as she sleeps.

Her performances rotate on repeated visits and during long activities. Blinking, cat-tail flicks, steam and sky effects continue independently. She puts her headphones on for all three music scenes. Music-tool activity and the radio are independent. Hermes can put on her headphones without starting audio. The download meter is decorative, and confetti marks a normal turn ending.

**Sky** follows the local computer clock. Dawn begins at 5:30 am, daylight at 8 am, sunset at 5 pm, and night at 7:30 pm. The moon sometimes has a shooting star for company.

Watch for a ladybug in Windowsill garden and a sleigh crossing the window in December. The Library hotline is an animated prop. Use the letter buttons for approval decisions.

**Seasonal weather** is a local simulation. Every 20 minutes the library picks a sky with a 40% chance of the season's special effect, 30% clear, 17% rain and 13% clouds. Spring brings petals, summer fireflies, autumn maple leaves, and winter snow. The seasons follow Northern Hemisphere months. There are no location lookups or weather service calls. Every effect is confined to the panes of the enlarged window.

## A letter from Hermes

Use **−** and **+** in the upper right of an open letter, or press **Ctrl + minus** and **Ctrl + plus**. The app remembers the selected size from 100% through 250% in 25% steps, with a default of 150%. The actual window is capped at the available screen space.

**Letters → Chime** offers Maple bells, Felt piano, Bamboo drops, Stardust and Silent. Selecting a sound previews it. The default is Maple bells at 35% of its soft maximum. The chime and radio have independent volume controls. Neither changes Windows volume. The companion and approval helper share these preferences in `%USERPROFILE%\AppData\Local\MoonleafMini\sound.txt`.

Canary's `register_approval_transport` interface can replace the usual presenter for eligible command and code approvals across this profile. The helper opens next to the library or near the screen edge if the library is closed. Drag its top bar to move it. Read both the command and reason, and scroll for longer text. The host redacts sensitive values, but details may still be private.

- **Review in Hermes** brings Canary forward for context. The letter stays open and the countdown continues. Return to the letter to make your decision.
- **Approve once** is for that one request only. The button becomes available after a brief delay to reduce accidental clicks.
- **Deny**, Escape, closing the letter, or letting the countdown expire grants no permission.
- If the helper cannot be opened or the plugin is unavailable, Hermes can return to its built-in prompt. An explicit denial is final for that request.
- The choice is bound to the request ID and digest. Hermes validates the answer and retains control of policy and timing. The plugin offers no permanent or session-wide approval.
- Other requests, including some tool permissions and clarification questions, can still use Hermes's own interface. If the letter only shows **Later** and **Review in Hermes**, the companion saw a log entry without an actionable request. Use the waiting conversation in Hermes for these decisions. The Windows notification settings are unchanged.

The plugin starts a dedicated copy of the letter window from its own folder. It uses private redirected process streams for host-provided display fields and the reply. Requests are never put on the command line or in a temporary file. No listener port or dashboard credentials are used. Only one direct approval is shown at a time, and queued requests retain their own deadlines.

**Returning to the original presenter.** Set `security.approval.transport` to `builtin` in the profile configuration and restart Canary. You can keep the tool cues. To remove the integration entirely, also remove `moonleaf-cues` from `plugins.enabled` and remove just the `moonleaf-cues` plugin directory while Hermes is closed. Restoring the entire backup would also undo any later config edits.

## Activity observation

The app starts at the end of `logs\agent.log` and checks new records about twice a second. It uses `HERMES_HOME` if set, then the Windows Hermes data directory, then the user profile's `.hermes` directory. To select a specific profile after closing the companion, run `.\Hermes-chan.exe --log "D:\MyProfile\logs\agent.log"`. The menu reports file availability and cue count. Activity from concurrent sessions is combined.

Log entries can contain private text. The companion checks bounded record prefixes locally. It does not save conversations, access the session database, or open network connections. The plugin also observes authorized tool starts, classifying names, music file paths and a bounded portion of command text in the Hermes process. Only a fixed activity signal is sent for these hints. Music detection includes MIDI, OpenUtau, MuseScore, LilyPond and several other tools. A generic command can be ambiguous and cues can overlap. Without the plugin, many tools are only named when they finish.

## Integration notes

I checked the installed Windows Canary build **26.1213.6.5224** and its actual log records. The companion also works as a log-only observer if the plugin is removed.

| Interface examined | What it offers and why it matters |
| --- | --- |
| Gateway hooks in `gateway/hooks.py` | A `HOOK.yaml` and Python handler receive gateway, session and agent lifecycle events including `agent:start`, `agent:step` and `agent:end`. Loading a handler changes the running setup and steps alone do not identify every tool. |
| Plugin hooks in `hermes_cli/plugins.py` and `plugins_context.py` | `register_hook` exposes model hooks and tool events. `pre_tool_call` can affect execution. Tool hints use the observational `on_tool_start` hook after authorization. `post_tool_call` can provide outcomes. |
| Desktop events and built-in pets | `gateway/run_turn_progress.py` publishes tool lifecycle events to session viewers. Viewer payloads can include arguments. `agent/pet/state.py` maps broader signals to built-in poses. The independent window avoids viewer credentials and pet installation. |
| [Runs API](https://github.com/NousResearch/hermes-agent/blob/main/website/docs/user-guide/features/api-server.md) | `GET /v1/runs/{run_id}/events` offers a structured event stream for a known run. It requires an API setup and run identity. The companion never starts a run or opens a port. |
| [Programmatic integration](https://github.com/NousResearch/hermes-agent/blob/main/website/docs/developer-guide/programmatic-integration.md) | An application creating an `AIAgent` can provide tool-start and progress callbacks. Those callbacks belong to that instance and do not attach to the user's existing Desktop agent. |
| Existing log | The installed build writes turn context, API calls, tool outcomes, approvals and turn endings. This gives useful coverage without installing a hook. Record formats may change across versions. |

## From the first sketchbook

<details>
<summary>Watch the original miniature library in motion</summary>

![Early animation reel of Hermes-chan before the library expansion](previews/first-library.gif)

This early version predates the larger window, desk radio and palette collection.

</details>

## Rebuilding and verification

Clone this repository or extract the source ZIP and run `Build.ps1` from Windows PowerShell or PowerShell 7. It builds the companion and copies the same binary to the plugin helper location in the source folder. This does not install or enable anything in Hermes. Run `Test.ps1` with Python 3 available to check the parser, bridge and rendering. The test log is temporary.

The 12 MIDI scores are in `Radio`. Their generators are `score.py` and `stations.py`. Running `python stations.py` in an extracted source folder writes all three stations. Rebuilding the app does not regenerate the music. The drawing and window code is under `src`. The plugin source lives in `optional/moonleaf-cues`. The frame exporter and preview encoder are `render.cs` and `gif.py`. The GIF is a staged selection of scenes with example skies and a uniform preview speed. The companion renders directly to a reused pixel buffer at around 3 to 8 frames per second.

Testing covered the 44 scenes, window controls, log rotation, overlapping approvals, real named event signals, and plugin registration in a separate Canary test profile. Practice requests used Canary's installed transport contract. A timed letter expired with a denial. Mismatched or broader replies could not authorize the sample. The playback checks covered start, stop, skipping, advancing, looping and switching stations during playback and while stopped. The drawing checks included all ten palettes and 1,408 frames with checks for two hands and opaque pixels behind the desk. A separate sample letter exercised all seven zoom settings. The weather test compared indoor pixels across 216 variations. No real approval was sent in these tests.
