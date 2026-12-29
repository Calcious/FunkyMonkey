# Kurt Crowbain: "Rust Haven"

Third boss, chosen by the owner. Every number is provisional. "Phase" for players is `Act` in code.
Code id `crow`, `BossIds.KurtCrowbain` ("Grunge"), scene `Grunge`. He is a VULTURE (the name is the joke), the Feathered Philosopher.
He is an original character: no likeness, lyrics, logos or life events of any real musician, and no self-harm themes. His sadness is dry, poetic and a bit funny.

## Why him, and what makes him different
- **The goat owns the floor. The hawk owns the lines. Kurt owns the echo.** "We're all just echoes." When he strikes, a grey echo of him stays behind
  on the spot and repeats the same strike about a second later. Read the strike, leave, and do not walk back into it.
- **Quiet verse, loud chorus.** He drags himself around as if he could not care less, blade scraping the floor, long quiet tells. Then it all comes out at once.
  Quiet = slouched, slow, muted. Loud = wings thrown open, whole body in it, screen shaking. Afterwards he is empty: that is the opening.
- He takes blows on purpose (`feedback`) and gives them back. The only boss so far who punishes hitting without thinking.
- Look: 1990s, wet concrete, mold green light, denim, torn flannel, rust. Dull and worn, never neon, never fire.

Palette: Soot 14130F, Wet 23282A, Concrete 4A5150, Fog 8C9690, Moss 5E6B3A, Tube C9D69A (sick fluorescent light), Denim 3E5568, Flannel 7E2F2A,
Rust B4602D, Straw C98A4B, Bone E4DCC4. Danger red FF3B30 stays the warning color drawn by the game.

## Five acts

| Act | Name | Place (layout id) | Entrance | Ends when |
|---|---|---|---|---|
| 1 | Opening duel | Rust Haven, abandoned warehouse in the rain (`crow_haven`, width 28) | garage door | health threshold |
| 2 | Bleeding Chorus: he slams the blade, all color drains out of the world, Funky runs slower. He sits cross-legged on the hanging catwalk and plays | same place in grey (`crow_drained`) | Drain: the grey place fades in over the old one | the song ends (about 16 s) |
| 3 | Undertow: the floor breaks, both fall into the flooded hall under the pier. Surges sweep the floor, beams give way | `crow_undertow`, width 24 | Fall | health threshold |
| 4 | The Quiet Crowd: he tears the wall down; the loading dock is a stage, a silent crowd in raincoats holds up lighters | `crow_dock`, width 30 | Wreckage | health threshold |
| 5 | Last Encore, the longest: the crowd is gone, the storm is right above, amplifiers overload, one thin line of dawn | `crow_encore`, identical platforms | Ignite | health 0 |

Leisure area: Echo Nest (`crow_lounge`), a gloomy loft. The gate is a rusty garage door that is hauled up in jerks and slams open.
In act 2 only Funky and dangerous things keep their color. He cannot be hurt there.

## Attacks (snake_case ids, clips `telegraph_<id>` and `attack_<id>`)

| Id | Acts | Telegraph / active (s) | What happens |
|---|---|---|---|
| rust_cut | 1, 3, 4, 5 | 0.8 / 0.35 | Drags the guitar-blade behind him, sparks on the floor, then a lunging rising cut. Echo repeats it |
| feedback | 1, 3, 4, 5 | 1.3 / 0.45 | Lowers his guard, arms open, eyes to the sky. Blows he takes now barely hurt and feed the blast: the more, the bigger. Leave him alone and it is a cough |
| broken_chord | 1, 4, 5 | 0.7 / 1.5 | Three strums with a broken rhythm (one, two ... three). Each sends a wall of distortion along the floor: low, HIGH, low. Jump, stay down, jump |
| carrion_drop | 1, 3, 4, 5 | 0.6 / 1.0 | One lazy flap, hangs in the air above Funky, drops flat with the blade under him. Echo repeats it |
| bleeding_chorus | 2 (loop), 5 (short) | 1.1 / 16 loop, 4 short | Signature. Distortion ripples, echoes of himself, and a flock, in turns |
| undertow | 3 | 0.9 / 1.6 | Plunges the blade into the water; a surge 2.4 units high crosses the whole floor. Up on a beam, or a very good jump |
| falling_beam | 3, 5 | 0.8 / 1.6 | A chord that hurts the building: the beam under Funky shakes, then breaks (act 3); steel falls where he stands, three times (act 5) |
| murder | 4, 5 | 0.7 / 2.2 | Seven crows gather above the screen edge, then swoop one after another at where Funky is |
| meltdown | 4, 5 | 0.9 / 2.0 | It all comes out: five wild swings, each faster, stumbling forward. Then he sits down, out of breath (long opening) |
| last_encore | 5 | 1.3 / 2.4 | Climbs into the air, smashes the blade down like a guitar; three echoes repeat the smash where Funky was. Longest opening |

