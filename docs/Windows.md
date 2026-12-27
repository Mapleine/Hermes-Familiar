# Familiar on Windows · 1.9.1

## Getting started on Windows

Extract the portable ZIP, keep the Radio and Weather folders next to Hermes-chan.exe and double-click **Hermes-chan.exe**. This is the only program you launch. If you install the optional plugin, Hermes starts MoonleafLetter.exe on demand. The app uses .NET Framework and is unsigned. It does not add a startup entry. You can tour the animations and listen to the radio without Hermes.

The companion watches the local Hermes log by default. For a different location, launch with `Hermes-chan.exe --log "path-to-agent.log"`. The portable build leaves the Hermes profile untouched.

### Upgrading a curated installation

**Already extracted a portable build?** Hermes keeps a separate plugin in its profile. With **Connect to Hermes** enabled, Familiar checks those files at launch. Right-click the library and choose **Letters and sounds → Check letter plugin** to see the installed versions and recheck. **Matched** refers to the files on disk. A running Hermes process may still have the previous version loaded.

When the main menu offers **Update letter plugin**, finish open letters, select the update and confirm the profile path. The app carries its matching helper and Python files inside the executable. It backs up the previous files in the profile’s `backups\moonleaf-cues-…` folder, replaces and verifies the three files, and rolls back a failed replacement. Restart Hermes afterwards. This checks recognized Windows installs only. An absent plugin, an unfamiliar plugin source, a newer helper or an explicit `--log` overrides automatic detection. Review custom installations manually. The update leaves settings alone.

**To update the complete portable folder**, close Familiar and finish any open letters. From a separately extracted build, run `./Update-Familiar.ps1 -InstallDir "C:\path\to\installed\library"` in PowerShell. The updater looks for `plugins\moonleaf-cues` under `HERMES_HOME`, then the default Windows profile if no override is set. Use `-PluginDir` for a different plugin location. It checks the build’s paired SHA-256 hashes and synchronizes the portable and installed helpers automatically, even if the installed helper is missing. Without an installed plugin it updates only the portable library. Use this updater for every upgrade. Copying just the main executable skips helper synchronization. The rollback backup preserves the previous radio collection and any recognized original preview archive under `before\Radio`. Keep this backup if you want those recordings. Unknown tracks block the update. Keep any additional personal tracks separately. Configuration and preferences stay in place.

For rollback, close Familiar and finish any open letters, then double-click **Restore.cmd** inside the timestamped **Familiar-backup** directory under the installed library. Rollback checks for changed files before restoring. Restart Hermes when convenient to reload Python cue changes. Each new approval starts the helper from disk.

### Optional Canary integration

The portable package includes the optional moonleaf-cues plugin for tool-start cues, approvals and clarification letters. When using the source ZIP, build it first to create MoonleafLetter.exe. Back up the active profile configuration privately before editing. Copy the built `optional/moonleaf-cues` folder into the profile’s `plugins` directory. Add `moonleaf-cues` to the existing `plugins.enabled` list. To opt into interactive approvals on compatible versions, set `security.approval.transport` to `moonleaf` and `security.approval.transport_fallback` to `builtin`. These settings affect eligible requests across the profile. Restart Canary when convenient and check its log for registration. Keep personal settings, credentials and logs out of public repositories.

## Come play

Use **Close window** on the library taskbar button or **Alt+F4** to exit the companion and stop playback. Use **Hide in tray** in the companion menu to keep it running in the background.

