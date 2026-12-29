# Emo Owl: "The Melancholy Messenger"

Seventh boss, chosen by the owner: same quality and standards as Punk Rat ("definitely the new standard, the difficulty is just about perfect"). Every number is provisional. "Phase" for players is `Act` in code.
`BossIds.EmoOwl` ("Emo"), scene `Emo`, sound voice `owl`, sprites `owl`, everything else `owl_*`. An original character: no real band, artist, brand, logo or lyric.

## Sources, in this order
1. **The owner's design sheet**: `FunkyMonkeyArt/01 Hero Art/EmoOwlHeroArt.png` on the owner's desktop. Look at it before drawing anything. Do not copy the file into the repository.
2. **The GDD**: 2000s emotional rock. Twin black katanas wrapped in guitar strings and eyeliner ribbons. Graceful, sorrowful, dramatic pauses before each strike. Whispers lines like "Even in victory, no one truly wins." Signature Bleeding Moon Slash: a cross-shaped strike that leaves a glowing red arc fading into darkness. Midnight Attic, then Crimson Nocturne, a gothic cathedral rooftop under a red moon, rain, black stone, bell towers, arched windows, gargoyle ledges.

They differ in the blades: the sheet shows wing-blades (long glowing feathers), the GDD black katanas. **Both:** two slim black katanas, grips wound with guitar strings, whose edges are feathers of violet light.

## What makes him different
- **Goat: floor. Hawk: lines. Kurt: echoes. Peacock: the drop. Bamboo: call and response. Rat: never stops. Owl: HE MAKES YOU WAIT, AND HE CANNOT STAND NOISE.**
- **The Pause.** In the middle of a swing he freezes, eyes closed, feathers hanging in the air. The pause is short, long or very long and never announced. What IS announced, always, is the end of it: a star of light runs down his blade and one heartbeat sounds exactly 0.3 s before the blow (`BossGlint`). Watch the blade, not the clock. Early dodgers get hit.
- **Break the silence.** Hurting him during the Pause staggers him three times as much. The brave are rewarded.
- **He is silent, and hates noise.** In the belfry he glides through the dark without a sound. Ring a bell while he flies and he drops like a stone.
- **He is the most airborne boss after the hawk,** but floats instead of darting: hang, hang, fall.
- **Fair, always.** Every danger has its own warning; the pause can be long, the glint is never late.

What he takes from the Rat: acts that change the rules, attacks that come in chains, mistakes that leave him open. After a chain he folds his wings around himself and stands with his head down (`recover`): that is the opening.

Palette (sheet): Night 1A1626, Raven 2B2240, Dusk 423359, Plum 6B4C7F, Violet A78BFF, Moon D8D4E6, Mist 8A92A6, Slate 68708A, Iron 3A3F4F, Void 0B0B12. Blood Moon C2183A with E8506A for the moon, its light and his signature, in the ROOF AND SPIRE only. Danger red FF3B30 stays the warning color drawn by the game.
His attacks are Violet with a Moon white core. Shape language: long feathers, crescents, thin handwriting, wax and lace, torn paper. Not the Rat's jagged stencils, not the Hawk's straight neon tubes, not the Crow's rust.
Writing in the art: only unreadable handwriting.

## Five acts

| Act | Name | Place (layout id) | Entrance | Ends when |
|---|---|---|---|---|
| 1 | Opening duel, in the rain | Crimson Nocturne: cathedral roof under a red moon (`owl_roof`, width 28) | gate | health threshold |
| 2 | The Belfry: dark, five floors of bells, he glides unseen. **Ring a bell while he is in the air. Three times**; otherwise it ends after 26 s | `owl_belfry`, width 26 | Launch `owl_updraft`: a whirl of black feathers lifts both up through the tower | three rings, or time |
| 3 | The Silent Nave: the great bell tears loose, smashes through the floor, and everybody falls after it into the candle-lit nave | `owl_nave`, width 30 | Fall `owl_toll`, a **plunge** (no platform, free fall beside the bell) | health threshold |
| 4 | The Moonlit Spire: the window bursts, a bridge crumbles behind Funky while the owl chases him, to the highest spire, over the clouds | `owl_spire`, width 30 | Run right `owl_bridge` | health threshold |
| 5 | Eclipse, the longest: the moon bleeds, the sky goes red, stones float | `owl_eclipse`, identical platforms | Ignite | health 0 |

