# Punk Rat: "The Alley Assailant"

Sixth boss, chosen by the owner, who asked to "push the envelope a bit". Every number is provisional. "Phase" for players is `Act` in code.
`BossIds.PunkRat` ("Punk"), scene `Punk`, sound voice `punk`, sprites `punk`, everything else `punk_*`. An original character: no real band, artist, brand, logo or lyric.

## Sources, in this order
1. **The owner's design sheet**: `FunkyMonkeyArt/01 Hero Art/PunkRatHeroArt.png` on the owner's desktop. Look at it before drawing anything. Do not copy the file into the repository.
2. **The GDD**: 1970s-80s punk. Rusty katana and a spiked trash-can-lid shield with the anarchy sign. "Street Bushido": fast, scrappy, anti-form, bites and low blows. Defiant, loud, always chewing gum, mocks any notion of honor. "Rules are for rodents in cages!" Signature Anarchy Crash: throws his spiked shield like a riot grenade, a chaotic area explosion. Junkyard Sanctuary, then Riot Ruins.

They differ in one thing: the sheet shows a switchblade, the GDD a katana and a lid. **Both are used:** the lid on his left arm and the short, notched, rusty katana are his weapons; the switchblade is the dirty trick that comes out of his sleeve in Cheap Shot. Chain wallet and spiked collar as on the sheet.

## What makes him different
- **Goat: floor. Hawk: lines. Kurt: echoes. Peacock: the drop. Bamboo: call and response. Rat: HE NEVER STOPS, AND HE CHEATS.**
- **One, two, three, four!** His attacks come in chains. The first one is announced clearly, the next follow quickly. Then he is out of breath: hands on his knees, tongue out, wide open. The chain gets longer as the fight goes on: 2, then 3, then 4.
- **He steals.** Cheap Shot takes a Funky Flask. He waves it around on his belt; hit him hard enough before he drinks it and it comes back.
- **He is small.** The only boss no taller than Funky. Low blows, many of them, never one that ends the fight.
- **Fair, always.** Every danger has its own warning, every chain has an end, the bin he hides in can be seen. Demanding because there is a lot of it, not because it is hidden.

What he takes from Metal Goat, the standard: acts that change the rules, things that break, mistakes of his that leave him open.

