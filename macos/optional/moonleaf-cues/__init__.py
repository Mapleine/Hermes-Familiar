"""Moonleaf on macOS. Tool cues, scoped approvals and local gateway questions.

Ported from the Windows plugin. The two platform-specific pieces are replaced:
  * named events  -> one fixed-name byte over a Unix datagram socket
  * helper .exe   -> the Moonleaf binary, launched with --letter / --letter-session / --question
Everything else (classification, redaction, the approval contract) is unchanged.
"""
import base64
import asyncio
import contextvars
import json
import os
import secrets
import time
import socket
import threading
import logging
from urllib.parse import urlsplit
import subprocess
from pathlib import Path
import re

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

def art_cue(name, args):
    # Match tool names first, then short local script/command excerpts.
    if name in {"terminal","shell","bash","powershell","execute_code","run_python",
                "patch","write_file","edit_file","apply_patch","create_file"}:
        text = " ".join(x[:8192] for k in ("command","code","path","content","patch","new_string","script")
                        if isinstance((x := args.get(k)), str)).lower()
    else:
        text = ""
    if re.search(r"(?:^|[_.:-])(?:forge_model3d|model3d|generate_3d|mesh_generate|blender)(?:$|[_.:-])", name) or re.search(
            r"\b(?:blender|bpy|blib|trimesh|forge_model3d|sd_rig)\b|\.(?:blend|glb|gltf|fbx|stl)\b", text):
        return "Sculpting"
    if re.search(r"(?:^|[_.:-])(?:forge_sprite|forge_tileset|pixelize|pixel_art|sprite_generate)(?:$|[_.:-])", name) or re.search(
            r"\b(?:forge_sprite|forge_tileset|pixelize|aseprite|rd[-_]flow[-_]64|pixel_art|spritesheet)\b|\.aseprite\b", text):
        return "PixelArt"
    if re.search(r"(?:^|[_.:-])(?:image_gen(?:erate|eration)?|generate_image|edit_image|image_edit|comfyui|model_forge_image|illustrate|draw_image)(?:$|[_.:-])", name) or re.search(
            r"\b(?:comfyui|vislib|openai_images|image_generate|anima_t2i|imagedraw|atlib|render_brief)\b|/v1/images/(?:generations|edits)|:8188/prompt|hermes-library[/\\]vision[/\\]projects", text):
        return "Painting"

def classify(tool_name, args):
    name = str(tool_name).lower()[:150]
    if re.search(r"(?:^|[_.:-])(?:ssh|scp|sftp|rsync|network|remote_exec|remote_shell|port_forward|tunnel)(?:$|[_.:-])", name):
        return "Traveling"
    if name in {"terminal", "shell", "bash", "powershell", "execute_code"}:
        command = str(args.get("command") or args.get("code") or "")[:4096]
        if re.search(r"(?:^|[\n;&|])\s*(?:sudo\s+)?(?:[\w:./\\-]+[/\\])?(?:ssh|scp|sftp|rsync|ping|traceroute|tracert|test-netconnection|nslookup|dig|sshuttle|mosh|sshfs|git\s+(?:push|fetch|pull))(?:\.exe)?(?=\s|$)", command, re.I):
            return "Traveling"
    if re.search(r"(?:^|[_.:-])(?:reflect|reflection|self_reflect|background_review|review_memory)(?:$|[_.:-])", name):
        return "Reflecting"
    if re.search(r"(?:^|[_.:-])(?:learn|learning|skill_manage|skill_create|skill_update)(?:$|[_.:-])", name):
        return "Learning"
    if re.search(r"(?:^|[_.:-])(?:memory|remember|memorize)(?:$|[_.:-])", name):
        return "Remembering"
    art = art_cue(name, args)
    if art:
        return art
    if re.search(r"rookery_|music|midi|compose_song|suno|udio_generate|utau|musescore|synthv|lilypond|songwriting|sequencer|arrange_song|render_score|vocaloid|fluidsynth", name):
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