Leisure area: Midnight Attic (`owl_attic`).

## Attacks (snake_case ids, clips `telegraph_<id>` and `attack_<id>`)

(P) has a Pause between telegraph and attack: he holds the LAST frame of the telegraph, so that frame must be a beautiful, tense, readable pose.

| Id | Acts | Telegraph / active (s) | What happens |
|---|---|---|---|
| silent_wing (P) | 1, 3, 4, 5 | 0.45 / 0.5 | A quiet gliding slash right through Funky, low and long |
| falling_feather | 1, 3, 4, 5 | 0.5 / 1.2 | Rises, hangs in the air, the spot under him is marked, falls on it diagonally with a razor feather. Four quills burst out sideways |
| moonlit_lament (P) | 1, 3, 4, 5 | 0.6 / 1.1 | Spins; a ring of light opens low around him in three widths: jump it |
| midnight_waltz | 3, 4, 5 | 0.6 / 3.0 | Four floating swoops through Funky, each aimed again, with uneven pauses in between; each has its glint |
| quill_rain | 1, 4, 5 | 0.6 / 2.4 | Throws his arms up; nine feathers drift down, hang in the air, all turn to Funky, and go one after another |
| moths | 3, 4, 5 | 0.6 / 1.0 | Opens his coat: four pale moths flutter slowly after Funky for 7 s. One cut each, anything hits them |
| silent_hunt | 2 | 0.8 / 26 loop | The belfry |
| candles_out | 3 | 0.9 / 3.5 | Snuffs the candles. Five parts of the nave go dark one by one; only one stays lit. Whoever stands in the dark is cut. Twice. The light is always right next to where Funky stands |
| final_goodbye (P) | 4, 5 | 0.6 / 1.9 | Crosses the place in one step, two cuts in an X where Funky stood, turns his back, sheathes: ghost feathers left behind cut the same X again a moment later |
| bleeding_moon | 4, 5 | 1.0 / 2.0 | Signature. Raises both blades to the moon and draws a cross: one arc through the whole width, one through the whole height, both through where Funky stands. Get off both lines. Twice, three times in act 5 |
| last_song | 5 | 1.2 / 4.4 | Everything he has: three swoops, a cross, then hangs before the moon for a very long pause, and falls with everything. Longest opening |

Growth: twist (2 rivals): the quills of Falling Feather hang, turn and come back at Funky. Ability (4): `night_terror` (acts 1, 4, 5; 0.7 / 3.7): the light goes out except around Funky; three times two eyes open at the side of the picture, and he swoops across from there. Passive (6): his Long Pause: the first blow after a Pause hurts 25% more.

## Remixes: slow, floating, late
The opposite of the rat: few hits, big ones, that land after Funky has already turned away. Long hang times.

| Slot | Id | Clip | s | What it does |
|---|---|---|---|---|
| Opener | `owl_remix.silent_wing` | `remix_silent_wing` | 0.62 | Glides 3.5 units past the boss with the blade behind him, not a sound; click of the sheath, and only then (0.40 s) the cut opens where he went through |
| Groove | `owl_remix.falling_feather` | `remix_falling_feather` | 0.78 | Rises 3 units, hangs with arms spread and hat pulled down (to 0.42 s), falls diagonally as a feather, stab at 0.54 s |
| Chorus | `owl_remix.moonlit_lament` | `remix_moonlit_lament` | 0.90 | A slow pirouette in the air, coat out, sword trailing: a ring that opens in three beats, 0.20, 0.44, 0.68 s, each wider |
| Solo | `owl_remix.midnight_waltz` | `remix_midnight_waltz` | 1.30 | Dances with a partner made of feathers: dip, turn, lift, let go. Cuts at 0.16, 0.50, 0.92 s, 1.18 s; floats all along and can be steered |
| Closer | `owl_remix.final_goodbye` | `remix_final_goodbye` | 1.05 | Two crossing cuts (0.14, 0.26 s), turns his back, walks off, sheathes; at 0.80 s the ghost feathers cut the big X |
| Move Tech "Shadow Glide" | `tech.shadow_glide` | `shadow_glide` | 0.55 | Turns into a shadow of feathers and glides 6 units, steerable up and down, right through the boss. Safe for the first 0.4 s, 1.7 s recharge. Longest of all techniques |

