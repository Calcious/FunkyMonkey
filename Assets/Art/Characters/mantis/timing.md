# Mainstream Mantis: timing of the clips

Written by `dotnet run mantis` in Tools/CharacterForge, do not edit. Cell 400x176 px, 32 px = 1 unit, facing right, pivot in the middle of the width on the foot line. At most 20 frames per clip (a strip may be 8192 px wide).

Names: a clip that exists in several forms has the prefix of its form (`vest_` act 5, `true_` act 7, none = jacket), one that exists in one form only has no prefix (`attack_stolen_rake`, `attack_swarm`).

Every telegraph: folded up after 0.15 s, then completely still, the glint begins 0.25 s before the end and is brightest at 0.2 s; the last frame can be held. Percent = moment / length of the clip.

## Act 1, 2, 4: in the jacket

| Clip | Frames | fps | Seconds | Loop | Moments: frame (percent, seconds) | Picture reaches in front, units | What |
|---|---|---|---|---|---|---|---|
| idle | 20 | 9 | 2.22 | yes | 5 (25 %, 0.56) | 1.16 | a glint runs over the glasses; he tugs at his cuff around frame 13 |
| walk | 16 | 12 | 1.33 | yes | 0 (0 %, 0.00) / 8 (50 %, 0.67) | 1.06 / 1.06 | a foot comes down; one loop covers 67 px (2.1 units), so 1.6 units per second without sliding |
| turn | 8 | 20 | 0.40 |  | 3 (38 %, 0.15) | 1.19 | from left to right; mirror the sprite from this frame on if you flip in code. The head turns first |
| recover | 16 | 10 | 1.60 | yes | 0 (0 %, 0.00) | 2.13 | OPEN. Bows to the applause, loops as long as the opening lasts |
| stagger | 18 | 14 | 1.29 |  | 0 (0 %, 0.00) / 4 (22 %, 0.29) | 1.38 / 1.88 | OPEN. Hit / legs tangle; the last frame can be held |
| intro | 20 | 7 | 2.86 |  | 3 (15 %, 0.43) / 9 (45 %, 1.29) / 11 (55 %, 1.57) / 14 (70 %, 2.00) | 1.16 / 1.16 / 0.66 / 1.97 | looks at the watch / turns round / glasses glint / claws fall open with a snap |
| phase | 20 | 16 | 1.25 |  | 6 (30 %, 0.38) / 8 (40 %, 0.50) / 10 (50 %, 0.63) / 15 (75 %, 0.94) | 1.00 / 1.22 / 1.09 / 0.66 | three strokes over the sleeve / glint |
| defeat | 20 | 8 | 2.50 |  | 0 (0 %, 0.00) / 9 (45 %, 1.13) / 15 (75 %, 1.88) | 1.19 / 1.13 / 2.50 | last blow / on his knee / down; hold the last frame |
| tumble | 12 | 16 | 0.75 | yes | 0 (0 %, 0.00) | 2.66 | falling between two acts, one turn per loop, pivot under him |
| rise | 8 | 20 | 0.40 |  | 3 (38 %, 0.15) / 5 (63 %, 0.25) | 0.88 / 1.09 | leaves the floor / out of the picture, the cell is empty from here |
| telegraph_sign_here | 11 | 20 | 0.55 |  | 6 (55 %, 0.30) / 7 (64 %, 0.35) | 0.81 / 0.81 | glint begins / brightest; hold the last frame |
| attack_sign_here | 10 | 25 | 0.40 |  | 2 (20 %, 0.08) | 5.94 | HIT, straight ahead, from the shoulder at 2.0 units height down to the tip at 1.1, the tip is 6 units from his middle until frame 5. Safe behind him |
| telegraph_fine_print | 12 | 20 | 0.60 |  | 7 (58 %, 0.35) / 8 (67 %, 0.40) | 0.97 / 0.97 | glint begins / brightest; hold the last frame |
| attack_fine_print | 18 | 14 | 1.29 |  | 1 (6 %, 0.07) / 4 (22 %, 0.29) / 7 (39 %, 0.50) / 11 (61 %, 0.79) | 2.66 / 2.47 / 1.88 / 1.09 | draws line 1 / line 2 / line 3 (the lines are mantis_line, no damage) / HIT: he folds the claws and all lines close |
| telegraph_leaf_sway | 10 | 20 | 0.50 |  | 5 (50 %, 0.25) / 6 (60 %, 0.30) | 1.28 / 1.28 | glint begins / brightest; hold the last frame |
| attack_leaf_sway | 16 | 10 | 1.60 |  | 12 (75 %, 1.20) | 0.91 | to here he sways (a hit starts leaf_strike) / from here he straightens the tie: OPEN |
| leaf_strike | 10 | 20 | 0.50 |  | 0 (0 %, 0.00) / 4 (40 %, 0.20) | 1.50 / 3.06 | appears behind Funky in a burst of leaves / HIT, 3 units in front of him. Glint 0.1 s after he appears |
| telegraph_pounce | 12 | 20 | 0.60 |  | 7 (58 %, 0.35) / 8 (67 %, 0.40) | 1.41 / 1.41 | glint begins / brightest; hold the last frame |
| attack_pounce | 20 | 18 | 1.11 |  | 3 (15 %, 0.17) / 10 (50 %, 0.56) / 11 (55 %, 0.61) / 16 (80 %, 0.89) | 0.22 / 2.31 / 2.84 / 2.81 | gone, the cell is empty / back in the picture / HIT, lands with both claws, 2.8 units in front / HIT to both sides, 2.6 units each. The spot has to be locked before frame 10 |
| telegraph_exclusive_deal | 16 | 20 | 0.80 |  | 11 (69 %, 0.55) / 12 (75 %, 0.60) | 1.13 / 1.13 | glint begins / brightest; hold the last frame |
| attack_exclusive_deal | 20 | 9 | 2.22 |  | 2 (10 %, 0.22) / 9 (45 %, 1.00) / 16 (80 %, 1.78) | 1.47 / 3.44 / 3.44 | contracts fly / HIT on the floor, 1.0 to 3.4 units in front / HIT, the same again. A glint two frames before each |

