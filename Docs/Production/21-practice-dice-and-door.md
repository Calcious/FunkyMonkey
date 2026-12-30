# Practice dummy, better dice, a door for the Mantis (owner's requests of 2026-12-30, after testing 0.13)

What the owner asked for, and what was decided. Numbers are provisional.

1. **Shrine prompts.** The new devices sometimes showed no "press E". Cause: two zones touch, and leaving one wiped the words of the next. `ShrineSpot`: only the nearest spot speaks and answers. Every spot must show its prompt from both sides, also after closing its screen.
2. **Flasks.** Attacks always refill the last flask, as often as needed (`PlayerVitals.CanEarnFlask`), never more than one. It was limited to once per fight. Relic Extra Refill: attacks refill up to 2 flasks instead of 1; flasks still heal 50 %.
3. **Arena riff per boss.** The riff at the gate (`sting.gate`: gong, E2 E2 G2 F2 E2) stays recognisable as one motif, but each boss gets it in their own genre and instruments: `sting.gate.<voice>`. Same length and loudness as today, still in time with the gate opening. The old one stays as the fallback.
4. **Practice dummy in the Shrine.** Funky can try his loadout at once. Near the dummy:
   - every attack, Move Tech, thrown item and Remix Attack works as in a fight, with damage numbers;
   - the Remix meter is always full, also right after use;
   - thrown items come back at once;
   - the dummy can be staggered, never dies and recovers by itself.
   - Nothing done to it counts: no relic challenges, records, flasks or saved progress.
5. **Suggested shuffle.** A switch beside the dice on the loadout screen, remembered in the player's settings. Off: fully random as today. On: a build whose parts work together, still different on each press. It uses only what the player owns and respects slot rules.
6. **Keyword filter** on the loadout screen: show only moves with a chosen keyword (all keywords of the glossary that moves use). With the suggested shuffle on, a chosen keyword is also the theme of the build.
7. **Flamingo's chase** (`pop_float`, between her acts 2 and 3; done 2026-12-30, see "The parade" in 19) is only a walk. It becomes a platforming challenge like the goat's chase and the owl's bridge, in her own style. The owner has confirmed that the owl's bridge is right now: it is the model.
8. **Flamingo is a bit too easy.** Raise her to the level of the owl and the rat through her behaviour first, not only through health.
9. **The way to Mainstream Mantis.** When all eight standard bosses are beaten, another door appears in the Shrine, near the Venture gate, that leads to him. His fight is being designed with the owner.