# The bridge carries one byte: an index into a fixed table of mood names.
# No tool text, path, command or argument can cross it.
_CUES = ("Thinking", "Downloading", "Writing", "Reading", "Researching",
         "Composing", "Painting", "PixelArt", "Sculpting",
         "Reflecting", "Learning", "Remembering", "Delegating", "DelegationEnd", "Traveling")


def _socket_path():
    return Path.home() / "Library" / "Application Support" / "MoonleafMini" / "cues.sock"


def signal(mood):
    index = _CUES.index(mood) if mood in _CUES else -1
    if index < 0:
        return
    path = _socket_path()
    try:
        with socket.socket(socket.AF_UNIX, socket.SOCK_DGRAM) as sock:
            sock.settimeout(0.2)
            sock.sendto(bytes([index]), str(path))
    except OSError:
        pass

# The receiver expires the cue if Hermes exits without a stop notification.
_children = set()
_child_lock = threading.Lock()
_pulse = None


def _renew(stop):
    while not stop.wait(3):
        with _child_lock:
            if stop.is_set():
                return
            signal("Delegating")


def child_started(child_session_id=None, **kwargs):
    global _pulse
    with _child_lock:
        _children.add(child_session_id)
        if _pulse is None:
            signal("Delegating")
            _pulse = threading.Event()
            threading.Thread(target=_renew, args=(_pulse,), daemon=True).start()


def child_stopped(child_session_id=None, **kwargs):
    global _pulse
    with _child_lock:
        _children.discard(child_session_id)
        if not _children and _pulse is not None:
            _pulse.set()
            _pulse = None
            signal("DelegationEnd")


def on_start(tool_name="", args=None, **kwargs):
    try:
        signal(classify(tool_name, args if isinstance(args, dict) else {}))
    except Exception:
        pass
    return None

def _library_running():
    """A stale flag on disk cannot open a letter without the companion's lock."""
    try:
        import fcntl
        with _socket_path().with_name("forwarding.lock").open("rb") as flag:
            try:
                fcntl.flock(flag, fcntl.LOCK_SH | fcntl.LOCK_NB)
            except BlockingIOError:
                token = flag.read(37)
                if len(token) == 36:
                    return token
    except OSError:
        pass
    return None


def _helper():
    """Locate the Moonleaf binary the same way on every machine."""
    candidates = []
    env = os.environ.get("MOONLEAF_BIN")
    if env:
        candidates.append(Path(env))
    here = Path(__file__).resolve().parent
    candidates += [
        here / "Moonleaf",
        here / "Moonleaf.app" / "Contents" / "MacOS" / "Moonleaf",
        Path.home() / "Applications" / "Moonleaf.app" / "Contents" / "MacOS" / "Moonleaf",
        Path("/Applications/Moonleaf.app/Contents/MacOS/Moonleaf"),
    ]
    for c in candidates:
        if c.is_file() and os.access(c, os.X_OK):
            return c
    return here / "Moonleaf"


def _decode_decision(request, raw):
    if "session" in request.allowed_choices and raw.rstrip(b"\r\n") == f"{request.request_id} {request.digest} session".encode("ascii"):
        return request.respond("session")
    expected = f"{request.request_id} {request.digest} once".encode("ascii")
    if raw.rstrip(b"\r\n") == expected and "once" in request.allowed_choices:
        return request.respond("once")
    return request.respond("deny")


