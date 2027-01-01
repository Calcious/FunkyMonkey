# Roadmap from 0.17 on (owner's list of 2026-12-31)

One theme and a few small fixes for each update. New ideas are sorted into this update or a later one. Every number is provisional. Nothing is released without the owner.

## 0.17 Draw! (released)
- Drawn katana on the shoulder, all ten flourishes.
- **Light behind the swing**: a subtle trail that follows the blade in the style of the katana. `KatanaTrail` exists but is hardly seen (0.15 s, only above 13 units a second). The slash keeps the color of its boss. Timing, reach and damage stay locked.
- **Untouchable aura, more subtle** (`ShieldFx`). It must still be clear at a glance that he cannot be hurt, also with Reduced Flashing.

- Added on 2026-12-31 at the owner's wish: Tab and View open the loadout, Mantis grows and has rematch levels (`22-mainstream-mantis.md`), every boss is wholly in the picture at the first meeting (`ArenaCamera` meeting rooms, `EncounterDirector.meetingDistance`, `BossEntranceTests`).

## 0.18 Bosses fight back
0. **Shorter full test first** (owner agreed 2026-12-31): 47 tests of a minute or more take 69 of 134 test minutes. Start with PlantTests, RemixShowTourTests, ParadeTests and BladeViewTests: drop what is shown twice and waits that are longer than needed. Don't check less, and no faster game speed where timing matters.
1. **Balance simulator first**, so that the rest can be measured. Base: `BotDuel` and `MantisDuel`. New: a player who stays close and only attacks (the owner's complaint), several fights for each case, one table for all bosses: length, wins, damage by act, longest beating without an answer. Compare before and after a change.
2. **A way out for every boss**: about two combos' worth of damage in a short time, and he leaves with his Move Tech or something like it, readable and in character.
   - Now: Hawk, Crowbain, Bamboo and Flamingo answer after three blows, but only at the end of a recovery (`BossController.Answers`), and only Hawk moves away. Goat, Peacock, Rat, Owl and Mantis have no such answer.
   - Rules to keep: a stagger stays the player's reward and is never cut short; the escape has a pause, so that he can't be chased for ever; no change to Funky's attacks.
3. **Mantis harder**: a first step is in 0.17 (growth). Still open above all act 6, the chart with the rolling records. In the stored test duels act 6 lasted 13 to 15 s and cost no health in 8 of 8 visits. The third 0.17 test copy led to big surges and three times the records (see 22): measure again with a player who doesn't dodge. Act 3 cost none in any of 12 duels either: look at it too.

## 0.19 Know your goal
- **End screens show what the next rank takes**: what each hit, flask and slow finish cost, and the points still missing. The rule exists (`DuelGrading`: 90 S, 75 A, 55 B; a hit 3, a flask 6, time up to 25) but the player is never told.
- **Loadout menu**: a switch that shows or hides the filter options, off at first, and remembered.
- **Relics**: when the owner's ideas are there. Nothing is changed before.

## 0.20 and later: art with Retro Diffusion
- In small steps, each shown to the owner before it spreads: one stage, then the weapons, then one boss as a trial.
- Stages and props are the easy part. A boss has many pictures that must match each other in every movement, so the trial decides whether whole bosses are redone or only touched up.
- Silhouettes, timing and hit areas stay as they are. The use of AI tools stays disclosed.