Palette (owner's sheet): Coal 1A1A20, Asphalt 2B2B34, Iron 3D3D46, Slate 5C5C6A, Fur 7E7E8F, Ash C7C7D1, Mohawk FF2E7A, Riot Purple A020F0, Toxic 00FF7A, Straw F0E68C. Rust B5532A for blades and scrap. Danger red FF3B30 stays the warning color drawn by the game.
Funky's own accent is magenta too, so the rat's ATTACKS are Riot Purple and Toxic, never pink. Shape language: torn edges, jagged stencil and spray marks, safety pins, studs, ripped paper, photocopy grain. Not Bamboo's fat round letters, not Hawk's clean neon lines.
Writing in the art: only the circled A, NO MASTERS NO MERCY, BURN THE SYSTEM (both from the sheet), and invented scrawls nobody can read.

## Five acts

| Act | Name | Place (layout id) | Entrance | Ends when |
|---|---|---|---|---|
| 1 | Cheap shots: opening duel | Riot Ruins, back alley by the stage (`punk_ruins`, width 28) | gate | health threshold |
| 2 | Dumpster Dive: he shoots out the lights and hides in five trash bins. **Catch him four times**; otherwise it ends after 22 s. The bin with the TAIL is his; the ones with a smoking fuse blow up | same place in the dark (`punk_bins`) | Drain | four catches, or time |
| 3 | The Underground Pits: the street caves in and they land in the sewer he was cast out of. He shoots in and out of pipes; sludge geysers erupt from grates on their own clock | `punk_sewer`, width 26 | Fall | health threshold |
| 4 | The Pit: a geyser throws both up through a manhole, into the middle of his concert. His crew throws bottles | `punk_pit`, width 30 | Launch | health threshold |
| 5 | Riot, the longest: scaffolds burn, graffiti burns, the billboard comes down | `punk_riot`, identical platforms | Ignite | health 0 |

Leisure area: Junkyard Sanctuary (`punk_yard`). In act 2 he can only be hurt by being caught. Four catches: he begins act 3 staggered.
His crew is scenery and thrown things. There are no other enemies to fight.

## Attacks (snake_case ids, clips `telegraph_<id>` and `attack_<id>`)

| Id | Acts | Telegraph / active (s) | What happens |
|---|---|---|---|
| cheap_shot | 1, 3, 4, 5 | 0.55 / 0.5 | Grins, hides a hand behind his back, lunges: switchblade. If it hits, he takes a flask |
| gnaw | 1, 3, 4, 5 | 0.45 / 0.9 | On all fours, a scrambling flurry of bites and slashes straight through where Funky stands; ends behind him |
| lid_toss | 1, 3, 4, 5 | 0.55 / 0.7 | Skims the lid along the floor. It bounces off both walls. Jump it, twice or three times. Until it is back he has no lid |
| cherry_bomb | 1, 4, 5 | 0.5 / 0.7 | Tosses three firecrackers in an arc. They lie there fizzing, then go off |
| dumpster_dive | 1, 4, 5 | 0.7 / 1.1 | Wild spinning leap, a warning follows Funky and locks, he comes down in a shower of scrap that flies to both sides |
| street_riot | 3, 4, 5 | 0.65 / 1.9 | Three dashes through Funky, each aimed again, and a headbutt |
| hide_and_seek | 2 | 0.8 / 22 loop | The bins |
| pipe_run | 3 | 0.7 / 3.6 | Into a pipe, then right across the place out of a low or a high mouth, three times. Low: jump. High: stay down |
| bottle_storm | 4, 5 | 0.7 / 2.4 | Whistles on two fingers. Bottles rain in a wave from one side to the other with one gap: move with the gap |
| anarchy_crash | 4, 5 | 1.0 / 1.6 | Signature. Hangs a lit bundle of crackers on the spiked lid and throws it like a riot grenade. It lands, spins, and blows up most of the stage: get away or get high |
| billboard | 5 | 1.0 / 1.6 | Kicks a strut. Half the billboard scaffold falls over one half of the stage: run to the other half |
| anarchy | 5 | 1.2 / 3.4 | One, two, three, four slashes, leaps, and slams everything he has into the ground: Toxic blast, debris everywhere. Longest opening |

## Remixes: the fastest set, all dirty tricks
Shortest moves in the game, most hits, little damage each. For players who like to stay glued to the boss.

| Slot | Id | Clip | s | What it does |
|---|---|---|---|---|
| Opener | `punk_remix.cheap_shot` | `remix_cheap_shot` | 0.34 | Kicks dirt in the boss's face (0.06 s), then a sneaky low stab from behind his back (0.18 s) |
| Groove | `punk_remix.gnaw` | `remix_gnaw` | 0.50 | Sword between his teeth, on all fours, thrashing his head: six cuts from 0.08 s, every 0.055 s, 1.6 units forward |
| Chorus | `punk_remix.dumpster_dive` | `remix_dumpster_dive` | 0.72 | Wild flat spin through the air, 4 units, arms and tail and sword out (0.12, 0.24, 0.36 s), and a crash landing in scrap (0.54 s) |
| Solo | `punk_remix.street_riot` | `remix_street_riot` | 0.92 | Dashes right through the boss (0.10 s), back through (0.30 s), a dizzy spin (0.50 s), and a headbutt (0.72 s) with the straw hat flying up and landing again |
| Closer | `punk_remix.anarchy` | `remix_anarchy` | 1.00 | Sticks a lit firecracker on his straw hat, throws it like the rat's lid (0.18 s), fingers in his ears while it spins, and it blows up 3.5 units in front of him (0.60 s, 7 units wide). The smoking hat drops back on his head |
| Move Tech "Scurry" | `tech.scurry` | `scurry` | 0.14 | Drops low and bolts 2.8 units in a blur. Three charges, one after the other as fast as you press; each comes back in 0.9 s. Shortest safe moment of all |

Passive, **my proposal, NOT confirmed by the owner**: *Underdog*. Each rat move adds up to 5% damage, growing as Funky's health falls (none at full, all of it at a quarter or less). Five moves: up to 25%.
Outfit for beating him: **Riot Gear** (`riot_gear`, sprites `funky_riot`).

## Art deliverables

Characters (`Tools/CharacterForge`), output `Assets/Art/Characters/punk`, cell 192x144, footY 8, facing right. As on the sheet: hunched grey rat, tall ragged Mohawk FF2E7A, torn ear with a safety pin, scar over the eye, buck teeth, wiry limbs, long segmented pink-grey tail that acts on its own. About 62 px to the top of the head, the mohawk above it.
Open sleeveless leather vest with studs and purple lining, cut like a jinbaori; spiked collar; one spiked shoulder plate made from a car hubcap; ripped dark jeans tied like kyahan at the shins; wrapped feet in torn sneakers; chain wallet swinging. Left arm: dented trash-can lid with spikes and the circled A in purple. Right hand: short, notched, rusty katana. Jaw always chewing.
- Clips: idle (bounces from foot to foot, chewing, tail flicking), walk (crouched scuttle, quick), turn, intro (sits on a car roof sharpening the sword on the metal, blows a gum bubble, pop, jumps down), phase (throws both arms up and yells), recover (OUT OF BREATH: hands on knees, tongue out, tail limp; must read at a glance), stagger (dizzy, mohawk flopped over),
  defeat (flat on his back, blows one last bubble, sits up and holds out the switchblade handle first), `hidden` (one empty frame), `pop` (0.45 s: bursts out of a bin to the waist, blade circling; the bin itself is not drawn, his body is cut off 26 px above the foot line), `gloat` (loop: from the bin, laughing, tongue out, pulling an eyelid; same cut), `caught` (0.6 s: knocked up out of the bin, limbs everywhere), `drink` (0.8 s: gulps a flask), `idle_bare`, `walk_bare` (no lid on the arm), plus `telegraph_` and `attack_` for all twelve. `attack_hide_and_seek` is one empty frame.
  `attack_cheap_shot` stabs at 20%. `attack_gnaw` bites evenly from 10% to 85%. `attack_lid_toss` lets go at 15%, no lid after that. `attack_cherry_bomb` throws at 15%. `attack_dumpster_dive` gone upwards by 25%, spinning, falls from 62%, impact at 72%. `attack_street_riot` dashes at 10 to 20%, 33 to 43%, 56 to 66%, headbutt at 82%. `attack_pipe_run`: loop, flat out on all fours in the air like a bullet. `attack_bottle_storm` whistles, then conducts. `attack_anarchy_crash` lights the fuse in the telegraph, throws at 12%, then ducks with fingers in his ears. `attack_billboard` kicks at 10%. `attack_anarchy` slashes at 6%, 16%, 26%, 36%, leaps at 48%, impact at 65%.
- `punk/fx`, pivot center, facing right: `punk_lid` 48x48, 4 loop (spinning on its edge, spikes); `punk_cracker` 32x32, 8 frames (0-3 fizzing, 4-7 unused copies); `punk_blast` 96x96, 8 frames (0-3 a shrinking dashed ring on the floor, very quiet, 4-7 the bang); `punk_scrap` 32x32, 4 loop (tumbling bolts and tin); `punk_bin_rat` 64x80, 8 frames (0-3 bin rattling, HIS TAIL and two eyes sticking out under the lid, 4-7 the lid flung open), `punk_bin_bomb` 64x192, 8 frames (0-3 the same bin rattling with a smoking, sparking fuse, no tail; 4-7 it blows a column of burning trash; bin at the bottom of the cell in both);
  `punk_geyser` 64x192, 8 frames (0-3 grate bubbling and glowing Toxic, 4-7 sludge column); `punk_bottle` 24x32, 4 loop (tumbling); `punk_grenade` 64x64, 4 loop (the lid with a lit bundle of crackers, spinning flat); `punk_crash` 448x192, 8 frames (0-3 only a ground ring marking the full width, 4-7 the Toxic and purple explosion with debris, bottom of the cell on the floor); `punk_billboard` 480x224, 8 frames (0-3 a flat shadow on the floor over the full width and falling dust, 4-7 scaffold and torn billboard crashing down, bottom on the floor). Everything dangerous has an Ash or Straw core or edge.
- Funky's clips above for every outfit, same cell and foot line as his others. Outfit `funky_riot`: sleeveless black leather haori covered in studs with a torn purple lining, hakama in a red and black tartan of our own with zips and straps, a spiked wristband, prayer beads replaced by a chain with a padlock, straw hat patched with safety pins and a purple band. Portraits like the others.

Environments (`Tools/EnvironmentForge`), floor top y 0, spawn names like the other bosses:
- `punk_yard`: scrapyard at night. Stacked cars, pipe scaffolds and hanging sheet metal to climb, rusted bikes, broken neon, fires in oil drums, a cracked radio, his sharpening spot on a car roof. Gate prop id `arena`: a crushed bus on a crane chain that is hauled up.
- `punk_ruins` and `punk_bins` (same picture, lamps shot out, moonlight and small fires): back alley behind the stage, chain-link fences, overturned barriers, burnt-out van, posters. Platforms `scaffold_left` x 2.5 width 5 y 2.6 and `scaffold_right` x 20.5 width 5 y 2.6. Five dented trash bins stand against the wall at x 4, 9, 14, 19, 24 (bin 64x80 px, the same drawing as the hazards: share it), closed, behind the fighters, in both. In `punk_bins` nothing else on the floor competes with them.
- `punk_sewer`: brick vault, rushing sludge behind a railing (scrolling layer), dripping, Toxic light from below, old graffiti of him as a kid. Platforms `pipe_left` x 2 width 5 y 2.6, `pipe_right` x 19 width 5 y 2.6. On both end walls two round pipe mouths, centers at y 0.9 and y 3.5. Four floor grates 2 units wide with centers at x 5, 10.5, 15.5, 21.
- `punk_pit` and `punk_riot`: the concert in the ruins. Platforms `scaffold_left` x 3 width 6 y 2.6, `scaffold_right` x 21 width 6 y 2.6, `billboard` x 11 width 8 y 5.2 (catwalk under a smashed billboard). Crowd of rats, opossums and hyenas pogoing, amps, drum riser, banner with the circled A. Riot: scaffolds and graffiti on fire, sparks, smoke, the billboard hanging by one bolt. Prop `wall_glow` in `punk_ruins`, `punk_pit`, `punk_riot`: the graffiti burning in Riot Purple and Toxic, drawn like Bamboo's (transparent picture just in front of the wall).
- The fighting lane (y 0 to 4) stays darker and calmer than the actors. No fast full-screen flicker anywhere.

Effects (`Tools/VfxForge`, new file `Punk.cs`): torn strokes, stencils, studs, debris. Funky's versions add his magenta to Riot Purple and Toxic.
`mark_punk_rat` (as `mark_mc_bamboo`; his head with mohawk over the circled A, sprayed on, drips), `hit_punk` (ripped star), `dirt_kick` (cone of grit, 2.4 units, pivot left center), `sneak_stab` (thin fast thrust star, 2.8 units), `gnaw_flurry` (loop 6, crossing scratches, 2.6 units), `dive_whirl` (loop 6, flat ragged spin disc, 3.8 units), `dive_crash` (scrap landing, bottom center, 4 units), `riot_dash_a`, `riot_dash_b` (torn dash streaks, 5 units, one low, one high), `riot_spin` (dizzy scribble, 3.4 units), `riot_butt` (headbutt star with a big ring, 3 units), `hat_fuse` (loop 4, the straw hat spinning flat with a lit cracker, 1.4 units), `hat_blast` (the big one: Toxic and purple explosion with debris, bottom center, 7 units wide, 4 high, big from the first frame),
`scurry_blur` (low streak, 3 units, pivot right center), `scurry_ready` (tiny spark when a charge returns), `flask_stolen` (flask yanked away with a scribbled trail, 2 units), `flask_back` (it flies back, Straw and green, 2 units), `lid_clang` (spark burst where the lid bounces, 1.6 units), `bin_burst` (trash flying from a bin, bottom center, 3 units), `caught_burst` (comic smack with stars, 3 units), `rat_slash` (his rusty cut, 3.4 units), `rat_flurry` (loop 6, 3 units), `rat_slam` (his landing, bottom center, 4.4 units), `gum_pop` (1 unit), `sludge_splash` (bottom center, 3 units), `underdog_aura` (loop 8, ragged purple rim that rises around Funky, 2.4 units, bottom center).
Full-screen sweeps `wreck_street` (paving stones, pipes and bins; used falling and rising) and HUD icons (`Tools/UiForge`): `tech_scurry` like the other tech icons, `flask_stolen` (a flask outline with a little rat bite), jukebox and closet pieces like the last boss (`robe_riot_gear`).

Audio (`Tools/SoundForge`): loops `music.punk.lounge`, `.duel`, `.bins`, `.sewer`, `.pit`, `.riot`; `sfx.ambience.sewer` (loop); `sfx.dialogue.punk` (raspy squeaky chatter); `sfx.punk.<attack>.telegraph` and `.impact` for all twelve; `sfx.punk.act_change`, `.defeat`, `.lid` (rolling whirr), `.clang` (it bounces), `.fuse`, `.blast`, `.scrap`, `.rattle` (bin), `.bin_bomb`, `.pop`, `.laugh`, `.caught`, `.geyser_warn`, `.geyser`, `.pipe_warn` (low and high: `_low`, `_high`, clearly different), `.bottle`, `.crash` (the grenade), `.billboard`, `.steal`, `.drink`, `.pant` (out of breath), `.gum`, `.crash_1` to `_3`;
`sfx.remix.punk.<cheap_shot|gnaw|dumpster_dive|street_riot|anarchy>`, `sfx.remix.punk.scurry`, `sfx.player.flask_back`.
Punk at 176 BPM: buzzing downstroke guitars, three chords, picked bass, no solos longer than a bar. Lounge: the same tune thin and crackling out of a broken radio. Duel raw, starts on a stick count. `bins`: sneaking bass and floor tom with holes in it. `sewer`: echoing post-punk bass, dripping delays. `pit`: hardcore, gang shouts (wordless). `riot`: everything, faster still, a shamisen fighting the guitar.
