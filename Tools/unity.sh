#!/bin/bash
# Runs the project's Unity version headless, one at a time (Unity allows one process per project folder).
# Usage: Tools/unity.sh <log-name> [unity args...]
cd "$(dirname "$0")/.." || exit 1
ROOT="$(pwd -W 2>/dev/null || pwd)"; NAME="$1"; shift; LOCK=Logs/unity.lock; mkdir -p Logs
GOT=; for _ in $(seq 1 180); do mkdir "$LOCK" 2>/dev/null && GOT=1 && break; sleep 3; done
[ -n "$GOT" ] || { echo "Unity is still busy with another run (Logs/unity.lock)"; exit 90; }
trap 'rmdir "$LOCK"' EXIT
"/c/Program Files/Unity/Hub/Editor/6000.2.9f1/Editor/Unity.exe" -batchmode -projectPath "$ROOT" -logFile "$ROOT/Logs/$NAME.log" "$@"
CODE=$?
grep -E "error CS[0-9]+|Scripts have compiler errors|executeMethod.*(threw|not found)" "Logs/$NAME.log" | sort -u | head -40
echo "unity exit $CODE (Logs/$NAME.log)"; exit $CODE
