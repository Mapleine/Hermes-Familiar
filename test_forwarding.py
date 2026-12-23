"""No live profile or external endpoint. Exercise both plugin paths."""
import asyncio
import importlib.util
import subprocess
import threading
from pathlib import Path
from unittest.mock import patch

from runpy import run_path
desk = run_path("optional/moonleaf-desk/__init__.py")
assert desk["travel"]("terminal", dict(command="ssh example.invalid")) == "Traveling"
assert not desk["travel"]("terminal", dict(command="echo ssh"))
if hasattr(subprocess, "CREATE_NO_WINDOW"):
    from unittest.mock import Mock
    from io import BytesIO
    client = run_path("optional/MacDesk.py")
    cmd = client["command"]("example.invalid")
    assert "StrictHostKeyChecking=yes" in cmd and "BatchMode=yes" in cmd
    client["outbox"].put(("old", {"choice":"once"}))
    client["outbox"].put(("new", {}))
    class Pipe:
        def readline(self, n):
            active[0] = None
            return b'{"waiting":true}\n'
    mock = Mock(stdin=BytesIO(), stdout=Pipe())
    mock.poll.return_value = None
    active = ["new"]
    with patch.dict(client["connected"].__globals__, opening=lambda:active[0]):
        client["connected"](mock, "new")
    assert mock.stdin.getvalue() == b"{}\n"
    assert mock.terminate.called
    print("PASS optional SSH desk discards old messages and disconnects")
for prefix in ("", "macos/"):
    path = Path(prefix + "optional/moonleaf-cues/__init__.py")
    spec = importlib.util.spec_from_file_location("plugin", path)
    plugin = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(plugin)
    for tool, cmd, expected in [
        ("ssh_run", "", "Traveling"), ("network_status", "", "Traveling"),
        ("terminal", "ssh -T example.invalid", "Traveling"),
        ("terminal", "scp.exe x host:dir", "Traveling"),
        ("terminal", "echo ssh", "Thinking"),
        ("terminal", "curl -o book.txt https://example.invalid", "Downloading")
    ]:
        assert plugin.classify(tool, {"command":cmd}) == expected
    with patch.object(plugin, "_library_running", return_value=None), \
         patch.object(plugin.subprocess, "Popen") as spawn:
        plugin.prompt(kind="clarify", session_id="s", prompt_id="srq-one",
                      params={"questions":[{"qid":"q0","question":"A?"}]})
        assert not plugin._open
        try:
            plugin.present(object())
        except RuntimeError:
            pass
        else:
            raise AssertionError("offline approval")
        plugin._ask(("s","srq-one",None), threading.Event(), [], 2, None, "old-session")
        spawn.assert_not_called()
    class Client:
        async def rpc(self, method, **kwargs):
            assert method == "session.resume", "no answer after disconnect"
            return {"session_id":"s","execution_generation":4,
                    "prompts":[dict(kind="clarify",prompt_id="p",execution_generation=4,question="Q?")],
                    "open_requests":[dict(method="clarify",id="p",params={"question":"Q?"})]}
    for generation in (4,None):
        assert not asyncio.run(plugin._deliver(Client(), ("s","p",generation),
            plugin._pages({"question":"Q?"}), {"q0":"yes"}, lambda:False))
    print("PASS", path, "network cues, offline letters, stale opening and disconnect before reply")
