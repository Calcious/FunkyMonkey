#!/bin/bash
# The second test lane: a plain copy of this project in the folder "<project>-lane2", with its own Library, so that two Unity
# processes can test at once. Tools/unity.sh uses it by itself when it exists. Everything goes one way, from here to there.
# Usage: Tools/test-lane.sh setup    make the lane (about 9 GB; refuses when less than 25 GB would stay free)
#        Tools/test-lane.sh sync     bring the sources up to date (Tools/unity.sh does this before every run)
#        Tools/test-lane.sh remove   delete the lane; nothing else needs to change
cd "$(dirname "$0")/.." || exit 1
ROOT="$(pwd -W 2>/dev/null || pwd)"; LANE="$ROOT-lane2"; MAIN_LOCK=Logs/unity.lock; LANE_LOCK=Logs/unity.lock2
mirror() { # copies what differs and deletes what is gone; robocopy says 0 for "nothing to do", 8 and more for errors
  MSYS_NO_PATHCONV=1 robocopy "$(cygpath -w "$1")" "$(cygpath -w "$2")" /MIR /R:3 /W:1 /MT:8 /NFL /NDL /NJH /NJS /NP "${@:3}" > /dev/null; }
settings() { # the lane has its own product name: so it has its own PlayerPrefs, save folder and temporary folder
  sed 's/^  productName: .*/  productName: Funky Monkey Lane 2/' ProjectSettings/ProjectSettings.asset > "$LANE/lane.tmp" || return 1
  grep -q '^  productName: Funky Monkey Lane 2' "$LANE/lane.tmp" || { echo "The product name was not found in ProjectSettings.asset"; return 1; }
  cmp -s "$LANE/lane.tmp" "$LANE/ProjectSettings/ProjectSettings.asset" && rm "$LANE/lane.tmp" || mv -f "$LANE/lane.tmp" "$LANE/ProjectSettings/ProjectSettings.asset"; }
sync() {
  [ -d "$LANE" ] || { echo "There is no second lane: Tools/test-lane.sh setup"; return 1; }
  local try folder code copied
  rm -f "${LANE:?}"/Assets/InitTestScene*   # what the test runner forgets when it is stopped; the same files of a running test here are not copied
  # Someone may save a file while it runs: repeat until a pass finds nothing new, so the lane holds one state of the sources.
  for try in 1 2 3 4; do
    copied=
    for folder in Assets Packages ProjectSettings Docs Tools/CompileCheck; do
      mirror "$folder" "$LANE/$folder" /XD bin obj /XF ProjectSettings.asset "InitTestScene*"; code=$?
      [ $code -lt 8 ] || { echo "Could not copy $folder to the second lane (robocopy $code)"; return 1; }
      [ $((code & 1)) -eq 0 ] || copied=1
    done
    settings || return 1
    [ -n "$copied" ] || break
  done; }
case "$1" in
  setup)
    [ ! -e "$LANE" ] || { echo "The second lane exists already"; exit 1; }
    NEED=$(MSYS_NO_PATHCONV=1 robocopy "$(cygpath -w .)" 'C:\none' /E /L /BYTES /NFL /NDL /NJH /XD Logs Builds Temp obj bin PlayerDataCache BuildPlayerData Bee .git | awk '/Bytes :/ {printf "%d", $3 / 1048576}')
    FREE=$(df -m . | awk 'NR == 2 {print $4}'); echo "The lane needs $NEED MB, $FREE MB are free"
    [ -n "$NEED" ] && [ $((FREE - NEED)) -ge 25600 ] || { echo "Not made: less than 25 GB would stay free"; exit 1; }
    mkdir "$MAIN_LOCK" 2>/dev/null || { echo "Unity is busy; try again when no run is going"; exit 90; }
    trap 'rmdir "$MAIN_LOCK"' EXIT
    # The imported Library saves the lane a long first import. Build caches and anything bound to this folder stay out.
    mkdir -p "$LANE/Logs" && mirror Library "$LANE/Library" /XD PlayerDataCache BuildPlayerData Bee /XF ilpp.pid '*-lock'
    [ $? -lt 8 ] && sync && echo "The second lane is ready" ;;
  sync) sync ;;
  remove)
    mkdir "$LANE_LOCK" 2>/dev/null || { echo "The second lane is running a test; try again later"; exit 90; }
    trap 'rmdir "$LANE_LOCK"' EXIT
    case "$LANE" in *-lane2) rm -rf "${LANE:?}" && echo "The second lane is gone" ;; esac ;;
  *) sed -n '2,7p' "$0"; exit 1 ;;
esac