## Covers, shared by all eight

| Clip | Frames | fps | Seconds | Loop | Moments: frame (percent, seconds) | Picture reaches in front, units | What |
|---|---|---|---|---|---|---|---|
| telegraph_cover | 12 | 20 | 0.60 |  | 4 (33 %, 0.20) | 1.38 | the snap: start the record (mantis_record_*, clip flip) here, 1.4 units in front of him and 3.5 up |
| attack_cover | 16 | 12 | 1.33 | yes | 0 (0 %, 0.00) / 4 (25 %, 0.33) / 8 (50 %, 0.67) / 12 (75 %, 1.00) | 1.16 / 0.91 / 1.38 / 1.03 | one beat each, 0.33 s apart. Loop it as long as the cover lasts (speed it so that a beat is a beat of the cover) |
| hook | 18 | 20 | 0.90 |  | 5 (28 %, 0.25) / 12 (67 %, 0.60) | 1.19 / 3.16 | glint, 0.33 s before the blow / HIT, 0.6 s after the start: from the floor to above his head, 3.2 units in front. Start it on the last beat of the cover |

## Act 5: without the jacket

| Clip | Frames | fps | Seconds | Loop | Moments: frame (percent, seconds) | Picture reaches in front, units | What |
|---|---|---|---|---|---|---|---|
| vest_idle | 20 | 9 | 2.22 | yes | 5 (25 %, 0.56) | 1.16 | a glint runs over the glasses; he tugs at his cuff around frame 13 |
| vest_walk | 16 | 12 | 1.33 | yes | 0 (0 %, 0.00) / 8 (50 %, 0.67) | 1.06 / 1.06 | a foot comes down; one loop covers 67 px (2.1 units), so 1.6 units per second without sliding |
| vest_turn | 8 | 20 | 0.40 |  | 3 (38 %, 0.15) | 1.19 | from left to right; mirror the sprite from this frame on if you flip in code. The head turns first |
| vest_recover | 16 | 10 | 1.60 | yes | 0 (0 %, 0.00) | 2.13 | OPEN. Bows to the applause, loops as long as the opening lasts |
| vest_stagger | 18 | 14 | 1.29 |  | 0 (0 %, 0.00) / 4 (22 %, 0.29) | 1.38 / 1.88 | OPEN. Hit / legs tangle; the last frame can be held |
| vest_phase | 14 | 14 | 1.00 |  | 4 (29 %, 0.29) / 9 (64 %, 0.64) | 0.78 / 0.94 | slips out of the jacket / it lies on the floor behind him |
| vest_telegraph_leaf_sway | 10 | 20 | 0.50 |  | 5 (50 %, 0.25) / 6 (60 %, 0.30) | 1.28 / 1.28 | glint begins / brightest; hold the last frame |
| vest_attack_leaf_sway | 16 | 10 | 1.60 |  | 12 (75 %, 1.20) | 0.91 | to here he sways (a hit starts leaf_strike) / from here he straightens the tie: OPEN |
| vest_leaf_strike | 10 | 20 | 0.50 |  | 0 (0 %, 0.00) / 4 (40 %, 0.20) | 1.50 / 3.06 | appears behind Funky in a burst of leaves / HIT, 3 units in front of him. Glint 0.1 s after he appears |
| telegraph_stolen_quick_draw | 8 | 20 | 0.40 |  | 3 (38 %, 0.15) / 4 (50 %, 0.20) | 1.25 / 1.25 | glint begins / brightest; hold the last frame |
| attack_stolen_quick_draw | 9 | 28 | 0.32 |  | 2 (22 %, 0.07) / 3 (33 %, 0.11) | 1.84 / 1.84 | HIT, both frames, 1.85 units in front, hip height |
| telegraph_stolen_rake | 8 | 20 | 0.40 |  | 3 (38 %, 0.15) / 4 (50 %, 0.20) | 0.88 / 0.88 | glint begins / brightest; hold the last frame |
| attack_stolen_rake | 10 | 21 | 0.48 |  | 2 (20 %, 0.10) / 5 (50 %, 0.24) | 1.97 / 2.00 | HIT from above / HIT from below, 2.0 units in front |
| telegraph_stolen_banana_boogie | 8 | 20 | 0.40 |  | 3 (38 %, 0.15) / 4 (50 %, 0.20) | 1.34 / 1.34 | glint begins / brightest; hold the last frame |
| attack_stolen_banana_boogie | 12 | 20 | 0.60 |  | 4 (33 %, 0.20) / 6 (50 %, 0.30) | 1.50 / 2.09 | HIT from the first to the second, from above his head to the floor, 1.8 units in front |
| telegraph_stolen_cyclone | 8 | 20 | 0.40 |  | 3 (38 %, 0.15) / 4 (50 %, 0.20) | 1.56 / 1.56 | glint begins / brightest; hold the last frame |
| attack_stolen_cyclone | 18 | 25 | 0.72 |  | 3 (17 %, 0.12) / 6 (33 %, 0.24) / 10 (56 %, 0.40) | 1.78 / 1.78 / 1.78 | HIT to both sides each time, 1.7 units, hip height |
| telegraph_stolen_execution | 10 | 20 | 0.50 |  | 5 (50 %, 0.25) / 6 (60 %, 0.30) | 1.28 / 1.28 | glint begins / brightest; hold the last frame |
| attack_stolen_execution | 16 | 17 | 0.94 |  | 5 (31 %, 0.29) / 7 (44 %, 0.41) | 1.28 / 3.06 | small glint / HIT, one line from 0.9 units behind to 3.0 units in front of him, at 1.2 units height |

