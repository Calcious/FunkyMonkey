# Status: all eight standard bosses (Metal Goat, Synth Hawk, Kurt Crowbain, Bass Peacock, MC Bamboo, Punk Rat, Emo Owl, Electro Pop Flamingo) and the final boss, Mainstream Mantis

## Play it
- Built game: `Builds/Windows/FunkyMonkey.exe` (not in git; rebuild with menu Funky Monkey > Build Windows Player).
- In Unity: open `Assets/Scenes/MainMenu.unity` and press Play.
- The button list lives in `Assets/Scripts/UI/Shared/ControlsGuide.cs` and feeds the Controls screen and every on-screen hint. A test checks it against the real bindings.

## Added in 0.17 (requested 2026-12-31)

- One button draws and sheathes the katana; the blade stays out in duels. Spec: `28-the-drawn-sword.md`. He carries it on his shoulder. All ten katanas have their own flourish, a thin light follows the swings, and the aura of a boss who can't be hurt is calmer.
- `OutfitLibrary` loads one outfit at a time (`Assets/Resources/Outfits`); the closet shows small mirror sets.
- `CharacterArtImporter.ImportAll` resets the pivots of 8 files in `goat/fx` and `pop/fx`: restore them from git after using it.
- Tab and View open the loadout. Mainstream Mantis grows with every beaten rival, has four rematch levels, and act 6 has bar surges and three times the records (`22-mainstream-mantis.md`). Every boss is wholly in the picture at the first meeting.
- The owner has not commented on: Execution ending in the sheath, and both sounds. View and the right stick are untested on a real gamepad.

## Added in 0.16 (requested 2026-12-31)

- The blade is in plain sight in every swing: `BladeView` draws it, `SwingHold` keeps it out for a moment at the end of a swing, `KatanaTrail` and `SlashArc.shader` let the slash follow the blade. The slash color belongs to the move (its boss), the blade to the katana. Timing, reach, damage and hitstop are those of 0.15 and are locked by the owner. Setting `BladeView.Look` to `BladeLook.One` in a test shows the old look for a comparison.
- Moves that show no sword at a blow, on purpose: Anarchy, Silent Wing, the last blow of Final Goodbye.
- Katana wheel: smaller, with a close-up when Funky steps up to it. The katana he carries leaves an outline on the wheel. Details: `26-katanas-and-outfits.md`.
- Tests: `Tools/test.sh changed|full|extra duels`, two Unity runs at a time, one plan that names every test class. Spec: `27-testing.md`.
- From here on an update has one theme and stays small.
- Next, 0.17: drawing and sheathing the katana. Not in 0.16.

## Added in 0.15 (requested 2026-12-30)

- Katanas: ten, one per boss and Funky's own, one bonus each. Outfits: one bonus each. Spec and numbers: `26-katanas-and-outfits.md`. Rules: `Katanas`, `OutfitBonuses`, `BuildTotals`; save version 7. In the hand: `KatanaInHand`, `KatanaOnPicture`, `KatanaTrail`. A new katana picture needs the two commands named in the spec.
- Shrine: the katana wheel (`KatanaRack`, `KatanaScreen`), the room is 10 units longer.
- Remix Attacks: ten performances with a frozen boss, twice the average damage, Funky Explosion from the start. Spec: `24-remix-performances.md`. The meter is locked at 100%. What the end of an act cuts off arrives in the next act (`RemixAttacks.CarryLimit`, `CarryDelay`; rule in `BossController`); a mark at the boss's bar shows that something is on its way.
- Finishing screens: one show per rank. Spec: `25-finishing-screens.md`.
- Sound: throws, performances, finishers, wheel, and a limiter that only touches peaks above -1 dBFS.
- Build: LZ4HC compression and leaner imports, about 364 MB installed instead of 5 GB.
- Trailer: `Tools/TrailerForge` (README there) and the explicit tests in `Assets/Tests/PlayMode/Trailer`.
- Art made with Retro Diffusion: the katanas (`Tools/CharacterForge/katanas`) and the wheel (`Tools/EnvironmentForge/sources`).
- Open for the owner: all numbers; act 4 of MC Bamboo and Synth Hawk may feel short after a Remix Attack; whether the credits name the font sources (the AI tools are named since 0.15). A physical gamepad was never tried.

## Added in 0.14 (requested 2026-12-30)

