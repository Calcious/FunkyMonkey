# SoundForge

Synthesizes every sound in the game. No samples and no packages: strings, drums, brass, amps and rooms are all code.

| Command (from the repository root) | Does |
|---|---|
| `dotnet run -c Release --project Tools/SoundForge -- render` | Writes all WAV files to `Assets/Audio` (about half a minute) |
| `... -- render music.title` | Renders only ids starting with the given text |
| `... -- analyze [id-prefix]` | Checks peaks, loudness, DC, loop seams, spectrum, rhythm and key |
| `... -- selftest` | Checks that every pitched instrument is in tune |

Then in Unity run **Funky Monkey > Content > Build Audio** to refresh import settings and `Resources/AudioLibrary`.

- `Songs.cs`, `Songs.Goat.cs`, `Songs.Hawk.cs`, `Songs.Crow.cs`, `Songs.Dub.cs`, `Songs.Rap.cs`, `Songs.Punk.cs`, `Songs.Owl.cs`, `Songs.Bridge.cs`, `Songs.Pop.cs`: the compositions. Notes are text: `step:NOTE:length` plus flags, 16 steps a bar (see `Track.cs`).
- `Sfx.cs`: effects and ambience. Seeds follow list order, so add new effects after the existing ones. A file named `id_1.wav`, `id_2.wav` is a variation of `id`.
- `Sfx.Hawk.cs`: Synth Hawk, the remixes of his moves, critical hit, relic, guard release and rain. It has its own seeds, so it never changes older files.
- `Sfx.Crow.cs`: Kurt Crowbain, the remixes of his moves, the garage door and the sea. Own seeds. Render his sounds with `sfx.crow.` (with the dot): `sfx.crow` also matches `sfx.crowd`.
- `Sfx.Dub.cs`: Bass Peacock, the remixes of his moves, Showtime, the echo passive, the festival field and the stagger sounds of all bosses (`sfx.boss.`). Own seeds. His remix files start with the move, not with its first hit; boss impact files start with the blow, except `the_drop.impact`, which starts with the attack and holds all three beats.
- `Sfx.Rap.cs`: MC Bamboo, the remixes of his moves, the parry, the answered word, the train and the empty station. Own seeds. Render with `music.rap`, `sfx.rap.`, `sfx.remix.rap`, `sfx.dialogue.rap`, `sfx.player.word_return`, `sfx.ambience.train` and `sfx.ambience.subway`. Boss impact files start with the blow and play once per hit window; `spit_bars`, `tag_wall`, `flow_state`, `headspin` and `last_train` are one file for the whole attack. Remix files start with the move and hold all its hits. `freestyle`, `freestyle_2` and `freestyle_3` are three separate ids, not variations: `AudioContentBuilder` makes that exception.
- `Sfx.Punk.cs`: Punk Rat, the remixes of his moves, Scurry, the returned flask and the sewer. Own seeds. Render with `music.punk`, `sfx.punk`, `sfx.remix.punk`, `sfx.dialogue.punk`, `sfx.player.flask_back` and `sfx.ambience.sewer`. Impact files of `cheap_shot`, `gnaw`, `dumpster_dive`, `street_riot` and `pipe_run` start with the blow and play once per hit window. `anarchy.impact` is one file for all five blows and starts with the first one (0, 0.34, 0.68, 1.02 and 2.01 s). `lid_toss`, `cherry_bomb`, `hide_and_seek`, `bottle_storm`, `anarchy_crash` and `billboard` start with the attack. `sfx.punk.grenade` is the big explosion; `sfx.punk.crash_1` to `_3` are scenery breaking.
- `Sfx.Owl.cs`: Emo Owl, the remixes of his moves, Shadow Glide, the raven's quill, his two places and the last trash bin of the rat. Own seeds. Render with `music.owl`, `sfx.owl`, `sfx.remix.owl`, `sfx.dialogue.owl`, `sfx.intro.owl`, `sfx.hand.raven_quill`, `sfx.ambience.roof_rain`, `sfx.ambience.belfry` and `sfx.punk.blowout`. `sfx.owl.glint` lasts exactly 0.30 s and ends with the blow; no other sound of his uses its note. `last_song.impact` (0, 0.47, 0.94 and 3.36 s) and `moonlit_lament.impact` (0, 0.28 and 0.56 s) hold all swings and are played once. `bell_1` to `bell_3` are three separate ids, not variations: `AudioContentBuilder` has to make that exception.
- `Sfx.Pop.cs`: Electro Pop Flamingo, the remixes of her moves, the Glow Sticks, studio and club, the parade float, and the falling bridge of the owl. Own seeds. Render with `music.pop`, `sfx.pop`, `sfx.remix.pop`, `sfx.dialogue.pop`, `sfx.intro.pop`, `sfx.hand.glow_sticks`, `sfx.ambience.studio`, `sfx.ambience.club`, `sfx.travel.float`, `sfx.owl.bridge` and `music.owl.bridge`. Her kicks are files of their own (`kick_1` to `kick_3`, not variations), and so are the six cheers. Her songs use the desk of the owl.
- `Sfx.Mantis.cs`: Mainstream Mantis (`sfx.mantis.*`), the remixes of his moves (timed from the start of the move; `selftest` compares them with the blows in `RemixMoves`), the added beats of Funky's true style (`sfx.funky.true.*`), the gold record, and the tutorial (`sfx.tutorial.*`). Own seeds. Every `.impact` holds one blow at zero. The glint is one file that lies above everything else he does; `selftest` measures it. `sfx.mantis.belt` is a loop: play it as an ambience. Render with `sfx.mantis`, `sfx.remix.mantis`, `sfx.dialogue.mantis`, `sfx.intro.mantis`, `sfx.hand.gold_record`, `sfx.funky.true`, `sfx.tutorial`.
- `Sfx.Shrine.cs`: the practice dummy (`sfx.dummy.*`) and the evening before the last fight (`sfx.shrine.*`). Played by id from `PracticeDummy` and `ShrineGathering`, not by the router. Seeds from 10500. Render with `sfx.dummy`, `sfx.shrine`.
- `Sfx.Parade.cs`: the flamingo's parade (`sfx.pop.parade_*`). `ParadeCourse` plays them itself; `parade_roll` is the ambience of the trip and swells with `AudioDirector.SetAmbienceLevel`. `parade_tile_1` to `_6` are single ids on purpose: the course plays them as a tune. Seeds from 10600. Render with `sfx.pop.parade`.
- `Songs.Mantis.cs`: `music.main.lounge`. His other songs are recordings, see the table below. Render each by its full name, never with `music.main` alone out of habit: `render` skips recordings, but only those listed in `Songs.Recorded`.
- `Desk.Owl.cs`: the mixing desk of the owl's songs: faders that move through a song, two rooms, little compression, a true-peak limiter, and a gap at 3 kHz for the glint.
- `Measure.cs`: `measure [prefix]` (loudness range, mud, harshness, true peak, width), `bars <song> <bpm>` (loudness bar by bar), `tune` (is the melody the strongest pitch?), `mask` (how far the glint and the held breath stand above the songs and the other sounds of a fight).
- `Sfx.Remix.cs`: Remix Attacks (`sfx.remix.<voice>.special`, blow at 2.10 s, and `special_hit`, the same blow alone), the meter, Funky's stagger, combo effects and the dice. Own seeds. Render with `sfx.remix.<voice>.special` or the full id; `selftest` measures the blow times and compares their weight with the grenade.
- `Sfx.Finish.cs`: the screen after a duel (`sfx.finish.*`), everything in E, the key of the victory sting. Seeds from 10700. Render with `sfx.finish`. The tool compiles `FinishPlan.cs` from the game, so `selftest` checks the real times, and `finish <file.wav>` writes all four shows (then B and S skipped after 1.4 s) as the game plays them. `sfx.finish.rain` is a loop: play it as an ambience.
- `Sfx.Shows.cs`: Remix Attacks in the arena (`sfx.show.<cue>`, ten finishers `sfx.show.<voice>.struck`, and `.fast` for the short version, where the clock runs faster). Each show is one little piece in the key of its boss. Seeds from 10900. Render with `sfx.show.`. The tool compiles `ShowScore.cs` (the times, compared with `RemixShows` by `ShowAudioTests`), `ShowRests.cs` (which moments silence the ones before) and `SafetyCeiling.cs` from the project. `shows` measures them: every finisher has to be bigger than anything else in the game and unlike the other nine. `performances <file.wav>` (`ShowMix.cs`) writes all ten with a list of times; `ceiling` proves that the safety ceiling leaves everything below -1 dBFS untouched, and `clipping` shows the loudest places before and after it.
- `Sfx.Katana.cs`: the katana wheel of the Shrine (`sfx.katana.*`): `turn_forward`, `turn_back`, `settle`, `refused`, `arrive`, and for every blade `hum.<art>` (at rest, in the notes of the shrine song) and `draw.<art>` (taken, in the key of its boss). `unsheathe` and `sheathe` belong to his own button and to every blade; the click comes 40 ms after the start (`SheathClick`). Each blade is an old craft first, then a relay and one figure of four steps that all ten share. Seeds from 11100. Render with `sfx.katana.`. `katanas` checks them, `wheel <file.wav>` writes them over the shrine song. `WheelTouch.cs` (how a quick hand sounds) comes from the game.
- `Sfx.OffHand.cs`: the off-hand (`sfx.hand.<art>.throw`, `.hit`, and `.burst`, `.bounce`, `.caught` where it has them, `sfx.hand.denied`, `sfx.hand.charge`, `sfx.hand.blocked` when it glances off, `sfx.hand.dazed` on top of a hit on a reeling boss), walls (`sfx.player.wall_*`) and growing bosses (`sfx.boss.grown`, `sfx.boss.echoed`). Own seeds. Render with `sfx.hand`, `sfx.player.wall`, `sfx.boss.grown` and `sfx.boss.echoed`. `wall_slide` is a swell the game repeats every 0.15 s, not a loop. What lands is built on `Struck` (click, slap, body) and has to sit between the light and the heavy sword hit; `selftest` checks it. `impacts` (`HandMix.cs`) measures every throw as the game plays it, next to the sword and over the loudest boss song; `impacts <folder> <library> none` does it for an older set of sounds. `clipping` adds the Closer and that song to the loudest throws; `audition <old folder> <old library> <file.wav>` writes old and new one after the other.
- `Sfx.Grown.cs`: the ability each boss learns (`wall_of_death`, `hologram`, `static`, `plume_halo`, `double_time`, `smoke_out`), `sfx.goat.absorb`, `sfx.goat.hammer_answer`, `sfx.punk.smoke` and `sfx.punk.smoke_leap`. Own seeds. Impact files of `hologram`, `static`, `plume_halo` and `double_time` start with the attack and follow its timing.
- `Songs.Intros.cs` and `Sfx.Travel.cs`: the boss showcases (`sfx.intro.<voice>`, stereo, hit at 1.40 s, played by the band of his duel) and the passages (`sfx.travel.*`; `fall`, `launch`, `train`, `water` are stereo loops of 3 s). Own seeds. `Track.Human = 0` makes the players of a pose exact.
- `Songs.Gates.cs`: the riff at the gate for each boss (`sting.gate.<voice>`; `sting.gate` in `Songs.cs` stays as the fallback). Own seeds. Always the same five notes and rhythm; the blow at zero falls as the door begins to move, the third note (1.25 s) as it stands open, so the tempo follows from the door. `selftest` listens to the finished files for the five notes at their moments. Render with `sting.gate`.
- `Instruments.cs`, `Instruments.Synth.cs`, `Instruments.Grunge.cs`, `Instruments.Dub.cs`, `Instruments.Rap.cs`, `Instruments.Punk.cs`, `Instruments.Owl.cs`, `Instruments.Pop.cs`, `Dsp.cs`: the synthesizer. `Track.Mix` sets each part's level in dB.
- In-game volume, pitch variation and voice limits are set in `AudioContentBuilder.Tune`.

