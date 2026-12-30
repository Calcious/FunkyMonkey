#!/bin/bash
# Runs the project's Unity version headless, one at a time (Unity allows one process per project folder).
# Usage: Tools/unity.sh <log-name> [unity args...]
# Exits 90 if Unity stays busy, 91 if the scripts do not compile (Unity would hang in a PlayMode run).
cd "$(dirname "$0")/.." || exit 1
ROOT="$(pwd -W 2>/dev/null || pwd)"; NAME="$1"; shift; LOCK=Logs/unity.lock; mkdir -p Logs
# First come, first served: a ticket per log name holds the time of the first request; touching it shows that its owner still waits.
# After exit 90 the ticket stays, so running the same command again within 20 minutes keeps the place in the line.
QUEUE=Logs/unity.queue; TICKET="$QUEUE/$NAME"; mkdir -p "$QUEUE"; find "$QUEUE" -type f -mmin +20 -delete 2>/dev/null
[ -s "$TICKET" ] || date +%s%N > "$TICKET"
first() { find "$QUEUE" -type f -newermt "-20 seconds" -exec awk "{print \$1, FILENAME}" {} + 2>/dev/null | sort -n | head -1 | cut -d" " -f2; }
GOT=; END=$((SECONDS + 540)); while [ $SECONDS -lt $END ]; do touch "$TICKET"; [ "$(first)" = "$TICKET" ] && mkdir "$LOCK" 2>/dev/null && GOT=1 && break; sleep 1; done
[ -n "$GOT" ] || { echo "Unity is still busy with another run (Logs/unity.lock). Your place in the line is kept: run the same command again"; exit 90; }
rm -f "$TICKET"
trap 'rmdir "$LOCK"' EXIT
# CS2012 only means that another check is writing the same file: wait and look again.
for TRY in 1 2 3 4 5; do
  FOUND="$(dotnet build Tools/CompileCheck -v q -nologo 2>&1 | grep -E "error CS" | sort -u)"
  BROKEN="$(echo "$FOUND" | grep -v CS2012 | head -10)"
  if [ -n "$BROKEN" ] || ! echo "$FOUND" | grep -q CS2012; then break; fi
  sleep 5
done
[ -z "$BROKEN" ] || { echo "$BROKEN"; echo "Not started: the scripts do not compile (Logs/$NAME.log is not from this run)"; exit 91; }
rm -f "Logs/$NAME.log"
"/c/Program Files/Unity/Hub/Editor/6000.2.9f1/Editor/Unity.exe" -batchmode -projectPath "$ROOT" -logFile "$ROOT/Logs/$NAME.log" "$@" &
UNITY=$!
while kill -0 $UNITY 2>/dev/null; do
  sleep 3
  grep -q "All compiler errors have to be fixed before you can enter playmode" "Logs/$NAME.log" 2>/dev/null && { echo "Stopped: compiler errors, Unity would wait forever"; kill -9 $UNITY; break; }
done
wait $UNITY; CODE=$?
grep -E "error CS[0-9]+|Scripts have compiler errors|executeMethod.*(threw|not found)" "Logs/$NAME.log" | sort -u | head -40
echo "unity exit $CODE (Logs/$NAME.log)"; exit $CODE