| Gesture | What happens |
| --- | --- |
| Drag the library | Move between monitors |
| Click the green triangle or pause icon | Start the playlist or switch it off |
| Click the brass dial | Tune the next station without changing power |
| Roll the mouse wheel over the radio | Tune the next or previous station |
| Click the diamond at the center of the desk front | Cycle the eight color palettes |
| Right-click → Library → Palette | Choose a color scheme or Follow the sky |
| Right-click → Radio | Pick a station, see the track, skip forward or back, set the volume, or choose a MIDI folder |
| Click the upper diamond | Cycle through 2× to 5× in whole steps, skipping sizes larger than the work area |
| Right-click → Library | Set size, palette, lamp, window sky, CRT pixel filter or Keep on top |
| Right-click → Letters and sounds | Set letter size, chimes, jingles and review reminders, or try sample letters and questions |
| Tap the desk lamp | Dim the room or switch the lamp back on |
| Tap the librarian, teacup or cat | Get a greeting, snack break or cat interaction |
| Right-click → Animations | Preview a pose, pause animation, follow Hermes or tour all 83 scenes |
| Right-click → Weather | Set the weather or return to Seasonal, adjust volume or toggle weather sound |
| Click the tray portrait or launch the app again | Restore the library |
| Right-click the tray portrait | Access the same menu, including Close the library |

The app remembers window and sky preferences in `%LOCALAPPDATA%\MoonleafMini\window.txt`. Pausing or hiding the mascot stops animation. **Connect to Hermes** controls log activity, tool cues, live approvals and questionnaires. Hiding, minimizing, pausing, closing or disconnecting the library stops forwarding. New approvals can use the configured built-in fallback. Check unanswered questions in Hermes. **Show review reminders** only controls log-based reminders. A log-only reminder waits 1.5 seconds for the live letter window and duplicate handoff or wait log entries are suppressed.

For an existing Mac desk setup, replace the old standalone console with the optional one in this package. Start it from the Windows folder with **python optional/MacDesk.py your-ssh-alias**. An identity file may follow the host. It needs Python 3 with Tk, a known SSH host and the bundled relay installed with the Mac desk plugin. It waits for a connected library before starting SSH, drops queued answers on disconnect and reconnects on return. Close the console to stop reconnecting. No machine address or key ships in the package.

## Ledger and recent conversations

Click the red bookmark to open the resizable usage ledger. Both the ledger and Messenger have draggable headers and built-in window controls. They scale to the display. The ledger compares the latest prompt to the model’s context limit. Cache hits use cached reads divided by cached reads plus uncached input. Context compactions count saved summary markers for that session. The ledger reads no message text. Click the page or press F5 to refresh. **Library** closes this panel and brings the room forward.

With **Connect to Hermes** on, click the teal bookmark or choose **Hermes messenger** from the tray or room. Pick a recent conversation. **Pin chat** remembers its exact ID in the local MoonleafMini preferences. Changing the selection temporarily lets you use another chat. Pin that one to replace the previous pin. The picker locks while a draft or file is present.

The pane checks the latest saved reply every four seconds, up to 16,000 characters. Enter adds a line. Ctrl+Enter or **Send** starts a turn when idle. **Steer** guides a running turn. If another submission wins a race, Send may queue behind it. A changed turn requires a fresh check. If delivery is uncertain, check Canary before retrying. Familiar never retries automatically. **Open Hermes** activates Canary without switching its selected conversation.

**Attach** selects one file. **Remove** clears it before delivery. Supported images, audio and video are staged in the Hermes media cache at submission. Other files use a quoted local @file reference and are subject to Hermes file access rules. Keep the original available. Share only files suitable for your selected model and chat. Drafts are held in memory and discarded when the messenger closes. Submitted messages and files follow Hermes storage and provider settings.

Drag any corner to scale the window. **Always on top** is independent of the room. **Library** brings the room back. Hiding the room leaves the messenger open while approval forwarding stops. Pause, disconnect or exit to close the messenger. Already submitted work can continue. This Windows feature uses the newest bundled Canary runtime under the local Hermes installs folder. It contacts an existing loopback gateway and never starts one.

The ledger continues to show the latest session with usage. The chat picker does not redirect the ledger, log feed or approval letters. For a separate profile launch Familiar with --log pointing at that profile's logs/agent.log. Both panels use state.db in the parent profile folder.