- Mainstream Mantis, seven acts, designed from the owner's answers. Spec: `22-mainstream-mantis.md`. Rules: `MainstreamMantisBoss`, `MantisChart` (act 6), `PlantCourse` (act 3), numbers: `MainstreamMantisContent`. Scene `Main`. Rewards: five remixes, five true versions of the starting moves, Move Tech `StandStillTech`, Remix Attack Greatest Hits, off-hand Gold Record, relic Royalties, outfit Hitmaker. No practice levels in rematches.
- With all eight beaten, the rivals gather at the Shrine once (`ShrineGathering`, save field `gatheringSeen`) and the door "Face the Mantis" stays. Both need `Main` in the build list; a build must never have a door to an unfinished fight.
- Ending: scene `Ending` (`EndingDirector`, `EndingSong`). It follows every victory over the Mantis until it was watched or skipped once (`endingSeen`). Texts: `CreditsText`.
- Tutorial: scene `Tutorial`, spec `23-tutorial.md`. It runs on lent progress (`GameProgress.BeginSandbox`) and never writes the save.
- Shrine: practice dummy (`PracticeDummy`), nearest device speaks (`ShrineSpot`), wider terrace. Loadout: suggested shuffle and keyword filter. Spec: `21-practice-dice-and-door.md`.
- Flasks: hitting the boss refills up to one flask as often as needed; with Extra Refill up to two.
- Electro Pop Flamingo: harder, and the float ride is a chase (`ParadeCourse`, `ParadeLayout`, `ParadeBuilder`).
- Every boss has a gate riff of his own. Suno songs: see `Songs.Recorded` in SoundForge.
- Open for the owner: names and numbers of the Mantis rewards, all rival lines at the Shrine, the band credits, the tutorial's texts, whether the credits name the music and font sources.

## Added in 0.13 (requested 2026-12-29)

- Electro Pop Flamingo, five acts. Spec: `19-electro-pop-flamingo.md`. Rules: `ElectroPopFlamingoBoss`, `DanceFloor`, `PopHologram`, numbers: `ElectroPopFlamingoContent`. Scene `Pop`. Move Tech `SpotlightStepTech`. Outfit: Headliner. Off-hand: Glow Sticks. Remix Attack: Costume Change.
- All eight standard bosses can be fought. A boss can now meet seven beaten rivals. The final boss is not designed; nothing about him is approved.
- Clarity and Shrine requests: `20-clarity-and-shrine.md`. Glossary (`Glossary`, keywords in texts, card with the mouse or T / RB), `DamageNumbers`, own devices for music, relics and rematches (the gate is now at x 34.5), equip all five moves of one emblem, relic Siphon.
- Rematches: `RematchHeat` chooses how many rivals a boss is treated as having met (0, 2, 4, 7). Best runs are kept per level (`DuelRecord.steps`). Boss intros play before rematches unless switched off at the cabinet.
- Emo Owl: the bridge is a chase now (`BridgeCourse`, `BridgeLayout`, `BridgeBuilder`). It never pushes faster than Funky runs, and one mistake is never the end. His remix sounds start with the move.
- Remix Attacks: all of them deal damage, 25% more than before. Dear Diary sends six feathers after the boss.
- Main menu picture: bosses as they look in the game, Funky's face above them. Accepted by the owner for now; do not change it unasked.
- Music: title, `punk.duel`, `punk.riot`, `metal.chase` and `rap.cypher` come from Suno (`Songs.Recorded` in SoundForge; `render` leaves them alone).
- Open for the owner: the Spotlight bonus, Glow Sticks, the extra of Costume Change, Headliner, the challenge of Siphon (15,000 damage), Famous Last Words and the song title "The Falling Bridge" are proposals.

## Added in 0.12 (requested 2026-12-29)

