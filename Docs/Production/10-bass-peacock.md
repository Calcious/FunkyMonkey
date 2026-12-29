# Bass Peacock: "Bassdrop Pavilion"

Fourth boss, chosen by the owner. Every number is provisional. "Phase" for players is `Act` in code.
`BossIds.BassPeacock` ("Dub"), scene `Dub`, sound voice `dub`, sprites `dub`, everything else `dub_*`. An original character: no real artist, festival, brand or logo.

## What makes him different
- **Goat: floor. Hawk: lines. Kurt: echoes. Peacock: the DROP.** Total stillness, then everything at once. He freezes like a statue, the lights go down, and then it hits.
- **The floor is a speaker.** An equalizer of light bars rises out of the floor: tall ones (leave the spot), low ones (jump). Bass pads throw Funky high into the air.
- **Vain.** Mirrors everywhere. He fights beside his own reflections, bows after his attacks, and that bow is the opening.
- Hawk was neon lines and chrome. Peacock is ROUND: feather eyes, circles, LED dots, petals. Iridescent emerald, teal and violet with gold on deep blue-black. Never pink sunset grids.

Palette: Night 0D0B1E, Plum 2A1846, Violet 6B35C9, Ultraviolet A45CFF, Peacock 0E7C86, Emerald 1FC98B, Aqua 4FE8E0, Gold F2B63C, Pearl F3ECFF. Danger red FF3B30 stays the warning color drawn by the game.

## Five acts

| Act | Name | Place (layout id) | Entrance | Ends when |
|---|---|---|---|---|
| 1 | Sound check: opening duel | Bassdrop Pavilion at blue hour, rows still empty (`dub_pavilion`, width 28) | gate | health threshold |
| 2 | Wub Display: every lamp goes out, only the LEDs live. On the DJ booth he opens his tail across half the screen; the floor becomes an equalizer | same place in the dark (`dub_blackout`) | Drain | the song ends (about 16 s) |
| 3 | Hall of Mirrors: the stage lift drops them into the mirror hall below the stage. Reflections fight beside him | `dub_mirrors`, width 24 | Fall | health threshold |
| 4 | Festival: the lift shoots back up into a full festival at night. Bass pads | `dub_festival`, width 30 | Launch | health threshold |
| 5 | The Headliner, the longest: lasers, fireworks, confetti, the crowd goes wild | `dub_headline`, identical platforms and pads | Ignite | health 0 |

Leisure area: Featherlight Festival (`dub_lounge`), a VIP lounge. He cannot be hurt in act 2.

## Attacks (snake_case ids, clips `telegraph_<id>` and `attack_<id>`)

| Id | Acts | Telegraph / active (s) | What happens |
|---|---|---|---|
| fan_cut | 1, 3, 4, 5 | 0.7 / 0.75 | Snaps both fans open: a sweep forward, a turn on the heel, a second wider sweep |
| plume_volley | 1, 4, 5 | 0.7 / 0.8 | Throws a hand of five feathers, spread from low to high. Stand between them or jump |
| peacock_drop | 1, 4, 5 | 0.7 / 1.2 | Leaps out of the picture, a warning follows Funky and locks, he lands on it. A bass wave rolls out to both sides |
| bass_line | 1, 4, 5 | 0.8 / 1.4 | Holds a fan to the floor: bars of the equalizer shoot up one after another away from him, tall, tall, LOW, tall ... Dodge through or take the low ones |
| freeze_frame | 1, 3, 4, 5 | 0.6 / 1.9 | Stands perfectly still. Nobody knows for how long. A gleam, a third of a second, and he has crossed the arena. Then a long pose |
| wub_display | 2 (loop), 5 (short) | 1.2 / 16 loop, 4 short | Signature. The tail opens; the whole floor plays: patterns with gaps, waves that travel, low rows to jump |
| mirror_match | 3 | 1.0 / 1.0 | Three of him around Funky; all strike, one after another. Only his cut counts as an opening: the others burst into glass |
| glass_rain | 3 | 0.8 / 1.6 | A high note. Four mirror panes break loose above Funky, one after another |
| resonance | 4, 5 | 0.8 / 1.6 | The speaker stacks answer him: big rings of bass on three spots, one after another. Leave the circle |
| the_drop | 5 | 1.3 / 2.8 | Rises, everything goes dark and silent. Then the WHOLE floor jumps three times in the beat: be in the air or on a platform. Longest opening |

## Remixes: a set built upside down
The other sets start quick and end long. This one is a dubstep track: the build-up is the longest move Funky owns, the drop is the shortest. Two moves fly, one is played from afar.

