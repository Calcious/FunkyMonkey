# MC Bamboo: "The Answer"

Fifth boss, chosen by the owner, with stagger as his passive. Every number is provisional. "Phase" for players is `Act` in code.
`BossIds.McBamboo` ("Rap"), scene `Rap`, sound voice `rap`, sprites `rap`, everything else `rap_*`. An original character: no real artist, crew, brand, logo or lyric. Writing in the art is only invented tags and the words YO, UH, OK, YEAH.

## What makes him different
- **Goat: floor. Hawk: lines. Kurt: echoes. Peacock: the drop. Bamboo: CALL AND RESPONSE.** He talks, you answer. His words fly as solid blocks of letters, and Funky can knock them back at him.
- **He listens too.** In Flow State he waits with a smile; whoever swings at him gets answered. Stop swinging and he is wide open.
- **Off the beat.** Goat's blows are even and Peacock's are sudden. His come on a boom-bap rhythm: one, two ... and THREE a hair late.
- **Weight.** He is huge, soft and unhurried. One paw stays in his pocket until act 5. Never angry.

What he takes from Metal Goat, the standard: weapon blows that really hurt (18 to 34) after wind-ups nobody can miss; acts that change the rules, not only the picture; things that break; and mistakes of his that leave him open.

Palette: Night 14110F, Concrete 3B404B, Fog 7D8796, Bamboo 7FB03A, Lime B6E34A, Jade 2F7D4F, Gold F2B63C, Brass B07A24, Cream FFF3D6, Spray Sky 4FB8F0, Spray Tangerine FF8A3D. Danger red FF3B30 stays the warning color drawn by the game.
Shape language: fat outlined letters, paint splats and drips, arrows, record grooves, bamboo segments. Not Peacock's dots and petals, not Hawk's thin neon lines.

## Requirements from the owner (2026-12-29)
Quality bar: Metal Goat first, Bass Peacock second. A boss who really moves, a clear and dramatic change between every phase, surroundings that take part, and **boom-bap hip-hop** in everything.

**Boom-bap leads.** Its four arts are his four ways to fight: the MC (words, `spit_bars`, `mic_drop`, `final_verse`), the DJ (records that scratch back, `scratch`), the b-boy (`headspin`, toprock steps, freezes) and graffiti (`tag_wall`, `mural_fist`, the living walls). Dusty swung drum breaks, vinyl crackle, chopped original samples, scratches, boom boxes, crates of records, cardboard dance mats, cans of paint. Samurai side: bamboo, brocade, geta, ink.

**He moves.** Rolling strut and toprock steps instead of a slow walk; he vaults on his staff, comes down on the wreck Funky stands on, spins across the ring on his head, falls off his sign, rides a train.

**Every phase announces itself.** 1 to 2: the record scratches to a stop, the lights die, one spotlight finds him up on the sign. 2 to 3: the express tears across the whole screen and they are on its roof. 3 to 4: it crashes through the terminal wall. 4 to 5: paint blasts run outward from him and every wall wakes up. No fades.

**The place takes part.** Trains pass behind the station and shake it. The graffiti lights up as Funky's combo grows and flares when he answers a word or breaks the boss's balance (`wall_glow`). Signals race over the train roof on their own clock. A painted ghost train runs through the ring. The mural punches.

## Five acts

| Act | Name | Place (layout id) | Entrance | Ends when |
|---|---|---|---|---|
| 1 | Mic check: opening duel | Graffiti Dojo, an abandoned subway station (`rap_dojo`, width 28) | gate | health threshold |
| 2 | The Cypher: lights out, one spotlight. From the station sign he drops the mic: pulses roll over the floor, words fly. **Answer six words and he falls off the sign**; otherwise the track ends after 18 s | same place in the dark (`rap_cypher`) | Drain | six answers, or the end of the track |
| 3 | The Night Express: a train thunders through and they fight on its roof at full speed. Signals race past on their own clock: low ones (jump), high ones (stay down) | `rap_train`, width 24 | Wreckage (the train itself) | health threshold |
| 4 | The Ring: the train smashes into the terminal. A crowd, a spotlit ring, wrecked cars as platforms | `rap_ring`, width 30 | Wreckage | health threshold |
| 5 | Final Verse, the longest: every wall comes alive in paint, his own mural joins in. Both paws out of the pockets | `rap_final`, identical platforms | Ignite | health 0 |

Leisure area: Boom-Bap Back Alley (`rap_alley`). He cannot be hurt in act 2, only answered. Six answers mean he begins act 3 staggered.

