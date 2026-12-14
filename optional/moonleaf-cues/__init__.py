"""Moonleaf on Windows. Cosmetic tool hints plus an opt-in approval transport."""
import base64
import subprocess
from pathlib import Path
import ctypes
import re
from ctypes import wintypes

# Examine bounded slices of tool inputs in memory. Only the mood leaves the hook.
_MUSIC = re.compile(
    r"\.(?:midi?|ustx?|musicxml|mxl|mscz|mscx|ly|vsqx?|svp|rpp|flp|als|sf2|sfz|gp5|modplug|itp)\b"
    r"|\b(?:mido|pretty_midi|midiutil|music21|miditoolkit|fluidsynth|pyfluidsynth|lilypond|openutau|musescore\d*|abc2midi|vocaloid|reaper|synthv|note_on|note_off|midifile|miditrack|mthd|mtrk|tinysoundfont|pedalboard|tone\.js)\b"
    r"|(?<![a-z])(?:midi|music|compose|melody|chords?|arpeggio|soundfont|tracker_song|drumkit|soundtrack|bgm|chiptune|synthesizer|songwriter|orchestration|composer|vst3|chord|sequencer|orchestrate|arranger|midiutil|synth|ustx)(?![a-z])"
    r"|\b(?:bpm|tempo|ppq|ticks_per_beat|midi_to_hz|note_to_freq)\s*[:=]"
    r"|(?:score|compose|arrange|song|synth|orchestrate|composer|sequencer|soundtrack|ost)[_.-](?:py|js|ps1|rb|lua|ts)\b"
    r"|(?:compose|arrange|render|make|build|generate)[_-]?(?:score|song|track|theme|waltz|suite|ost)\b", re.I)

def musical_input(args):
    for key in ("path","file_path","filename","command","code","content","patch","patch_text","input","new_string","new_text","replacement","diff","text","name","script"):
        value = args.get(key)
        if isinstance(value, str) and (_MUSIC.search(value[:16384]) or
                (len(value)>16384 and _MUSIC.search(value[-4096:]))):
            return True
    return False

def classify(tool_name, args):
    name = str(tool_name).lower()[:150]
    if re.search(r"music|midi|compose_song|suno|udio_generate|utau|musescore|synthv|lilypond|songwriting|sequencer|arrange_song|render_score|vocaloid|fluidsynth", name):
        return "Composing"
    if re.search(r"download|fetch_file|save_url|pull_artifact", name):
        return "Downloading"
    if name in {"write_file","patch","apply_patch","edit_file","read_file","terminal","shell","bash","powershell","execute_code","skill_view","create_file","replace","run_python"} and musical_input(args):
        return "Composing"
    if name in {"terminal", "shell", "bash", "execute_code", "powershell"}:
        # Classify locally and immediately discard. Never forward command text.
        command = str(args.get("command") or args.get("code") or "")[:4096].lower()
        if re.search(r"\b(utau|openutau|synthv|vocaloid|reaper|musescore\d*|mscore|lilypond|fluidsynth|pretty_midi|mido|music21|midiutil|abc2midi)\b|\.(mid|midi|ustx?|musicxml|mxl|mscz|ly|vsqx?|svp|rpp)\b", command):
            return "Composing"
        if re.search(r"\b(wget|yt-dlp|aria2c|invoke-webrequest|start-bitstransfer|urlretrieve|hf_hub_download)\b|\bcurl(?:\.exe)?\s.*(?:-o|--output)|\b(?:git clone|hf download|pip install)\b", command):
            return "Downloading"
        if re.search(r"\b(get-content|cat|head|tail|type)\s", command):
            return "Reading"
        if re.search(r"\b(rg|grep|findstr|select-string|find|where-object)\s", command):
            return "Researching"
        if re.search(r"\b(set-content|out-file|add-content|write_text|write_bytes|tee)\b", command):
            return "Writing"
    if re.search(r"search|research|browse|web_|lookup|find_|grep|explore", name):
        return "Researching"
    if re.search(r"read|view|list|inspect|extract|vision|describe|open_file|preview|recall", name):
        return "Reading"
    if re.search(r"writ|edit|patch|replace|append|creat|skill_manage|save_|update", name):
        return "Writing"
    return "Thinking"

def signal(mood):
    kernel = ctypes.WinDLL("kernel32", use_last_error=True)
    kernel.OpenEventW.argtypes = [wintypes.DWORD, wintypes.BOOL, wintypes.LPCWSTR]
    kernel.OpenEventW.restype = wintypes.HANDLE
    kernel.SetEvent.argtypes = kernel.CloseHandle.argtypes = [wintypes.HANDLE]
    handle = kernel.OpenEventW(2, False, "Local\\Moonleaf_Hermes_" + mood)
    if handle:
        try:
            kernel.SetEvent(handle)
        finally:
            kernel.CloseHandle(handle)

def on_start(tool_name="", args=None, **kwargs):
    try:
        signal(classify(tool_name, args if isinstance(args, dict) else {}))
    except Exception:
        pass
    return None

def _decode_decision(request, raw):
    # Only an exact, explicit, single-use answer to this request grants consent.
    expected = f"{request.request_id} {request.digest} once".encode("ascii")
    if raw.rstrip(b"\r\n") == expected and "once" in request.allowed_choices:
        return request.respond("once")
    return request.respond("deny")


def present(request):
    """Use the host's immutable, redacted display fields and return a bound answer."""
    helper = Path(__file__).resolve().with_name("MoonleafLetter.exe")
    if not helper.is_file() or request.schema_version != 1:
        raise RuntimeError("Moonleaf display unavailable")
    if not request.command.strip() or "deny" not in request.allowed_choices or "once" not in request.allowed_choices:
        raise RuntimeError("Unsupported prompt")
    timeout = int(request.timeout_seconds) - 1
    if timeout < 3:
        return request.respond("deny")
    lines = [request.request_id.encode("ascii"), request.digest.encode("ascii"), str(timeout).encode("ascii")]
    for field in (request.command, request.description, request.surface):
        lines.append(base64.b64encode(field.encode("utf8")))
    # Neither the command line nor a temporary file ever contains the request.
    try:
        result = subprocess.run(
            [str(helper), "--letter"], input=b"\n".join(lines)+b"\n",
            stdout=subprocess.PIPE, stderr=subprocess.DEVNULL, check=False,
            cwd=str(helper.parent), creationflags=subprocess.CREATE_NO_WINDOW,
            timeout=timeout+0.3,
        )
    except subprocess.TimeoutExpired:
        return request.respond("deny")
    if result.returncode:
        raise RuntimeError("Moonleaf display failed")
    return _decode_decision(request, result.stdout)


def register(ctx):
    ctx.register_approval_transport("moonleaf", present)
    ctx.register_hook("on_tool_start", on_start)