- Emo Owl, five acts. Spec: `18-emo-owl.md`. Rules: `EmoOwlBoss`, `BelfryBell`, numbers: `EmoOwlContent`. Scene `Emo`. Move Tech `ShadowGlideTech`. Outfit: Nocturne. Off-hand: Raven Quill. Remix Attack: Dear Diary. Set bonus: Long Pause.
- With seven bosses, a boss can now meet six beaten rivals, so the last step of growth can be reached in play.
- Punk Rat: arms redrawn, bins with wider blasts and individual fuses, trash thrown while he hides, the last catch blows a hole down to the sewer. Scurry: one press, three dashes.
- Main menu: Funky's face in front of the gold record, all eight bosses around him in their entrance poses, everybody on a loop (`Tools/TitleForge`; run it again when a boss figure in `Tools/RemixForge` changes). The New Game story has matching pictures. Buttons with a visible plate; the whole button lights up.
- Remix Attacks do not reach a boss in the belfry or the bins act, but thrown things and poison do once he is exposed (`IFoe.CanBeReached`).
- Open for the owner: Long Pause, Raven Quill, Dear Diary (heals half of the health lost in the last 8 s) and Nocturne are proposals. Known gap: a late cut of a cancelled Final Goodbye does not carry the "Call" bonus and is not repeated by an echo.

## Added in 0.11 (owner approved all three, 2026-12-29)
- Design: `17-growing-bosses-offhand-walls.md`.
- Wall moves: `PlayerController.Wall`, numbers in `PlayerTuning`. Not a Move Tech. No climbs in the passages yet.
- Off-hand: `OffHands` (table), `PlayerController.OffHand`, `OffHandThrow`. Input action `Offhand`. Save version 6. Every new boss needs one, with an icon, picture and sounds.
  - Thrown hits (`DamageInfo.Thrown`) do not count for relic challenges, for greed, for the words of MC Bamboo or in the trash cans.
- Growing bosses: `BossGrowth`, `BossController.Grow`, one `OnGrown` per boss. Every new boss needs a twist, an ability and his passive.
  - The third step needs six beaten rivals; reachable since 0.12.
  - The game never says what changed, and neither may the patch notes.
- Tests: `OffHandAndWallTests`, `GrowthEarlyBossesTests`, `GrowthLateBossesTests`, `GrownTourTests` (pictures), `BotDuel.Grown`.

## Added in 0.10 (owner requests, 2026-12-29)
- Punk Rat, five acts. Spec: `12-punk-rat.md`. Rules: `PunkRatBoss`, numbers: `PunkRatContent`. Scene `Punk`. Move Tech `ScurryTech`. Outfit: Riot Gear.
  - **His bonus, Underdog, is a proposal the owner has not confirmed** (each rat move up to 5% damage as health falls).
- Remix systems: request in `13-remix-systems-request.md`, design in `14-remix-systems.md`. `ComboFlow` (Volume, Tempo, Discord, 35 attributes), `BuildConfigs`, `RemixPerformance` with `RemixCinema`, Funky's balance (player stagger), relics Remix Special, Risky Recovery and Steady Feet, dice and ten saved combos. Every new boss needs a Remix Attack, five attributes and blows that stagger.
- Travel and showcases: `16-travel-and-intros.md`. `BossStages` and `Passage` move everybody through a passage; no phase change covers the screen any more. `BossShowcase` plays before a boss scene loads, from Venture and from the jukebox. `RunSign` is the arrow.
- Title menu: a strip of `UiTab` along the bottom.
- Greed is answered (hawk, crow, panda): three different moves in one opening and the boss replies at once with `BossDefinition.answerId`, if it is ready. `patience` 0 turns it off. A move with many hits counts once, echoes never.
  - Hawk: blinks behind Funky and cuts; a line of light on Funky every few seconds in acts 4 and 5. Crow: Feedback; echoes repeat once more from act 4. Panda: Flow State; speakers send low booms from act 4.
- Tests: `PunkRatRulesTests`, `PunkRatTests`, `BossGreedTests`, `SceneTourTests` (pictures of all showcases, Remix scenes and loadout screens), `BotDuel.Punk*`.

## Added in 0.9 (owner requests, 2026-12-29)
- MC Bamboo, five acts. Spec: `11-mc-bamboo.md`. Rules: `McBambooBoss`, numbers: `McBambooContent`. Scene `Rap`, built by `SceneAssembler.BuildRap`.
  - Words are hazards that can be struck (`BossHazardKind.Word`): they fly back, hurt him and unbalance him. Six answers in the Cypher (act 2) end it early and he starts act 3 staggered.
  - Flow State: he listens (`IsListening`). Striking him then does nothing and brings `flow_answer`; leaving him alone opens him.
  - Night Express (act 3): signals come at low or high height, announced by a bell and an outline at the screen edge.
  - `LivingWall` (graffiti that lights up) and `PassingTrain` are scenery only.
