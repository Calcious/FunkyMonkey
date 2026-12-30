# Electro Pop Flamingo: "The Dance Floor Diva"

Eighth and last standard boss. Same quality as Emo Owl ("probably the best yet") and Punk Rat (difficulty). Every number is provisional. "Phase" for players is `Act` in code.
`BossIds.ElectroPopFlamingo` ("Pop"), scene `Pop`, sound voice and sprites `pop`, everything else `pop_*`. She/her (the owner's sheet). An original character: no real band, artist, brand, logo or lyric.

## Sources, in this order
1. **The owner's design sheet**: `FunkyMonkeyArt/01 Hero Art/ElectroPopFlamingoHeroArt.png` on the owner's desktop. Look at it before drawing anything. Do not copy the file into the repository.
2. **The GDD**: 2000s to 2010s synthpop. Prism-blade fan that projects light holograms. Glitter Form: elegant, dazzling, manipulates rhythm and strobe timing. Fashion-obsessed, treats every duel like performance art. Signature Starlight Cascade: a rainbow shockwave of neon petals that stun in shimmering slow motion. Prism Lounge: a kaleidoscopic dream bar floating in the clouds, transparent walls that shift color, floating glass walkways, mirrored stairs. Hologlam Studio: holographic panels that refract the fighters into copies, light beams that sweep the floor like searchlights, rising platforms and hologram bridges that fade in and out to the beat.

They differ in the weapon: the sheet shows light-up leg blades and a dance fighter who kicks, the GDD a prism fan. **Both:** she fights with her legs (blades of light on her boots) and opens the prism fan for everything made of light.

## What makes her different
Goat: floor. Hawk: lines. Kurt: echoes. Peacock: the drop. Bamboo: call and response. Rat: never stops. Owl: makes you wait. **Flamingo: SHE PUTS YOU IN THE SPOTLIGHT, AND SHE IS NEVER ALONE.**
- **The spotlight.** Light is the language of the whole fight. A thin outline of light is where something will happen, a filled one is where it happens. In act 2 the light is where Funky must BE, everywhere else it is where he must not be; the two never look alike: safe is Gold with stars in it and an arrow over it, danger is the red warning of the game.
- **Holograms.** From act 3 on, copies of her dance along. They look like her but are see-through, lined, without a reflection in the floor, and flicker. Their kicks hurt as well. One cut breaks a copy, and breaking all of them before the number is over throws her off balance.
- **Broken rhythm.** Her chains are choreography: quick, quick, slow. Never the same gap between all beats, always the same warning before each.
- **Platforms on the beat** (acts 3 to 5): two of the three platforms are holograms that take turns: solid for 4 s, blinking for 1 s, gone for 2.5 s, never both gone at once. Funky falls through what is gone.
- **Fair, always.** Every danger has its own warning. No rhythm scoring, nothing depends on hearing the music.
What she takes from the Rat and the Owl: acts that change the rules, chains, mistakes that leave her open. After a chain she strikes a pose for a camera that is not there (`recover`): that is the opening.

Palette (sheet): Hot Pink FF1493, Pink FF69BA, Blush FFB6E8, Purple A020F0, Blue 00BFFF, Aqua 00FFFF, Gold FFD700, White, Black 1A1A1A, Coal 2B2B2B. Danger red FF3B30 stays the warning color drawn by the game, so nothing of hers is plain red.
Shape language: five-pointed stars, ribbons, facets and refraction, petals, chrome. Not the Hawk's straight neon tubes and grids, not the Peacock's eyes and waves.

## Five acts

| Act | Name | Place (layout id) | Entrance | Ends when |
|---|---|---|---|---|
| 1 | Opening number | Hologlam Studio (`pop_studio`, width 28) | gate | health threshold |
| 2 | The Dance Floor: she conducts from a star that hangs over the floor, out of reach. A spotlight jumps from panel to panel; **be in it when it flashes. Six times**; otherwise it ends after 28 s | `pop_floor`, width 26 | Fall `pop_drop`, a **plunge**: the panels of the studio floor switch off one after another and they fall through a shaft of screens and confetti | six flashes in the light, or time |
| 3 | Hall of Holograms: copies | `pop_prism`, width 30 | Run right `pop_float`, **the parade**: a platforming course (184 units, about 28 s), see below | health threshold |
| 4 | Sky Stage, over the clouds at night: searchlights | `pop_sky`, width 30 | Launch `pop_lift`: a star-shaped stage lift shoots up on fireworks | health threshold |
| 5 | Encore, the longest: everything at once, everybody lights up | `pop_encore`, identical platforms | Ignite | health 0 |

Leisure area: Prism Lounge (`pop_lounge`).

## Attacks (snake_case ids, clips `telegraph_<id>` and `attack_<id>`)

| Id | Acts | Telegraph / active (s) | What happens |
|---|---|---|---|
| spotlight_step | 1, 3, 4, 5 | 0.45 / 0.6 | A small circle of light appears BEHIND Funky; she steps along a curve into it and kicks him in the back, leg straight out. The spot locks 0.32 s before the kick |
| flash_dance | 1, 3, 4, 5 | 0.45 / 1.5 | Three kicks forward, each draws a ribbon of light: low, high, low. Quick, quick, slow (0.1, 0.42, 1.1 s). The high one only catches somebody in the air |
| glitter_burst | 1, 3, 4, 5 | 0.55 / 1.4 | A pirouette; a ring close around her, then eight stars fly out in all directions, stop, twinkle once, and burst where they hang (0.9 s later) |
| prism_fan | 1, 4, 5 | 0.6 / 1.5 | Opens the fan: five thin rays spread out from her, then burn 0.55 s later in turn from one side to the other. The gaps between them are safe |
| star_spin | 3, 4, 5 | 0.6 / 2.6 | Spins like a top across the whole place, bounces off the edge once and comes back lower or higher. Jump it, then stay down (or the other way round); height is shown by the spin of the telegraph and a line of light |
| follow_spot | 2 | 0.8 / 28 loop | The dance floor |
| copycat | 3, 5 | 0.7 / 3.4 | Two holograms step out of her. All three do Spotlight Step from different sides, one after another in an order shown by stars over their heads (one, two, three stars). Both copies broken in time: she stumbles (short stagger) |
| searchlights | 4, 5 | 0.7 / 3.6 | Three beams from above sweep over the floor, each with a thin outline running 0.5 s ahead of it. Pass between them or be on a platform (they stop at platforms) |
| starlight_cascade | 4, 5 | 1.0 / 2.6 | Signature. She snaps the fan shut: a rainbow wave of petals rolls out to both sides, three times (quick, slow, quick), jump each. Whoever is caught moves in shimmering slow motion for 1.6 s (`ISlowable`) |
| supernova_finale | 5 | 1.2 / 4.2 | Everything: Flash Dance through Funky, a leap out of the picture, a star of light follows Funky over the floor, stops 0.7 s before she comes down: radiant explosion, wide, plus five upright rays that go off outwards from it. Longest opening of the fight |

Growth: **twist** (2 rivals): the stars of Glitter Burst do not burst where they hang, they fly back in to her first, then burst. **Ability** (4): `paparazzi` (acts 1, 3, 4, 5; 0.8 / 3.2): cameras rise at the edges; three flashes at uneven times, each with a ring that closes over Funky. Whoever moves when it flashes is dazzled (damage and slow); whoever stands still strikes a pose and is safe. A sign over Funky says "Hold that pose!" the whole time. She does nothing else meanwhile. **Passive** (6): Spotlight: after a Spotlight Step a light stays on her for 4 s and her blows hurt 20 % more; staggering her puts it out.

The dance floor in detail: seven panels of 3.4 units. The next panel is outlined in Gold, it is at most three panels away from the last one, and never the same. It fills over 1.5 s (1.35, 1.2, 1.05 after two, three, five hits), then flashes: in the light nothing happens to Funky and the crowd cheers, outside he takes 13 and a small knock. Between two flashes she also throws something: from the third panel on a star runs along the floor, from the fifth two. Three misses in a row make the next one 0.4 s slower. After the sixth the star she sits on comes down and drops her on the floor: long stagger at the start of act 3 (she is still dizzy on the float), like the owl after the bells.

## Remixes: fast feet, turning, never where he was
The opposite of the owl: kicks and quick steps, many light hits, position changes all the time. Funky fights with his feet and his tail, the sword in the light.

| Slot | Id | Clip | s | What it does |
|---|---|---|---|---|
| Opener | `pop_remix.spotlight_step` | `remix_spotlight_step` | 0.42 | A half turn and a long side kick with sword and leg in one line, sliding 1.8 units forward. Hit at 0.16 s |
| Groove | `pop_remix.flash_dance` | `remix_flash_dance` | 0.70 | Four ribbon kicks, two left foot, one right, one with the tail (0.10, 0.22, 0.36, 0.56 s), 2 units forward |
| Chorus | `pop_remix.glitter_burst` | `remix_glitter_burst` | 0.72 | Pirouette on one toe, sword over his head; a ring (0.18 s), then glitter goes off all around him (0.46 s, wide) |
| Solo | `pop_remix.star_spin` | `remix_star_spin` | 1.15 | Spins on his back and up into the air like a star, six hits (0.12 every 0.15 s), can be steered |
| Closer | `pop_remix.supernova_finale` | `remix_supernova_finale` | 1.10 | Jumps out of a spotlight 4 units up, poses for a blink at the top, comes down on one knee: explosion at 0.72 s, a ring of five stars at 0.84 s |
| Move Tech "Spotlight Step" | `tech.spotlight_step` | `spotlight_step` | 0.45 | Curved step BEHIND the boss if he is within 8 units, otherwise 4 units ahead. Safe for the first 0.4 s, recharge 1.9 s. An attack may follow from 0.3 s on, and the combo goes on where it was |

**Build bonus "Spotlight"** (my proposal): after a Move Tech Funky stands in the spotlight for 4 seconds and deals 4 % more damage per Flamingo move.
Attributes: Spotlight Step *Cue*: landing it takes 1 second off the recharge of the Move Tech. Flash Dance *Strobe*: +1 Tempo for every hit that lands. Glitter Burst *Sparkle*: 10 % critical chance for the rest of the combo. Star Spin *Center Stage*: 40 % more damage while the Move Tech recharges. Supernova Finale *Big Finish*: 12 % more damage for every point of Tempo.
Remix Attack: **Costume Change** (`special.pop`, art `pop`): five spotlights, five outfits in five beats (his real outfits), one pose, and the whole stage goes off. Extra: 20 % more damage for 8 seconds.
Off-hand: **Glow Sticks** (`hand.glow_sticks`, art `glow_sticks`): three at once in a fan. 2 charges, one back after 3 moves, 4 damage each.
Outfit for beating her: **Headliner** (`headliner`, sprites `funky_headliner`).

## Art deliverables

Characters (`Tools/CharacterForge`), output `Assets/Art/Characters/pop`, cell 256x176, footY 8, facing right. As on the sheet: a slender flamingo woman, about 88 px to the crest; long S-neck, wild pink crest feathers, gold star tiara and star earring, big black-tipped beak, blue eye shadow; cropped white-and-gold jacket with feather shoulders over a black sequinned body; pink plume wings as sleeves and skirt; long pink legs, white-and-gold high-heeled boots with a blade of light along the shin (aqua to pink). The prism fan is folded at her hip until she needs it.
- Clips: idle (weight on one hip, wing fluffs, taps one heel to the beat), walk (a catwalk walk, one foot before the other), turn (a pivot on one toe, HEAD LAST), intro (back to the audience, one arm up, snaps, lights, turns, kicks and holds), phase (arms wide, drinks in the applause), recover (holds a pose for the cameras, breathing hard, proud; must read at a glance as OPEN), stagger (tiara over one eye, legs crossed, stars), defeat (sinks down gracefully, then blows a kiss, the lights go out one by one on her), `conduct` (loop: sitting on the star, one leg over the other, conducts with the closed fan), `annoyed` (once, 0.5 s: stamps, a feather flies), `tumble` (loop: falling), `rise` (0.35 s: leaps straight up out of sight), `step` (0.25 s: the curved step, half light), plus `telegraph_` and `attack_` for all attacks and `paparazzi`. `attack_follow_spot` is the same as `conduct`.
  `attack_spotlight_step`: step to 25 %, kick at 53 %, holds the leg. `attack_flash_dance` kicks at 7 %, 28 %, 73 %. `attack_glitter_burst` ring at 12 %, stars leave at 30 %. `attack_prism_fan` opens at 15 %, rays from 37 % to 85 %. `attack_star_spin` spins in a loop. `attack_copycat` snaps at 5 %, then claps along. `attack_searchlights` points at 8 %, then conducts the light. `attack_starlight_cascade` fan snaps at 10 %, 38 %, 55 %. `attack_supernova_finale` kicks at 6 %, 14 %, 26 %, leaps at 36 %, falls from 74 %, impact 79 %, kneels, looks up.
- `pop/holo`: the clips idle, step, telegraph_spotlight_step, attack_spotlight_step and `break` (shatters into facets, 0.35 s) as a hologram: 55 % opaque, aqua and pink, scan lines, no black.
- `pop/fx`, pivot center, facing right: `pop_star` 32x32, 4 loop (the shard that flies and hangs); `pop_star_burst` 96x96, 8 frames (0-3 warning: a thin star, 4-7 bursts); `pop_ray` 384x32, 8 frames, pivot LEFT center (0-3 hair-thin line, 4-7 burning ray); `pop_petals` 64x64, 6 loop, pivot bottom center (the rolling wave, jumpable); `pop_beam` 128x384, 8 frames, pivot bottom center (0-3 the outline that runs ahead, 4-7 the beam); `pop_column` 64x384, 8 frames, pivot bottom center (upright ray of the Supernova); `pop_panel` 112x24, 8 frames, pivot bottom center (0-3 gold outline that fills, 4-5 full, 6-7 flash) and `pop_light` 112x384, 4 loop, pivot bottom center (soft gold cone over the panel); `pop_perch` 192x96, 4 loop, pivot top center (the star she sits on, hanging from cables); `pop_floorstar` 32x32, 4 loop; `pop_target` 64x24, 4 loop (star of light on the floor that follows).
- Legs bend the way a bird's legs of the sheet bend, and both arms are always where the drawing before had them.
- Funky's clips above for every outfit, same cell and foot line as his others. Outfit `funky_headliner`: white cropped tailcoat with gold star buttons and feathered shoulders, hot pink sash, black sequinned hakama, white straw hat with a gold band and a pink plume, star-shaped pink glasses. Portraits like the others.

Environments (`Tools/EnvironmentForge`), floor top y 0, spawn names like the other bosses:
- `pop_lounge`: transparent walls over clouds at dusk, floating glass walkways and mirrored stairs at several heights to climb, holographic drinks, a mirror star that turns, posters of herself, a wardrobe that never ends. Gate prop id `arena`: a tall star-shaped iris of chrome and glass that opens leaf by leaf.
- `pop_studio` (28): a television studio: glossy floor of panels that reflects, holographic panels, cameras, lamps on rails, seats in the dark. Platforms `lamp_left` x 2.5 width 5 y 2.6, `lamp_right` x 20.5 width 5 y 2.6, `crane` x 11.5 width 5 y 5.2.
- `pop_floor` (26): a club floor deep below: dark, mirror balls, crowd with glow sticks in silhouette on both sides. No platforms. The floor shows seven panels 3.4 wide, middle one at x 13, seams at the right places; the panels light up by code, so paint them dark.
- `pop_prism` (30): a hall of glass prisms and mirrors, light broken into bands, calm behind the lane. Platforms are objects of the game: only paint where they are fixed (`glass_middle` x 12 width 6 y 5.2).
- `pop_sky` and `pop_encore` (30): a round stage over the clouds, city lights far below, fireworks, searchlight towers. Encore: every lamp on, gold and pink, confetti rising, crowd in balloons and airships. Platform `glass_middle` as above.
- Hologram platforms: `Assets/Art/Environments/pop_shared/holo_platform.png` 160x32, 8 frames: 0-3 solid loop, 4-5 blinking, 6-7 a bare outline. Pivot top center. They stand with their middle at x 4.5 and x 25.5, y 2.6.
- The fighting lane (y 0 to 4) stays darker and calmer than the actors; a PINK flamingo must stand out from it: keep it in deep blue and violet, never pink. No fast full-screen flicker anywhere.
- Passages as in 16-travel-and-intros.md: `pop_drop` (Fall, plunge), `pop_float` (Run right with a course), `pop_lift` (Launch).
- The parade (`ParadeLayout`, `ParadeCourse`, since 2026-12-30, instead of the ride on a float): a giant mirror ball rolls behind Funky with her strutting on top. It follows at a speed that adapts to him, like the collapse of the owl's bridge. Tiles light up under him, go dark and fall. Confetti cannons shoot him over gaps nobody can jump, drums throw him over walls of screens, stars lift him to roads of glass. Three times she leaps ahead and comes back as a Star Spin: low (jump), high (stay down), low, with her usual line of light. Falling or being caught costs 5 health and he is carried on, never faster than he runs; it never takes the last of his health. Numbers are provisional.

Effects (`Tools/VfxForge`, new file `Pop.cs`): stars, ribbons, facets, petals. Funky's versions add his magenta.
`mark_flamingo` (the crest of the sheet: a flamingo in a star), `hit_pop` (five-pointed star), `pop_step_mark` (circle of light on the floor, bottom center, 2 units), `pop_ribbon_low`, `pop_ribbon_high` (5 units), `pop_ring` (4 units), `pop_ray_flash` (3 units, at her fan), `pop_spin` (loop 8, 4 units), `pop_holo_break` (facets, 3 units), `pop_copy_out` (a copy steps out, 3 units), `pop_cheer` (bottom center, gold stars and confetti up from the panel, 4 units), `pop_miss` (bottom center, 3.4 units), `pop_cascade` (fan snap, 5 units), `pop_nova` (bottom center, 9 units, big from the first frame), `pop_camera_flash` (star at a camera, 4 units), `pop_pose_ring` (closes around Funky, 0.6 s, 3 units), `pop_pose_ok` (2 units), `pop_dazzle` (loop 8, slow shimmering petals around somebody in slow motion, 2.4 units), `pop_spotlight` (loop 8, cone from above, bottom center, 2.4 x 6 units: the passive);
Funky: `spot_kick` (4 units, pivot left center), `ribbon_a`, `ribbon_b`, `ribbon_c`, `ribbon_tail` (3.2 units), `glitter_ring` (3 units), `glitter_go` (5.6 units), `star_spin_loop` (loop 8, 3.4 units), `star_spin_hit` (2.6 units), `nova_land` (bottom center, 6.4 units), `nova_stars` (bottom center, 7 units), `spot_out` (2.4 units), `spot_in` (2.4 units), `spotlight_aura` (loop 8, bottom center, 2.4 x 5 units, soft: he stands in the light), and for the Glow Sticks what the other off-hand items have.
HUD icons (`Tools/UiForge`): `tech_spotlight`, Glow Sticks icons, jukebox and closet pieces like the last boss (`robe_headliner`), Remix Attack icon `remix_pop`, brand marks.

Showcase (`Tools/RemixForge`), `Assets/Art/Intros/pop`: contract in 16-travel-and-intros.md. Total black, one spotlight, only her leg comes into the light; snap; five more lights; on the beat the high kick of the sheet in front of the neon star.
Costume Change: contract like the other Remix scenes (14-remix-systems.md), folder `Assets/Art/Remix/pop`.

Audio (`Tools/SoundForge`): loops `music.pop.lounge`, `.duel`, `.floor`, `.prism`, `.sky`, `.encore`; `sfx.ambience.studio`, `sfx.ambience.club`; `sfx.dialogue.pop` (bright, autotuned vowels); `sfx.pop.<attack>.telegraph` and `.impact` for all and paparazzi; `sfx.pop.act_change`, `.defeat`, `.step`, `.kick_1` to `.kick_3`, `.star`, `.star_burst`, `.ray`, `.copy_out`, `.copy_break`, `.panel` (the light jumps), `.cheer_1` to `.cheer_6` (rising), `.miss`, `.floorstar`, `.perch_down`, `.beam`, `.cascade`, `.slow` (time stretches), `.camera`, `.pose_ok`, `.spotlight_on`, `.platform_on`, `.platform_off`;
`sfx.remix.pop.<spotlight_step|flash_dance|glitter_burst|star_spin|supernova_finale>`, `sfx.remix.pop.tech_spotlight_step`, `sfx.intro.pop`, the Costume Change scene (`sfx.remix.pop.special`, `.special_hit`), the Glow Sticks sounds like the other items.
2000s to 2010s electro pop, 126 to 128 BPM, major with a bittersweet turn, one hook that all six tracks share: supersaw stabs with side-chain, plucked lead, gated pads, four on the floor, claps, chopped wordless vocal "ah" lines, a sub that breathes; koto pluck doubles the hook. Lounge: slow, filtered, late at night. Duel: bright and tight. Floor: bass and clap, the hook in pieces, a clear rise every 8 bars. Prism: half of it backwards and gated, glassy arpeggios. Sky: wide, big chords, sidechained strings. Encore: key change, everything, double claps, the hook in octaves.
