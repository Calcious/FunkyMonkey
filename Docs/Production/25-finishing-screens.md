# 25 Finishing screens

The screen after a duel. Victory comes in with a show that grows with the grade; Defeat uses the same lacquer and gold, but is calm and there at once.

## Where things are

| What | File |
| --- | --- |
| Timetable of every grade, and the rule for presses | `Assets/Scripts/UI/Shared/FinishPlan.cs` (`FinishPlan`, `FinishGate`) |
| Everything that moves, as a function of time | `Assets/Scripts/UI/Shared/FinishScene.cs` |
| Rays, lamps, mirror ball spots, record (painted in code, no picture files) | `Assets/Scripts/UI/Shared/FinishLights.cs` |
| Drawing in the game | `Assets/Scripts/UI/Kit/FinishView.cs`, `FinishDancer.cs` |
| Screens | `ResultScreen.cs`, `VictoryScreen.cs`, `DefeatScreen.cs`, `TutorialEnd.cs` |
| Art | `Tools/UiForge/Finish.cs` -> `finish_atlas.png` (17 KB) |

Look at it without Unity: `dotnet run --project Tools/UiForge -- finish` redraws the atlas and writes `Tools/UiForge/preview/finish_sheet.png`, every grade over time.

## What each grade adds

| Grade | Choice after | Show |
| --- | --- | --- |
| C | 1.5 s | Picture fades in, one brush stroke behind Funky, slash, a plain iron seal is set down. |
| B | 2.4 s | One lamp, a record rolls in, Funky drops onto the stage, panel slides in, numbers count, bronze medal, one ring, a handful of paper. |
| A | 3.5 s | Two lamps, spinning record, Funky's headspin, show bulbs, fans, gold medal with laurels, two rings, shake, two paper cannons, sparks beside the stage. |
| S | 4.8 s | Gong in the dark, four lamps, gold record, mirror ball, title slams down, lights hold their breath, giant S lands, three rings across the screen, two volleys of paper, crown, sun rays, fountains and gold leaf that never stop. |

A new best run gets a ribbon with sparks, a first win a "1st" seal on the portrait. With the seal the katana of that boss drops in over Funky and floats there in its own light (`UiLayout.Result.Katana`, picture from `KatanaPictures`). Neither takes extra time.

## Presses

- Presses in the first 0.6 s do nothing: they belong to the fight.
- Then any key or button jumps to the finished picture.
- The choice opens after 0.3 s without a press, or after 1 s if somebody keeps hammering, and never in the frame of a press.
- Defeat has no show. Retry works after 0.6 s, as before.

## Reduced flashing

No white flash, rays and lamps stand still, bulbs glow steadily. Without the setting there are at most two white flashes in a show (S: gong and grade; A: grade).

## Cues for the sound

`UiSignals.FinishCued(FinishCue cue, DuelGrade grade, int index)`, raised once per moment. `index` counts moments of the same kind (lamps, bursts). As long as nobody listens, the screen plays the old confirm click at Slash and Grade; the first listener replaces both.

Seconds since the screen opened. "-" means the grade does not have it.

| Cue | C | B | A | S | Character of the sound |
| --- | --- | --- | --- | --- | --- |
| Open | 0 | 0 | 0 | 0 | C: soft wooden clap. B, A: curtain. S: the room goes dark, low rumble. |
| Gong | - | - | - | 0.40 | Large gong, long tail. May ring under everything until Hush. |
| Lamp 0 | - | 0.15 | 0.10 | 0.85 | Heavy switch, a little electric hum. Each later lamp a step higher. |
| Lamp 1 | - | - | 0.35 | 1.01 | same |
| Lamp 2 | - | - | - | 1.17 | same; the mirror ball comes down with it |
| Lamp 3 | - | - | - | 1.33 | same |
| Record | - | 0.30 | 0.50 | 1.10 | Vinyl rolls in for half a second, needle touches down. S: a gold shimmer on top. |
| Funky | - | 0.65 | 0.90 | 1.55 | B: he lands. A, S: he lands and starts his headspin (1.6 s): whirl with sword swishes, feet at the end. |
| Title | - | 0.80 | 1.20 | 1.90 | The board drops in: wood. S: slams down over 0.13 s, brass stab. |
| Panel | - | 0.90 | 1.45 | 2.25 | Slides in for 0.3 s, wood on wood; the scroll follows 0.12 s later. |
| Slash | 0.55 | 1.30 | 1.90 | 2.65 | Blade across the portrait, 0.1 s. |
| Count | - | 1.30 | 1.90 | 2.65 | Numbers run. B: all together for 0.45 s. A, S: six rows, one every 0.09 s, 0.67 s in all: ticks that climb. |
| Hush | - | - | - | 3.35 | Everything stops. Half a second of drum roll or held breath. |
| Grade | 1.00 | 1.95 | 2.80 | 3.85 | C: a seal stamp on paper. B: stamp with a short bass. A: big hit, horns. S: the biggest hit of the game, full band chord. |
| Burst 0 | - | 1.95 | 2.80 | 3.85 | Paper cannon. B: a small pop. |
| Burst 1 | - | - | - | 4.25 | Second volley. |
| Rain | - | - | - | 4.05 | Gold leaf: a quiet glitter that can loop while the screen is open. |
| BestRun | 1.15 | 2.10 | 3.00 | 4.35 | Only with a new best or fastest run: ribbon, rising three notes. |
| FirstWin | 1.15 (1.30) | 2.10 (2.25) | 3.00 (3.20) | 4.35 (4.55) | Only the first time against this boss: a seal, warm. In brackets when BestRun comes first. |
| Ready | 1.50 | 2.40 | 3.50 | 4.80 | The button appears. Quiet or nothing. |
| Skipped | any | any | any | any | Instead of all later cues except Ready: cut long tails, play one short chord in the mood of the grade. |

Defeat raises only `Defeat` at 0 with grade `None`: a low, warm note, no punishment. The existing sting plays when the fight ends, before this screen.
