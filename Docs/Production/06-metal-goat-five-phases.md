# Metal Goat: five phases

Source: playtest feedback of 2026-12-28. Every number is provisional. "Phase" for players is `Act` in code.

| Act | Name | Place | Ends when |
|---|---|---|---|
| 1 | Opening duel (existing) | Hell Stage (`metal_arena`) | health threshold |
| 2 | Infernal Solo (existing) | Hell Stage | solo ends |
| 3 | The Stampede: a chase | Backstage hallway (`metal_chase`) | Funky reaches the end |
| 4 | The Big Show | Giant concert (`metal_concert`) | health threshold |
| 5 | Encore in Flames, the longest | The same concert, burning (`metal_inferno`) | health reaches 0 |

He cannot be hurt in acts 2 and 3. The feedback gives two directions for the chase ("run to the right" and "from right and
running to the left"). Built: the goat comes from the right and Funky runs LEFT. One constant mirrors it.

## Attacks (snake_case ids)

| Id | Acts | Telegraph / active (s) | What happens |
|---|---|---|---|
| horn_rush, iron_cleave | 1, 4, 5 | existing | |
| forge_hammer | 1, 5 | existing | |
| steel_tempest | 4, 5 | existing | |
| apocalypse | 5 | existing | |
| infernal_solo | 2 | existing | |
| stampede | 3 | 1.2 / whole chase, looping | Unstoppable gallop that smashes scenery |
| spike_riff | 4, 5 | 0.8 / 0.9 | Shreds a riff; iron spikes burst from the floor in a row towards Funky |
| power_chord | 4, 5 | 0.8 / 1.2 | One huge chord; sound waves roll out both ways, low then high |
| stage_dive | 4, 5 | 0.7 / 2.2 | Leaps off the top of the screen, the crowd throws him back, slam at 1.6 s |
| skull_riff | 5 | 0.7 / 1.0 | A quick burst of the act 2 skulls |
| hellgate | 5 | 1.0 / 1.2 | Slams the axe down; pillars of fire erupt in lanes |
| brimstone | 5 | 1.0 / 1.4 | Roars at the sky; burning rocks fall and leave fire on the floor |

## Art deliverables

Characters (`Tools/CharacterForge`, `Assets/Art/Characters`, `Assets/Art/Portraits`):
- Funky: most purples become maroon (fur shadows, face shadows, hakama shadows, scabbard). Sunglasses sit over his eyes in every
  clip and portrait; no eyes showing. New clip `air_jump`: 6 frames, not looping, about 0.35 s, a flip off thin air.
- Goat, 160x160, facing right: `telegraph_X` and `attack_X` for stampede (attack loops), spike_riff, power_chord, stage_dive,
  skull_riff, hellgate, brimstone. Attack clips are stretched over the active time, so stage_dive needs its slam at 73% of the clip.
- Hazard strips in `goat/fx`, pivot center, facing right, art fills the cell:
  `goat_spike` 32x56, 4 frames (0 = tip peeking out as a warning, 1 to 3 = fully out, loop);
  `goat_pillar` 48x256, 5 frames (0 = glowing vent warning at the bottom, 1 to 4 = roaring loop);
  `goat_wave` 32x48, 4 frames loop (sound wave travelling right); `goat_meteor` 32x40, 4 frames loop (falling straight down);
  `goat_flame` 40x32, 4 frames loop (fire patch on the floor, base at the cell bottom).

Environments (`Tools/EnvironmentForge`, `Assets/Art/Environments`):
- `metal_chase`, 200 units wide: backstage hallway of the volcano venue, ground at y 0, no platforms and no obstacles in the
  layout (code places those). It must read well while scrolling fast in either direction. Loose sprites in the same folder, saved but
  not in the layout, base at the bottom edge unless noted:
  `ob_amp` 48x40; `ob_stack` 64x72; `ob_spikes` 64x20; `ob_firegate` 6 frames of 40x320 (roaring fire curtain, loop);
  `ob_firegate_off` 40x320 (vent only); `ob_light` 48x40 (falling stage light, pivot center);
  `pillar` 64x320 and `pillar_broken` 64x320 (same footprint, snapped, burning edges); `rubble` 64x32;
  `debris` 6 frames of 16x16 (6 different chunks); slices `catwalk_left/_mid/_right` like the arena's speaker platform.
- `metal_concert` and `metal_inferno`, both 30 units wide with IDENTICAL platforms: floor 0..30 at y 0; `riser_left` x 3 width 5
  y 2.5; `riser_right` x 22 width 5 y 2.5; `riser_top` x 12.5 width 5 y 5. Spawns: player (6,0), boss (22,0), bossStage (15,0).
  Concert: a giant metal show, a huge animated crowd cheering behind the stage, screens, spotlights, banners. Inferno: the same
  venue collapsing in flames, and the crowd cheers even harder. The fighting lane stays readable in both.
- Shrine: a jukebox-like "Boss Select" shrine to beaten rivals at x 19, floor, interact id `rematch`, spawn key `rematch` (19, 0).

Audio (`Tools/SoundForge`, `Assets/Audio`, `AudioContentBuilder.Tune`):
- Loops: `music.metal.chase`, `music.metal.concert`, `music.metal.inferno`, `sfx.ambience.crowd`.
- `sfx.goat.<attack>.telegraph` and `.impact` for the seven new attacks; `sfx.goat.spike`, `.wave`, `.meteor`, `.pillar`;
  `sfx.goat.crash_1.._3` (scenery being smashed); `sfx.crowd.cheer_1.._2` (one-shot roar); `sfx.player.air_jump`.

## Remix names on the loadout

From the design document's Metal Goat slot order: Opener Horn Rush, Groove Iron Cleave, Chorus Forge Hammer, Solo Steel Tempest,
Closer Apocalypse, Move Tech Iron Guard. Shown as Funky's remix of each, still locked: how they behave is not designed yet.
