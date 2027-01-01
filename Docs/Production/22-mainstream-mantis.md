# Mainstream Mantis: "The Hitmaker"

Final boss. Every number is provisional. "Phase" for players is `Act` in code. He/him.
`BossIds.MainstreamMantis` ("Main"), **not** part of `BossIds.Standard`: he never counts as a rival, never appears in Venture. Scene `Main`, sound voice and sprites `mantis`. An original character: no real company, person, logo or lyric.

## What the owner decided (2026-12-30)

| Question | Answer |
|---|---|
| What he stands for | The industry: a slick mogul who takes every genre, sands off its soul and sells it. Polished chart pop |
| What he did to Funky | Stole his sound, put his own name on it, got famous with it |
| Main idea | He covers the bosses: polished versions of their signature attacks, plus moves of his own |
| Size | Seven acts, several arenas, a true final form |
| Look | Tall, thin mantis in a sharp white and gold suit cut like samurai armor, slicked antennae, dark glasses, gold records as shoulder plates |
| Weapon | Only his claws. The trident note of the GDD is dropped |
| Stolen sound in the fight | One late act in which he uses polished versions of Funky's five starting moves |
| Difficulty | Clearly the hardest boss, but fair |
| After a defeat | From the start, no checkpoint |
| Shrine when all eight are beaten | The eight rivals gather in support, the door to him appears behind them |
| Reward | All of it: the full set, a strong relic, and upgraded versions of Funky's five starting moves |
| Ending | Everyone jams: Funky takes his sound back, the eight join him on stage, skippable credits over the concert, main menu. Mantis can be rematched |

From the GDD: moves loosely based on the animal; the player can still customize in the Shrine before the fight; cutscene and credits are skippable. **Everything below is my proposal**, to be judged by playing.

## What makes him different
Everyone else has a style. **MANTIS HAS EVERYBODY'S.** Two languages, never mixed up:
- **His own: the stillness.** A real mantis does not move, sways a little like a leaf, and then the strike is over before you saw it. His own attacks begin with him going completely still, claws folded, one glint on the glasses. The glint is the warning, always the same time before the strike.
- **The covers.** Before a cover a gold record with the mark of the original boss flips up beside him. The danger looks and is answered like the original, so what the player learned pays off. Polished means: white and gold, perfectly even timing (no broken rhythm, no pause that fools: that was the soul), and at the end he adds a **hook**, one claw strike of his own. Knowing the original gets you through the cover; watching him gets you through the hook.
- He never sweats: until act 7 he is neat, brushes off his sleeve, checks his watch. In act 7 all of that is gone.
- Openings: after a cover he bows to the applause (`recover`). Long opening after each finale.
- Fair: one warning at a time per place, every blow has an answer, no unavoidable damage, nothing depends on hearing the music.

Palette: Ivory FFF8E7, Pearl E8E2D0, Gold FFC83D, Deep Gold B8862B, Mantis Green 7BC950 (skin, only at head, hands, legs), Dark Green 2F5D33, Glass 15151C, Champagne F5D9A0. Danger red FF3B30 stays the game's own. Shape language: circles and grooves of records, straight lapels, thin diagonals of the claws.

## Seven acts

