# Remix Attacks in the arena: the performances

Since 0.15 a Remix Attack has two parts. First the pictures (`14-remix-systems.md`, unchanged, 2.7 s), then the **performance**: Funky alone moves in the arena, everything else stands still, and the boss takes the blow when the world moves again. All timings and shares are provisional.

## How it works

| What | Where |
|---|---|
| Choreographies as data: his path, his clips, effects, light, camera, hits, sounds | `Core/RemixShows.cs`, types in `Core/RemixShow.cs` |
| Clock, his picture, skipping | `Player/RemixPerformance.cs` |
| The room, where he stands afterwards, the call of the full meter | `Player/PlayerController.Show.cs` |
| Effects, dark, after-images, hanging cuts, camera | `Presentation/PresentationRoot.Show.cs`, `ShowFx.cs`, `ArenaCamera.Perform` |
| Props (amp, car, bulb, button, mic, dumpster, moon, record, mirror ball, floor tile) and the burst of the meter | `Tools/VfxForge/Shows.cs` (`shows_save` writes only these) |
| Glow of the meter | `UI/Shared/MeterGlow.cs` |

* The world stands still because `Time.timeScale` is 0. Only Funky's **picture** moves. His body stays where the fight goes on, so no pit, wall, hazard or moving course can catch him.
* If he starts on the ground he ends there. If he starts in the air or in something that hurts, he comes down on the nearest safe floor. He is safe for 1 second afterwards.
* The boss is hit **once**, at the end, with the full damage. The small numbers on the way are parts of that blow; the last number shows what remains. If less can be taken from the boss (the end of an act), all numbers shrink with it, and the rest arrives in the next act (`14-remix-systems.md`).
* The camera shakes more slowly during a performance than in the fight, so that bright pictures do not flicker. The shaking runs on the clock of the show, so it is the same every time. The view does not come close in the quiet beat before the strike, and no second large burst goes over the finisher: a jump of the camera from near to far, or a second burst, flickers as much as a lamp.
* A press skips to the finisher, from the pictures too, but not in the first 0.4 s.
* With the scenes off: no pictures, 0.45 s of the last part of the choreography, then the finisher (0.85 s in all).
* Reduced flashing (`CalmShow.cs`): the same dance and the same finisher, but the view hardly zooms or travels, does not tilt or shake, and the dark stays nearly even; the finisher is one size smaller, and its echoes and the lines across it are left out. Effects start after their brightest pictures. Measured limit: 2 flashes a second (3 without the option). Bright starts go through the shared budget of 3 per second in any case. No screen shake also means no tilted camera.

## The ten

| Attack | In one line | Strike | End | Short version from |
|---|---|---|---|---|
| Hell of a Solo | A wall of amps, a knee slide, an uppercut, a long hang, the hammer, and a chord that sets everything on fire | 2.50 | 3.15 | 1.75 |
| Midnight Convertible | Drives through the boss three times; the cuts hang in the air until he has put the sword away | 2.35 | 2.95 | 1.55 |
| Unplugged | Three soft notes under one bulb, a look up, then three raw cuts and a smash | 2.65 | 3.30 | 1.80 |
| Guest List | Three bounces on the boss's head, higher each time; darkness; one button | 2.60 | 3.25 | 1.70 |
| Last Word | Breakdances through him and back, walks off, and a giant mic drops | 2.70 | 3.30 | 1.85 |
| Garbage Day | Six ricochets across the screen, then the burning dumpster comes down the street | 2.35 | 3.00 | 1.55 |
| Dear Diary | Three slow waltz turns before the moon, a farewell, a fall like a feather | 2.85 | 3.50 | 1.95 |
| Costume Change | Five spotlights, five poses, five copies, and all go for him at once | 2.45 | 3.05 | 1.60 |
| Greatest Hits | Eight cuts around him like a clock, one from each rival, then he signs the gold record | 2.75 | 3.40 | 1.90 |
| **Funky Explosion** (his own, from the start) | A mirror ball comes down, the floor lights up tile by tile, a head spin with the sword in his foot, a kick for the ball; lights out, the tail tosses the sword, and all of it goes off when he catches it | 2.70 | 3.35 | 1.85 |

## Events for sound

All of it is hooked up (`AudioRoutes`). The meaning of the older events is almost unchanged.

