#!/bin/bash
set -euo pipefail
cd "$(dirname "$0")"
swift build -c release
APP=".build/Moonleaf.app"
stage="$(mktemp -d .build/package.XXXXXX)"
bundle="$stage/Moonleaf.app"
mkdir -p "$bundle/Contents/MacOS" "$bundle/Contents/Resources"
cp .build/release/Moonleaf "$bundle/Contents/MacOS/Moonleaf"
cp packaging/Info.plist "$bundle/Contents/Info.plist"
dotnet run -c Release --project ../tools/RadioBake -- "$PWD/../Radio" "$PWD/$bundle/Contents/Resources/Radio"
codesign --force --sign - "$bundle"
codesign --verify --strict "$bundle"
"$bundle/Contents/MacOS/Moonleaf" --audio-check
if [[ -e "$APP" ]]; then mv "$APP" "$stage/previous.app"; fi
mv "$bundle" "$APP"
if [[ -d .build/Radio ]]; then mv .build/Radio "$stage/old-radio"; fi
cp -R "$APP/Contents/Resources/Radio" .build/Radio
echo "Built $APP"
