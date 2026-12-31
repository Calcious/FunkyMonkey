# Remix systems: design

Answers `13-remix-systems-request.md`. All numbers are provisional.

## The language of the combo

Three things moves can build and spend. They live as long as the combo does and end with the Closer or when it is dropped.

| | What it does | Limit |
|---|---|---|
| **Volume** | each point: 3% more damage for the rest of the combo | 15 |
| **Tempo** | each point: 3% more attack speed for the rest of the combo | 6 |
| **Discord** | a mark on the boss for 6 seconds. Does nothing alone; some moves use it | one mark |

An effect that says "next move" waits for one move. A hit counts as landed when it hurts the boss (Hit or Killed).

## Move attributes (35)

**Openers set the terms.**

| Move | Attribute | Effect |
|---|---|---|
| Quick Draw | Count-In | The next move is always critical. |
| Horn Rush Remix | Downbeat | The whole combo staggers 25% more. |
| Laser Draw Remix | Tempo Up | +2 Tempo. |
| Rust Cut Remix | Distortion | Puts Discord on the boss. |
| Bass Drop Remix | Crescendo | +1 Volume for every hit that lands. |
| Mic Check Remix | Call | The Closer answers: it adds the damage this move dealt. |
| Cheap Shot Remix | Off-Beat | +4 Volume if it lands while the boss winds up or attacks. |

**Grooves build momentum.**

| Move | Attribute | Effect |
|---|---|---|
| Rake | Harmony | +2 Volume, or +5 if the Opener came from the same character. |
| Iron Cleave Remix | Heavy Groove | 50% more damage while the boss is not staggered. |
| Neon Cross Remix | Sequencer | +3 Tempo if all three cuts land. |
| Feedback Remix | Feedback Loop | Against Discord: triple stagger, and Discord starts over. |
| Subwoofer Swing Remix | Launch | The next move deals 40% more damage in the air. |
| Flow State Remix | Rest | Leaning back under a blow gives +10 Volume. |
| Gnaw Remix | Sixteenths | Every hit that lands: +5% critical chance for the rest of the combo. |

**Choruses answer what came before, or repeat it.**

| Move | Attribute | Effect |
|---|---|---|
| Banana Boogie | Refrain | 30% chance that the combo goes back to the Opener and keeps everything it built (at most twice). |
| Forge Hammer Remix | Breakdown | Double stagger once the stagger bar is half full. |
| Afterimage Array Remix | Arpeggio | Double damage at 10% attack speed or more. |
| Broken Chord Remix | Dissonance | Puts Discord on the boss. 20% more damage for each other character used before it in the combo. |
| Wub Wub Waltz Remix | Sustain | Volume counts three times for this move. |
| Bar Breaker Remix | Backbeat | The Closer staggers 60% more. |
| Dumpster Dive Remix | Sample | Plays the Opener's attribute a second time. |

**Solos are where he takes risks.**

| Move | Attribute | Effect |
|---|---|---|
| Funky Cyclone | Showboat | 60% more damage if he was not hit for 6 seconds. |
| Steel Tempest Remix | Wall of Sound | Nothing interrupts it, and blows hurt half as much while it lasts. |
| Prism Spiral Remix | Key Change | +2 Volume for every point of Tempo. |
| Meltdown Remix | Burnout | 80% more damage. Costs 5 health, never the last of it. |
| Resonance Spin Remix | Resonance | 4% more damage for every hit landed earlier in the combo. |
| Freestyle Remix | Improvisation | One of three at random: +5 Volume, +3 Tempo, or a sure critical Closer. |
| Street Riot Remix | Mosh | 70% more damage below half health. |

**Closers resolve it.**

| Move | Attribute | Effect |
|---|---|---|
| Execution | Resolution | Double damage against a staggered boss. |
| Apocalypse Remix | Power Chord | Uses up Discord for 60% more damage and stagger. |
| Final Transmission Remix | Signal Boost | 1.5% more damage for every 1% of attack speed, up to 60%. |
| Last Encore Remix | Encore | Half of the Volume and Tempo carries over into the next combo. |
| Earthshaker Remix | The Drop | Every point of Volume adds another 4% damage. |
| Final Verse Remix | Full Verse | If every step before it landed: 40% more damage, double stagger. |
| Anarchy Remix | Nothing to Lose | 25% more damage for every flask that is gone. |

