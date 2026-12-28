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
Tall, lanky monkey samurai: wide conical straw hat tilted low, shaggy dark mane, round magenta sunglasses, sly one-sided smirk (never a grin), wooden prayer beads, teal haori, gold/orange trim, bracelets, cream baggy hakama, woven sandals, katana, long expressive tail. No mohawk, no gold chain. Moves erratically and acrobatically: somersaults, handstands, sword in the feet, tail as a counterweight.

## Metal Goat
Hulking goat, huge ridged horns (widest point of the silhouette), beard, iron spiked shoulder plates, ember-lit seams, guitar-shaped battle axe. Heavy, deliberate, head-banging idle. Moves like a goat: horns lead, hoof pawing, rearing, stamping.

## Animation
Every fighter moves, attacks and jumps like its animal (owner decision, 2026-12-28).
Anticipation, snap, hold. Smear on the active frame. Attack readability beats frame count. Nothing is a statue: idles move body, cloth, tail. Suggested 10-14 fps.

## Environments
Four parallax depths: sky/far, mid, near, gameplay; optional foreground. Background value range stays darker and less saturated than characters. Platform tops carry a bright 2 px lip. Leisure area calmer; arena louder.

## UI
Ink panels, 2 px gold or magenta keyline, slanted "sleeve art" shapes, cream text. Pixel display font for titles. Selection is always magenta plus a shape change, never color alone. Minimum text size: 8 px glyph height at 640x360.

## Effects
Player attacks: magenta/gold/cream arcs. Boss danger: red telegraph, always the same language. Hit = flash + spark + hitstop. Effects never hide a telegraph. Flashes are limited and can be reduced in Options.

## Sound
Funk is the house band: slap bass, clav, wah, tight drums. Each boss plays its genre at full commitment; the Shrine is relaxed funk. All compositions original. Combat SFX sit above music; music ducks slightly on heavy hits.
