"""Keep SSH open and alternate with a native client on the serial server."""
import json
import os
import socket
import subprocess
import sys
import tempfile
import threading
from pathlib import Path

relay = Path(__file__).parent / "moonleaf-desk" / "relay.py"
with tempfile.TemporaryDirectory(dir="/tmp") as home, socket.socket(socket.AF_UNIX) as server:
    folder = Path(home) / ".hermes" / "moonleaf-desk"
    folder.mkdir(mode=0o700, parents=True)
    path = str(folder / "test.sock")
    server.bind(path)
    server.listen(2)
    def serve():
        for _ in range(6):
            conn, _ = server.accept()
            with conn, conn.makefile("rb") as stream:
                for line in stream:
                    conn.sendall(line)
    threading.Thread(target=serve, daemon=True).start()
    with subprocess.Popen([sys.executable, str(relay)], env=dict(os.environ, HOME=home),
                          stdin=subprocess.PIPE, stdout=subprocess.PIPE) as proc:
        try:
            for n in range(3):
                line = json.dumps({"probe": n}).encode() + b"\n"
                proc.stdin.write(line)
                proc.stdin.flush()
                assert proc.stdout.readline() == line
                with socket.socket(socket.AF_UNIX) as client:
                    client.settimeout(1)
                    client.connect(path)
                    client.sendall(line)
                    assert client.recv(128) == line
            folder.chmod(0o755)
            proc.stdin.write(b"{}\n")
            proc.stdin.flush()
            assert json.loads(proc.stdout.readline()) == {"waiting": True}
        finally:
            proc.terminate()
print("PASS alternating relay/native polls and private-directory enforcement")
