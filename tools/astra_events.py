"""Local, best-effort Familiar animation. No task data or approval traffic."""
import os
import re
import sys
import threading
import time
import uuid
from pathlib import Path

_NAME = re.compile(r"[0-9a-f]{32}\.(run|done|failed|cancelled)")


def _directory():
    if sys.platform == "win32":
        base = Path(os.environ["LOCALAPPDATA"])
    elif sys.platform == "darwin":
        base = Path.home() / "Library/Caches"
    else:
        return None
    return base / "MoonleafMini/Astra-v1" if base.is_absolute() else None


def _sweep(root):
    now = time.time()
    with os.scandir(root) as entries:
        for i, entry in enumerate(entries):
            if i >= 256:
                break
            match = _NAME.fullmatch(entry.name)
            if not match:
                continue
            try:
                if not entry.is_file(follow_symlinks=False):
                    continue
                info = entry.stat(follow_symlinks=False)
                ttl = 3600 if match[1] == "run" else 10
                if info.st_size == 0 and now - info.st_mtime > ttl:
                    os.unlink(entry.path)
            except OSError:
                pass


def _refresh(path):
    # Windows Python lacks utime(..., follow_symlinks=False).
    if os.utime in os.supports_follow_symlinks:
        os.utime(path, follow_symlinks=False)
    elif not path.is_symlink():
        os.utime(path)


class _Job:
    def __init__(self):
        self.path = None
        self.stop = threading.Event()

    def heartbeat(self):
        while not self.stop.wait(3):
            try:
                _refresh(self.path)
            except (OSError, NotImplementedError):
                return

    def finish(self, outcome):
        if not self.path or self.stop.is_set():
            return
        self.stop.set()
        try:
            if outcome not in ("done", "failed", "cancelled"):
                outcome = "failed"
            # utime never recreates a marker, even if the heartbeat races us.
            _refresh(self.path)
            self.path.replace(self.path.with_suffix("." + outcome))
        except (OSError, NotImplementedError):
            pass  # Lost terminal events expire on the reader.


def begin():
    job = _Job()
    try:
        root = _directory()
        if not root or any(p.is_symlink() or getattr(p, "is_junction", lambda: False)()
                           for p in (root.parent, root)):
            return job
        root.mkdir(parents=True, exist_ok=True, mode=0o700)
        _sweep(root)
        path = root / (uuid.uuid4().hex + ".run")
        with path.open("xb"):
            pass
        job.path = path
        threading.Thread(target=job.heartbeat, daemon=True, name="astra-heartbeat").start()
    except (OSError, KeyError, RuntimeError, ValueError):
        pass
    return job
