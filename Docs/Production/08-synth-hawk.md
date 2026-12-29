# Synth Hawk: "Neon Skyrise"

Second boss, chosen by the lead at the owner's request (2026-12-28). Every number is provisional. "Phase" for players is `Act` in code.
Code id `hawk`, `BossIds.SynthHawk` ("Synth"), scene `Synth`.

## Why him, and what makes him different
Metal Goat is heavy, grounded, loud and hot. Synth Hawk is weightless, precise, cool-voiced and cold.
- **The goat owns the floor. The hawk owns the lines.** Almost every attack first draws a thin neon line, then he travels along it. Read the
  line, leave the line, punish the landing. Lines are straight and geometric: horizontal, vertical, 45 degrees.
- He spends time in the air but every attack ends with him landed or hovering within a single jump, so a player is never left waiting.
- Rhythm: quick pairs and triplets, then a pose. The pose is the opening (he "loves to pose").
- Look: 1980s techno future. Night blue, violet, hot pink, cyan. Rain, chrome, grids, scanlines, sunset gradients. No orange or fire at all.
- Voice: brooding, few words, speaks in reverb. "..." is a full sentence to him.

Palette (genre colors): Night 0A0B24, Indigo 1C1650, Violet 5B2BC4, Pink FF3DA5, Cyan 35E6FF, Ice D6FBFF, Chrome 8FA3C8, Sunset FF8A5C (sparingly, sky only).
Danger red FF3B30 stays the warning color for the floor bands drawn by the game. Funky's magenta F0227A must still read as his: the hawk leads with CYAN,
pink is his accent.

## Five acts

| Act | Name | Place (layout id) | Ends when |
|---|---|---|---|
| 1 | Opening duel | Neon Skyrise, a rainy rooftop (`hawk_roof`) | health threshold |
| 2 | Neon Grid: he hovers out of reach and draws laser patterns over the roof | same roof | the pattern set ends (about 16 s) |
| 3 | Express Elevator: the roof gives way, a glass lift rockets up the tower with both of them on it. He strafes past in marked lanes and can be hit when he lands | glass lift (`hawk_lift`), city streaming downwards | health threshold |
| 4 | The Spire Show: a floating stage above the clouds, giant hologram of him, a crowd of drones | `hawk_spire` | health threshold |
| 5 | Final Transmission, the longest: the storm hits the same stage, everything comes back | `hawk_overload`, identical platforms | health 0 |

Leisure area: Skyline Solo (`hawk_lounge`), a neon penthouse. The gate on the right is a chrome elevator-style door with a neon hawk that splits open.
He cannot be hurt in act 2. Unlike the goat's chase he CAN be hurt in act 3.

## Attacks (snake_case ids, clips `telegraph_<id>` and `attack_<id>`)

| Id | Acts | Telegraph / active (s) | What happens |
|---|---|---|---|
| laser_draw | 1, 3, 4, 5 | 0.7 / 0.35 | Sheathed crouch, a cyan line at chest height, then he is on the far side of it. Ducking is not possible: jump or dodge through |
| neon_cross | 1, 4, 5 | 0.65 / 0.5 | Two crossing talon slashes in front, then an X of light flies on at low height |
| afterimage_array | 1, 4, 5 | 0.9 / 1.6 | Three afterimages light up one after another; he dashes through them in that same order |
| prism_spiral | 4, 5 | 0.7 / 1.2 | Spinning rise with wings open, prism feathers fan outward |
| neon_divebomb | 1, 3, 4, 5 | 0.6 / 1.5 | Signature. Shoots off the top, a vertical line locks on to Funky, he plummets and explodes; light ripples run along the floor both ways |
| neon_grid | 2 | 1.0 / 16, looping | Hovers playing the keytar. Alternating patterns of vertical and horizontal laser lines with clear gaps, plus feather fans |
| skyline_strafe | 3, 5 | 0.6 / 2.4 | Flies off one side, then passes across the screen at low, high, low height; each lane is marked before he uses it |
| arpeggio | 3, 4, 5 | 0.6 / 1.2 | Keytar run: a rising staircase of note bolts, then a falling one. A rhythm to walk through |
| thunder_chord | 5 | 0.9 / 1.4 | Lightning columns, two sets; the second is marked only when the first strikes |
| final_transmission | 5 | 1.3 / 1.8 | Hovers low at one edge and fires a huge beam across the floor lane. Platforms are safe |

## Remixes (Funky learns them; the genre in his body, not the hawk's copy)
Drama in the movement comes first: most of these travel. All are balanced later.

| Slot | Id | Clip | What it does |
|---|---|---|---|
| Opener | `hawk_remix.laser_draw` | `remix_laser_draw` | Blinks 3 units forward along a neon line and is already sheathing: the cut lands behind him |
| Groove | `hawk_remix.neon_cross` | `remix_neon_cross` | Moonwalk step in, two crossing cuts that leave a glowing X; the X pops a moment later |
| Chorus | `hawk_remix.afterimage_array` | `remix_afterimage_array` | Robot dance: three afterimages of Funky slash one after another, stepping forward |
| Solo | `hawk_remix.prism_spiral` | `remix_prism_spiral` | Corkscrews upward with the blade out, prism light all around, then floats for a moment |
| Closer | `hawk_remix.final_transmission` | `remix_final_transmission` | Leaps back, plays the sword like a keytar, one long beam forward |
| Move Tech | `tech.phase_shift` | `phase_shift` | Precision teleport 4 units in the held direction (also up and diagonal), passes enemies and projectiles, short cooldown, no attack |