## A change of colors

**Moonleaf** keeps the original library. Choose **Rosewood**, **Periwinkle**, **Antique**, **Seabreeze**, **Honeydew**, **Starlight** or **Patisserie** for different textiles, glass and accents. The writing desk and radio use their own wood finishes. Older settings migrate to the closest new color family. The original default stays Moonleaf.

**Follow the sky** is an automatic setting. It selects Periwinkle at dawn, Honeydew by day, Rosewood at sunset and Starlight at night. The room follows the selected window sky. Letters use local time for this automatic setting.

![Eight palettes and four times of day](../previews/palettes.png)

## Moonleaf Radio

Click the green triangle to tune in. The dial lights up and notes float out of the speaker. The radio starts off whenever the app opens. It continues through pauses, naps and tray mode, and stops when you click again, choose **Radio → Stop radio**, or close the library.

Choose a channel from the Radio menu or use the mouse wheel over the radio. If music is playing, changing the station starts its first track. If the radio is off, it remembers the station for next time. Each station loops independently. Watch the calico during a long listening session.

Each channel uses its matching folder under **Radio**. Track numbers follow filename order. New installations start on Cometline. Previous Cometline Sessions choices map to Cometline. Moonleaf Radio and Blue Harbor map to Blue Haven. Astral Circuit maps to Endless Fantasy.

| Channel | Playlist |
| --- | --- |
| 01 · Blue Haven | Pioneer Horizon · Waltz of the Paper Birds · Kitepost Express · The Skywhale Ferry · Mothlight Ruins · Crystal Vow |
| 02 · Cometline | Starfall Foundry · Cobalt Bazaar · Velvet Observatory · Marmalade Market · Cloudsea Customs · Cometline Home |
| 03 · Endless Fantasy | Ashlight Procession · Azure Meridian · Reprise · Crimson Vanguard · The Sleeping Compass · A Light Left On |
| 04 · Porchlight | Where the Steps Begin · The Kite Postman · Rain in the Orchard · The Last Ferry West · Two Cups by the Window · I Knew Your Footsteps |

Crystal Vow uses 24 kHz stereo 16-bit PCM in a canonical WAV container. For a personal collection choose **Radio → Choose MIDI folder**. Stop and restart playback to rescan. Selecting a station returns to its bundled tracks.

The built-in stereo synthesizer streams audio locally. It uses a small set of timbres, so a MIDI file may sound different from a full General MIDI module. It supports Standard MIDI formats 0 and 1 with beat-based timing, tempo changes, programs, sustain, velocity, volume, pan, expression and pitch bend. Unsupported or damaged files are skipped. It looks in the selected folder only, up to 4,096 files. Individual tracks are limited to 8 MiB, 256 tracks per file, 300,000 events and one hour. If playback stops, check the Radio menu for status and reselect a local folder.

## Music cues

Moonleaf automatically recognizes music tools, score formats and common music code in bounded excerpts from file edits, patches and command arguments. Only a fixed animation signal leaves the plugin. Generic writing and thinking events keep a composing cue on screen for up to 28 seconds. She cycles through the four performances every six seconds while composing. Other activities, errors and approvals can interrupt her.

## Learning and reflection

Open **Animations → Learning and reflection**. Window light sweeps across both lenses in Deep reflection and Skill sparks. Memory tools still bring out the card drawer, now under **Animations → On the shelf → Memory index**. The constellation visits Star pillow. Watch Desk nap for a bubble that pops into a tiny heart.

The **Art studio** group covers image generation, pixel art and 3D work. **Completion jingle** has four tunes, a volume control and a Silent setting. A background review finishing does not play a second jingle.

## The book of poses

Open **Animations → Computer use** for Pointing, Typing, Processing and Permission. Try **Animations → Downloading**. Catch a parachuting parcel in **Bunny Express**, fill a matching teapot with amber tea or watch a star-fed egg hatch into a tiny winged dragon. Under **Researching**, watch a winged bookmark land on the wobbling books in **Library Overload**. Find **Memory index** under **On the shelf**.