- Bonus (owner decision: stagger): each Bamboo move adds 8% stagger to every attack. The amount is provisional. The Move Tech does not count.
- His remixes: Flow State evades, Bar Breaker vaults over the boss and strikes from behind, Freestyle picks one of three routines and never the same twice in a row (`MoveDefinition.routines`; routines are never offered in the loadout, `MoveIds.Shown` maps them back).
- Difficulty (owner decision): bosses can be fought in any order, so none is meant to be harder because it came later. Aim for the same level; the owner revisits this once all fights exist. He finds all of them a bit too easy for now, partly because of the three flasks, and plans to raise them together. Nothing is changed for that yet.
- `ParryTech`: 0.2 s window. Success stops the blow, unbalances the boss, and the next attack within 1.4 s staggers twice as much. No Groove gain: that part of the design is not approved.
- Shrine jukebox (was "Boss Select"): Rematch or Listen. `TrackCatalog` lists the songs of each boss; a new boss needs an entry. Only beaten bosses are shown.
- Outfit: Golden Era.
- Tests: `McBambooRulesTests`, `McBambooTests`, `BotDuel.Rap*`.

## Added in 0.8 (owner requests, 2026-12-29)
- Bass Peacock, five acts. Spec: `10-bass-peacock.md`. Rules: `BassPeacockBoss`, numbers: `BassPeacockContent`. Scene `Dub`, built by `SceneAssembler.BuildDub`.
  - `StagedBoss`: what Kurt and Bass Peacock share (the untouchable show act, the leap onto Funky, the way between places).
  - Hazards `BarTall` and `BarLow` are the equalizer: tall ones are stepped around, low ones jumped.
  - `BassPad`: throws whoever stands on it (`ILaunchable`), then rests.
- His remixes are built upside down (owner asked for movesets that differ): longest move first, shortest last. `MoveDefinition.returns`, `flies`, `diveTime` and `diveSpeed` are new. `BassLeapTech`: internal id `tech.bass_leap`, shown as "Bass Drop".
- Showtime (owner decision): each peacock move adds 1% damage per second without being hit, up to 5 seconds. The Move Tech does not count.
- Kurt Crowbain bonus is an echo now (owner decision): 2% chance per crow move that any move repeats itself (`AttackEcho`). An echo never echoes and does not count as a second Closer.
- Stagger is shown now: bar under the boss health, burst, stars, word and sounds. Owner decision: stagger will be the MC Bamboo bonus. Do not give it to another boss.
- Relic Stagger Power (owner set +20% stagger, -30% damage). Name and challenge (hit staggered bosses 100 times) are provisional.
- Outfit: Main Stage.
- Tests: `BassPeacockRulesTests`, `BassPeacockTests`, `BotDuel.Dub*`.

## Added in 0.7 (owner requests, 2026-12-28)
- Kurt Crowbain, five acts. Spec: `09-kurt-crowbain.md`. Rules: `KurtCrowbainBoss`, numbers: `KurtCrowbainContent`. Scene `Grunge`, built by `SceneAssembler.BuildGrunge`.
  - Echoes are hazards (`EchoCut`, `EchoSlam`) with a warning, a short strike and a harmless fade (`BossHazardSpec.Fade`).
  - Feedback: `BossController.DamageShare` lets a boss swallow part of a blow; the ring hazard grows with it.
  - `CollapsingPlatform`: one-way platform that shakes, falls and returns. `StageEntrance.Drain`: the place turns into another picture without moving anybody. `ISlowable`: run slower for a moment.
- Crowbain remixes and `ShoulderRushTech` (armor, no evasion, attack straight out of it). Bonus per Crowbain move was 8% more stagger; replaced in 0.8. Outfit: Flannel Drifter.
- Synth Hawk bonus is attack speed now (owner decision): each hawk move adds 2% per combo step, so five give +10, 20, 30, 40 and 50%. `BuildBonuses.SpeedAt`. The recharge bonus is kept in code, unused.
- Dialogue never advances by itself (owner decision). Click, Enter, Space or gamepad A.
- Down drops through one-way platforms, one per press, never through the ground (`PlayerController.TryDrop`).
- Relics: Extra Refill, Attack Armor, Air Power. The owner set the effects; names and challenges (30 flasks drunk, 25 staggers, 150 hits in the air) are provisional.
- Tests: `KurtCrowbainRulesTests`, `KurtCrowbainTests`, `BotDuel.Crow*`.