| Event | When |
|---|---|
| `RemixAttackStarted(player, id, seconds, cinematic)` | As before. Without scenes `seconds` is now 0.45. |
| `RemixAttackImpact(player, id)` | With scenes: the picture explodes at 2.1 s, or at once when he skips. Without scenes: together with the finisher. |
| `RemixShowStarted(player, show, stage, secondsToStrike)` | The arena is back, the performance begins. Not raised twice, also raised when he skips. |
| `RemixShowSound(player, id, name)` | Every line of the table below. When he skips, the ones he skipped are not raised. |
| `RemixShowStruck(player, id)` | **The finisher.** Always raised, also after a skip. The biggest sound of the game. |
| `RemixAttackEnded(player, id)` | 0.6 s later: the world moves, the boss takes the blow. |
| `RemixShowEnded(player)` | The performance is over, also when it is broken off: stop its sounds here. |
| `RemixAftershock(boss, id, damage, where)` | What the end of an act had cut off arrives, often seconds later. A small, short version of the finisher (`..._hit`), clearly quieter. |
| `RemixMeterReady(player)` | The meter is full, with burst and words. Once per filling, not at the practice dummy. |

The game raises the sounds at these times, in seconds after `RemixShowStarted`. In the short version only those after "short version from" are raised, and they come about 1.7 times as fast.

### Hell of a Solo (heavy, orange)
| Time | Name | Character |
|---|---|---|
| 0.08 | `goat.amps` | six amps thud down one after another, 0.07 s apart, each a little higher; tube hum begins |
| 0.55 | `goat.slide` | knees on metal, pick scraping down a string; hit at 0.84 |
| 0.98 | `goat.uppercut` | rising power chord with a blade in it; hit at 1.08 |
| 1.36 | `goat.hang` | the chord thins out to one squealing harmonic, held |
| 1.76 | `goat.hammer` | falling whoosh into an anvil; lands at 1.88 |
| 2.30 | `goat.chord` | muted string, breath in |
| 2.50 | struck | the lowest chord possible, fire, amps bursting |

### Midnight Convertible (cool, cyan and pink)
| Time | Name | Character |
|---|---|---|
| 0.05 | `hawk.engine` | an engine turns over somewhere, synth bass pulse |
| 0.36, 0.84, 1.24 | `hawk.pass` | the car goes past with a Doppler drop (left to right, right to left, left to right and up); a thin laser cut in the middle at 0.57, 1.02, 1.40 |
| 1.66 | `hawk.sheath` | no engine any more; a blade slides home very slowly, 0.6 s |
| 2.27 | `hawk.click` | the guard clicks |
| 2.35 | struck | three cuts arrive at once, 0.05 s apart, glass and neon |

### Unplugged (quiet, then raw, rust)
| Time | Name | Character |
|---|---|---|
| 0.05 | `crow.bulb` | the hum of one bulb, a stool creaks |
| 0.32, 0.65, 0.98 | `crow.pluck1`, `crow.pluck2`, `crow.pluck3` | three soft plucks on an acoustic guitar, going down |
| 1.50 | `crow.snap` | the bulb bursts, feedback jumps in |
| 1.72, 1.87, 2.02 | `crow.slash1`, `crow.slash2`, `crow.slash3` | three fast distorted slashes, each dirtier |
| 2.20 | `crow.leap` | feedback pulls upward and nearly stops |
| 2.65 | struck | a guitar smashed on the floor, screaming ring of feedback |

### Guest List (up and down, blue)
| Time | Name | Character |
|---|---|---|
| 0.12 | `dub.leap` | rubber bass pad fires him off |
| 0.52, 0.92, 1.32 | `dub.stomp1`, `dub.stomp2`, `dub.stomp3` | three wubs exactly on the beat, each deeper and louder |
| 1.78 | `dub.silence` | everything is cut off; at most a crowd holding its breath |
| 2.52 | `dub.button` | one small plastic click |
| 2.60 | struck | the drop |

### Last Word (on the ground, relaxed, green)
| Time | Name | Character |
|---|---|---|
| 0.00 | `rap.scratch` | record scratch, a dry beat starts |
| 0.25, 0.46, 0.67, 0.88 | `rap.kick1` to `rap.kick4` (`rap.kick2`, `rap.kick3`) | kick, snare, kick, snare; each also a slap on the boss |
| 1.10 | `rap.freeze` | the beat stops on one hand clap |
| 1.95 | `rap.hush` | footsteps are over; quiet, a short sniff |
| 2.38 | `rap.drop` | something very large comes down from above |
| 2.70 | struck | the mic hits the floor: thud, feedback, boom |

### Garbage Day (frantic, green and purple)
| Time | Name | Character |
|---|---|---|
| 0.13 and every 0.15 | `punk.zip1`, `punk.zip2`, `punk.zip3`, `punk.zip4`, `punk.zip5`, `punk.zip6` | ricochets like a pinball, changing pitch, a small stab in each |
| 1.12 | `punk.whistle` | he whistles with two fingers |
| 1.55 | `punk.dumpster` | rattling wheels and fire coming closer very quickly |
| 2.10 | `punk.crash` | sheet metal crash |
| 2.35 | struck | the whole dumpster goes up |

