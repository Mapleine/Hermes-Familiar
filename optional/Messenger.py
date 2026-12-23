"""One explicit local Messenger action. UTF-8 JSON in, fixed result code out."""
import asyncio
from contextlib import contextmanager
import json
import mimetypes
import os
from pathlib import Path
import shutil
import sqlite3
import sys
import tempfile
from urllib.parse import urlsplit
import uuid


@contextmanager
def attachment(path, params):
    if not path:
        yield
        return
    file = Path(path)
    if not file.is_absolute() or not file.is_file() or file.is_symlink():
        raise ValueError("file")
    mime = mimetypes.guess_type(file.name)[0] or ""
    if mime not in ("image/jpeg", "image/png", "image/webp", "image/gif") and not mime.startswith(("audio/", "video/")):
        params["text"] += '\n@file:"' + file.as_posix() + '"'
        yield
        return
    from gateway.platforms.base import get_image_cache_dir
    staged = None
    try:
        with tempfile.NamedTemporaryFile(dir=get_image_cache_dir(), suffix=file.suffix, delete=False) as target:
            staged = Path(target.name)
            with file.open("rb") as src:
                shutil.copyfileobj(src, target)
        params["attachments"] = [{"path": str(staged), "mime": mime}]
        yield
    finally:
        if staged:
            staged.unlink(missing_ok=True)


async def deliver(client, data):
    sid, action = data["id"], data["action"]
    if action not in ("send", "steer") or not sid:
        return "invalid"
    snap = await client.rpc("session.resume", session_id=sid, omit_messages=True)
    generation = snap.get("execution_generation")
    if (snap.get("stored_session_id") != sid or snap.get("session_id") != sid
            or type(generation) is not int or str(generation) != data["generation"]):
        return "changed"
    if snap.get("running") is not (action == "steer"):
        return "idle" if action == "steer" else "busy"
    params = dict(session_id=sid, text=data["text"])
    with attachment(data.get("file"), params):
        if action == "steer":
            result = await client.rpc("session.steer", execution_generation=generation, **params)
            return "steered" if result.get("status") == "queued" else "unknown"
        # A competing admission may win after the idle check. Never redirect it.
        result = await client.rpc("prompt.submit", queued=True, submission_id=uuid.uuid4().hex, **params)
        if not result.get("admission_id"):
            return "unknown"
        return {"started": "sent", "queued": "queued", "terminal": "accepted"}.get(result.get("status"), "unknown")


async def main(data):
    from hermes_cli.gateway_runtime import discover_gateway_endpoint
    from hermes_cli.gateway_client import connect_gateway
    home = Path(os.environ["HERMES_HOME"])
    db = sqlite3.connect((home / "state.db").as_uri() + "?mode=ro", uri=True)
    try:
        row = db.execute("""SELECT runtime_generation FROM sessions WHERE id=? AND hidden=0
            AND archived=0 AND parent_session_id IS NULL AND source IN ('gui','desktop','local','tui','cli')""",
                         (data["id"],)).fetchone()
        if not row or str(row[0]) != data["generation"]:
            return "changed"
    finally:
        db.close()
    owner = discover_gateway_endpoint(home)
    if owner.state != "ready" or owner.endpoint is None:
        return "offline"
    if urlsplit(owner.endpoint.api_origin).hostname not in ("localhost", "127.0.0.1", "::1"):
        return "offline"
    async with connect_gateway(endpoint=owner.endpoint) as client:
        return await deliver(client, data)


if __name__ == "__main__":
    try:
        answer = asyncio.run(asyncio.wait_for(main(json.loads(sys.stdin.buffer.read())), 25))
    except Exception:
        answer = "unknown"
    print(answer)
