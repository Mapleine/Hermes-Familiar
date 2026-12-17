"""Check the single release number against both native metadata formats."""
from pathlib import Path
import plistlib
import re

root = Path(__file__).resolve().parents[1]
version = (root / "VERSION").read_text().strip()
if not re.fullmatch(r"\d+\.\d+\.\d+", version):
    raise SystemExit("Expected major.minor.patch")
metadata = (root / "src/Version.cs").read_text()
for field, suffix in [("Version", ".0"), ("FileVersion", ".0"), ("InformationalVersion", "")]:
    if f'Assembly{field}("{version}{suffix}")' not in metadata:
        raise SystemExit("Windows version mismatch in " + field)
info = plistlib.loads((root / "macos/packaging/Info.plist").read_bytes())
if info["CFBundleShortVersionString"] != version:
    raise SystemExit("Mac version mismatch")
for file in ["README.md", "RELEASE-NOTES.md", "VERIFICATION.md"]:
    if version not in (root / file).read_text(encoding="utf-8-sig").splitlines()[0]:
        raise SystemExit("Update " + file)
print("Familiar", version, "Mac build", info["CFBundleVersion"])
def fringe(path, marker):
    line = next(line for line in (root / path).read_text().splitlines() if marker in line)
    return [int(x) for x in re.findall(r"-\d+", line)]
outline = fringe("src/Hermes.cs", "int[] Fringe")
if len(outline) != 43 or outline != fringe("macos/Sources/Moonleaf/Character.swift", "let fringe"):
    raise SystemExit("Fringe outlines differ")
