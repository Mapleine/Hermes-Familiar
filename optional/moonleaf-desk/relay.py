"""SSH stdin/stdout relay. Release the single-client desk after every reply."""
import json
import os
import socket
import stat
import sys
from pathlib import Path

home = Path.home() / ".hermes" / "moonleaf-desk"


def exchange(line):
    info = home.lstat()
    if not stat.S_ISDIR(info.st_mode) or info.st_uid != os.getuid() or info.st_mode & 0o077:
        raise PermissionError("Private directory required")
    for path in sorted(home.glob("*.sock"), key=lambda p: p.lstat().st_mtime, reverse=True):
        info = path.lstat()
        if not stat.S_ISSOCK(info.st_mode) or info.st_uid != os.getuid():
            continue
        with socket.socket(socket.AF_UNIX) as conn:
            conn.settimeout(3)
            try:
                conn.connect(str(path))
            except OSError:
                continue
            # Once sent, never replay a decision, even if the reply is lost.
            conn.sendall(line)
            with conn.makefile("rb") as stream:
                reply = stream.readline(1048577)
                if len(reply) <= 1048576 and reply.endswith(b"\n"):
                    return json.loads(reply)
                raise ConnectionError()
    return {"waiting": True}


if __name__ == "__main__":
    for line in sys.stdin.buffer:
        try:
            result = exchange(line)
        except (OSError, ValueError):
            result = {"waiting": True}
        print(json.dumps(result), flush=True)