Passive, **my proposal, NOT confirmed by the owner**: *Long Pause*. After one second without attacking, the first hit deals 20% more damage for each owl move. Five moves: double.
Attributes: Silent Wing *Hush*: +4 Volume if it is the first hit after a pause of a second. Falling Feather *Suspension*: the next move waits for nothing: 35% more damage if this one hit from the air. Moonlit Lament *Minor Key*: puts Discord on the boss; against Discord +4 Volume instead. Midnight Waltz *Rubato*: every hit that lands gives +2 Volume and takes nothing away. Final Goodbye *Fade Out*: up to 60% more damage the lower the health of the boss.
Remix Attack: **Dear Diary** (14-remix-systems.md). Rain on a window, he writes one line, closes the book, a thousand black feathers fall off the page. Extra: heals half of what Funky lost in the last 8 seconds.
Off-hand: **Raven Quill** (`hand.raven_quill`, art `raven_quill`): thrown, it stops and hangs in the air for 0.9 s, then turns and flies at the boss wherever he is. 3 charges, back after 3 moves each, 9 damage.
Outfit for beating him: **Nocturne** (`nocturne`, sprites `funky_nocturne`).

## Art deliverables

Characters (`Tools/CharacterForge`), output `Assets/Art/Characters/owl`, cell 256x176, footY 8, facing right. As on the sheet: an owl standing upright, slender, about 78 px to the ear tufts; white heart-shaped face with dark eye make-up that runs, violet eyes, hooked beak; one long fringe of feathers over one eye; plum scarf with tattered ends that move by themselves; long black buckled coat of feathers whose tails are his folded wings; heart brooch with a chain; black boots over talons. Two blades.
- Clips: idle (breathes, scarf drifts, blinks one eye at a time), walk (glides a hand above the floor, no steps), turn (HEAD FIRST, all the way round, then the body), intro (sits hunched on a gargoyle writing in a small book, tears the page out, lets it blow away, unfolds, drops down), phase (wings wide open, head thrown back, feathers flying off), recover (wrapped in his wings, head down; must read at a glance as OPEN), stagger (dizzy, both ear tufts limp, one eye half shut), defeat (sinks to his knees, writes one last line, holds out the page), `hidden` (one empty frame), `glide` (loop: flat out in the air, blades back), `eyes` (loop: ONLY two violet eyes and a hint of ear tufts), `deaf` (0.7 s: hands over his ears, wings crumple, drops out of the air), `cover` (loop: perched, ears covered, annoyed), `tumble` (loop: falling, all feathers), plus `telegraph_` and `attack_` for the ten attacks and `night_terror`. `attack_silent_hunt` is one empty frame.
  `attack_silent_wing` cuts at 25%. `attack_falling_feather` rises to 20%, hangs to 60%, falls, impact at 75%. `attack_moonlit_lament` opens at 15%, 40%, 65%. `attack_midnight_waltz` swoops at 12%, 35%, 58%, 85%, drifting poses in between. `attack_quill_rain` throws at 10%, then conducts. `attack_moths` opens the coat at 15%. `attack_candles_out` snuffs with two fingers, then bows. `attack_final_goodbye` dash at 8%, cuts at 12%, back turned from 30%, sheathes at 70%. `attack_bleeding_moon` draws the arcs at 20%, 60%. `attack_last_song` swoops at 8%, 20%, 33%, cross at 43%, rises and hangs 57% to 80%, impact at 86%.
