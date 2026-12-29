# Metal Goat remixes

Status: approved to design and build (second goat playtest). All numbers are provisional and live in `RemixMoves.cs` and `IronGuardTech.cs`.

**Idea.** Beating Metal Goat teaches Funky five moves and one Move Tech. They are not the goat's attacks: Funky plays them his way, loose and showing off, with metal's toys: horns, headbanging, knee slides, feedback, pyro. Compared with Funky's own set they are slower, hit harder and stagger more.

| Slot | Move | What Funky does | Hits (seconds: damage) | Length |
|---|---|---|---|---|
| Opener | Horn Rush Remix | Tips the straw hat down like horns, blade levelled beside it, short low charge with hoof-like stomps | 0.10: 7 | 0.42 |
| Groove | Iron Cleave Remix | Drags the blade round two-handed as if it were a huge axe; a ghost axe echoes the swing (feedback) | 0.16: 10, 0.34 echo: 4 | 0.60 |
| Chorus | Forge Hammer Remix | Leaps, holds the sword overhead like a hammer, slams the floor (lands at 0.36); sparks and a shock on both sides | 0.28: 13, 0.39: 6 | 0.76 |
| Solo | Steel Tempest Remix | Windmill headbang: hair, hat and blade whirl while he walks into it | 0.14, 0.30, 0.46: 4 each, 0.62: 8 | 0.94 |
| Closer | Apocalypse Remix | Knee slide playing the sword like a guitar, one big strum; a beat later fire erupts ahead | 0.50 strum: 10, 0.74 eruption: 22 | 1.36 |
| Move Tech | Iron Guard | Plants the blade, throws the horns, skin turns to iron. Stands still, takes 20% damage, next attack staggers much more | stance 0.6 | - |

**Which boss is that from?** Every remixed move carries the same marks, so one glance is enough:
1. Color. Funky's own moves: magenta and gold. Goat moves: steel, ember orange, lava yellow, with no magenta. Cream stays the cutting edge on all of Funky's attacks.
2. Shape. Goat effects are jagged: spikes, horns, bolts, embers. Funky's own are smooth crescents and petals.
3. A stamp. The boss's emblem flashes behind Funky as the move starts.
4. Glow. Funky has a thin rim in the boss color for the length of the move.
5. Text. The move name over his head uses the boss color and emblem; the combo tabs at the bottom of the screen show each slot's boss color and emblem all the time.
6. Sound. A short distorted guitar hit under every goat move; the five play a rising riff.

A new boss needs: ids, an entry in `MoveIds.BossOf`, a style in `MoveStyles`, clips, effects and sounds.