## Remixes (Funky's own 1970s body, never the vulture's copy)
| Slot | Id | Clip | s | What it does |
|---|---|---|---|---|
| Opener | `crow_remix.rust_cut` | `remix_rust_cut` | 0.45 | Knee slide, 3.5 units, back arched, blade dragging sparks, then rips upward as he pops to his feet. A faded Funky repeats the cut |
| Groove | `crow_remix.feedback` | `remix_feedback` | 0.6 | Leans back against nothing, strums the sword: a ring of feedback bursts around him, a hop and a hip turn, a second bigger ring |
| Chorus | `crow_remix.broken_chord` | `remix_broken_chord` | 0.8 | Windmill arm. Three broken hops forward: short, short ... long, a slab of sound erupts at each landing |
| Solo | `crow_remix.meltdown` | `remix_meltdown` | 0.9 | Loses it completely: six cuts while stumbling, spinning and rolling, hat flying off and caught on his tail |
| Closer | `crow_remix.last_encore` | `remix_last_encore` | 1.15 | Runs up, leaps high, smashes the sword down like a guitar; two echoes smash after him; ends sitting cross-legged for a beat |
| Move Tech | `tech.shoulder_rush` | `shoulder_rush` | 0.32 | Short armored dash, 4 units, shoulder first. Hits hurt far less and cannot stop him; attack straight out of it. No evasion |

Build bonus (owner decision, 0.8): each Crowbain move adds a 2% chance that a move repeats itself as an echo. It was 8% more stagger until 0.7.
Outfit for beating him: **Flannel Drifter** (`flannel_drifter`, sprites `funky_flannel`).

## Art deliverables

Characters (`Tools/CharacterForge`), output `Assets/Art/Characters/crow`, cell 192x160, footY 8, facing right. Standing about 88 px slouched, about 104 px when he is loud.
Bald vulture head on a long bent neck, dirty blond shaggy feather hair over his eyes, feather ruff, worn moss cardigan over a torn shirt, ripped denim hakama, one rusted shoulder plate,
guitar-blade (a rusted guitar body as guard and pommel, long chipped blade as the neck, strings still on it) on a strap of torn flannel. Wings are ragged and mostly hang like a coat.
- Clips: idle (slow breath, head hangs, strands sway), walk (drags his feet and the blade), turn, intro (sits with his back turned, sighs, stands), phase (loud: wings open, scream to the sky), recover (doubled over, hands on knees),
  stagger, defeat (sits down cross-legged, looks at the sky), sit (loop: cross-legged, playing the blade as a guitar), plus `telegraph_` and `attack_` for all ten. `attack_bleeding_chorus` loops seated.
  `telegraph_feedback` must hold and loop well, arms open. `attack_meltdown` has five swings evenly from 5% to 85%, faster each time; `attack_carrion_drop` falls from 55%, impact at 70%; `attack_last_encore` smash at 30%, then stays down.