| Slot | Id | Clip | s | What it does |
|---|---|---|---|---|
| Opener | `dub_remix.bass_drop` | `remix_bass_drop` | 1.10 | THE BUILD-UP. A drum roll of eight fan-quick cuts, each sooner than the last (0.12, 0.28, 0.42, 0.54, 0.64, 0.73, 0.81, 0.88 s), sliding forward 2.5 units, getting wilder |
| Groove | `dub_remix.subwoofer_swing` | `remix_subwoofer_swing` | 0.66 | A huge uppercut that carries him 3 units up (cut at 0.14 s), a somersault, then a straight dive with the blade down (cut at 0.46 s, lands) |
| Chorus | `dub_remix.wub_wub_waltz` | `remix_wub_wub_waltz` | 0.95 | Hovers a unit above the floor and waltzes in the air, one-two-three; every turn sends a bass wave flying 8 units ahead (0.2, 0.44, 0.7 s). From afar only |
| Solo | `dub_remix.resonance_spin` | `remix_resonance_spin` | 0.85 | Takes off flat like a spinning record, flies 6 units straight through the boss, and boomerangs back. Cuts all the way (0.08, 0.22, 0.36 out, 0.52, 0.66 back) |
| Closer | `dub_remix.earthshaker` | `remix_earthshaker` | 0.36 | THE DROP. One frame of nothing, one stomp (0.08 s), and the floor jumps 4.5 units to both sides. The shortest move in the game, and the hardest hit of this set |
| Move Tech "Bass Drop" | `tech.bass_leap` | `bass_leap` | 0.75 | Leaps 5 units high (untouchable on the way up, 0 to 0.3 s), hangs (0.3 to 0.42), can be steered, dives (last frames hold until he lands). The landing sends out a shockwave |

The Move Tech and the Opener are both called Bass Drop in the design document. In code the tech is `bass_leap`.

Passive (chosen by the owner), **Showtime**: each Peacock move adds 1% damage for every second without being hit, up to 5 seconds. Five moves: 25%.
Outfit for beating him: **Main Stage** (`main_stage`, sprites `funky_stage`).

## Art deliverables

Characters (`Tools/CharacterForge`), output `Assets/Art/Characters/dub`, cell 256x192, footY 8, facing right. Standing about 92 px to the crest, tall, slim, chest out, weight on one leg.
Peacock head on a long proud neck, crest of five LED-tipped plumes, small mirrored visor pushed up on the beak ridge, high-collared festival kimono jacket open over the feathered chest, wide hakama with a dotted light hem, gold bangles,
two big fans whose ribs are mirrored feather blades. The tail is a closed train that sweeps behind him; opened it is a wheel of feather eyes taller than himself.
- Clips: idle (statue-like: only the crest and light dots move), walk (runway strut), turn (flourish), intro (back to us, looks into a hand mirror, turns, opens the tail), phase (tail explodes open, arms wide), recover (deep theatrical bow, holds the pose, breathing hard), stagger (fans slip, visor falls over one eye),
  defeat (feathers fall out one by one, he sits down and picks one up), display (loop: standing on the booth, tail fully open and pulsing, conducting with the fans), plus `telegraph_` and `attack_` for all ten. `attack_wub_display` is the display loop.
  `telegraph_freeze_frame` and the first 60% of `attack_freeze_frame` are a held statue pose (one leg up, fan over the face) with one gleam at 58%; the dash is 65% to 80%; then the end pose. `attack_fan_cut` cuts at 12% and 60%. `attack_peacock_drop`: gone upwards by 25%, falls from 58%, impact at 66%.
  `attack_mirror_match` one lunging cut at 25%. `attack_the_drop`: in the air to 30%, slams at 32%, then fans to the floor on the beat at 32%, 60%, 88%.
- `dub/fx`, pivot center, facing right: `dub_feather` 40x16, 4 loop (blade feather flying right); `dub_wave` 48x40, 4 loop (round bass wave rolling right along the floor); `dub_reflection` 192x128, 12 frames (0-3 mirror image in the wind-up of attack_mirror_match, see-through, cracked glass edge, loop; 4-11 the lunging cut, then it shatters; his feet at the bottom edge, body in the middle of the cell);
  `dub_pane` 96x48, 2 frames (falling mirror pane, glinting); `dub_ring` 192x192, 8 frames (0-3 thin dotted circle as warning, 4-7 blast of round bass ripples); `dub_bar_tall` 64x128, 8 frames (0-3 warning: only the lowest dots of the column flicker, faint outline to the top; 4-7 a full column of LED segments, Aqua to Gold);
  `dub_bar_low` 64x40, 8 frames (same idea, 1 unit high). Everything dangerous has a Pearl core and a Gold edge.
- Funky clips above for every outfit, same cell and foot line as his others. Outfit `funky_stage`: short festival kimono of midnight violet with a peacock-eye pattern on the back and one LED-dotted hem, small collar of teal feathers, bead bracelets, straw hat with a ring of light dots. Portraits like the others.