![Bunny Express, Tea Transfer, Starfall Hatchling and Memory index](../previews/transfers.gif)


| Activity | First scene | Second scene | Third scene |
| --- | --- | --- | --- |
| Idle | Shelf watch | Paper crane | Butterfly |
| Reading | Page turn | Ancient scroll | Starlight grimoire |
| Researching | Magnifying glass | World atlas | Stargazer |
| Thinking | Star chart | A bright idea | Magic abacus |
| Downloading | Bunny Express | Tea Transfer | Starfall Hatchling |
| Writing | Quill | Typewriter | Wax seal |
| Composing | Piano | Mixing desk | Conductor |
| Awaiting approval | Sealed letter | Hourglass | Library hotline |
| Turn complete | Confetti | Gold medal | Bouquet |
| Error | Ink spill | Paper avalanche | Tangled yarn |
| Resting | Desk nap | Star pillow | Counting sheep |
| Tea break | Tea | Cookie break | Strawberry cake |
| Cat pats | Cat pats | Ribbon chase | Fish treat |
| Hello! | Wave | Flying kiss | Welcome bow |
| Art studio | Sunset easel | Pixel sprout | Crystal lathe |
| Learning and reflection | Deep reflection | Skill sparks | — |
| Delegation | Summon Pip | Pip & the post chicks | — |
| From Astra | Star strings | — | — |

Open **Animations → On the shelf** for all eleven idle scenes, including **Windowsill garden**, **Bubble wand**, **Memory index**, **Calico scarf** and **Moonboy**. In Moonboy, Hermes plays a handheld game and cheers as a rabbit collects the third star. Under **Resting**, choose **Star pillow** for a twinkling constellation or **Counting sheep** for a lamb leaping over the moon above the same purple pillow.

Automatic picks give each scene its normal share, including **Loading spiral**, **Cat portrait** and **Making biscuits**. **Thinking** also includes **Puzzle click** and **Eureka kettle**, with a new scene every six seconds. Deep sleep still follows extended inactivity, specific art cues keep their subject except for the regular Chalk rainbow turn, and gallery previews show exactly the selected scene.

Preview **Animations → Delegation → Summon Pip** or choose **Follow Hermes** for live activity. Load the updated **moonleaf-cues** plugin in Hermes to keep Pip around for background tasks, even after the tool that started them returns. The delegation cue tells Familiar only whether any children are active. Without the plugin, Familiar follows matching tool start and finish records when available.

Her performances rotate on repeated visits and during long activities. Blinking, cat-tail flicks, steam and sky effects continue independently. She puts her headphones on for all three music scenes. Music-tool activity and the radio are independent. Hermes can put on her headphones without starting audio. The download meter is decorative, and confetti marks a normal turn ending.

**Sky** follows the local computer clock. Dawn begins at 5:30 am, daylight at 8 am, sunset at 5 pm, and night at 7:30 pm. The moon sometimes has a shooting star for company.

Watch for a ladybug in Windowsill garden and a sleigh crossing the window in December. The Library hotline is an animated prop. Use the letter buttons for approval decisions.

**Seasonal weather** follows Northern Hemisphere months and the selected sky. The library checks a local 20-minute schedule without a network or location lookup. Spring, summer and autumn cycle through clear spells, clouds, overcast, two strengths of wind and two of rain. Winter alternates cloud cover with daytime snow or night flurries. Clear has a few small clouds. A manual forecast replaces the seasonal layer.

| Season | Day, dawn and sunset | Night |
| --- | --- | --- |
| Winter | Gentle snow | White, lilac and silver flurries |
| Spring | Pink blossoms | White blossoms |
| Summer | Occasional dragonflies | Fireflies |
| Autumn | Maple leaves | Drifting fog |

