#!/bin/bash
# Runs the project's Unity version headless. Unity allows one process per project folder, so runs wait in one line.
# Usage: Tools/unity.sh <log-name> [unity args...]
# Exits 90 if Unity stays busy, 91 if the scripts do not compile (Unity would hang in a PlayMode run).
# There are two lanes: this folder (main) and, when it exists, a copy of it (Docs/Production/27-testing.md). Only -runTests may use
# the copy; whatever writes assets or builds the game stays in main. Tests marked [Category("Quiet")] run while the other lane is empty.
cd "$(dirname "$0")/.." || exit 1
ROOT="$(pwd -W 2>/dev/null || pwd)"; NAME="$1"; shift; mkdir -p Logs
LOCK=(- Logs/unity.lock Logs/unity.lock2); INFO=(- Logs/unity.info1 Logs/unity.info2); FOLDER=(- "$ROOT" "$ROOT-lane2")
SPARE_MB=5120; UNITY_MB=${UNITY_MB:-3000}   # free memory a second run needs, and what one Unity grows to

# What may this run do? wants: the lanes it can use. Quiet runs want both lanes at once.
value() { local take=; for arg in "${@:2}"; do [ -n "$take" ] && { echo "$arg"; return; }; [ "$arg" = "$1" ] && take=1; done; }
quiet() { # does the run contain a test that is marked Quiet?
  local filter category folder=Assets/Tests part names; filter="$(value -testFilter "$@")"; category="$(value -testCategory "$@")"
  case "$category" in *'!Quiet'*) return 1 ;; *Quiet*) return 0 ;; esac
  [ -d "Assets/Tests/$(value -testPlatform "$@")" ] && folder="Assets/Tests/$(value -testPlatform "$@")"
  names="$(bash Tools/test-list.sh quiet "$folder")"; [ -n "$names" ] || return 1
  [ -n "$filter" ] || return 0
  while IFS= read -r part; do [ -n "$part" ] && echo "$names" | grep -qE -- "$part" && return 0; done <<< "${filter//;/$'\n'}"
  return 1; }
KIND=main; WRITES=1
case " $* " in *" -runTests "*)
  WRITES=; KIND=any
  if quiet "$@"; then KIND=quiet; else case " $* " in *[Tt]railer*|*Film*|*" -film "*|*" -executeMethod "*) KIND=main ;; esac; fi ;;
esac
case " $* " in *" -executeMethod "*) KIND=main; WRITES=1 ;; esac
[ -d "${FOLDER[2]}/Library" ] || KIND=main
[ "$UNITY_LANE" = 1 ] && [ $KIND = any ] && KIND=main   # for tests of this script
[ "$UNITY_LANE" = 2 ] && [ $KIND = any ] && KIND=lane2

# First come, first served: a ticket per log name holds the time of the first request and the kind of run; touching it shows that its
# owner still waits. After exit 90 the ticket stays, so running the same command again within 20 minutes keeps the place in the line.
QUEUE=Logs/unity.queue; TICKET="$QUEUE/$NAME"; mkdir -p "$QUEUE"; find "$QUEUE" -type f -mmin +20 -delete 2>/dev/null
SINCE="$(awk '{print $1; exit}' "$TICKET" 2>/dev/null)"; echo "${SINCE:-$(date +%s%N)} $KIND" > "$TICKET"
earlier() { # is someone who came earlier waiting for lane $1?
  find "$QUEUE" -type f -newermt "-20 seconds" -exec awk '{print $1, ($2 ? $2 : "main"), FILENAME}' {} + 2>/dev/null | sort -n |
    awk -v me="$TICKET" -v lane="$1" '$3 == me {exit} lane == 1 && $2 != "lane2" || lane == 2 && $2 != "main" {found = 1; exit} END {exit !found}'; }
free_mb() { awk '/^MemFree/ {m = $2} /^SwapFree/ {s = $2} END {t = m; if (m + s < t) t = m + s; printf "%d", t / 1024}' /proc/meminfo; }
used_mb() { # memory of the Unity in lane $1 right now
  local id; id="$(awk '$1 == "pid" {print $2}' "${INFO[$1]}" 2>/dev/null)"; [ -n "$id" ] || { echo 0; return; }
  MSYS_NO_PATHCONV=1 tasklist /FI "PID eq $id" /FO CSV /NH 2>/dev/null | awk -F'","' '{gsub(/[^0-9]/, "", $5); printf "%d", $5 / 1024; exit}'; }
room() { # enough memory for a second run beside lane $1? A Unity that just started has not taken all of its share yet.
  local used grow; used="$(used_mb "$1")"; grow=$((UNITY_MB - ${used:-0})); [ $grow -gt 0 ] || grow=0
  [ $(($(free_mb) - grow)) -ge $SPARE_MB ]; }
