#!/usr/bin/env python3
"""Cross-boundary checks for the macOS port.

Run with the port's plugin on sys.path:
    python3 tests/test_bridge.py

It exercises the real plugin code against the real Swift binary: the cue
socket, the question reply encoding and the approval decision contract.
"""
import base64
import importlib.util
import json
import os
import socket
import subprocess
import sys
import tempfile
import threading
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
BIN = Path(os.environ.get("MOONLEAF_BIN", ROOT / ".build" / "debug" / "Moonleaf"))
PLUGIN = ROOT / "optional" / "moonleaf-cues" / "__init__.py"

failures = []


def check(cond, label):
    print(("ok   " if cond else "FAIL ") + label)
    if not cond:
        failures.append(label)


def load_plugin():
    spec = importlib.util.spec_from_file_location("moonleaf_cues", PLUGIN)
    mod = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(mod)
    return mod


def test_cues(plugin):
    scratch = tempfile.TemporaryDirectory(dir="/tmp")
    path = Path(scratch.name) / "cues.sock"
    plugin._socket_path = lambda: path
    server = socket.socket(socket.AF_UNIX, socket.SOCK_DGRAM)
    server.bind(str(path))
    server.settimeout(2)
    for name in ("Reading", "Composing", "Reflecting", "Traveling"):
        plugin.signal(name)
        data = server.recv(8)
        index = data[0]
        check(plugin._CUES[index] == name, f"cue {name} arrives as byte {index}")
    plugin.signal("NotAMood")          # ignored, never raises
    plugin.signal("Reading")
    check(server.recv(8)[0] == plugin._CUES.index("Reading"), "unknown cue ignored")
    plugin.child_started(child_session_id="one")
    plugin.child_started(child_session_id="two")
    check(server.recv(8)[0] == plugin._CUES.index("Delegating"), "Pip arrives")
    plugin.child_stopped(child_session_id="one")
    check(plugin._pulse is not None, "one child remains")
    plugin.child_stopped(child_session_id="two")
    check(server.recv(8)[0] == plugin._CUES.index("DelegationEnd"), "final child leaves")
    server.close()
    path.unlink()


def test_answers(plugin):
    out = subprocess.run([str(BIN), "--selftest"], capture_output=True, text=True, check=True).stdout
    enc = [l[4:] for l in out.splitlines() if l.startswith("ENC ")]
    nonce = next(l[6:] for l in out.splitlines() if l.startswith("NONCE "))
    check(len(enc) == 2, "two encoded answers produced")

    pages = [("q0", "Pick a palette", ("A", "B", "C"), False),
             ("q1", "Anything else?", (), False)]
    raw = (nonce + "\n" + "\n".join(enc) + "\n").encode()
    answers = plugin._answers(raw, nonce, pages)
    check(answers["q0"] == "B", f"pick decodes to B (got {answers.get('q0')!r})")
    check(answers["q1"] == "use the rosewood one, please",
          f"text decodes and trims (got {answers.get('q1')!r})")

    # A wrong nonce or a short answer set must be rejected, not guessed.
    cases = (("wrong nonce", (nonce[:-1] + "d"), enc),
             ("missing answer", nonce, enc[:1]))
    for label, first, body in cases:
        payload = (first + "\n" + "\n".join(body) + "\n").encode()
        try:
            plugin._answers(payload, nonce, pages)
            check(False, f"{label} rejected")
        except Exception:
            check(True, f"{label} rejected")


class FakeRequest:
    schema_version = 1
    request_id = "a" * 32
    digest = "b" * 64
    command = "echo hello"
    description = "say hello"
    surface = "terminal"
    allowed_choices = ("once", "deny")
    timeout_seconds = 6

    def __init__(self):
        self.answer = None

    def respond(self, choice):
        self.answer = choice
        return choice


def test_decisions(plugin):
    # The exact bytes the Swift helper prints, through the plugin's decoder.
    req = FakeRequest()
    ok = f"{req.request_id} {req.digest} once".encode()
    check(plugin._decode_decision(req, ok) == "once", "exact approve accepted")
    scoped = FakeRequest()
    session = f"{req.request_id} {req.digest} session".encode()
    check(plugin._decode_decision(scoped, session) == "deny", "unauthorized session denied")
    scoped.allowed_choices = ("once", "session", "deny")
    check(plugin._decode_decision(scoped, session) == "session", "scoped session accepted")
    req2 = FakeRequest()
    near = f"{req.request_id} {req.digest} once ".encode()
    check(plugin._decode_decision(req2, near) == "deny", "trailing space denied")
    req3 = FakeRequest()
    check(plugin._decode_decision(req3, b"") == "deny", "empty answer denied")
    req4 = FakeRequest()
    other = f"{'c' * 32} {req.digest} once".encode()
    check(plugin._decode_decision(req4, other) == "deny", "wrong request id denied")


def test_letter_helper():
    """Without an active library the built-in transport retains control."""
    if load_plugin()._library_running():
        print("Skip offline test while the real library is running")
        return
    lines = ["a" * 32, "b" * 64, "4",
             base64.b64encode(b"echo hello").decode(),
             base64.b64encode(b"say hello").decode(),
             base64.b64encode(b"terminal").decode()]
    out = subprocess.run([str(BIN), "--letter"], input=("\n".join(lines) + "\n").encode(),
                         capture_output=True, timeout=30)
    text = out.stdout.decode().strip()
    check(out.returncode != 0, "offline helper reports unavailable")
    check(not text, "offline helper returns no decision")

    # Malformed input must fail closed with a non-zero code and no answer.
    bad = subprocess.run([str(BIN), "--letter"], input=b"short\nfields\n",
                         capture_output=True, timeout=30)
    check(bad.returncode != 0 and not bad.stdout, "malformed letter input fails closed")


def test_plugin_rewrite():
    src = PLUGIN.read_text()
    check("ctypes" not in src and "wintypes" not in src, "no Windows ctypes left")
    check("CREATE_NO_WINDOW" not in src, "no Windows creation flags left")
    check("register_approval_transport(\"moonleaf\"" in src, "transport name unchanged")
    check(src.count("def signal(mood)") == 1, "single signal implementation")


class FakeCtx:
    def __init__(self):
        self.transports = []
        self.hooks = {}

    def register_approval_transport(self, name, fn):
        self.transports.append((name, fn))

    def register_hook(self, name, fn):
        self.hooks[name] = fn


def test_registration(plugin):
    ctx = FakeCtx()
    plugin.register(ctx)
    names = [n for n, _ in ctx.transports]
    check(names == ["moonleaf"], f"transport registered as moonleaf (got {names})")
    check(ctx.transports[0][1] is plugin.present, "transport points at present()")
    check(set(ctx.hooks) == {"on_tool_start", "subagent_start", "subagent_stop", "on_session_prompt",
                             "on_session_prompt_settled"},
          f"five hooks registered (got {sorted(ctx.hooks)})")


if __name__ == "__main__":
    if not BIN.is_file():
        sys.exit(f"build the package first: {BIN} missing")
    plugin = load_plugin()
    test_cues(plugin)
    test_answers(plugin)
    test_decisions(plugin)
    test_letter_helper()
    test_plugin_rewrite()
    test_registration(plugin)
    print()
    print("FAILURES:", len(failures))
    for f in failures:
        print(" -", f)
    sys.exit(1 if failures else 0)
