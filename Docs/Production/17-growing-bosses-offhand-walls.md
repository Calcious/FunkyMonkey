# Growing bosses, the off-hand, and wall moves

The owner approved all three on 2026-12-29 ("Build all three, as I described them"). Every number is provisional.

## 1. Wall moves (part of Funky's normal movement, never a Move Tech)

- **Grab**: in the air, moving towards a wall and touching it: he hangs on by a hand, a foot and his tail, with his back to the wall and looking out into the arena. `PlayerState.OnWall`. His jump in the air comes back.
- **Hang** lasts 0.7 s, then he **slides** at 3.2 units a second until the floor or until he lets go. Down lets go at once; so does moving away for 0.12 s.
- **Wall jump**: jump throws him off, 9 sideways and 16 up; steering back towards the wall is weak for 0.18 s. Works for 0.1 s after letting go, too. Every wall jump off the same wall without touching the floor or the other wall is lower (75 %, 50 %, then nothing), and he does not hang again there, only slides: walls are a way out, not a place to stay.
- From the wall he can attack (outwards), throw his off-hand and use his Move Tech. He cannot drink.
- A wall is a ground-layer surface at least 1.5 units high, straight up and down, beside his chest and his feet. Crates and platforms are not walls. Not while travelling between places (PlayerController.Travelling).
- Clips, all in Funky's usual cell, **drawn with the wall at his back, on the left**, facing right: `wall_hang` (loop), `wall_slide` (loop), `wall_jump` (once, 0.3 s).

## 2. The off-hand (right mouse button, L, right trigger)

One extra slot in the loadout: **Off-hand**. Something small he throws. It never interrupts what he is doing: he can throw in the middle of a combo, in the air and on a wall, and the combo goes on. It is not a combo step, builds no Volume, is never critical, never echoes, and boss "greed" does not count it.
It has a few charges. **Landing sword moves gives them back** (one charge for so many different moves that land); time does not. Full at the start of every fight. 0.22 s between throws.

| Id | From | Name | What it does | Charges | Moves for one back | Damage, stagger |
|---|---|---|---|---|---|---|
| `hand.kunai` | Funky | **Kunai** | Straight, fast, far | 3 | 2 | 7, 2 |
| `hand.cowbell` | Metal Goat | **More Cowbell** | A heavy cowbell in a high arc. Hurts little, shakes a lot | 2 | 3 | 6, 16 |
| `hand.laser_disc` | Synth Hawk | **Laser Disc** | Flies flat and bounces off walls twice; can hit on every pass | 2 | 3 | 7 a pass, 2 |
| `hand.guitar_pick` | Kurt Crowbain | **Lost Pick** | A grey pick that hits again by itself 1.5 s later, harder | 3 | 3 | 4 then 9, 2 |
| `hand.mirror_ball` | Bass Peacock | **Mirror Ball** | Stops in the air and hangs there 3 s, giving off a pulse four times | 1 | 5 | 5 a pulse, 3 |
| `hand.dubplate` | MC Bamboo | **Dubplate** | Flies out and comes back like a boomerang, hits both ways. Catch it and the charge is back at once, but only if a sword move landed since the last catch; otherwise one more move brings it back | 1 | 4 | 5 each way, 3 |
| `hand.cherry_bomb` | Punk Rat | **Cherry Bomb** | Lobbed, lies there fizzing 0.8 s, then goes off | 2 | 4 | 16, 6 |

Damage bonuses of the build apply. It fills the Remix Meter half as fast. It passes through things bosses throw (Bamboo's words need the sword) and does not catch the rat in his bin, but it can knock a stolen flask loose. Swallowed blows are swallowed and flow_state hears them like any other.
Sprites (`Assets/Art/VFX/`, sheets by `Tools/VfxForge`): see `OffHands.All[].Art`; frames below. Icons in UiForge: `hand_<short>` 32x32.

## 3. Bosses that grow

Counted from **other** standard bosses beaten (`GameProgress.Rivals(bossId)`), so the order stays free and rematches grow too.
Each rival: 4 % more health. **Level 1 at two rivals:** one familiar attack gets a nasty twist. **Level 2 at four:** a brand-new ability. **Level 3 at six:** the boss uses their own passive against Funky.
With six bosses finished, level 3 cannot be reached yet (five rivals at most). It is built and tested, and waits for the next bosses.
**The game never says what changed.** In Venture the portraits burn, higher for each level, with the line "Word is spreading. They've been practicing." Patch notes do not say either.

Rules for all: nothing without its own warning; the new danger must be readable the first time it is met; every twist has an answer (jump, step, stay down, platform); no health gates; twists live in the act tables like everything else.

| Boss | 1: twist | 2: new ability | 3: passive |
|---|---|---|---|
| Metal Goat | `forge_hammer`: 0.55 s after the slam the ground answers, a second pair of shockwaves runs from where he struck | `wall_of_death`: raises the horns, the crowd parts; two walls of fire (Wave) start at both ends and run at each other. Jump one, then the other, or be up high | Thick hide: 15 % less damage taken unless he is staggered |
| Synth Hawk | `laser_draw`: the line stays lit and he comes back along it 0.45 s later | `hologram`: Phase Shifts three times; where he vanished a column of light goes off a moment later; ends beside Funky, out of breath | Tempo: each attack in a chain is wound up 10 % faster than the last, 30 % at most (never below the shortest warning) |
| Kurt Crowbain | `broken_chord`: a fourth wave after a pause, high | `static`: walls of distortion from both ends at once, one low and one high; the low one always reaches Funky first | Echo: 20 % of his attacks are done again at once, with a grey glow and a short warning; never twice |
| Bass Peacock | `freeze_frame`: after the pose begins, a second gleam and he crosses back | `plume_halo`: seven feathers hang in a ring round him and then fly at Funky one by one, each aimed when it leaves | Showtime: 4 % more damage for every second he was not hit, up to 20 %; his tail glows with it |
| MC Bamboo | `scratch`: the records roll back a second time | `double_time`: five words in a quick burst, low and high in turns; every one can be sent back | Boom: his blows shake Funky's balance 40 % more |
| Punk Rat | `cherry_bomb`: the crackers roll slowly towards Funky while they fizz | `smoke_out`: a smoke bomb, he is gone; two scuffling dust trails, only his has the tail; he leaps out of it | Underdog: up to 25 % more damage as his health falls |

## Code contracts (written first; owners may not rename them)

`Core/OffHands.cs`, `Core/BossGrowth.cs`, the new `GameEvents`, `DamageInfo.Thrown`, `PlayerState.OnWall`, `ILoadoutView` off-hand members, `IProgressView.Growth`, `BossController.Grow(rivals)`.
