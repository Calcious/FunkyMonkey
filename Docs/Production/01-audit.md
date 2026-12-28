# Project audit (2026-12-28)

Baseline: tag `pre-overhaul-2026-12-28` (commit 720b060). Work happens on branch `overhaul`.
Findings come from reading code, scenes and assets. Items marked (test) still need a play check.

| Area | State | Decision |
|---|---|---|
| Main menu, key art, story intro, hold-to-skip | Works | Keep flow and key art; restyle |
| Scene fades (SceneTransitionManager) | Works | Keep |
| Boss select, 8 buttons, slash on cleared bosses | Works | Keep logic; restyle, controller focus |
| Pause / options | Partial: one volume slider, empty Visual tab | Keep, extend |
| Hub menu / customization | UI only; drives no gameplay; 1.3 MB prefab, heavy debug logging and fallback code | Replace UI, keep concept (5 slots) |
| Save / Continue | Partial | Fix, version, keep file location |
| Player movement and attack | Prototype | Rebuild as explicit states |
| Dodge | Broken: velocity overwritten next frame, no i-frames, no gamepad binding | Rebuild |
| Player death | Logs only; nothing damages the player | Build |
| Five-step combo | Missing | Build |
| Boss encounters | Missing; 8 scenes are near-copies using one chasing enemy that never attacks | Build framework, then each boss |
| Shrine and arenas | Untextured squares | Replace |
| Funky sprites | 32 px, 4 clips; do not match key art | Replace |
| Boss sprites, portraits, VFX, SFX, boss music | Missing | Create |
| Music | 2 WAVs (69 MB), provenance unconfirmed | Keep; ask owner to confirm rights |

## Defects
1. Dash cancelled by `PlayerMovement.Update`.
2. Leaving contact with anything (wall, enemy) marks the player airborne.
3. Walking to a level exit marks the boss defeated without a fight.
4. New Game never clears progress.
5. `Rap` missing from the save, restore and clear lists.
6. Loadout is written to the save but never restored.
7. `FunkyFinal` is not in the build list (left out deliberately until the final boss is designed).
8. `CustomizationManager` counts `Level1-3`, not the real boss scenes.
9. Slot names in UI (Opener, Riff, Bridge, Solo, Finisher) differ from the approved names (Opener, Groove, Chorus, Solo, Closer).

## Removal candidates (verify references first)
SampleScene, Level1, Level2, ButtonClickTest, UIDebugger, LevelCompletionDebugger, one-time editor setup tools, placeholder squares.