Build bonus (proposal, one rule per boss): each hawk move recharges the Move Tech 8% faster.
Outfit for beating him: **Neon Rider**. For the goat: **Tour Shirt**.

## Art deliverables

Characters (`Tools/CharacterForge`):
- `Assets/Art/Characters/hawk`, cell 192x160, footY 8, facing right. Standing height about 92 px without wings spread. Clips: idle (weightless bob, feathers lit in a
  slow sequence), walk (glides, feet barely touch), turn, intro, phase, recover (the pose), stagger, defeat, hover (loop), plus `telegraph_` and `attack_` for all ten attacks.
  Attack clips are stretched over the active time. `attack_neon_grid` loops. `attack_neon_divebomb`: he is off screen from 25% to 70% of the clip, plummeting to 80%, impact pose after.
  He wields a keytar-sword hybrid with a cyan laser edge; talons glow. Pompadour-like crest feathers, mirrored visor, long coat tails like wings folded, chrome shoulder plates.
- `hawk/fx`, pivot center, facing right: `hawk_bolt` 24x24, 4 frames loop (note-shaped light bolt); `hawk_cross` 48x48, 4 loop (flying X); `hawk_feather` 24x16, 4 loop;
  `hawk_ripple` 32x24, 4 loop (light ripple on the floor); `hawk_vline` 32x360, 8 frames (0-3 thin dashed warning line, 4-7 full laser column, loop);
  `hawk_hline` 960x32, 8 frames (same, horizontal); `hawk_thunder` 48x360, 8 frames (0-3 warning: flat floor ring and dashed edges, nothing pointed; 4-7 lightning);
  `hawk_beam` 960x72, 8 frames (0-3 warning edges only, 4-7 huge beam); `hawk_ghost` is not needed, the game tints his own frames.
- Funky clips listed above for every outfit, same cell as his others. `phase_shift`: 6 frames, folds into a vertical line of light and out again.
- Outfits: `funky_tour` (Tour Shirt: sleeveless black band shirt with horned skull, studded cuffs, torn denim hakama, straw hat with small horns)
  and `funky_neon` (Neon Rider: chrome-blue racing jacket with cyan piping, dark hakama with grid pattern, visor-like shades, hat band glowing cyan). Portraits for both, as the existing outfits.

Environments (`Tools/EnvironmentForge`): layouts `hawk_lounge`, `hawk_roof` (width 28), `hawk_lift` (width 20), `hawk_spire` and `hawk_overload` (width 30, identical platforms).
- Floor top y 0 everywhere. Same spawn names as the metal places. Gate prop id `arena` in the lounge, like `metal_lounge`.
- roof platforms: `billboard_left` x 3 width 5 y 2.6; `billboard_right` x 20 width 5 y 2.6; `glass_top` x 11 width 6 y 5. Rain, tower lights, animated billboards.
- lift: a round glass deck filling x 0..20, one platform `drone` x 8 width 4 y 2.8. Background layers of the streaming city must tile vertically without a seam and carry
  a new optional layer field `"scrollY": <units per second downward>`; the game moves them. Nearer layers faster (about 4, 10, 22). Glass rails at both ends.
- spire/overload platforms: `ring_left` x 3 width 5 y 2.5; `ring_right` x 22 width 5 y 2.5; `ring_top` x 12.5 width 5 y 5. Spire: above moonlit clouds, giant hologram hawk, hovering drones as the
  crowd with lights, equalizer bars. Overload: the same place in a lightning storm, hologram glitching, screens torn, much more light but a readable lane.
- The fighting lane (y 0 to 4) stays darker and calmer than the actors in all of them.

Effects (`Tools/VfxForge`, new file `Neon.cs`), cyan and pink with white cores, hard geometric edges, scanlines:
`mark_synth_hawk` (large emblem, same cell, frames and timing as `mark_metal_goat`, matches icon of the hawk in UiForge), `hit_neon`, `slash_laser_draw` (long thin line), `slash_neon_cross_1`, `slash_neon_cross_2`,
`cross_pop`, `slash_afterimage_1.._3` as `slash_afterimage`, `prism_spiral`, `transmission_beam`, `phase_out`, `phase_in`, `neon_blast` (divebomb impact), `beam_muzzle`, `critical_wave`.
- `critical_wave` replaces the word "Critical!": see below.

Audio (`Tools/SoundForge`): loops `music.synth.lounge`, `.duel`, `.grid`, `.lift`, `.spire`, `.overload`; `sfx.ambience.rain`; `sfx.hawk.<attack>.telegraph` and `.impact` for all ten;
`sfx.hawk.bolt`, `.beam`, `.thunder`, `.ripple`, `.strafe`, `.crash_1.._3` (glass and steel); `sfx.remix.hawk.<laser_draw|neon_cross|afterimage_array|prism_spiral|final_transmission|phase_shift>`;
`sfx.player.critical` (bright rising two-note chime over a low thump); `sfx.player.relic` (relic unlocked).
Synthwave: gated drums, arpeggiated bass, long pads, A minor, about 100 BPM for the duel, 118 for the finale.

## Critical hits without the word
A shockwave ring in white and gold bursts from the hit, the picture's colors briefly drain at the edge of the ring, and about 24 confetti-like particles in Funky's colors dance outward in arcs for one second.