## Attacks (snake_case ids, clips `telegraph_<id>` and `attack_<id>`)

| Id | Acts | Telegraph / active (s) | What happens |
|---|---|---|---|
| mic_check | 1, 3, 4, 5 | 0.65 / 1.15 | Jab with the staff, jab, a pause that fools everyone, then a wide sweep |
| spit_bars | 1, 4, 5 | 0.6 / 1.5 | Raps three words, off the beat. Each is a block Funky can hit back |
| bar_breaker | 1, 4, 5 | 0.8 / 1.2 | Pole-vaults on his staff, a warning follows Funky and locks, he comes down staff first. Pulses roll out to both sides |
| flow_state | 1, 3, 4, 5 | 0.5 / 1.7 | Staff across the shoulders, eyes closed, nodding. Blows are swallowed and answered. Left alone, he dozes off and is open |
| flow_answer | by flow_state | 0.5 / 0.45 | The answer: one huge round swing |
| scratch | 1, 4, 5 | 0.7 / 2.0 | Rolls two records along the floor. They stop, scratch, and roll BACK |
| mic_drop | 2 (loop), 5 (short) | 1.2 / 18 loop, 4 short | Signature, "Mic Drop Avalanche": pulses to jump, words to answer |
| headspin | 4, 5 | 0.7 / 1.8 | Spins on his head right across the ring and back. Low: jump over him |
| tag_wall | 3, 4, 5 | 0.7 / 1.7 | Sprays tags in the air, one after another; each bursts a moment later |
| last_train | 4, 5 | 1.0 / 1.7 | Whistles. A painted ghost train roars through at floor level: be on a wreck or in the air |
| mural_fist | 5 | 0.9 / 1.8 | His mural punches out of the wall, three times, where Funky stands |
| final_verse | 5 | 1.3 / 3.4 | Everything on the beat: boom (pulse), bap (word), boom boom, bap, and the slam. Longest opening |

## Remixes: the set that never plays the same way twice
Reach, a built-in dodge, a vault to the other side, an improvised solo, and three booms from one dropped blade. Less damage than the others, more stagger.

| Slot | Id | Clip | s | What it does |
|---|---|---|---|---|
| Opener | `rap_remix.mic_check` | `remix_mic_check` | 0.60 | Swings the sword on a cord like a microphone: it flies 6 units out (0.14 s), snaps back (0.32 s), and the pull brings Funky 2.5 units in |
| Groove | `rap_remix.flow_state` | `remix_flow_state` | 0.56 | Leans back under everything like a limbo dancer, untouchable (0 to 0.26 s), and answers: palm and hilt (0.28 s), a turning cut (0.42 s) |
| Chorus | `rap_remix.bar_breaker` | `remix_bar_breaker` | 0.78 | Plants the sword, pole-vaults right over the boss, turns in the air and cracks him from the other side (0.48 s) |
| Solo | `rap_remix.freestyle` | see below | 0.86 | Improvised: a different one of three routines each time |
| | `rap_remix.freestyle` | `remix_freestyle` | 0.86 | WINDMILL: on his back, legs whirling, sword between his feet (0.10, 0.24, 0.38, 0.52, 0.68 s) |
| | `rap_remix.freestyle_2` | `remix_freestyle_2` | 0.86 | TOPROCK: struts in, cross-steps, three big swings to both sides (0.14, 0.40, 0.66 s), 2.6 units |
| | `rap_remix.freestyle_3` | `remix_freestyle_3` | 0.86 | AIRFLARE: springs off one hand, two flips in the air (0.12, 0.32, 0.50 s), lands in a freeze (0.70 s) |
| Closer | `rap_remix.final_verse` | `remix_final_verse` | 1.00 | Holds the sword out at arm's length. Silence. Lets go. Boom, Boom, BOOM: three rings, each wider (0.42 s 3.6 units, 0.58 s 6.4, 0.76 s 9.6). Arms crossed, hat down; he kicks the sword back up into his hand |
| Move Tech "Parry" | `tech.parry` | `parry`, then `parry_hit` | 0.45 | A flick of the blade. In the first 0.2 s a blow is stopped cold: it hurts nobody, knocks the boss off balance, and Funky's next attack staggers double. Too early or too late: nothing, and he is open |

Passive (chosen by the owner), **stagger**: each Bamboo move adds 8% stagger. Five moves: 40%.
Outfit for beating him: **Golden Era** (`golden_era`, sprites `funky_golden`).

## Art deliverables

