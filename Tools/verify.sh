#!/bin/bash
# Rebuilds content and scenes, then runs every test. Unity allows one process per project, so these run in turn.
cd "$(dirname "$0")/.." || exit 1; R="$(pwd -W)"
[ "$1" = "--skip-build" ] || Tools/unity.sh build -quit -executeMethod FunkyMonkey.EditorTools.SceneAssembler.BuildAll || exit 1
Tools/unity.sh edit -runTests -testPlatform EditMode -testResults "$R/Logs/edit.xml"
Tools/unity.sh play -runTests -testPlatform PlayMode -testResults "$R/Logs/play.xml"
for f in edit play; do echo "$f: $(grep -m1 -oE 'total="[0-9]+" passed="[0-9]+" failed="[0-9]+"' Logs/$f.xml)"; grep -oE '<test-case [^>]*result="Failed"' Logs/$f.xml | grep -oE ' name="[^"]*"'; done
echo "runtime errors:"; grep -hE "Exception:|NullReference|^Error|^Script error" Logs/build.log Logs/edit.log Logs/play.log | sort | uniq -c | head
