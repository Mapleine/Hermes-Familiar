"""Package native clients on Mac or import the signed ZIP verified on the Mac builder."""
import argparse
import hashlib
import plistlib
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
parser = argparse.ArgumentParser()
parser.add_argument("--verified-mac", nargs=2, metavar=("ZIP", "SHA256"),
                    help="App-only archive and digest from the Mac after codesign and audio checks")
args = parser.parse_args()
if not args.verified_mac:
    subprocess.run(["codesign", "--verify", "--strict", str(app)], check=True)
    subprocess.run([str(app / "Contents/MacOS/Moonleaf"), "--audio-check"], check=True)
common = ["VERSION", "README.md", "RELEASE-NOTES.md", "VERIFICATION.md", "LICENSE", "ASSET-LICENSE.md", "docs"]
win = ["Hermes-chan.exe", "optional/moonleaf-cues/MoonleafLetter.exe"]
def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()
if [sha(root / name).upper() for name in win] != (root / "Familiar-pair.sha256").read_text().splitlines():
    raise SystemExit("Mismatched Windows pair")
stations = ("Blue Haven", "Cometline", "Endless Fantasy", "Porchlight")
if (any(len(list((root / "Radio" / name).glob("*"))) != 6 for name in stations)
        or len(list((root / "Radio").rglob("*.mid"))) != 6 * len(stations) - 1
        or len(list((root / "Radio").rglob("*.wav"))) != 1
        or len(list((root / "Weather").glob("*.wav"))) != 6):
    raise SystemExit("Missing audio")
clients = {
    "Windows": ["Hermes-chan.exe", "optional/MacDesk.py", "optional/Messenger.py", "optional/moonleaf-cues", "Familiar-pair.sha256",
                "Update-Familiar.ps1", "previews", "Radio", "Weather"],
    "macOS": ["macos/.build/Moonleaf.app", "optional/moonleaf-desk", "macos/optional/moonleaf-cues"]
}
def add(archive, folder, name):
    path = root / name
    if path == app and args.verified_mac:
        source, digest = args.verified_mac
        if sha(Path(source)) != digest.lower():
            raise SystemExit("Mac transfer mismatch")
        with zipfile.ZipFile(source) as native:
            contents = "Moonleaf.app/Contents/"
            info = plistlib.loads(native.read(contents + "Info.plist"))
            if info["CFBundleShortVersionString"] != version:
                raise SystemExit("Wrong Mac version")
            if not native.getinfo(contents + "MacOS/Moonleaf").external_attr >> 16 & 0o111:
                raise SystemExit("Missing Mac executable mode")
            expected = {contents + "Resources/" + f.relative_to(root).with_suffix(".m4a").as_posix()
                        for f in (root / "Radio").glob("*/*") if f.is_file()}
            if expected != {name for name in native.namelist() if name.endswith(".m4a")}:
                raise SystemExit("Mac soundtrack mismatch")
            for entry in native.infolist():
                if entry.is_dir():
                    continue
                if not entry.filename.startswith(contents) or ".." in entry.filename.split("/"):
                    raise SystemExit("Unexpected Mac file")
                target = zipfile.ZipInfo(folder + "/" + entry.filename, entry.date_time)
                target.create_system = 3
                target.external_attr = entry.external_attr
                archive.writestr(target, native.read(entry), compress_type=zipfile.ZIP_DEFLATED)
        return
    dest = name.removeprefix("macos/.build/").removeprefix("macos/")
    for file in sorted(path.rglob("*")) if path.is_dir() else [path]:
        if not file.is_file() or file.name.startswith(".") or "__pycache__" in file.parts:
            continue
        target = Path(folder) / dest / file.relative_to(path)
        if folder.endswith("/macOS") and file.name == "Windows.md":
            # Avoid bundling legacy Windows preview reels in the Mac app ZIP.
            archive.writestr(target.as_posix(), re.sub(r"^!\[.*?\]\(.*?\)$", "", file.read_text(encoding="utf8"), flags=re.M))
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