| Act | Name | Place (layout id, width) | Entrance | Ends when |
|---|---|---|---|---|
| 1 | The Meeting: only his own moves; the player learns the stillness | Top-floor office (`main_office`, 28) | gate | health threshold |
| 2 | Greatest Hits, side A: covers of Goat, Hawk, Crowbain, Peacock | Award show stage (`main_awards`, 30) | the office wall is a stage set and swings open | health threshold |
| 3 | The Pressing Plant: a platforming chase. Presses stamp gold records out of a belt that runs the wrong way; he rides on the closing machines behind Funky, bored | `main_plant`, course about 35 s | Run through the right wall of the awards | the end of the course |
| 4 | Greatest Hits, side B: covers of Bamboo, Rat, Owl, Flamingo | Rooftop of the tower with billboards of himself (`main_roof`, 30) | freight lift | health threshold |
| 5 | Cover Version: he takes off the jacket and fights with **Funky's own five moves**, in the order of the combo. No platforms, no hazards, an empty white studio: a pure duel | `main_studio`, 24 | the billboard falls over them like a page | health threshold |
| 6 | Number One, short gimmick: the bars of a chart shoot up and drop like a level meter; he sits on top. Climb to number one and hit him, three times | `main_chart`, 26, vertical | the floor becomes the chart | three hits, or 30 s |
| 7 | Off the Record: the true form. The suit tears, four wings, both claws unfolded, the glasses break. Own moves, medleys of two covers, the longest act | the tower top, open sky (`main_finale`, 32) | Ignite | health 0 |