Rendering is seeded, so the same code gives the same files.

`Songs.Recorded` lists songs that are not rendered here. They were made with Suno from the old sketches (the goat's chase from a description), then cut to whole bars and set to the game's loudness. `render` leaves their files alone:

| Song | Length | Tempo | Bars |
|---|---|---|---|
| `music.title` | 73.6 s | 104 BPM | 32 |
| `music.metal.chase` | 63.8 s | 195 BPM | 52 |
| `music.punk.duel` | 65.1 s | 177 BPM | 48 |
| `music.punk.riot` | 84.2 s | 194 BPM | 68 |
| `music.rap.cypher` | 63.6 s | 90.5 BPM | 24 |
| `music.shrine` | 81.9 s | 82 BPM | 28 |
| `music.tutorial` | 69.4 s | 97 BPM | 28 |
| `music.tutorial.duel` | 57.5 s | 117 BPM | 28 |
| `music.main.meeting` | 80.0 s | 120 BPM | 40 |
| `music.main.hits_a` | 60.0 s | 128 BPM | 32 |
| `music.main.plant` | 58.1 s | 157 BPM | 38 |
| `music.main.hits_b` | 82.0 s | 129 BPM | 44 |
| `music.main.cover` | 73.1 s | 105 BPM | 32 |
| `music.main.chart` | 51.7 s | 130 BPM | 28 |
| `music.main.finale` | 72.0 s | 150 BPM | 45 |
| `music.main.credits` | 176.9 s | 107 BPM | plays once |