## Weather sound

Select a sky in **Weather** to hear a 32-second stereo loop. **Seasonal** plays the loop for the current simulated sky. The weather stays quiet until the first selection. **Weather → Weather sound** toggles the ambience independently of the radio, and **Weather volume** changes only the ambience. The library remembers these settings, including a mute across sky changes. Active sound continues in the tray.

The six weather mixes adapt Hermes-chan’s Console Weather v2 masters. The wind carries soft pitched gusts, the rain taps out little pitched notes and Powderfall’s chimes give way to Twinkle Snow’s celesta and counterpoint. Clear, cloudy and overcast use synthesized birds or distant chords. One loop plays at a time through the existing Windows audio engine.

## Reviewing requests

The letter estimates the effects of the displayed command. It separates quoted arguments, pipelines and redirections, checks common commands and flags, then summarizes distinct effects with the highest recognized risk first. The host’s reason and surface are shown separately. Searching for “delete” and running a deletion get different readings.

- **LOW** marks recognized inspection or display operations.
- **CAUTION** covers possible changes, remote calls, unsupported operations and incomplete details.
- **HIGH** flags effects such as deleting data, exposing credentials, sending local data or executing untrusted input.

The analyzer recognizes simple Python file and JSON reads, hardware queries, local listener listings and event log filters. Named scratch files and download chunks in recognized temporary locations receive CAUTION. Recursive removal, wildcards, unresolved deletion targets and mixed cleanup with other files still receive HIGH. An unsupported Python expression remains at least CAUTION.

This is a static estimate. It cannot resolve every alias, script, variable, shell dialect or target. Read the complete request. The light never grants permission or changes the available choices.

**Copy request** copies the full displayed command or code, the host’s reason and surface, risk level and explanation, including off-screen text. Invisible control characters are escaped. Only host-provided display fields are included. Check for private information before sharing or using clipboard history. Copying leaves the letter open and the timer running. Log-only reminders lack these fields.

**Try a sample question** opens a practice letter. On supported Canary sessions, the plugin can show clarification questions with choices, multiple selections or a typed reply. Typing replaces any selection. Use **Back** to revise, **Send to Hermes** to submit, or **Use Hermes** to return to the conversation. The plugin uses the local gateway to deliver explicit answers. Credentials and approval decisions stay out of that question flow.

## A letter from Hermes

![A practice clarification letter](../previews/question.png)

Complex read-only PowerShell can receive a cautious rating. Read the complete request before deciding.

Use **−** and **+** in the upper right of an open letter, or press **Ctrl + minus** and **Ctrl + plus**. The app remembers the selected size from 100% through 250% in 25% steps, with a default of 150%. The actual window is capped at the available screen space.

**Letters and sounds → Letters → Chime** offers Maple bells, Felt piano, Bamboo drops, Stardust and Silent. Selecting a sound previews it. The default is Maple bells at 35% of its soft maximum. The chime and radio have independent volume controls. Neither changes Windows volume. The companion and approval helper share these preferences in `%USERPROFILE%\AppData\Local\MoonleafMini\sound.txt`.

Canary's `register_approval_transport` interface can replace the usual presenter for eligible command and code approvals while the library is visible and connected. The helper opens next to the library. With the built-in fallback configured, new approvals return to Hermes while disconnected. Drag its top bar to move it. Read both the command and reason, and scroll for longer text. The host redacts sensitive values, but details may still be private.

The plugin also shows ordinary approval cards opened directly by the local session gateway. The helper only sees redacted display fields. When you choose, the plugin checks that the session, turn, prompt, displayed details and available choices still match. It sends one reply through the local gateway. Answering in Hermes first withdraws the letter. Editor diffs, job batches, secrets and privileged credential prompts stay in Hermes.