- `owl/fx`, pivot center, facing right: `owl_quill` 40x16, 4 loop; `owl_moth` 32x32, 4 loop (pale, dusty, one of them must be easy to see on dark ground); `owl_arc_h` 960x64 and `owl_arc_v` 64x384, 8 frames (0-3 a hair-thin trembling line of light, 4-7 the bleeding crescent, Moon white core, Blood Moon edge); `owl_ghost` 192x160, 8 frames (0-3 faint feathers hanging in an X, 4-7 they cut); `owl_dark` 192x384, 8 frames (0-3 darkness coming down like a curtain, its border clearly visible, Funky still visible in it, 4-7 the same with violet cuts all over it); `owl_shade` 128x24, 4 loop (his shadow on the floor); `owl_page` 32x32, 4 loop.
- His sword hand and elbows must bend the way arms bend, in every clip.
- Funky's clips above for every outfit, same cell and foot line as his others. Outfit `funky_nocturne`: long black coat-haori with feathered hem and plum lining, striped arm warmers, plum scarf instead of the beads' orange, one strand of mane over his glasses, slim dark hakama with buckles, straw hat dyed black with a violet band and a feather. Portraits like the others.

Environments (`Tools/EnvironmentForge`), floor top y 0, spawn names like the other bosses:
- `owl_attic`: a candle-lit attic: sloping beams, ladders and rafters at several heights to climb, handwritten pages pinned everywhere, paper lanterns, guitars with a string missing, an old piano, a skylight with a faint red glow, a black cat asleep (breathes). Gate prop id `arena`: a tall round window with shutters that open outward on the red moon.
- `owl_roof` (28): black wet slate and stone, red moon big behind two bell towers, rain with crimson light in it, puddles, gargoyles. Platforms `gargoyle_left` x 2.5 width 5 y 2.6, `gargoyle_right` x 20.5 width 5 y 2.6, `arch` x 11.5 width 5 y 5.2 (narrow).
- `owl_belfry` (26): inside the tower at night, beams, ropes, gears, moonlight through slats. Platforms `beam_left` x 1.5 width 5 y 2.6, `beam_right` x 19.5 width 5 y 2.6, `beam_top` x 9.5 width 7 y 4.6. Bells are objects of the game: strip `Assets/Art/Characters/owl/fx/owl_bell.png` 128x128, 8 frames (0 hangs still, 1 to 3 swinging, 4 to 7 the same bell softly glowing: it can be rung), pivot center. They hang with their middle at x 4 y 5.2, x 13 y 7.4, x 22 y 5.2: paint a rope or beam above each spot and nothing behind that competes. Eye-catching but calm.
- `owl_nave` (30): long nave of black stone, tall windows of colored glass (moons, feathers, moths; nothing religious in the pictures), hundreds of candles, pews pushed aside, a hole in the vault where they came through, the great bell lying cracked in the back. Platforms `ledge_left` x 2 width 5 y 2.6, `chandelier` x 12 width 6 y 4.4, `ledge_right` x 23 width 5 y 2.6. Five candle stands behind the fighters at x 3, 9, 15, 21, 27.
- `owl_spire` and `owl_eclipse` (30): a round platform at the top of the world, a sea of clouds below, broken arches, the moon enormous. Eclipse: moon black with a bleeding rim, crimson sky, stones and feathers float upward. Platforms `ruin_left` x 3 width 5 y 2.6, `ruin_right` x 22 width 5 y 2.6, `ruin_top` x 12 width 6 y 5.2.
- The fighting lane (y 0 to 4) stays darker and calmer than the actors, but a BLACK owl must stand out from it: keep the lane in cool mid tones (Dusk, Slate) behind him, never Void. No fast full-screen flicker anywhere.
- Passages as in 16-travel-and-intros.md: `owl_updraft` (Launch; the vehicle is a dense whirl of black feathers, flat on top), `owl_toll` (Fall, plunge; debris: splinters, bricks, ropes; the great bell is a separate `companion.png` 192x192 that falls in front of the shaft), `owl_bridge` (Run right: flying buttresses and arches over the clouds, breaking away).