Environments (`Tools/EnvironmentForge`), floor top y 0, spawn names like the other bosses:
- `dub_lounge`: LED feathers on the walls, reflective pool, round sofas, DJ booth above, sweeping soft lamps. Gate prop id `arena`: a round door like a speaker cone that opens petal by petal. One bass pad to try out, prop id `pad_try`.
- `dub_pavilion` and `dub_blackout` (same picture, lamps out, only LED dots live): platforms `riser_left` x 3 width 4 y 2.5; `riser_right` x 21 width 4 y 2.5; `booth` x 10 width 8 y 4.9. Raised stage spawn on the booth. Behind: a sea of rolling sound waves instead of water.
- `dub_mirrors`: mirror hall, round and tall mirrors with soft reflections, a slow mirror ball. Platforms `mirror_left` x 2.5 width 5 y 2.7; `mirror_right` x 16.5 width 5 y 2.7. Bass pad prop `pad_middle` at x 12.
- `dub_festival` and `dub_headline`: platforms `stack_left` x 3 width 5 y 2.6; `stack_right` x 22 width 5 y 2.6; `truss` x 11 width 8 y 5.6. Bass pads `pad_left` at x 10 and `pad_right` at x 20. Giant feather-wheel LED wall, crowd with light sticks, balloons, laser fans high up. Headline: fireworks, confetti, everything on.
- Bass pads: 96x24 px prop, pivot bottom-center, 4 frames (0 rest, 1 pressed, 2 thrown up, 3 settling), flush in the floor, clearly a round speaker seen from the side, Aqua ring. Not looping, not autoplay.
- The fighting lane (y 0 to 4) stays darker and calmer than the actors. No fast full-screen flicker anywhere.

Effects (`Tools/VfxForge`, new file `Dub.cs`): round, petals, eyes, dots, ripples; Funky's versions add his magenta and gold.
`mark_bass_peacock` (as `mark_synth_hawk`, opens and closes like a fan), `hit_dub`, `slash_fan_1`, `slash_fan_2`, `slash_fan_3` (quick small fan cuts), `slash_sub_rise` (uppercut, 3 units tall), `slash_sub_dive` (dive, bottom center), `wub_wave` (a wave flying 8 units to the right over 0.3 s, drawn as one long strip, pivot left center), `resonance_disc` (spinning record of light around him, 3 units wide, loop 4), `earthshaker` (floor blast 9 units wide, bottom center, big from the first frame), `drop_hush` (a very short implosion of light, 2 units),
`stagger_break` (a boss loses his balance: a big, unmistakable burst of Gold and Pearl with cracked ring, 5 units), `stagger_stars` (loop 8: big cartoon stars and notes circling over a dazed boss, 3 units wide, 1 high; must read at a glance against every arena),
`leap_trail` (under him on the way up, bottom center), `leap_slam` (landing shockwave 5 units wide, bottom center), `glass_burst` (3 units), `plume_burst` (feathers, 3 units), `pad_bounce` (ring from the pad, 3 units, bottom center), `confetti_pop` (4 units), `showtime_tick` (one spotlight dot lights up over his head, one-shot, 32x32), `showtime_full` (soft spotlight with feather eyes around his feet, loop 8, 3 units, bottom center), `showtime_lost` (the light pops, one-shot), `echo_puff` (a small grunge puff, Bone and Rust, for Crowbain's passive).

Audio (`Tools/SoundForge`): loops `music.dub.lounge`, `.duel`, `.display`, `.mirrors`, `.festival`, `.headline`; `sfx.ambience.festival`; `sfx.dialogue.dub`; `sfx.dub.<attack>.telegraph` and `.impact` for all ten; `sfx.dub.act_change`, `.defeat`, `.bolt` (feather), `.wave`, `.echo` (reflection strikes and shatters), `.girder` (pane), `.bartall`, `.barlow`, `.ring`, `.gleam` (freeze_frame gives itself away: must be unmistakable), `.pad`, `.crash_1` to `_3`;
`sfx.remix.dub.<bass_drop|subwoofer_swing|wub_wub_waltz|resonance_spin|earthshaker|bass_leap>`, `sfx.remix.dub.bass_leap_land`; `sfx.player.showtime` (a step, soft), `sfx.player.showtime_full`, `sfx.player.showtime_lost`, `sfx.player.echo`; `sfx.boss.stagger_break` (a clear bell-like crack, heard over everything), `sfx.boss.stagger_ready` (short rising tick when the meter is nearly full).
Dubstep at 140 BPM in half time: long builds, wobbling bass, wide snares; duel holds back, `display` is hypnotic, `mirrors` glassy with a music box, `festival` full, `headline` the biggest drop.

## Stagger, made visible (all bosses, asked for by the owner)
A second, thinner bar under the boss's health shows stagger filling up; it glows when nearly full. When it breaks: burst, sound, the word STAGGERED over the boss, stars circling him, and the bar drains to show how long he stays open.
Later: Stagger becomes MC Bamboo's passive (decided by the owner, not built yet).