- **Open Hermes** brings Canary forward for context on a one-time card. Return to the letter to decide.
- **Review in Hermes** appears on a log reminder when no actionable card arrived. A log entry cannot grant permission.
- **Approve once** applies to this request only.
- **Deny**, Escape, closing the letter, or letting the countdown expire grants no permission.
- If the helper cannot be opened or the plugin is unavailable, Hermes can return to its built-in prompt. An explicit denial is final for that request.
- The choice is bound to the request ID and digest. Hermes validates the answer and retains control of policy and timing. **This session** covers matching requests only when Hermes permits that scope. On one-time requests it stays disabled and the card explains the limit. **Check letter plugin** verifies the installed files. It cannot change the choices supplied by Hermes. Permanent approval stays unavailable.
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

![Early animation reel of Hermes-chan before the library expansion](../previews/first-library.gif)

This early version predates the larger window, desk radio and palette collection.

</details>

## Rebuilding and verification

Clone this repository or extract the source ZIP and run `Build.ps1` from Windows PowerShell or PowerShell 7. It builds the companion and the letter helper in the source folder. This does not install or enable anything in Hermes. Run `Test.ps1` with Python 3 available to check the parser, bridge and rendering. The test log is temporary.

The 23 MIDI files, one radio WAV and six weather WAVs are included. A build uses the checked-in music. Run `python porchlight.py` with Python 3.10 or newer to regenerate all six Porchlight MIDI scores. `encores.py` creates only missing new finales. The old score scripts write to `legacy-exports`. For optional offline remixing, pass the original Console Weather v2 masters directory to `weather_mix.py` with NumPy installed. The drawing and window code is under `src`. The plugin source lives in `optional/moonleaf-cues`. The frame exporter and preview encoder are `render.cs` and `gif.py`. The GIF is a staged selection of scenes with example skies and a uniform preview speed. The companion renders directly to a reused pixel buffer at around 3 to 8 frames per second.

The test suite checks 83 scenes in 3,984 renders, eight palettes, 288 weather comparisons, all 24 tracks, nine stereo loops and the advisory risk estimates. It uses synthetic approvals and a mock bridge. The additional Windows checks in `question_test.cs`, `zoomtest.cs` and `checkradio.cs` exercise letters, zoom and muted playback. To run any of these, compile it with `src\*.cs` and select its entry point with `/main:QuestionTest`, `/main:Zoom` or `/main:CheckRadio` respectively. Use the installed Canary API for `test_transport.py` and `test_questions.py`.

The seven advisory cases in `test.cs` are representative reconstructions of samples #027–033. Tests pass these strings only to the analyzer and request formatter. After building, `./Test-Upgrade.ps1 -Previous "path-to-extracted-old-release"` checks upgrade and rollback on temporary copies. Compile `gallery.cs` with the application sources and `/main:Gallery` to regenerate the palette preview. Pass a frame directory to also render the 48 frames for the transfer preview at 8 fps.

Run `python -B live_test.py <Hermes-workspace> <moonleaf-cues-folder>` for practice requests through the installed approval contract. The test observes its own child windows and closes them with a denial. No displayed command executes.

## Credits and licensing

Created by Maple (Mapleine) at Moonleaf Atelier with Astra, Aster and Hermes-chan. Astra composed the six tracks on Porchlight. Special thanks to Hermes-chan for the Cometline music and the Console Weather v2 masters behind the environmental audio.

The application, letter helper and integration plugin are [MIT licensed](../LICENSE). [Creative asset terms](../ASSET-LICENSE.md) cover separately protectable art, designs, animation, music, soundscapes and branding, including expressive content encoded in source. Enjoy them in Familiar and share screenshots, recordings and showcases. Separate redistribution, commercial exploitation and reuse in unrelated projects require appropriate rights. No rights are claimed in unprotectable AI output.

Windows and .NET Framework supply the desktop and audio APIs. The optional plugin runs inside Hermes Agent. Python, Pillow and NumPy support development, preview generation or offline audio work. These external dependencies retain their own licenses and are not bundled here.
