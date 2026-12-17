"""Package already built native clients together on macOS. Preserve executable bits."""
import hashlib
import re
from pathlib import Path
import subprocess
import sys
import zipfile

root = Path(__file__).resolve().parents[1]
subprocess.run([sys.executable, str(root / "tools/check_version.py")], check=True)
version = (root / "VERSION").read_text().strip()
out = root / "dist"
out.mkdir(exist_ok=True)
app = root / "macos/.build/Moonleaf.app"
subprocess.run(["codesign", "--verify", "--strict", str(app)], check=True)
subprocess.run([str(app / "Contents/MacOS/Moonleaf"), "--audio-check"], check=True)
common = ["VERSION", "README.md", "RELEASE-NOTES.md", "VERIFICATION.md", "LICENSE", "ASSET-LICENSE.md", "docs"]
win = ["Hermes-chan.exe", "optional/moonleaf-cues/MoonleafLetter.exe"]
def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()
if [sha(root / name).upper() for name in win] != (root / "Familiar-pair.sha256").read_text().splitlines():
    raise SystemExit("Mismatched Windows pair")
if len(list((root / "Radio").rglob("*.mid"))) != 20 or len(list((root / "Weather").glob("*.wav"))) != 6:
    raise SystemExit("Missing audio")
clients = {
    "Windows": ["Hermes-chan.exe", "optional/moonleaf-cues", "Familiar-pair.sha256",
                "Update-Familiar.ps1", "previews", "Radio", "Weather"],
    "macOS": ["macos/.build/Moonleaf.app", "optional/moonleaf-desk", "macos/optional/moonleaf-cues"]
}
def add(archive, folder, name):
    path = root / name
    dest = name.removeprefix("macos/.build/").removeprefix("macos/")
    for file in sorted(path.rglob("*")) if path.is_dir() else [path]:
        if not file.is_file() or file.name.startswith(".") or "__pycache__" in file.parts:
            continue
        target = Path(folder) / dest / file.relative_to(path)
        if folder.endswith("/macOS") and file.name == "Windows.md":
            # Avoid bundling legacy Windows preview reels in the Mac app ZIP.
            archive.writestr(target.as_posix(), re.sub(r"^!\[.*?\]\(.*?\)$", "", file.read_text(), flags=re.M))
        else:
            archive.write(file, target.as_posix())
packages = []
for kind in [*clients, "Combined"]:
    path = out / f"Familiar-{version}-{kind}.zip"
    packages.append(path)
    with zipfile.ZipFile(path, "x", zipfile.ZIP_DEFLATED, compresslevel=6) as archive:
        for client, files in clients.items():
            if kind not in [client, "Combined"]:
                continue
            for name in common + files:
                add(archive, f"Familiar-{version}/{client}", name)
    with zipfile.ZipFile(path) as archive:
        if archive.testzip():
            raise SystemExit("Corrupt ZIP")
(out / "SHA256SUMS").write_text("".join(f"{sha(p)}  {p.name}\n" for p in packages))