## Act 6: on top of the chart

| Clip | Frames | fps | Seconds | Loop | Moments: frame (percent, seconds) | Picture reaches in front, units | What |
|---|---|---|---|---|---|---|---|
| throne | 20 | 10 | 2.00 | yes | 12 (60 %, 1.20) | 1.41 | a glint on the gold watch. The stack of gold records he sits on is in the clip and stands on the foot line; his hurt box is about 1.6 wide and 3.6 high, middle 0.3 behind the pivot |
| throne_hit | 14 | 20 | 0.70 |  | 0 (0 %, 0.00) / 9 (64 %, 0.45) | 1.38 / 1.38 | Funky's hit / in balance again; then back to throne |
| throne_fall | 14 | 16 | 0.88 |  | 0 (0 %, 0.00) / 6 (43 %, 0.38) | 1.38 / 1.38 | third hit / off the stack and in the air; goes over into tumble |

## Act 7: the true form

| Clip | Frames | fps | Seconds | Loop | Moments: frame (percent, seconds) | Picture reaches in front, units | What |
|---|---|---|---|---|---|---|---|
| true_phase | 20 | 12 | 1.67 |  | 4 (20 %, 0.33) / 6 (30 %, 0.50) / 9 (45 %, 0.75) | 1.66 / 1.75 / 1.63 | a seam gives / another / the suit bursts, four wings |
| true_idle | 16 | 12 | 1.33 | yes | 9 (56 %, 0.75) | 2.03 | twitch |
| true_walk | 12 | 14 | 0.86 | yes | 0 (0 %, 0.00) / 6 (50 %, 0.43) | 2.63 / 2.63 | a foot comes down; one loop covers 98 px (3.1 units), so 3.6 units per second |
| true_turn | 8 | 20 | 0.40 |  | 3 (38 %, 0.15) | 2.13 | from left to right; mirror the sprite from this frame on if you flip in code. The head turns first |
| true_recover | 12 | 12 | 1.00 | yes | 0 (0 %, 0.00) | 1.66 | OPEN. Out of breath, hands on his knees |
| true_stagger | 18 | 14 | 1.29 |  | 0 (0 %, 0.00) / 4 (22 %, 0.29) | 0.88 / 2.03 | OPEN. Hit / legs tangle; the last frame can be held |
| true_defeat | 20 | 8 | 2.50 |  | 0 (0 %, 0.00) / 5 (25 %, 0.63) / 13 (65 %, 1.63) | 0.84 / 1.75 / 2.66 | last blow / the stolen record comes off / it breaks: Funky's song starts here. Hold the last frame |
| true_telegraph_sign_here | 11 | 20 | 0.55 |  | 6 (55 %, 0.30) / 7 (64 %, 0.35) | 1.34 / 1.34 | glint begins / brightest; hold the last frame |
| true_attack_sign_here | 10 | 25 | 0.40 |  | 2 (20 %, 0.08) | 5.94 | HIT, straight ahead, from the shoulder at 2.0 units height down to the tip at 1.1, the tip is 6 units from his middle until frame 5. Safe behind him |
| true_telegraph_fine_print | 12 | 20 | 0.60 |  | 7 (58 %, 0.35) / 8 (67 %, 0.40) | 1.75 / 1.75 | glint begins / brightest; hold the last frame |
| true_attack_fine_print | 18 | 14 | 1.29 |  | 1 (6 %, 0.07) / 4 (22 %, 0.29) / 7 (39 %, 0.50) / 11 (61 %, 0.79) | 2.66 / 2.47 / 1.88 / 1.84 | draws line 1 / line 2 / line 3 (the lines are mantis_line, no damage) / HIT: he folds the claws and all lines close |
| true_telegraph_leaf_sway | 10 | 20 | 0.50 |  | 5 (50 %, 0.25) / 6 (60 %, 0.30) | 2.19 / 2.19 | glint begins / brightest; hold the last frame |
| true_attack_leaf_sway | 16 | 10 | 1.60 |  | 12 (75 %, 1.20) | 1.97 | to here he sways (a hit starts leaf_strike) / from here he straightens the tie: OPEN |
| true_leaf_strike | 10 | 20 | 0.50 |  | 0 (0 %, 0.00) / 4 (40 %, 0.20) | 1.63 / 3.06 | appears behind Funky in a burst of leaves / HIT, 3 units in front of him. Glint 0.1 s after he appears |
| true_telegraph_pounce | 12 | 20 | 0.60 |  | 7 (58 %, 0.35) / 8 (67 %, 0.40) | 2.47 / 2.47 | glint begins / brightest; hold the last frame |
| true_attack_pounce | 20 | 18 | 1.11 |  | 3 (15 %, 0.17) / 10 (50 %, 0.56) / 11 (55 %, 0.61) / 16 (80 %, 0.89) | 0.22 / 2.38 / 2.84 / 2.81 | gone, the cell is empty / back in the picture / HIT, lands with both claws, 2.8 units in front / HIT to both sides, 2.6 units each. The spot has to be locked before frame 10 |
| true_telegraph_exclusive_deal | 16 | 20 | 0.80 |  | 11 (69 %, 0.55) / 12 (75 %, 0.60) | 1.63 / 1.63 | glint begins / brightest; hold the last frame |
| true_attack_exclusive_deal | 20 | 9 | 2.22 |  | 2 (10 %, 0.22) / 9 (45 %, 1.00) / 16 (80 %, 1.78) | 2.03 / 3.44 / 3.44 | contracts fly / HIT on the floor, 1.0 to 3.4 units in front / HIT, the same again. A glint two frames before each |
| true_telegraph_cover | 12 | 20 | 0.60 |  | 4 (33 %, 0.20) | 1.66 | the snap: start the record (mantis_record_*, clip flip) here, 1.4 units in front of him and 3.5 up |
| true_attack_cover | 16 | 12 | 1.33 | yes | 0 (0 %, 0.00) / 4 (25 %, 0.33) / 8 (50 %, 0.67) / 12 (75 %, 1.00) | 2.06 / 1.97 / 2.34 / 1.91 | one beat each, 0.33 s apart. Loop it as long as the cover lasts (speed it so that a beat is a beat of the cover) |
| true_hook | 18 | 20 | 0.90 |  | 5 (28 %, 0.25) / 12 (67 %, 0.60) | 1.91 / 3.16 | glint, 0.33 s before the blow / HIT, 0.6 s after the start: from the floor to above his head, 3.2 units in front. Start it on the last beat of the cover |
| telegraph_swarm | 18 | 20 | 0.90 |  | 13 (72 %, 0.65) / 14 (78 %, 0.70) | 3.03 / 2.91 | glint begins / brightest; hold the last frame |
| attack_swarm | 12 | 20 | 0.60 | yes | 0 (0 %, 0.00) | 2.53 | HIT the whole time, from 2.8 units behind the pivot to 2.5 in front, 1.5 to 3.8 units above it (wings are only picture). ONE crossing of 0.6 s that loops, four of them are the attack. The game moves him |
| telegraph_final_cut | 20 | 15 | 1.33 |  | 7 (35 %, 0.47) / 11 (55 %, 0.73) / 15 (75 %, 1.00) | 2.31 / 2.31 / 1.47 | glint on one claw / on the other / on the eyes; light the three places on these frames |
| attack_final_cut | 10 | 20 | 0.50 |  | 3 (30 %, 0.15) | 4.72 | HIT, 4.7 units in front, from above to the floor. Play it once at each of the three places, in the order of the glints |
| final_cut_leap | 8 | 20 | 0.40 |  | 3 (38 %, 0.15) / 5 (63 %, 0.25) | 1.66 / 1.19 | leaves the floor / the cell is empty from here |
| final_cut_close | 20 | 20 | 1.00 |  | 1 (5 %, 0.05) / 6 (30 %, 0.30) / 9 (45 %, 0.45) | 2.13 / 4.00 / 5.50 | lands, no hit / glint on both claws / HIT over the whole middle, 5.5 units to each side. After frame 13 he is OPEN, go on with true_recover |