def present(request):
    """Use the host's immutable, redacted display fields and return a bound answer."""
    helper = _helper()
    opening = _library_running()
    if not opening or not helper.is_file() or request.schema_version != 1:
        raise RuntimeError("Moonleaf display unavailable")
    if not request.command.strip() or "deny" not in request.allowed_choices or "once" not in request.allowed_choices:
        raise RuntimeError("Unsupported prompt")
    timeout = int(request.timeout_seconds) - 1
    if timeout < 3:
        return request.respond("deny")
    lines = [request.request_id.encode("ascii"), request.digest.encode("ascii"), str(timeout).encode("ascii")]
    session = "session" in request.allowed_choices
    reason = request.description
    if session:
        reason += "\nThis session covers matching requests: " + ", ".join(request.pattern_keys)
    for field in (request.command, reason, request.surface):
        lines.append(base64.b64encode(field.encode("utf8")))
    # Neither the command line nor a temporary file ever contains the request.
    try:
        result = subprocess.run(
            [str(helper), "--letter-session" if session else "--letter"], input=b"\n".join(lines)+b"\n",
            stdout=subprocess.PIPE, stderr=subprocess.DEVNULL, check=False,
            cwd=str(helper.parent), start_new_session=True,
            timeout=timeout+0.3,
        )
    except subprocess.TimeoutExpired:
        return request.respond("deny")
    if result.returncode or _library_running() != opening:
        raise RuntimeError("Moonleaf display failed")
    return _decode_decision(request, result.stdout)


# Gateway approvals are separate from the selected transport. Some actions
# go straight to the native waiter. Only accept its redacted viewer event.
def _approval_fields(p):
    command, choices = p["command"], p["choices"]
    if (p.get("kind") != "approval" or "jobs" in p or "edit" in p
            or p.get("approval_kind", "command") not in ("command", "schedule", "schedule_edit")
            or not isinstance(command, str) or not command.strip()
            or not isinstance(choices, list) or not {"once", "deny"}.issubset(choices)
            or set(choices) - {"once", "deny", "session", "always"}):
        raise ValueError("unsupported approval")
    details = [p["description"]]
    for name, label in (("why", "Why"), ("runs_on", "Runs on"), ("boundary", "Boundary"), ("effect", "Effect")):
        if name in p:
            value = p[name]
            details.append(label + " · " + (value if isinstance(value, str) else json.dumps(value, ensure_ascii=False)))
    if "session" in choices:
        details.append("This session also allows matching requests in this conversation.")
    return command, "\n".join(details), "Hermes · " + p.get("approval_kind", "command")


def _approval_packet(p, timeout):
    # Private helper binding, independent of the gateway's opaque prompt ID.
    nonce, digest = secrets.token_hex(16), secrets.token_hex(32)
    lines = [nonce.encode(), digest.encode(), str(timeout).encode()]
    lines.extend(base64.b64encode(v.encode("utf8")) for v in _approval_fields(p))
    return b"\n".join(lines)+b"\n", f"{nonce} {digest} ".encode()


async def _approve(client, key, card, choice, live):
    from gateway.session_prompt_hooks import _redacted
    sid, pid, generation = key
    if (type(generation) is not int or choice not in ("once", "session", "deny")
            or choice not in card["choices"] or not live()):
        return False
    snapshot = await client.rpc("session.resume", session_id=sid, omit_messages=True)
    if snapshot.get("session_id") != sid or snapshot.get("execution_generation") != generation:
        return False
    current = next((p for p in snapshot.get("prompts", []) if p.get("kind") == "approval"
                    and p.get("prompt_id") == pid and p.get("execution_generation") == generation), None)
    # Only the countdown may change between the hook and the fresh snapshot.
    if (not current or _redacted({k:v for k,v in current.items() if k != "remaining_s"}) != card
            or current.get("remaining_s", 1) <= 0 or not live()):
        return False
    result = await client.rpc("approval.respond", session_id=sid, execution_generation=generation,
                              prompt_id=pid, choice=choice)
    return result.get("status") == "resolved" and result.get("prompt_id") == pid


_open = {}
_guard = threading.Lock()


