# Tutorial: "Stylish for Beginners" (owner's request of 2026-12-30)

The owner: "create a 'Tutorial' accessible from the main menu -- this would be an independent scenario that walks the player through all the systems ... feel free to play with how this tutorial is presented". Everything below is my proposal; he gives feedback after playing.

## Idea
Funky's own mix tape. A tape deck stands in an old rehearsal room; every lesson is a track on it. Funky speaks on the tape himself, short and dry. The sparring partner is the practice dummy with the afro, here on a rail, with a foam mallet, so it can also swing. The room is taken apart and rebuilt for each track (platforms slide in, a wall rolls up), in view, without fades.

## Rules
- **Learn by doing.** A track shows one goal in one short line with the real key of the device in use, and is done when the player has done it (two or three times where it matters). At most two short lines of speech before the player may act; dialogue advances by click as everywhere, but never stops the hands during a task.
- **Never stuck, never punished.** Health never reaches zero (at the last bit the tape rewinds a few seconds: "Again, from the top"). If somebody struggles for 20 s, one more precise hint appears.
- **Skip freely.** Pause offers: skip this track, choose a track, back to the main menu. The track list shows what was done. Finished tracks are remembered (player settings, not the save).
- **Independent.** It never reads or writes game progress: loadout, relics, records, challenges, unlocks, flasks and "Continue" are exactly as before, also after a crash or quit in the middle. It works without a save. Everything a lesson needs is lent for that lesson, and Funky says that it is lent.
- Every button, name and number comes from the game's own sources (ControlsGuide, Glossary, tuning), so the text cannot go out of date. Glossary words light up as elsewhere.
- About 8 to 10 minutes when played through; each track under a minute, the last one longer.

## Tracks

Side A, "The basics":
1. **Walk the Walk**: move, jump, double jump, drop through a platform, hang on a wall and jump off it: a tiny course to the first cassette.
2. **Five-Part Harmony**: the five steps of the combo with one button, their names lighting up; then the same by holding the button; what happens when a combo is dropped.
3. **Not the Face**: the dummy swings. First only read the warning, then dodge through it with the Move Tech, dodge out of an attack, and see the recharge ring.
4. **Refreshments**: get hurt a little, drink a flask, then with none left refill one by attacking.
5. **Off Balance**: the stagger bar: stagger the dummy and use the opening; then the same for Funky's own balance.

Side B, "The good stuff":
6. **Other Hand**: throw in the middle of a combo; sword moves bring the throws back.
7. **The Big One**: fill the Remix Meter, then use the Remix Attack.
8. **Turn It Up**: Volume, Tempo and Discord on lent moves: build it, see it, spend it.
9. **Make It Yours**: the loadout: put a lent boss move into a slot, see the build bonus change, try it at once. Then the dice.
10. **Borrowed Steps**: three lent Move Techs of clearly different feel, tried one after another.
11. **House Tour**: what waits in the Shrine: relics (wear a lent one and feel its gain and its price), rematches, jukebox, closet, glossary; then a few swings with the lent goat katana (one per beaten boss, one bonus each, on the record wheel in the Shrine). Short, on a small model of the Shrine.
12. **Showtime**: a real little duel: gate, title, a dummy dressed as a samurai with three acts and five readable attacks, everything the player has learned in play, a grade at the end. Losing only means again. Then: "That's the whole tape. Now go be somebody." New Game / Continue / main menu.

## Where it lives
Main menu: "Tutorial" directly after New Game / Continue. The menu picture stays as it is. On a first start without a save nothing is forced; the button is simply there. Scene `Tutorial`, own controller, tracks as separate small classes with goals that tests can fulfil.
Music: `music.tutorial` (relaxed, tape hiss) and the duel; until there is a song, reuse `music.select`.

## As built

- Scene `Tutorial` (`SceneAssembler.BuildTutorial`, menu "Funky Monkey/Rebuild Tutorial"). Code in `Assets/Scripts/Tutorial`: `TutorialDirector` runs the tape, `SideA.cs` and `SideB.cs` hold the twelve tracks, `TutorialRoom` moves the pieces, `TutorialUi` and `UI/Screens/Tutorial*.cs` show it.
- Independence: `GameProgress.BeginSandbox` lays lent progress over the real one, and nothing can be written until `EndSandbox`. The director begins in Awake and ends in OnDestroy; New Game and Continue end it as well. Finished tracks are in PlayerPrefs (`tutorial.tracksDone`).
- Nobody falls: `PlayerVitals.LeastHealth`. At the last bit of health the tape rewinds and only the current step (or the act of the duel) starts over.
- Provisional numbers: `TutorialDummy.Fill`, `ShowtimeDummy.Fill` (1300 health, three acts, five attacks) and the constants on top of each track.
- Tests: `TutorialRulesTests` (EditMode), `TutorialTests` with `TapePilot` (PlayMode; pictures in `Logs/shots/play/TU_*`).