Characters (`Tools/CharacterForge`), output `Assets/Art/Characters/rap`, cell 256x192, footY 8, facing right. A giant panda, about 100 px tall and very wide: round belly, thick arms, small round ears, heavy sleepy eyes in black patches, a smile in one corner.
Sleeveless black hooded haori with gold lining, hood down; baggy black and gold hakama; a thick gold rope chain woven into the belt cord; shoulder and shin plates shaped like split bamboo segments with spray-paint tags; geta sandals. The weapon: a golden staff as long as he is tall with a round old-school microphone head, bamboo knots along the shaft, a tail of cord. Left paw in the pocket whenever the pose allows.
- Clips: idle (head nod on a slow beat), walk (rolling heavy strut), turn, intro (sits on a folding chair nodding, looks up, taps the mic twice, gets up), phase (raises the staff, shoulders bounce, points at Funky), recover (leans on the staff like a cane, wipes his forehead), stagger (big wobble, staff slips, stars belong to the game),
  defeat (sits down with a thud, laughs, holds the mic out to Funky), cypher (loop: up on the sign, rapping, free paw marking the beat), plus `telegraph_` and `attack_` for all twelve. `attack_mic_drop` is the cypher loop. `attack_flow_state` loops-looking nod with the staff across the shoulders; from 85% his head drops, asleep.
  `attack_mic_check` jabs at 8% and 35%, hangs, sweeps at 75%. `attack_bar_breaker`: gone upwards by 25%, falls from 58%, impact at 66%. `attack_spit_bars` words leave his mouth at 7%, 37%, 53%. `attack_headspin` whirls evenly 5% to 92%. `attack_flow_answer` lands at 15%. `attack_mural_fist` punches the air at 15%, 45%, 75%. `attack_final_verse` stomps at 6%, 29%, 40%, speaks at 18%, 50%, slams the staff at 77%.
- `rap/fx`, pivot center, facing right: `rap_word` 64x40, 8 frames (four different words YO, UH, OK, YEAH, two frames each; fat outlined letters on a solid block, clearly something you can hit); `rap_word_back` 64x40, 4 loop (the same block turned gold, flying back); `rap_pulse` 48x40, 4 loop (rolling bass pulse with cracked concrete, moving right);
  `rap_vinyl` 48x48, 4 loop (record rolling on its edge); `rap_tag` 128x128, 8 frames (0-3 a spray outline of a crown filling up, 4-7 bursting splat); `rap_fist` 96x192, 8 frames (0-3 a flat painted shadow of a paw on the wall and a drip on the floor, 4-7 a giant painted panda fist planted on the floor at the bottom of the cell);
  `rap_train_ghost` 960x72, 8 frames (0-3 warning: rails glow, dust jumps; 4-7 a painted train rushing by, filling the band); `rap_signal_low` 40x48, 2 frames (steel signal box with a lamp, bottom on the roof); `rap_signal_high` 96x64, 2 frames (hanging sign board, swinging, seen edge on). Everything dangerous has a Cream core or edge.
- Funky's clips above for every outfit, same cell and foot line as his others. Outfit `funky_golden`: black haori with a gold brocade hem and hood, a thick rope of gold prayer beads, one bamboo shoulder plate, wide cream hakama with a gold stripe, straw hat with a black and gold band. Portraits like the others.

Environments (`Tools/EnvironmentForge`), floor top y 0, spawn names like the other bosses:
- `rap_alley`: night alley of a dojo quarter. Fire escapes, dumpsters and ledges to climb, streetlights that flicker softly, boom boxes, records on the wall, incense, a folding chair under a mural of himself. Gate prop id `arena`: a graffiti-covered steel shutter that rolls up.
- `rap_dojo` and `rap_cypher` (same picture, lights out, one spotlight, boom boxes breathing): platforms `car_left` x 2.5 width 5 y 2.6 and `car_right` x 20.5 width 5 y 2.6 (roofs of derelict subway cars); `sign` x 10.5 width 7 y 5 (hanging station sign). Raised stage spawn on the sign (14, 5).
- `rap_train`: the roof of a speeding train at night, no platforms. Behind it at least three layers racing by from right to left at different speeds (city, tunnel pillars and lamps, near rail walls), seamless. New layer fields `scrollX` (units per second to the left) and `tileWidth` (units), like `scrollY` and `tileHeight`.
- `rap_ring` and `rap_final`: platforms `car_left` x 3 width 6 y 2.6; `car_right` x 21 width 6 y 2.6; `catwalk` x 11 width 8 y 5.4. Ruined terminal, ring marked on the floor by spotlights, crowd nodding with raised hands, the wrecked engine, a huge mural of him over everything. Final: the walls glow with moving paint, the mural is alive, sparks and spray everywhere.
- The fighting lane (y 0 to 4) stays darker and calmer than the actors. No fast full-screen flicker anywhere.

