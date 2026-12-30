# Production roadmap

Rule: finish one boss to the quality bar before multiplying the work by eight.

## M1 - Vertical slice: Metal Goat
Title -> Shrine -> boss select -> Infernal Green Room -> gate -> Hell Stage duel -> victory or defeat -> Shrine.
Accept when:
- Five-step combo runs from one button with Funky's five starting moves; loadout order is data.
- Dodge travels, has i-frames and cancels attacks. Player can be hurt and die.
- Goat has three acts (duel, short gimmick, long final), every attack telegraphed.
- Defeat returns to the Shrine without a clear; victory records it exactly once and survives restart.
- New Funky and Goat sprites, both areas, HUD, music, SFX and hit effects are in the build.
- Zero compile errors; automated tests pass; Windows build produced; owner playtest done.

## M2 - Roster, in pairs, each to the M1 bar
Punk Rat + Kurt Crowbain; MC Bamboo + Emo Owl; Bass Peacock + Electro Pop Flamingo; Synth Hawk last (aerial AI).

## M3 - Customization and progression
Loadout and Move Tech editing with save/restore. Emblem/slot rules only once approved.

## M4 - Finale (built in 0.14)
Mainstream Mantis, the gathering at the Shrine, the concert with credits. Spec: `22-mainstream-mantis.md`. Next is M5.

## M5 - Cleanup, accessibility, optimization, final polish, full-journey test.

## Decisions reserved for the owner
- What a victory unlocks. Provisional: boss's Move Tech and its five moves; Emblem recorded, no stats.
- Emblem stats, Funky Points, modifier slots, elements, Fills.
- Funky Explosion and Gauge. Not implemented; no meter is shown.
- Jump: single now; GDD TODO mentions double jump.
- Flasks: decided. Refilled at the start of each attempt; hits win back up to one, as often as needed.