Chains worth finding: Bass Drop, Rake, Wub Wub Waltz, Resonance Spin, Earthshaker (loud). Laser Draw, Neon Cross, Afterimage, Prism Spiral, Final Transmission (fast), where Prism turns speed into volume. Rust Cut, Feedback, Broken Chord, any, Apocalypse (noise). Bass Drop then Dumpster Dive samples a whole crescendo. Quick Draw, Subwoofer, Banana Boogie: a refrain draws again.

## Build configurations

They count the characters of the five equipped moves. Exactly one can apply. The aim is about the same worth for each, in a different currency.

| Name | Moves | Reward |
|---|---|---|
| **Solo Act** | five from one | That character's build bonus is 20% stronger, and 5% more damage |
| **Featuring** | four and one | The guest's move deals 60% more damage |
| **Duet** | three and two | Move Tech recharges 25% faster, 10% faster running |
| **Power Trio** | three and two single ones | 6% attack speed on every step |
| **Supergroup** | five different | 10% more damage, Remix Meter fills 20% faster |

## Remix Meter and Remix Attacks

The meter holds 100. Damage dealt fills it (one point per 6 damage; echoes and poison do not count). Damage taken lowers it by 0.6 points per point, until it is full: at 100 it is locked, and only the Remix Attack (or a new fight) empties it. It starts every fight empty and shows only once a Remix Attack is owned. **Key: R. Gamepad: left trigger.** Usable standing, in the air or during an attack, not while hurt, staggered or locked.

While it runs the whole battlefield stands still (boss, hazards, timers), Funky cannot be hurt, and the damage lands at the end. Without cinematics the same damage, stagger and extra land after a performance of 0.85 s. The screen narrows to 2.35:1. Any press after 0.4 s skips the rest. Damage 450 (0.15, twice the 225 before), stagger 40; relic damage, Discord and combo effects do not change it, except for Remix Special and Stagger Power. It cannot hurt a boss who is out of reach by script (the show acts): then it cannot be started, and the meter says so by staying dim. It never skips an act: the damage stops at the end of the act. **What is cut off is not lost** (0.15): 0.6 s after the boss can be hurt again in the next act with health it arrives, with its own golden number and the finisher once more in small. It takes at most half of that act (what he lost before the act began counts too); what is left then is gone. Several amounts add up under the same limit. Acts that are won by other means (solo, chase, bells, bins, bridges, chart) are passed over. Only the blow itself is carried: no extra beats, feathers, echo or burning. A new fight, a retry and the last act carry nothing. While a rest or beats of Greatest Hits wait, a small golden record sits at the end of the boss bar and breathes slowly (steady with reduced flashing); on arrival it goes into the bar. State: `BossController.OwesRest`. Numbers in `RemixAttacks.CarryLimit` and `CarryDelay`, rule in `BossController`.