## Effects (folder fx)

| Strip | Cell, pivot | Clips | Use |
|---|---|---|---|
| mantis_record_<boss> (metal_goat, synth_hawk, kurt_crowbain, bass_peacock, mc_bamboo, punk_rat, emo_owl, electro_pop_flamingo, funky) | 96x96, middle | flip 10 at 20 fps once, loop 12 at 12 fps, away 6 at 20 fps once | the record that flips up before a cover, the mark is readable from frame 6 of flip (30 %) |
| mantis_line, mantis_line_steep | 352x176, 176x208, middle | warn 6 at 12 fps loop, close 6 at 20 fps once | one thin diagonal from bottom left to top right (mirror it for the other way); close hits on frame 1 (17 %) |
| mantis_arc | 160x144, middle | loop 6 at 20 fps, play once | a claw cut without him, opening to the right; hits on frames 0 to 2 |
| mantis_contract | 32x40, foot line | fall 8 at 12 fps loop, stuck 4 at 6 fps loop, torn 6 at 14 fps once | flutters down / lies on the floor and holds whoever stands on it / cut by Funky |
| mantis_glint | 64x64, middle | loop 6 at 24 fps, play once | the signal in the places of final_cut; brightest on frame 1 |
| mantis_leaf | 16x16, middle | loop 6 at 12 fps | a single leaf, for leaf_sway |