busy() { [ -d "${LOCK[$1]}" ]; }
says() { grep -q "^$2" "${INFO[$1]}" 2>/dev/null; }
claim() { # takes a lane for this run, or answers no
  local lane other
  if [ $KIND = quiet ]; then
    busy 1 || busy 2 || earlier 1 || earlier 2 && return 1
    mkdir "${LOCK[1]}" 2>/dev/null || return 1
    mkdir "${LOCK[2]}" 2>/dev/null || { rmdir "${LOCK[1]}"; return 1; }
    GOT=2; HELD="1 2"; return 0
  fi
  for lane in 2 1; do
    [ $lane = 2 ] && [ $KIND = main ] && continue
    [ $lane = 1 ] && [ $KIND = lane2 ] && continue
    busy $lane && continue; earlier $lane && continue
    other=$((3 - lane))
    if busy $other; then
      room $other || continue
      [ $lane = 2 ] && says 1 writes && continue        # the sources are being rebuilt: no copy of a half-made state
      [ $lane = 1 ] && [ -n "$WRITES" ] && says 2 copying && continue
    fi
    mkdir "${LOCK[$lane]}" 2>/dev/null || continue
    GOT=$lane; HELD=$lane; return 0
  done
  return 1; }
GOT=; HELD=; DOOR=Logs/unity.door; END=$((SECONDS + 540))
free_lanes() { local lane; for lane in $HELD; do rm -f "${INFO[$lane]}"; rmdir "${LOCK[$lane]}" 2>/dev/null; done; HELD=; }
trap free_lanes EXIT; trap 'exit 1' TERM INT HUP
while [ $SECONDS -lt $END ]; do
  touch "$TICKET"
  find $DOOR -maxdepth 0 -mmin +1 -exec rmdir {} \; 2>/dev/null
  if mkdir $DOOR 2>/dev/null; then   # one at a time through the door, so that two runs never judge the memory at the same moment
    if claim; then
      for L in $HELD; do echo "$([ -n "$WRITES" ] && echo writes || echo tests) $NAME" > "${INFO[$L]}"; done
      [ "$GOT" = 2 ] && echo copying >> "${INFO[2]}"
    fi
    rmdir $DOOR
  fi
  [ -z "$GOT" ] || break
  sleep 1
done
[ -n "$GOT" ] || { echo "Unity is still busy with another run (Logs/unity.lock). Your place in the line is kept: run the same command again"; exit 90; }
rm -f "$TICKET"; WORK="${FOLDER[$GOT]}"
if [ "$GOT" = 2 ]; then
  bash Tools/test-lane.sh sync || { echo "Not started: the second lane could not be brought up to date (Logs/$NAME.log is not from this run)"; exit 92; }
  sed -i '/^copying/d' "${INFO[2]}"
fi
# CS2012 only means that another check is writing the same file: wait and look again.
for TRY in 1 2 3 4 5; do
  FOUND="$(dotnet build "$WORK/Tools/CompileCheck" -v q -nologo 2>&1 | grep -E "error CS" | sort -u)"
  BROKEN="$(echo "$FOUND" | grep -v CS2012 | head -10)"
  if [ -n "$BROKEN" ] || ! echo "$FOUND" | grep -q CS2012; then break; fi
  sleep 5
done
[ -z "$BROKEN" ] || { echo "$BROKEN"; echo "Not started: the scripts do not compile (Logs/$NAME.log is not from this run)"; exit 91; }
FILTER="$(value -testFilter "$@")"; [ -z "$FILTER" ] || bash Tools/test-list.sh tests | perl Tools/test-filter.pl "$FILTER"
rm -f "Logs/$NAME.log"
"${UNITY_EXE:-/c/Program Files/Unity/Hub/Editor/6000.2.9f1/Editor/Unity.exe}" -batchmode -projectPath "$WORK" -logFile "$ROOT/Logs/$NAME.log" "$@" &
UNITY=$!; WINPID="$(cat /proc/$UNITY/winpid 2>/dev/null)"
for L in $HELD; do echo "pid $WINPID" >> "${INFO[$L]}"; done
while kill -0 $UNITY 2>/dev/null; do
  sleep 3
  grep -q "All compiler errors have to be fixed before you can enter playmode" "Logs/$NAME.log" 2>/dev/null && { echo "Stopped: compiler errors, Unity would wait forever"; kill -9 $UNITY; break; }
done
wait $UNITY; CODE=$?
if [ "$GOT" = 2 ]; then   # pictures and reports that tests write to Logs/ belong here too
  (cd "$WORK/Logs" && find . -type f ! -name 'shadercompiler*' -print0 | while IFS= read -r -d '' F; do mkdir -p "$ROOT/Logs/$(dirname "$F")"; mv -f "$F" "$ROOT/Logs/$F"; done)
fi
# A test that fails only in the clean-up guard comes too late for the exit code of Unity (2 for failed tests), but it is in the result file.
RESULTS="$(value -testResults "$@")"; case "$RESULTS" in ""|/*|?:*) ;; *) RESULTS="$ROOT/$RESULTS" ;; esac
[ $CODE = 0 ] && [ -n "$RESULTS" ] && grep -qE "<test-run [^>]*result=\"Failed" "$RESULTS" 2>/dev/null && CODE=2
grep -E "error CS[0-9]+|Scripts have compiler errors|executeMethod.*(threw|not found)" "Logs/$NAME.log" | sort -u | head -40
echo "unity exit $CODE (Logs/$NAME.log)"; exit $CODE
