#!/bin/bash
# Tests the game. Docs/Production/27-testing.md explains it.
# Usage: Tools/test.sh changed         what belongs to the files changed since the last commit (Tools/test-groups.txt), and a small smoke set
#        Tools/test.sh full            everything, split over both lanes
#        Tools/test.sh extra <group>   tests that only run on request, chosen as a group in Tools/test-groups.txt, such as "duels"
#        Tools/test.sh plan            shows what "full" would do, without running it ("plan changed", "plan extra duels": the same for those)
# Exits 0 only when every test that exists ran and passed (full), or every chosen test (changed, extra). 1: a test failed, or one
# that exists has no result. 2: a test class or a changed file is in no group, or an [Explicit] test is not in the list of those.
# 3: the sources changed while it ran, so the parts did not all test the same game.
cd "$(dirname "$0")/.." || exit 1
R="$(pwd -W 2>/dev/null || pwd)"; [ "$1" = plan ] && { SHOW=1; shift; set -- "${1:-full}" "$2"; }
MODE="$1"; EXTRA="$2"
case "$MODE" in full|changed) EXTRA= ;; extra) ;; *) sed -n "3,9p" "$0"; exit 1 ;; esac
OUT="Logs/test-$MODE"; [ -z "$SHOW" ] || OUT=Logs/test-plan
TIMES=Logs/test-durations.txt; FROM=$SECONDS; CHUNK=900   # seconds: a part of the plan is about this long
if [ -z "$SHOW" ]; then   # two of these at once would share the same names
  mkdir "Logs/test-$MODE.running" 2>/dev/null || { echo "Tools/test.sh $MODE is running already (if not: remove Logs/test-$MODE.running)"; exit 1; }
  trap 'rmdir "Logs/test-$MODE.running"' EXIT
fi
mkdir -p "$OUT"; find "${OUT:?}" -maxdepth 1 -type f -delete; find "${OUT:?}" -maxdepth 1 -type d -name 'taken-*' -empty -delete; touch "$TIMES"
bash Tools/test-list.sh tests > "$OUT/tests.txt"
# Unity writes some project settings anew at the end of a run without changing a letter, so those are compared by content.
sources() { { find Assets \( -name 'InitTestScene*' -o -name '*.meta' \) -prune -o -type f -printf '%p %s %T@\n'; find Packages ProjectSettings -type f -exec cksum {} + | awk '{print $3, $1, $2}'; } | sort; }
sources > "$OUT/sources.txt"
[ "$MODE" = changed ] && { git -c core.safecrlf=false diff --name-only HEAD; git ls-files --others --exclude-standard; } > "$OUT/files.txt"

# The plan has one line per part: name, platform, kind, estimated seconds and classes.
perl Tools/test-plan.pl plan "$MODE${EXTRA:+ $EXTRA}" "$OUT" Tools/test-groups.txt "$TIMES" $CHUNK || exit 2
echo "Plan ($MODE${EXTRA:+ $EXTRA}): $(perl Tools/test-plan.pl describe "$OUT")"
[ -n "$SHOW" ] && { awk -F'\t' '{printf "  %-10s %-9s %-6s %5d s  %s\n", $1, $2, $3, $4, $5}' "$OUT/plan.txt" | sed 's/FunkyMonkey\.Tests\.//g'; exit 0; }

part() { # runs one line of the plan; exit 90 only means that the queue was long
  local name platform kind seconds classes names try code=90 category='!Quiet'
  IFS=$'\t' read -r name platform kind seconds classes <<< "$1"; [ "$kind" = quiet ] && category=Quiet
  local run="test-$MODE-$name"; rm -f "Logs/$run.xml"
  names="$(echo "$classes" | sed 's/\./\\./g; s/ /|/g')"
  # An [Explicit] test runs only when the filter asks for nothing but names.
  if [ "$kind" = extra ]; then set -- -testFilter "^($names)(\\(|\$)"; else set -- -testCategory "$category" -testFilter "^($names)\\."; fi
  for try in $(seq 1 40); do
    bash Tools/unity.sh "$run" -runTests -testPlatform "$platform" -testResults "$R/Logs/$run.xml" "$@" < /dev/null > "$OUT/$name.out" 2>&1
    code=$?; [ $code = 90 ] || break
  done
  cp "Logs/$run.xml" "$OUT/$name.xml" 2>/dev/null; echo "$code" > "$OUT/$name.exit"
  [ Logs/test-names.txt -nt "$OUT/tests.txt" ] && cp Logs/test-names.txt "$OUT/$name.names"
  echo "  $name done after $(((SECONDS - FROM) / 60)) min: Unity exit $code, $(grep -m1 -oE 'total="[0-9]+" passed="[0-9]+" failed="[0-9]+"' "$OUT/$name.xml" 2>/dev/null || echo 'no result file')"; }
worker() { # takes the next part until none is left; mkdir decides who gets it
  local line; while IFS= read -r line; do mkdir "$OUT/taken-${line%%$'\t'*}" 2>/dev/null && part "$line"; done < <(awk -F'\t' '$3 != "quiet"' "$OUT/plan.txt"); }
worker & A=$!; B=
[ -d "$R-lane2/Library" ] && { worker & B=$!; }
wait $A $B
while IFS= read -r LINE; do part "$LINE"; done < <(awk -F'\t' '$3 == "quiet"' "$OUT/plan.txt")   # alone, when nothing else runs

perl Tools/test-plan.pl report "$OUT" "$TIMES"; CODE=$?
printf 'Time: %d min %d s\n' $(((SECONDS - FROM) / 60)) $(((SECONDS - FROM) % 60))
if ! sources | cmp -s - "$OUT/sources.txt"; then
  echo "The sources changed while this ran, so the parts did not all test the same game:"
  sources | diff "$OUT/sources.txt" - | awk '/^[<>]/ {print "  " $2}' | sort -u | head -8
  [ $CODE = 0 ] && CODE=3
fi
[ $CODE = 0 ] && echo "RESULT: passed" || echo "RESULT: NOT passed (exit $CODE)"
exit $CODE