Effects (`Tools/VfxForge`, new file `Emo.cs`): feathers, crescents, ink, wax. Funky's versions add his magenta to Violet and Moon.
`mark_emo_owl` (his face in a crescent, two feathers), `hit_owl` (crescent star), `owl_glint` (THE signal: a star that runs along a blade and a thin ring closing in, 0.3 s, 2.4 units, bright, unmistakable), `owl_hold` (loop 8, feathers hanging still around him, 3 units), `silence_broken` (the hanging feathers shatter outward, 3.6 units), `wing_cut` (his long low crescent, 5 units), `feather_fall` (diagonal streak down, 5 units), `feather_land` (bottom center, 4 units), `lament_ring` (flat ring, drawn three times with growing scale, 6 units wide), `waltz_cut` (3.6 units), `goodbye_x` (4 units), `song_land` (bottom center, 7 units), `bell_wave` (rings of sound from a bell, 9 units), `bell_dull` (a small sad ring, 2 units: rung at the wrong moment), `moth_dust` (1.4 units), `candle_out` (smoke curl, bottom center, 1.2 units), `owl_feathers` (burst when he vanishes or is hit out of the air, 3 units);
Funky: `late_cut` (thin line that opens into a cut, 4.5 units, pivot left center), `quill_drop` (4 units), `lament_small`, `lament_mid`, `lament_big` (flat rings 3, 4.6 and 6.4 units), `waltz_partner` (loop 8, a dancing figure of feathers, 2.4 units, bottom center), `waltz_a`, `waltz_b`, `goodbye_cut` (3.6 units), `goodbye_late` (the big X of feathers, 6 units), `glide_shadow` (loop 6, 3 units, pivot right center), `glide_out` (2 units), `long_pause_aura` (loop 8, quiet moonlight round his feet, 2.2 units, bottom center: his next hit is a big one), and for the Raven Quill what the other off-hand items have.
Punk Rat gets `bin_blowout`: the last bin goes up, Toxic and purple, trash everywhere, 9 units wide, bottom center, big from the first frame.
HUD icons (`Tools/UiForge`): `tech_glide`, Raven Quill icons, jukebox and closet pieces like the last boss (`robe_nocturne`), Remix Attack icon like the others.

Showcase (`Tools/RemixForge`), `Assets/Art/Intros/owl`: contract in 16-travel-and-intros.md. He falls slowly out of the dark as one feather, unfolds in front of the moon, and on the beat his wings open.
Dear Diary: contract like the other Remix scenes.

Audio (`Tools/SoundForge`): loops `music.owl.lounge`, `.duel`, `.belfry`, `.nave`, `.spire`, `.eclipse`; `sfx.ambience.roof_rain`, `sfx.ambience.belfry`; `sfx.dialogue.owl` (soft, low, breathy); `sfx.owl.<attack>.telegraph` and `.impact` for all ten and night_terror; `sfx.owl.act_change`, `.defeat`, `.hold` (everything holds its breath), `.glint` (ONE heartbeat with a bright edge, exactly 0.3 s, unmistakable), `.silence_broken`, `.glide` (almost nothing), `.eyes`, `.bell` (great bell, `_1` to `_3`, falling in pitch), `.bell_dull`, `.bell_break`, `.deaf` (a hoot of pain), `.moth`, `.moth_die`, `.candle`, `.cut_h`, `.cut_v`, `.quill`, `.page`;
`sfx.remix.owl.<silent_wing|falling_feather|moonlit_lament|midnight_waltz|final_goodbye>`, `sfx.remix.owl.shadow_glide`, `sfx.intro.owl`, the Dear Diary scene like the others, the Raven Quill sounds like the other items; `sfx.punk.blowout`.
2000s emotional rock around 160 BPM, minor, melody first: a clean arpeggio alone in a big room, then octave guitar leads over palm mutes, half-time breakdowns, tremolo picking, a wordless aching lead line that all six tracks share. Lounge: that melody on a guitar with one string out of tune, rain. Belfry: almost silent, heartbeat bass, plucked harmonics, bells far away. Nave: piano, strings and tom rolls that build. Spire: full band. Eclipse: double time, choir pads, koto and lead guitar fighting for the melody.

# Punk Rat, changes after the owner's test (2026-12-29)
- His sword elbow bent the wrong way. Sword hand in front like on the sheet; every clip checked.
- Bins: the bombs reach 3.4 units instead of 2 and every fuse has its own length (0.85 to 2.1 s). While he hides he throws trash out of his bin in an arc.
- The last catch: the bin explodes at once and blows the street open; both tumble into the sewer in free fall, no platform (`Passage.plunge`).
- Scurry: one press, all three bolts, one after the other. Each follows the stick. Attack or jump ends the run.