def _pages(params):
    pages = params.get("questions", [params])
    if not isinstance(pages, list) or not 1 <= len(pages) <= 5:
        raise ValueError("invalid question count")
    result = []
    for i, page in enumerate(pages):
        qid = page.get("qid", "q0")
        title, choices = page["question"], page.get("choices") or []
        if (("questions" in params and qid != f"q{i}") or not isinstance(title, str)
                or not title.strip() or len(title) > 16000 or not isinstance(choices, list)
                or len(choices) > 4 or any(not isinstance(c,str) or not c.strip()
                or len(c) > 8100 for c in choices) or len(set(choices)) != len(choices)):
            raise ValueError("unsupported question")
        result.append((qid, title, tuple(choices), bool(page.get("multi_select"))))
    return result


def _question_payload(nonce, timeout, pages):
    encode = lambda s: base64.b64encode(s.encode("utf8")).decode("ascii")
    lines = [nonce, str(timeout), str(len(pages))]
    for _, title, choices, multi in pages:
        lines.extend([encode(title), str(int(multi)), str(len(choices))])
        lines.extend(map(encode, choices))
    return ("\n".join(lines)+"\n").encode("ascii")


def _answers(raw, nonce, pages):
    lines = raw.decode("ascii").splitlines()
    if len(lines) != len(pages)+1 or lines[0] != nonce:
        raise ValueError("unbound reply")
    answers = {}
    for line, (qid, _, choices, multi) in zip(lines[1:], pages):
        kind, value = line.split(" ",1)
        if kind == "pick":
            mask = int(value)
            if not 0 < mask < 1 << len(choices):
                raise ValueError("invalid choice")
            selected = [c for i,c in enumerate(choices) if mask & (1<<i)]
        elif kind == "text":
            selected = [base64.b64decode(value, validate=True).decode("utf8").strip()]
        else:
            raise ValueError("invalid reply type")
        if (not multi and len(selected) != 1) or not selected[0]:
            raise ValueError("invalid reply")
        answer = json.dumps(selected, ensure_ascii=False) if multi else selected[0]
        if len(answer) > 16384:
            raise ValueError("answer too long")
        answers[qid] = answer
    return answers


async def _deliver(client, key, pages, answers, live=lambda: True):
    sid, pid, generation = key
    # A short-lived, authenticated local viewer. No transcript request.
    snapshot = await client.rpc("session.resume", session_id=sid, omit_messages=True)
    if snapshot.get("session_id") != sid:
        return False
    if generation is not None:
        if snapshot.get("execution_generation") != generation:
            return False
        current = next((p for p in snapshot.get("prompts", []) if p.get("kind")=="clarify"
                        and p.get("prompt_id")==pid and p.get("execution_generation")==generation), None)
        if not current or _pages(current) != pages:
            return False
        if not live():
            return False
        reply = await client.rpc("clarify.respond", session_id=sid, execution_generation=generation,
                                 prompt_id=pid, answer=answers["q0"])
        return reply.get("status")=="resolved"
    current = next((r["params"] for r in snapshot.get("open_requests", [])
                    if r.get("method")=="clarify" and r.get("id")==pid), None)
    if not current or current.get("answers") or _pages(current) != pages:
        return False
    for qid, answer in answers.items():
        if not live():
            return False
        result = await client.rpc("clarify.lock", request_id=pid, question_id=qid, answer=answer)
        if result.get("status") != "ok":
            return False
    return result.get("remaining") == []


async def _reply(home, key, pages, answers, live, deliver):
    if not live():
        return False
    from hermes_cli.gateway_runtime import discover_gateway_endpoint
    from hermes_cli.gateway_client import connect_gateway
    owner = discover_gateway_endpoint(home)
    if owner.state != "ready" or owner.endpoint is None:
        return False
    if urlsplit(owner.endpoint.api_origin).hostname not in ("localhost","127.0.0.1","::1"):
        return False
    async with connect_gateway(endpoint=owner.endpoint) as client:
        return live() and await deliver(client, key, pages, answers, live)