### Dear Diary (slow, violet)
| Time | Name | Character |
|---|---|---|
| 0.00 | `owl.moon` | low strings swell while the moon rises |
| 0.52, 0.90, 1.28 | `owl.waltz1`, `owl.waltz2`, `owl.waltz3` | one, two, three: long soft cuts in waltz time |
| 1.62 | `owl.apex` | the strings hold one note, wind |
| 2.25 | `owl.fall` | nothing but cloth and feathers |
| 2.80 | `owl.goodbye` | a book closes |
| 2.85 | struck | the late cut, bells, a flood of feathers |

### Costume Change (snappy, pink and cyan)
| Time | Name | Character |
|---|---|---|
| 0.00 | `pop.countin` | finger snaps |
| 0.14, 0.41, 0.68, 0.95, 1.22 | `pop.pose1`, `pop.pose2`, `pop.pose3`, `pop.pose4`, `pop.pose5` | spotlight switch and a synth stab, one note higher each time |
| 1.55 | `pop.hold` | a crowd breathes in |
| 2.10 | `pop.all` | five whooshes meet in one point at 2.25 |
| 2.45 | struck | glitter explosion, major chord, crowd |

### Greatest Hits (quick, gold)
| Time | Name | Character |
|---|---|---|
| 0.00 | `mantis.needle` | a needle drops into the groove |
| 0.12 and every 0.17 | `mantis.beat1`, `mantis.beat2`, `mantis.beat3`, `mantis.beat4`, `mantis.beat5`, `mantis.beat6`, `mantis.beat7`, `mantis.beat8` | one short cut in the sound of each rival: metal, synth, grunge, dub, rap, punk, emo, pop |
| 1.50 | `mantis.record` | the big record starts to turn |
| 2.34 | `mantis.sign` | one long pen stroke, half marker, half blade |
| 2.75 | struck | the gold record breaks |

### Funky Explosion (1970s funk, gold and magenta, his own)
| Time | Name | Character |
|---|---|---|
| 0.00 | `funky.ball` | a chain runs through a pulley, a wah guitar scratches once |
| 0.30 | `funky.floor` | eleven tiles light up, 0.045 s apart, a run up the clavinet; a step on every one; hit at 0.70 |
| 0.78 | `funky.headspin` | four-on-the-floor and slap bass, the blade hums in a circle; hits at 0.90, 1.03, 1.16 |
| 1.32 | `funky.kick` | a horn section slides up |
| 1.60 | `funky.sparkle` | the foot meets the mirror ball: glass bells, string stab, light everywhere |
| 2.05 | `funky.hush` | the band stops dead; one finger snap |
| 2.34 | `funky.toss` | a blade turns in the air, three soft whirrs; a tiny clear "ting" at 2.50, when it catches the light |
| 2.70 | struck | he catches it: horns, slap bass and the whole band on the one, a crowd, glass and a very deep boom |

## The meter

Taking damage lowers it, until it is full. From 100% on nothing takes any of it: no blow, no hazard, no press that is refused. Only the Remix Attack empties it, or a new fight. If a blow and the last point come in the same step, the meter is full.

From 90% it glows and breathes slowly. At 100% it beats strongly in gold, rings leave the bar, a gleam runs along it, and the button and "Ready!" stand beside it. The moment it is full the air bursts around Funky with "REMIX ATTACK READY!" over his head: once per filling, never at the practice dummy, never during a dialogue (then it waits). With reduced flashing the glow is steady and there are no rings.

## What a Remix Attack takes

Average over 60 moments spread evenly over his health, with every boss's own health and acts (`RemixCarryTests`, simplified fight). "Before" is 0.14: 225 damage, cut off at the end of the act.

| Boss | Before | 450, cut off | 450, rest carried | Times |
|---|---|---|---|---|
| Metal Goat | 186 | 290 | 393 | 2.11 |
| Synth Hawk | 171 | 234 | 358 | 2.09 |
| Kurt Crowbain | 179 | 257 | 377 | 2.11 |
| Bass Peacock | 172 | 237 | 359 | 2.08 |
| MC Bamboo | 181 | 266 | 383 | 2.12 |
| Punk Rat | 175 | 250 | 376 | 2.14 |
| Emo Owl | 186 | 286 | 399 | 2.14 |
| Electro Pop Flamingo | 190 | 306 | 412 | 2.17 |
| Mainstream Mantis | 212 | 388 | 439 | 2.07 |

In the arenas (`BotDuel.Shows`, `MantisDuel.Shows`: one fight each, a player who cannot be hurt) the rest arrived 3 to 8 seconds after the blow, 15 seconds after it when Mantis's chart lies between, and 32 seconds after it when the owl's bridge does. Results in `Logs/duel_shows_*.txt`.