Effects (`Tools/VfxForge`, new file `Rap.cs`): letters, splats, arrows, grooves. Funky's versions add his magenta to Gold and Lime.
`mark_mc_bamboo` (as `mark_bass_peacock`, slams on like a sticker), `hit_rap` (splat star), `mic_out` (sword on its cord flying 6 units, pivot left center, 0.2 s), `mic_back` (the same snapping back, 0.2 s), `flow_lean` (soft arc of afterimages, 3 units), `flow_palm` (round shock, 2.6 units), `flow_cut` (turning crescent, 3 units), `vault_arc` (high arc over 5 units, bottom center), `vault_smash` (downward crack with letters flying, 3.6 units, bottom center),
`free_windmill` (low disc, loop 6, 3.8 units), `free_swing_a`, `free_swing_b` (big paint-stroke crescents, 3.2 units), `free_flare` (upright wheel of paint, loop 4, 3.4 units), `free_freeze` (landing splat, bottom center, 3.6 units), `drop_boom_1`, `drop_boom_2`, `drop_boom_3` (rings on the floor 3.6, 6.4, 9.6 units wide, bottom center, big from the first frame),
`parry_ready` (thin bright edge in front of him, 1.4 units, 0.2 s), `parry_burst` (the unmistakable one: Cream and Gold cross-flash with a ring, 4 units), `word_return` (block struck: burst, 2.4 units), `word_break` (letters shatter, 2.6 units), `flow_guard` (calm rings around him while he listens, loop 8, 4 units, bottom center), `flow_caught` (the rings snap gold, 4 units), `staff_sweep` (his wide sweep, 5 units), `staff_slam` (crater dust and paint, 5 units, bottom center), `paint_burst` (4 units), `vinyl_scratch` (spark arcs as a record turns round, 2 units), `spin_wake` (low wake around him, loop 6, 4 units, bottom center).
Full-screen sweep `wreck_train` like the other wreckage pictures (Metal Goat's): the side of a train, windows lit, tagged all over. HUD icons (`Tools/UiForge`): `tech_parry` like the other tech icons.

Audio (`Tools/SoundForge`): loops `music.rap.lounge`, `.duel`, `.cypher`, `.express`, `.ring`, `.verse`; `sfx.ambience.train` (loop, wind and rails), `sfx.ambience.subway` (loop, quiet station); `sfx.dialogue.rap`; `sfx.rap.<attack>.telegraph` and `.impact` for all twelve; `sfx.rap.act_change`, `.defeat`, `.word`, `.wave` (pulse), `.vinyl`, `.scratchback` (the record turns round), `.ring` (tag bursts), `.pillar` (fist), `.lane` (ghost train), `.signal`, `.signal_warn` (two-note crossing bell), `.guard` (he swallows a blow), `.crash_1` to `_3`;
`sfx.remix.rap.<mic_check|flow_state|bar_breaker|freestyle|freestyle_2|freestyle_3|final_verse>`, `sfx.remix.rap.parry` (blade flick), `sfx.remix.rap.parry_hit` (a bright, proud clang, heard over everything), `sfx.player.word_return` (crack of a bat with a record stab).
Boom-bap at 90 BPM: dusty swung drums, upright bass, short jazzy piano and horn stabs, vinyl crackle. Lounge sleepy; duel lean; `cypher` only drums, bass and a beat that leaves holes for answers; `express` restless with rails as hi-hats; `ring` full with crowd chants (wordless); `verse` the big one with strings and koto.

## Living scenery (props the game moves itself)
- `wall_glow` in `rap_dojo`, `rap_ring`, `rap_final`: a prop with a transparent picture that covers the back wall, holding only the lit version of the graffiti (Lime, Spray Sky, Tangerine, Gold). Drawn just in front of the wall and behind everything else, not looping. The game fades it in and out, so the wall must also look good without it. In `rap_final` the wall itself is already half lit.
- `pass_train` in `rap_dojo` and `rap_cypher`: a prop, pivot bottom-left, one frame, about 26 units long, lit windows and tags, standing on the far track behind the platform edge. The game parks it out of sight and runs it through. It must pass behind pillars and the derelict cars.
- `rap_train` must also work with its scrolling layers stopped.
