# Testing

One command tests the game. It tells you in a few lines what happened.

| When | Command | What it runs |
|---|---|---|
| While you work | `Tools/test.sh changed` | The test classes that belong to the files changed since the last commit, and a small smoke set |
| Before a release | `Tools/test.sh full` | Everything, split over two lanes |
| Balance duels, only when wanted | `Tools/test.sh extra duels` | The `extra duels` line of `Tools/test-groups.txt`: the final boss and an average player against each boss |
| To see what would run | `Tools/test.sh plan` or `Tools/test.sh plan changed` | Nothing; it prints the parts and their expected time |

The last line says `RESULT: passed` or `RESULT: NOT passed`. Exit codes: 0 passed; 1 a test failed, or a test that exists has no result; 2 a test class or a changed file is in no group, or a test on request is not in the list of those; 3 the sources changed while it ran, so do it again when nobody is editing. Results are in `Logs/test-full` and `Logs/test-changed`.

One class only, as before: `Tools/unity.sh <name> -runTests -testPlatform PlayMode -testResults "$(pwd -W)/Logs/<name>.xml" -testFilter "TitleTests"`.

## Which class belongs to which file
`Tools/test-groups.txt` is a readable list: a part of a path on the left, test classes on the right. A new PlayMode class must be named there, or `Tools/test.sh` stops with exit code 2. EditMode classes need no line. `full` ignores the paths and runs every class.

No test can be forgotten silently. `Tools/test-list.sh tests` reads every test with its full name from the sources, Unity writes its own list to `Logs/test-names.txt`, and both are compared with the results by full name. Unity itself says nothing when a part of a `-testFilter` matches no test, which is how two classes were once missed in a release test; `Tools/unity.sh` now prints a NOTE for each such name.

Tests marked `[Explicit]`, such as duels, films and photographs, run only when somebody asks for them. They stand in the line `on request` of `Tools/test-groups.txt`, and every summary names them.

## Two lanes
Unity allows one process per project folder. The second lane is a plain copy of the project beside it, in `<project>-lane2`, with its own Library. `Tools/unity.sh` brings it up to date before every run (one way, deletions too) and sends test runs there when it is free. Nobody has to think about it.

- Whatever writes assets or builds the game (`-executeMethod`, the Windows build) always runs in the main folder. No copy is made while it runs.
- First come, first served, over both lanes. Exit codes 90 (busy, run the same command again) and 91 (does not compile) are as before; 92 means the copy could not be made.
- A second Unity starts only when about 5 GB of memory stay free, counting what the first one will still take. Otherwise it waits.
- The copy has its own product name, so it has its own options (PlayerPrefs), save folder and temporary folder. Logs, results and pictures come back to `Logs/` here.
- Make it: `Tools/test-lane.sh setup` (about 9 GB; it refuses when less than 25 GB would stay free). Remove it: `Tools/test-lane.sh remove`. Without it everything runs in the main folder.

## Quiet tests
Tests that measure time, listen to the running sound, or count flashes carry `[Category("Quiet")]`. They run alone, never beside another Unity. `Tools/unity.sh` sees by itself whether a run contains one.

## The clean-up guard
All tests of a run share one process. `SharedStateGuard` looks after every test whether the shared state is as it was: static events, replaced services, time, sound, input settings and devices, the save in use, the options. If not, the test fails and the message names what it left behind. The guard puts it back, so the next tests are not blamed.

How to stay clean:
- Take a handler back with `-=`, or call `SharedState.DropTestHandlers()` in the TearDown. In PlayMode never use `=` on an event and never `GameEvents.ResetAll()`: both silence the game's own listeners for all later tests.
- Put options back as they were, also "not set" : `options = SharedState.KeepOptions()` in SetUp and `options.Dispose()` in TearDown.

## The same result every time
The guard also fixes chance: every test starts with random numbers of its own that are the same in each run, and so do the bosses it meets. Tests marked `[Explicit]`, such as `BotDuel`, keep real chance. A test that must not depend on the speed of the computer sets `Time.captureDeltaTime` once its scene is loaded (not before: waits would pass faster than the loading) and sets it back to 0. The big shows run on real time, so the flash check paces its pictures to sixty a second instead. Its count can still differ by one between runs, always below the limit so far.

The second lane starts every run with the options of a first start. A run stopped by hand in the main folder can leave an option behind.