| From | Remix Attack | The scene | Extra |
|---|---|---|---|
| Metal Goat | **Hell of a Solo** | A wall of amps rises out of the floor. Funky in shades, sword held like a double-neck guitar, one foot on a monitor, headbangs his hat off, and plays one note. It burns the picture away. | Burns: 100 more damage over 5 s |
| Synth Hawk | **Midnight Convertible** | A neon sunset, an endless grid. Funky drives by in an open car, elbow out, does not even look, holds the sword out of the window. The line of light arrives later. | 6 s with 15% attack speed; Move Tech ready |
| Kurt Crowbain | **Unplugged** | Everything goes dark. A stool, one bulb, a cardigan far too big. He plucks softly. He looks up. Then every speaker screams at once. | The scream echoes: 25% of the damage again 2 s later, and Discord |
| Bass Peacock | **Guest List** | A DJ booth, ten thousand lights, silence. Funky adjusts one sunglass, raises one finger, and presses one button. The whole screen drops. | The next combo starts with 10 Volume |
| MC Bamboo | **Last Word** | Boom-bap spotlight, breath in the cold air. He takes the mic, thinks, shakes his head, and lets go of it. It falls for a very long time. | Stagger 100 instead of 40 |
| Punk Rat | **Garbage Day** | A burning dumpster comes down a steep street with Funky standing in it like a surfer, waving at someone. He steps off. It does not stop. | Up to 50% more damage as health falls |
| Emo Owl | **Dear Diary** | Rain on a window, he writes one line, closes the book, a thousand black feathers fall off the page. | Heals half of the health lost in the last 8 s (proposal) |
| Electro Pop Flamingo (when built) | **Costume Change** | Five spotlights, five outfits in five beats, one pose. | to be decided |
| Funky himself, from the start | **Funky Explosion** | A dance floor in 1976 under a mirror ball. He strolls in, throws his hat away and has a very good afro. Upside down, the sword in his foot; then it is in his tail. Everything goes dark: one finger. Then all of it at once, hair first. | 20% more critical chance for 6 s |

Art contract (`Assets/Art/Remix/<boss short name>/`): `back.png` 640x272 opaque, `funky.png` strip of 6 frames 240x240 (transparent, bottom center, big close view), `front.png` 640x272 transparent (foreground layer that slides), `burst.png` strip of 6 frames 640x272 (the impact, bright from the first frame, then clearing to transparent). Short names: goat, hawk, crow, dub, rap, punk, owl, pop, main (Mantis), funky. Icon `remix_<short>` 32x32 in UiForge. Sounds: `sfx.remix.<voice>.special` (whole scene, impact at 2.1 s) and `sfx.remix.<voice>.special_hit` (the impact alone, also used without cinematics).
Timing: 0 to 0.25 bars close and picture slides in, 0.25 to 1.6 scene (frames 0 to 3), 1.6 to 2.1 the held breath (frame 4), 2.1 impact (frame 5 and burst), 2.7 the arena is back and the performance begins (`24-remix-performances.md`). The blow lands at its end.

## Stagger

**Bosses.** The bar runs down 25% faster. After getting up from a stagger, five seconds during which nothing builds up; the bar is grey and drains like a clock. Stagger a script hands out (dragged out of the bins, fallen off the sign) still happens and starts the same five seconds.

**Funky.** He has a balance of 100. Blows from bosses take 1.5 times their damage (goat and panda 2, rat 1.25; heavy blows a quarter more), things thrown by the stage half of that. It recovers 12 a second, starting 1.5 s after the last blow. At 100 he is staggered for 1.4 s: he cannot act. He cannot be hurt for the first 0.9 s, and afterwards nothing builds up for five seconds, the same rule as for bosses. Guarded, parried and evaded blows build nothing.
These stagger at once when they land: Apocalypse and Stage Dive (goat), Neon Divebomb and Final Transmission (hawk), Last Encore and Carrion Drop (crow), Peacock Drop and Freeze Frame (peacock), Bar Breaker, the answer from Flow State and Final Verse (panda), Anarchy's slam, Anarchy Crash and the Billboard (rat).

## Relics

| Relic | Gain | Cost | Challenge |
|---|---|---|---|
| Remix Special | Remix Attacks deal 50% more | Meter fills 50% slower | Land 10 Remix Attacks |
| Risky Recovery | Staggering a boss refills one flask | Double damage taken | Stagger bosses 60 times |
| Steady Feet | 25% less stagger taken | Staggered 25% longer | Get staggered 10 times |

## Interface

Dice (Move screen, key and button prompt): five random known moves and a random Move Tech. Ten slots for saved combos (moves, Move Tech and Remix Attack), stored in the save file. The attribute of a move shows in its info box; the running combo shows Volume and Tempo as small pips beside the callout. Emblems beside text and callout words 25% smaller. Red lamps at the edge below 25% health. A small ring over Funky's shoulder fills until the Move Tech is back.