- `crow/fx`, pivot center, facing right: `crow_echo_cut` 192x128, 12 frames (0-3 grey see-through echo holding the drawn-back pose, loop; 4-11 the cut and fade); `crow_echo_slam` 192x160, 12 frames (0-3 echo hanging high in the cell, loop;
  4-11 falls, slams at the bottom, fades); `crow_wave_low` 48x40, 4 loop; `crow_wave_high` 48x40, 4 loop, clearly airborne; `crow_bird` 32x24, 8 frames (0-3 hovering, 4-7 swooping); `crow_surge` 160x88, 4 loop (wall of dirty water with foam, moving right);
  `crow_girder` 128x24, 2 frames (falling steel); `crow_ring` 192x192, 8 frames (0-3 thin unstable ring as warning, 4-7 blast of distortion).
  Everything dangerous carries a Rust to Bone edge so it stands out against grey.
- Funky clips above for every outfit, same cell as his others. Outfit `funky_flannel`: open flannel shirt in red-brown and black checks with rolled sleeves over a washed-out tee, torn denim hakama, frayed straw hat with one black feather. Portraits like the others.

Environments (`Tools/EnvironmentForge`), floor top y 0, spawn names like the other bosses:
- `crow_lounge`: Echo Nest. Loft, flickering lamps, rain through a broken skylight, puddles, scattered instruments, one humming amplifier, window with lightning. Gate prop id `arena`: rusty garage door.
- `crow_haven` and `crow_drained` (same picture without color, a little darker, puddles still): platforms `crates_left` x 3 width 4 y 2.4; `crates_right` x 21 width 4 y 2.4; `catwalk` x 10 width 8 y 4.9. Raised stage spawn on the catwalk. Swinging floodlights, amplifiers, chains, big windows on a rainy coast.
- `crow_undertow`: flooded hall under the pier, posts, hanging nets, light from the hole above. Floor is wet planks under a film of water. Platforms `beam_left` x 2.5 width 5 y 2.7; `beam_middle` x 9.5 width 5 y 2.7; `beam_right` x 16.5 width 5 y 2.7: each beam as its OWN prop picture (they shake and fall in the game).
- `crow_dock` and `crow_encore`: platforms `stack_left` x 3 width 5 y 2.5; `stack_right` x 22 width 5 y 2.5; `rig` x 12 width 6 y 5. Sea, lighthouse beam turning, wall of amplifiers, crowd of silent silhouettes with lighters. Encore: crowd gone, coats and lighters left on the ground, storm waves, sparks from overloaded amplifiers, one thin line of cold dawn.
- The fighting lane (y 0 to 4) stays darker and calmer than the actors.

Effects (`Tools/VfxForge`, new file `Grunge.cs`), torn edges, scratches, film grain, waveform shapes, Bone and Rust with Moss shadows; Funky's versions add his magenta and gold:
`mark_kurt_crowbain` (as `mark_synth_hawk`, breaks into feathers), `hit_grunge`, `slash_rust_cut`, `slash_rust_echo`, `feedback_ring`, `feedback_ring_big`, `chord_slab`, `slash_meltdown_1`, `slash_meltdown_2`, `slash_meltdown_3`, `encore_smash`, `encore_echo`,
`rush_trail`, `rush_armor`, `absorb` (a blow swallowed), `feather_burst`, `beam_dust`, `water_splash`; relics: `relic_air` (small wing puff), `relic_shell` (brief plate glint).

Audio (`Tools/SoundForge`): loops `music.grunge.lounge`, `.duel`, `.chorus`, `.undertow`, `.dock`, `.encore`; `sfx.ambience.sea`; `sfx.crow.<attack>.telegraph` and `.impact` for all ten;
`sfx.crow.echo`, `.absorb`, `.wave`, `.bird`, `.surge`, `.girder`, `.crash_1` to `_3`; `sfx.remix.crow.<rust_cut|feedback|broken_chord|meltdown|last_encore|shoulder_rush>`.
Grunge: detuned guitars, quiet verse and loud chorus inside each loop, loose heavy drums, about 92 BPM in the duel, 112 in the encore. The act 2 loop is hollow and slow, mostly one wailing feedback note.
