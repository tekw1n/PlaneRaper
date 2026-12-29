#!/bin/bash
# Usage: record.sh [seconds, default 12, max 60]. Plays the real scene with a bot and writes gameplay.mp4 (with sound) and sheet.png (six stills).
# Works on a temporary copy of the project (about 2 GB, deleted at the end), so the editor may stay open.
set -euo pipefail
seconds=${1:-12}
[[ $seconds =~ ^[0-9]+$ ]] && ((seconds >= 1 && seconds <= 60)) || { echo "seconds must be 1-60" >&2; exit 2; }
skill=$(cd "$(dirname "$0")" && pwd)
project=$(cd "$skill/../../.." && pwd)
version=$(sed -n 's/^m_EditorVersion: //p' "$project/ProjectSettings/ProjectVersion.txt")
out=$(mktemp -d "$HOME/.cache/planeraper-video.XXXXXX") # on disk: /tmp may be in memory
copy=$out/project
trap 'rm -rf "$copy" "$out/frames"' EXIT
mkdir -p "$out/frames" "$copy/Assets/Recorder"

# Temp holds the lock of an open editor.
rsync -a --exclude /.git --exclude /Temp --exclude /Logs --exclude /Library/Search "$project/" "$copy/"
# Its own product name, so the bot's best score never lands in the PlayerPrefs of the real game.
sed -i 's/^  productName: .*/  productName: PlaneRaperRecorder/' "$copy/ProjectSettings/ProjectSettings.asset"
cp "$skill/GameplayRecorder.cs" "$copy/Assets/Recorder/"
echo '{"name":"Recorder","references":["PlaneRaper","Unity.InputSystem","UnityEngine.TestRunner","UnityEditor.TestRunner"],"overrideReferences":true,"precompiledReferences":["nunit.framework.dll"],"autoReferenced":false,"defineConstraints":["UNITY_INCLUDE_TESTS"]}' > "$copy/Assets/Recorder/Recorder.asmdef"

# No -nographics: the frames need a GPU.
if ! RECORD_FRAMES=$out/frames RECORD_SECONDS=$seconds LD_LIBRARY_PATH=$HOME/.local/lib/unity-compat \
  timeout 170 "$HOME/Unity/Hub/Editor/$version/Editor/Unity" -batchmode -projectPath "$copy" \
  -runTests -testPlatform PlayMode -testFilter GameplayRecorder -testResults "$out/results.xml" -logFile "$out/unity.log"; then
  echo "Recording failed, see $out/unity.log" >&2
  grep -E 'error CS|Exception:' "$out/unity.log" | sort -u | head >&2 || true
  grep -s '<message>' "$out/results.xml" | grep -v 'One or more child tests' >&2 || true
  exit 1
fi
grep -oE 'score [0-9]+, combo [0-9]+' "$out/results.xml" | head -1

ffmpeg -v error -framerate 30 -i "$out/frames/%04d.jpg" -f f32le -ar "$(cat "$out/frames/sound.rate")" -ac 2 -i "$out/frames/sound.f32" \
  -c:v libx264 -preset veryfast -crf 18 -pix_fmt yuv420p -c:a aac -b:a 192k "$out/gameplay.mp4"
ffmpeg -v error -framerate 30 -i "$out/frames/%04d.jpg" -vf "select='not(mod(n,$((seconds * 5))))',scale=360:-1,tile=6x1" -frames:v 1 "$out/sheet.png"
echo "$out/gameplay.mp4"
echo "$out/sheet.png"
