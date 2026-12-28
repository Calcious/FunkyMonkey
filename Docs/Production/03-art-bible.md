# Art bible

**Style:** a midnight funk poster in motion - chunky HD pixel art, near-black teal shadows, hot magenta rim light, gold jewelry.
**Mood:** the stage light is always behind the fighter. Shadows are teal, never grey or pure black.
**Source of truth:** `Assets/Sprites/UI/MainMenuBackground.png` (the owner's key art).

## Core palette (`Palette.cs` in game, `CorePalette.cs` in the tools)
| Role | Hex |
|---|---|
| Ink (outline, deepest shadow) | #0B1418 |
| Midnight teal (background) | #12302F |
| Deep teal (cloth) | #1F5A57 |
| Bright teal (cloth light, UI info) | #35B5A2 |
| Magenta (accent, player attacks, selection) | #F0227A |
| Plum (mid shadow, fur shade) | #4A2348 |
| Gold (jewelry, rewards, titles) | #F2B134 |
| Orange (trim, warm light) | #E2622B |
| Cream (hakama, text) | #F3E3C3 |
| Danger (boss telegraphs ONLY) | #FF3B30 |

Genre ramps are added per boss. Metal: iron #2B2A33, steel #6D7285, ember #FF7A1A, lava #FFC24A, blood #8E1B1B.

## Pixel rules
- 32 pixels per unit. Reference view 640x360 (camera ortho size 5.625), integer scaled, point filter, no compression.
- One density everywhere. No runtime scaling or free rotation of character sprites; flip only.
- Funky: 96x96 frame, about 60-64 px tall to the crown plus the hat, feet at y=8 from the bottom, pivot at feet. Goat: 160x160 frame, about 92 px tall, same foot line. All sprites face right.
- 1 px ink outline on characters and interactables; none on backgrounds. 3-4 tone ramps, hue shifted toward teal in shadow. Light from upper back with magenta or genre rim. Hard pixels: no antialiasing, no gradients on characters.
- Silhouette must read filled in solid black at 1x.

## Funky (canonical look)
Tall, lanky monkey samurai with maroon fur (owner decision, 2026-12-28: maroon replaces the purples): wide conical straw hat tilted low, shaggy mane, dark sunglasses that fully cover both eyes in every frame and portrait (black lenses, gold bridge and temple arm, one dim teal glint at the edge, never eyes, never magenta lenses), sly one-sided smirk (never a grin), wooden prayer beads, teal haori, gold/orange trim, bracelets, cream baggy hakama with maroon folds, woven sandals, katana in a red lacquer scabbard, long expressive tail. No mohawk, no gold chain. Brows and mouth carry the expression. Moves erratically and acrobatically: somersaults, handstands, sword in the feet, tail as a counterweight.

Fur ramp: #1A0A10 line, #3A111B, #5E1F2C, #8E3644, #B8605E, with a warm rim #E0705E so he separates from dark red stages. Skin: #7A3238, #B0706A, #DDA491, #F6D6C0. Ramps live in `FunkyLook.cs`.

## Metal Goat
Hulking goat, huge ridged horns (widest point of the silhouette), beard, iron spiked shoulder plates, ember-lit seams, guitar-shaped battle axe. Heavy, deliberate, head-banging idle. Moves like a goat: horns lead, hoof pawing, rearing, stamping.

Each later attack owns one silhouette: stampede on all fours with the axe on his back; spike riff with the guitar neck in the floor; power chord as a windmill and high kick; stage dive with his back turned, then flat in the air; skull riff with the guitar behind his head, then aimed like a rifle; hellgate with the axe held blade down; brimstone with empty hands, breathing fire at the sky. Hazards have white cores and dark outlines and fill their cell.

## Animation
Every fighter moves, attacks and jumps like its animal (owner decision, 2026-12-28).
Anticipation, snap, hold. Smear on the active frame. Attack readability beats frame count. Nothing is a statue: idles move body, cloth, tail. Suggested 10-14 fps.

## Environments
Four parallax depths: sky/far, mid, near, gameplay; optional foreground. Background value range stays darker and less saturated than characters. Platform tops carry a bright 2 px lip. Leisure area calmer; arena louder.

Metal Goat's three later places (`Tools/EnvironmentForge/Chase.cs`, `Stadium.cs`):
- **Backstage hallway** (`metal_chase`): near-black iron, rust, lava light through windows and slats. Background dressing is dimmed and has no bright edge; anything that matters to the runner has a gold lip or gold/black hazard paint. Bays are 8 units with seams at 1, 9, 17, ..., where pillars stand.
- **The Big Show** (`metal_concert`): cold violet iron with gold lighters, so the fire of the next act is a full color change. Crowd rows get darker and lower in contrast towards the viewer, which keeps y 0 to 3 calm behind the fighters.
- **Encore in Flames** (`metal_inferno`): the same drawing with the ember ramp, a snapped rig, cracked screens and a broken horn. Platforms and spawns are identical, and the generator fails if they differ.
- The generator also fails if telegraph red appears in any of these three places.

## UI
Ink panels, 2 px gold or magenta keyline, slanted "sleeve art" shapes, cream text. Pixel display font for titles. Selection is always magenta plus a shape change, never color alone. Minimum text size: 8 px glyph height at 640x360.

## Effects
Player attacks: magenta/gold/cream arcs. Boss danger: red telegraph, always the same language. Hit = flash + spark + hitstop. Effects never hide a telegraph. Flashes are limited and can be reduced in Options.

## Sound
Funk is the house band: slap bass, clav, wah, tight drums. Each boss plays its genre at full commitment; the Shrine is relaxed funk. All compositions original. Combat SFX sit above music; music ducks slightly on heavy hits.