Health 7000 (the grown owl has about 3000; 4200 was the first idea and lasted only two and a half minutes). In this duel a flask refills for 450 damage dealt instead of 240, or the longest duel would also be the one with the most to drink. Approved after the bot series: 3 to 4, 1 and 0 wins of 4 for the 90, 65 and 25 percent player, won fights last 4 to 5 minutes. Numbers are provisional. **Since 0.17 he grows** (owner's request of 2026-12-31), see below.
Rule for act 3 as for every passage: a real challenge, different from goat, owl and flamingo in at least two ideas of movement (belt against the running direction, stamping presses on an even beat); one mistake is never the end; all nine Move Techs pass.

The plant as built (`PlantCourse`, `PlantLayout`, `PlantBuilder`, 168 units): belts push back at 2 units/s; the presses stamp every fourth beat of the song (157 BPM) and are a wall while they are down; trays on chains come toward Funky over two pits; records roll at him or drop in a beat; two claw strikes from behind have to be jumped. A mistake costs 5 health and he is carried to the next safe ground. The first press leaves out, once, the stamp that would meet whoever simply runs in, and comes down behind him instead. The course ends in a loading dock, where the lift of act 4 starts at once. He stands on a tray of the machines because his walk would slide at running speed. Numbers are provisional.

## Growth (0.17)
The owner wanted harder rematches and that Mantis gains from the beaten rivals like the others. The first meeting is always after eight rivals, so it is the hardest level; the rematch offers 0, 2, 4 and 7. Code: `MainstreamMantisBoss.Growth.cs`.
- Health: 2.5 % for each rival (others 4 %, he has so much already): 8400 at the first meeting instead of 7000.
- Twist (2): **encore**. After the hook one more blow of his own, the straight claw near him, the three lines further away. The bow comes after it and is as long as before.
- Ability (4): **medleys** already in act 4, not only in act 7.
- Passive (6): **royalties**, 15 % more damage, like his relic.
- Act 6, each level: records and surges come 15 % sooner, records roll 8 % faster.
- Act 6 since the third 0.17 test copy (owner: bolder bars, three times the records, no bar may block a record): every 2 s all bars but his go somewhere else, by up to 4.5 units, announced 0.8 s ahead. After a surge the way up may need the second jump (`SurgeReach`), at the start of a round it doesn't. A record hops from middle to middle and aims at where the bar will be (`MantisChart.Roll`).
- Test duels, wins of 4 before and after: 90 percent player 4 and 3, 65 percent player 4 and 2, 25 percent player 0 and 0. Rematches with the 65 percent player: 3, 4, 1 for the levels 0, 2, 4. Four duels each, so only a rough picture.
- Act 6 still costs the test player next to nothing. That stays a task for 0.18.

## Attacks (snake_case ids, clips `telegraph_<id>` and `attack_<id>`)

Own:

| Id | Acts | Telegraph / active (s) | What happens |
|---|---|---|---|
| sign_here | 1, 4, 7 | 0.55 / 0.4 | Still. Glint. One claw shoots out 6 units, straight. Jump or dodge through |
| fine_print | 1, 2, 7 | 0.6 / 1.3 | Three thin diagonal cuts hang in the air as lines, then all close at once. Stand in the gap |
| leaf_sway | 1, 5, 7 | 0.5 / 1.6 | Sways. If he is hit while swaying he is suddenly behind Funky and strikes. Leave him alone and he straightens his tie: open |
| pounce | 1, 2, 4, 7 | 0.6 / 1.1 | Leaps out of the picture, a marked spot follows and locks, lands with both claws; the claws close once more to both sides |
| exclusive_deal | 4, 7 | 0.8 / 2.2 | Contracts flutter down and stick to the floor; whoever stands on one is slowed (`ISlowable`), and he strikes there. One cut tears a contract |
| swarm | 7 | 0.9 / 2.4 | Opens the wings and crosses the arena four times, each lane marked before he uses it |
| final_cut | 7 | 1.3 / 3.6 | Everything: three glints in three places, then all three strikes in that order, a leap, and the claws close over the whole middle. Longest opening |

Covers (each ends with the hook, a short claw strike 0.6 s after the original's last beat, with its glint):

| Id | Act | Covers | Polished how |
|---|---|---|---|
| cover_goat | 2, 7 | Infernal Solo (the short burst of skulls) | golden records instead of skulls, evenly spaced |
| cover_hawk | 2, 7 | Neon Divebomb | ripples run out twice, same gap |
| cover_crow | 2, 7 | Bleeding Chorus | low, high, low without the pause that fooled everyone |
| cover_peacock | 2, 7 | Wub Display | pattern and its exact mirror image |
| cover_bamboo | 4, 7 | Mic Drop Avalanche | pulses and words; the words can be sent back as before |
| cover_rat | 4, 7 | Anarchy Crash | a gold record instead of the lid; two smaller blasts |
| cover_owl | 4, 7 | Bleeding Moon Slash | cross of light, twice, even timing |
| cover_flamingo | 4, 7 | Starlight Cascade | three waves in equal gaps |

Act 7 joins two covers of different answers into a **medley** (one from side A, one from side B), never two that need Funky in two places at once; the allowed pairs are a table that a test checks.
Which covers come is drawn so that each boss is heard at least once in his act before any repeats.

Act 5, his versions of Funky's moves (`stolen_quick_draw`, `stolen_rake`, `stolen_banana_boogie`, `stolen_cyclone`, `stolen_execution`): always in that order, as Funky's own combo; reach, rhythm and look like Funky's, in white and gold, without the wild parts. The player knows the timing from their own hands. If all five miss, he is long open. Funky's own starting moves hit him 25 % harder in this act: the original beats the copy.

## The Shrine before the fight
- All eight beaten (`GameProgress`): the next visit plays a short, skippable scene once: the eight samurai arrive one after another, light changes to warm gold dusk, the door appears behind them. Remembered in the save.
- From then on the rivals stay in the Shrine, idle, each with one line on click (dialogue never advances by itself). They stand clear of all devices and the practice dummy. The rivals and the light are the "changed Shrine" of the GDD; all devices work as before.
- The door is a `ShrineSpot` ("Face the Mantis"), near the Venture gate. It never shows before all eight are beaten.
- Rematch: from the arcade cabinet after his defeat, with the same four levels as everybody (since 0.17).

## Rewards

1. **The full set.** Emblem "Mantis"; five remixes `mantis_remix.<id>`, Funky as praying mantis gone wild: stillness, then too fast to see. Opener Sign Here, Groove Fine Print, Chorus Leaf Sway, Solo Swarm, Closer Final Cut. Move Tech **Stand Still** (`tech.stand_still`): he freezes for 0.35 s; a blow that lands then goes through a leaf and he strikes from behind (must differ from Parry: nothing is negated by timing on the blow, he changes place). Remix Attack **Greatest Hits**: one beat from each of the eight. Off-hand **Gold Record**. Outfit **Hitmaker**. Build bonus: proposal follows with the set; it may not be stagger (Bamboo's).
2. **A strong relic**, given at once, no challenge. Proposal **Royalties**: moves of three or more different bosses in the combo: 15 % more damage; no build bonus counts more than two moves.
3. **Funky's true style:** upgraded versions of his five starting moves, extra entries in the loadout with Funky as owner (`funky.true.<id>`). The old ones stay. Same idea and timing, one more beat each, his magenta and gold.

## Ending
Mantis falls, the stolen record breaks and Funky's song comes out of it. The eight join him on a stage, one instrument each; Funky plays. Credits roll over the concert, any key asks to skip, then the main menu. The save marks him as beaten first, so skipping or quitting loses nothing.

Built as scene `Ending` (`EndingDirector`, menu "Funky Monkey/Rebuild Ending"). `EncounterSession` saves the win, then leads there after every victory until the concert was heard to its end or skipped (`endingSeen` in the save); afterwards to the Shrine. Leaving by the pause menu does not count as seen. Everything on stage follows the beat table of the recording in `EndingSong` (its tempo drifts between 106 and 108): Funky alone, one rival every four beats from beat 16, full lights at 48, credits from 52 to 292, last picture at 296. Texts are in `CreditsText`, which the credits page of the title uses too. Holding any key for a second skips; Escape pauses.

## Order of work
1. Character art (all clips of acts 1, 2, 5 first), office and award stage, `MainstreamMantisBoss` with act 1 and 2, the door and the gathering.
2. Acts 3 to 5. 3. Acts 6 and 7, tuning with the bots. 4. Rewards. 5. Ending, credits, rematch, showcase, music.
Each step is tested and looked at before the next. A public build never has a door that leads to an unfinished fight.

## Audio
Chart pop, 118 to 122 BPM, major, flawless and a little empty: clean claps, pitch-perfect "oh" choir, everything in its place. Each cover quotes the instrument of its boss. Act 5: Funky's groove played stiff. Act 7: the polish cracks, distorted. Suno songs where they are better than ours; `sfx.mantis.*` like the other bosses.

Songs (made with Suno, in the project since 2026-12-30): `music.main.meeting`, `.hits_a`, `.plant`, `.hits_b`, `.cover`, `.chart`, `.finale`, `.credits` (plays once, 2:57, clear ending). `.lounge` is synthesized. His songs go on a record of his own in the jukebox once he is beaten.

## Code contracts (written first; owners may not rename them)
- `BossIds.MainstreamMantis = "Main"`, not in `BossIds.Standard`. `GameProgress` records him separately where it lists standard bosses: he may be cleared, recorded, rematched and rewarded, but `Rivals` never counts him as a rival of others. He himself counts all of them. `GameProgress.MantisUnlocked`: all of `BossIds.Standard` are cleared.
- Scene `Main`; `MainstreamMantisBoss` (partial class: `.cs` own attacks, `.Covers.cs`, `.Stolen.cs`, `.Finale.cs`), `MainstreamMantisContent`, hazard prefixes `mantis_*`, events in `GameEvents` prefixed `Mantis`.
- Act constants `MeetingAct = 1 ... FinaleAct = 7`. Stages as in the other scenes (`BossStages`); act 3 is a course, act 6 is climbed.
- `mantis_remix.<sign_here|fine_print|leaf_sway|swarm|final_cut>`, `tech.stand_still`, `special.mantis`, `hand.gold_record`, outfit `hitmaker`, relic `royalties`, `funky.true.<quick_draw|rake|banana_boogie|cyclone|execution>`.
- Songs: `music.main.lounge`, `.meeting`, `.hits_a`, `.plant`, `.hits_b`, `.cover`, `.chart`, `.finale`, `.credits`. A missing song falls back to an existing one without an error.
