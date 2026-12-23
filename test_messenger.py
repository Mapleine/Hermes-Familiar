"""Offline Messenger checks. No profile, model or gateway connection."""
import asyncio
from pathlib import Path
from tempfile import TemporaryDirectory
from types import SimpleNamespace
from unittest.mock import patch
from optional.Messenger import deliver


class Fake:
    def __init__(self, running=False, generation=7, sid="selected"):
        self.snapshot = dict(session_id=sid, stored_session_id=sid,
                             execution_generation=generation, running=running)
        self.writes = []

    async def rpc(self, method, **params):
        assert params["session_id"] == "selected"
        if method == "session.resume":
            assert params["omit_messages"]
            return self.snapshot
        self.writes.append((method, params))
        if "attachments" in params:
            assert Path(params["attachments"][0]["path"]).read_bytes() == b"example"
        return dict(status="queued", admission_id="receipt")


async def check():
    data = dict(id="selected", action="send", generation="7", text="a draft")
    for client, expected in ((Fake(True), "busy"), (Fake(generation=8), "changed"),
                             (Fake(sid="other"), "changed")):
        assert await deliver(client, data) == expected
        assert not client.writes
    with TemporaryDirectory() as tmp:
        local = Path(tmp) / "space here.txt"
        local.write_text("example")
        idle = Fake()
        assert await deliver(idle, dict(data, file=str(local))) == "queued"
        [(verb, params)] = idle.writes
        assert verb == "prompt.submit" and params["queued"] and params["submission_id"]
        assert params["text"].endswith('@file:"' + local.as_posix() + '"')
        data["action"] = "steer"
        assert await deliver(idle, data) == "idle" and len(idle.writes) == 1
        active = Fake(True)
        image = local.with_suffix(".png")
        image.write_bytes(b"example")
        with patch.dict("sys.modules", {"gateway.platforms.base": SimpleNamespace(get_image_cache_dir=lambda: tmp)}):
            assert await deliver(active, dict(data, file=str(image))) == "steered"
        [(verb, params)] = active.writes
        assert verb == "session.steer" and params["execution_generation"] == 7
        assert not Path(params["attachments"][0]["path"]).exists() and image.exists()
        assert await deliver(Fake(True, 8), data) == "changed"
    print("PASS Messenger identity, busy, idle, stale turn, explicit attachments, cleanup")


if __name__ == "__main__":
    asyncio.run(check())