## Added in 0.6 (owner requests, 2026-12-28)
- Synth Hawk, five acts. Spec: `08-synth-hawk.md`. Rules: `SynthHawkBoss`, numbers: `SynthHawkContent`. Scene `Synth` (replaces the empty prototype scene of that name), built by `SceneAssembler.BuildSynth`; `BuildDuel` holds what every boss scene shares.
  - `BossStage.entrance`: Fall and Launch sweep `wreck_glass` up or down the screen. `ScrollingLayer` streams the city past the lift.
  - Wide light (columns, lanes, lightning, beam) is drawn behind the fighters. Attacks made only of light show a glint on him; the danger marks itself.
- Hawk remixes and `PhaseShiftTech` (4 units, eight directions, no attack). Bonus per hawk move: 8% faster Move Tech recharge (provisional, not confirmed by the owner).
- Relics: `Core/Relics.cs` is one entry per relic; `RelicScreen`, `RelicToast`. Save version 4 counts challenges over every fight, lost ones included. Targets are provisional: 100 Closers (Poison), 10 flasks earned back (Health Regen), 100 perfect dodges (Movement Speed).
- Closet: Tour Shirt (Metal Goat) and Neon Rider (Synth Hawk), greyed out until earned (`OutfitIds.BossOf`).
- Build bonuses have a pie (`BonusPie`, `UiPie`). Emblem flashes are 25% smaller. Criticals throw confetti and a shockwave instead of a word.
- Iron Guard: the charged hit lasts 1.25 s, with an aura and a burst.
- Fullscreen: `DisplaySettings` applies the player's choice at every start; default on.
- Loadout: choosing a move locks its slot (`UiControl.IgnoresHover`).
- Tests: `SynthHawkRulesTests`, `RelicTests`, `SynthHawkTests` (every attack photographed), `BotDuel.Hawk*`.

## Added in 0.5 (owner requests, 2026-12-28)
- Build bonuses: one rule per move owner in `BuildBonuses.Rules`, words in `BonusText`, shown by `BonusPanel` in the loadout. The Move Tech does not count. Numbers provisional.
  - Funky: 1% critical chance per combo move. Critical = double damage (not stagger), rolled once per move for all its hits, on any owner's move.
  - Metal Goat: 5% less damage from the boss and 10% less from the stage, per combo move. A hit uses one or the other, never both: `DamageInfo.FromStage` marks fire, traps, waves and anything thrown.
  - The panel shows three owners with two lines each, or up to six in one line each. A combo has five moves, so at most five owners.
- Fire lanes (Hellgate): flat grille and dashed edges instead of flames that read as spikes. The second set is marked only once the first erupts, so unmarked floor is safe. Eruption times are unchanged.
- `BossStage.entrance`: Curtain (act 4, the archway), Wreckage (act 3) or Ignite (act 5, nobody is moved or loses control).
- `mark_funky`: large emblem for his own moves, through `MoveStyles.MarkOf`.
- Iron Guard: next attack staggers 7.5x (was 2.5x).

## Added in 0.4 (owner requests, 2026-12-28)
- Metal Goat remixes: five moves and Iron Guard, learned on the first win (`GameProgress.Knows`). Spec and numbers: `07-metal-goat-remixes.md`.
- Which boss a move is from: `MoveIds.BossOf`. World effects use `MoveStyles`, menus and HUD use `MoveBrand`, sounds use `AudioRoutes.Remix`. A new boss needs an entry in each.
- Damage: axe hits (cleave, hammer, tempest, apocalypse) up 25%. Everything the stage throws was halved. Horns, stage dive and the stampede itself are unchanged, because they are his body.
- Flask comeback: with no flasks left, 240 damage dealt earns one, once per fight (`PlayerVitals.flaskEarnDamage`, `maxEarnedFlasks`).
- Stats: flasks regained and perfect dodges. A dodge counts once however long the swing is. Neither changes the grade.
- Outfits: `OutfitLibrary` (Resources), saved in progress, worn through the Shrine closet. Looks only. CharacterForge draws every clip in each `FunkyLook`.
- Boss Select is `RematchScreen`, over the Shrine. The Venture board no longer has a rematch mode.