def _ask(key, stop, pages, timeout, home, opening, approval=False):
    def live():
        return not stop.is_set() and _library_running() == opening
    helper = _helper()
    options = dict(cwd=str(helper.parent), start_new_session=True,
                   stderr=subprocess.DEVNULL)
    submitted = False
    try:
        if not live() or not helper.is_file():
            return
        if approval:
            mode = "--letter-session" if "session" in pages["choices"] else "--letter"
            packet, prefix = _approval_packet(pages, timeout)
        else:
            mode = "--question"
            nonce = secrets.token_hex(16)
            packet = _question_payload(nonce, timeout, pages)
        with subprocess.Popen([str(helper), mode], stdin=subprocess.PIPE,
                              stdout=subprocess.PIPE, **options) as child:
            def expire():
                if child.poll() is None:
                    child.kill()
            # Closing on settlement never sends a fallback reply to Hermes.
            with _guard:
                if stop.is_set():
                    expire()
                else:
                    _open[key] = (stop, expire)
            try:
                raw, _ = child.communicate(packet, timeout=timeout+1)
            except (subprocess.TimeoutExpired, OSError):
                expire()
                child.communicate()
                return
        if child.returncode or not raw or not live():
            return
        submitted = True
        if approval:
            answers = next(c for c in ("deny", "once", "session") if raw.rstrip(b"\r\n") == prefix+c.encode())
        else:
            answers = _answers(raw, nonce, pages)
        deliver = _approve if approval else _deliver
        submitted = not asyncio.run(asyncio.wait_for(_reply(home, key, pages, answers, live, deliver), 15))
    except Exception:
        logging.getLogger(__name__).warning("Moonleaf letter unavailable. Use Hermes.")
    finally:
        with _guard:
            _open.pop(key, None)
        if submitted and live():
            subprocess.Popen([str(helper), "--undelivered"], **options)


def prompt(kind="", session_id="", prompt_id="", execution_generation=None, params=None, **kw):
    if kind not in ("clarify", "approval") or not session_id or not prompt_id or not isinstance(params, dict):
        return
    opening = _library_running()
    if not opening:
        return
    if execution_generation is None:
        if kind != "clarify" or not prompt_id.startswith("srq-") or "questions" not in params:
            return
    elif (type(execution_generation) is not int or "questions" in params or
          params.get("prompt_id") != prompt_id or params.get("kind") != kind
          or params.get("execution_generation") != execution_generation):
        return
    from hermes_constants import get_hermes_home
    home = get_hermes_home()
    try:
        timeout = min(int(params.get("timeout_s") or 600), 3600)
        if kind == "approval":
            from approval.context import _get_approval_transport_config
            if _get_approval_transport_config()[0] != "moonleaf":
                return
            _approval_fields(params)
            pages = dict(params)
            if "deadline_at" in params:
                timeout = min(timeout, int(params["deadline_at"] - time.time()))
            if timeout < 4:
                return
            timeout -= 1
        else:
            pages = _pages(params)
            timeout = max(2, timeout)
    except (KeyError, TypeError, ValueError, AttributeError, OverflowError):
        return
    key = (session_id, prompt_id, execution_generation)
    stop = threading.Event()
    with _guard:
        if key in _open or len(_open)>=8:
            return
        _open[key] = (stop, None)
    # Preserve the profile running this hook for the gateway client's own home lookup.
    context = contextvars.copy_context()
    threading.Thread(target=context.run, args=(_ask,key,stop,pages,timeout,home,opening,kind=="approval"), daemon=True).start()


def settled(kind="", session_id="", prompt_id="", execution_generation=None, **kw):
    if kind not in ("clarify", "approval"):
        return
    with _guard:
        pair = _open.get((session_id, prompt_id, execution_generation))
        if pair:
            stop, expire = pair
            stop.set()
            if expire:
                expire()


def register(ctx):
    ctx.register_approval_transport("moonleaf", present)
    ctx.register_hook("on_tool_start", on_start)
    ctx.register_hook("subagent_start", child_started)
    ctx.register_hook("subagent_stop", child_stopped)
    ctx.register_hook("on_session_prompt", prompt)
    ctx.register_hook("on_session_prompt_settled", settled)