## Added in 0.3 (owner requests, 2026-12-28)
- Metal Goat has five acts. Spec: `06-metal-goat-five-phases.md`. Rules: `MetalGoatBoss`, numbers: `MetalGoatContent`.
  - Moving between places: `BossStages` (one entry per act). Any boss can use it.
  - Act 3: `ChaseCourse` + `ChaseObstacle`, laid out by `ChaseBuilder` as distances along the run. `SceneAssembler.ChaseDirection` mirrors the whole hallway (-1: Funky runs left, the goat comes from the right).
  - Hazards are data: `BossHazardPool.art` has the pictures per kind (skull, shockwave, spike, pillar, wave, meteor, flame).
- Double jump: `PlayerTuning.airJumps`, `airJumpVelocity`. Comes back on landing.
- Boss Select in the Shrine (jukebox, x 16). A rematch grants nothing new.
- Funky: maroon fur, dark glasses over both eyes. Title dots removed.
- Grades: `DuelTracker` counts, `DuelGrading` scores, `GameProgress.RecordDuel` saves (save version 3, older saves load). All numbers provisional:
  - Start at 100. Minus 3 per hit, 6 per flask, 1 per 5 s over the boss's target time (at most 25). S from 90, A from 75, B from 55, otherwise C.
  - Target time is `BossDefinition.targetSeconds` (Metal Goat 300). Losses get no grade but are counted. A paused game does not run the clock.
  - Best run = highest score, ties go to the faster. New Game erases records with the rest of the save.
- Records: `RecordsScreen` (title, Shrine pause menu); best rank also on the boss board.
- `LocationLabel` names the place in every playable scene. Names of the new places are working titles (`SceneAssembler`, `displayName`).
- Option "Combo name pop-ups": `GameplaySettings.ComboCallouts`.
- `FiveActTests` plays acts 3 to 5 in the real scene. `BotDuel` reports per act.

## Added in 0.2 (owner requests, 2026-12-28)
- Funky redesigned (straw hat, mane, prayer beads, taller, sly) and animated like a monkey; the goat moves like a goat.
- Double-tap dash (`Player/DoubleTap.cs`), D-pad movement, "Hold to attack" option.
- Retry after defeat: `SceneFlow.Load(scene, startInArena: true)`; skips the green room and dialogue.
- Controls and Patch Notes screens, heal and dash key hints, combo callouts (`MoveCallout`), moving title.
- Boss cannot be hurt: `ShieldFx` around the boss and a chained health bar (`UiBarLock`). Both read `BossController.IsInvulnerable`, so new bosses get them for free.
- Stronger swings, hits and damage. Strengths are inspector fields on `PresentationRoot`, `ScreenEdgeFx`, `ShieldFx` and `HitReact`.

## Patch notes
Player-facing notes are in `Assets/Resources/PatchNotes.txt`, newest first. Add to them with every update, in plain language; keep technical detail here.
Format: `# version | title | date`, `> summary`, `## section`, `- bullet`.

## Unlocks: decided and open
- Decided: a beaten boss teaches Funky his own remix of that boss's style, not the boss's move. Locked ones show greyed out in the loadout.
- Open: the design document's "List of Attacks" is empty, so names come from the attack lists in CLAUDE.md (one per combo slot). Four sets are built; the other four show "Unknown remix".
- Open: the document says players may put moves in any order; CLAUDE.md says "eligible" slots. Today each starting move fits only its own slot.

## Testing
How to run the tests: `27-testing.md`. `Tools/verify.sh` rebuilds content and scenes and runs them all. `JourneyTests` plays the real scenes with a simulated keyboard.
`BotDuel` (category Balance, run on request) is a rough difficulty probe.

## Not verified
- No real gamepad has been tried. Sound changes were not listened to.
- Holding one direction while double-tapping the opposite key can dash in the held direction.

## Rebuilding scenes
Funky Monkey > Rebuild Content And Scenes replaces MainMenu, Hub, LevelSelect and the four boss scenes, all boss data and the effect library.
Hand edits to those are lost. Change the layouts, `MetalGoatContent.cs`, `SynthHawkContent.cs` or `SceneAssembler.cs` instead.

## Behaviour kept or assumed until decided
- Beaten bosses stay locked on the Venture board; the Shrine jukebox is the way back to them.
- Flasks do not refill between acts, and a retry starts at act 1. Both are open questions now that the fight is longer.
- Flasks refill at the start of each attempt. All combat numbers are provisional.
- The four other bosses show "Not ready yet". Their prototype scenes are kept but are out of the build list.
- Prototype scripts are kept. Removing them is part of M5.
