# SoundForge

Synthesizes every sound in the game. No samples and no packages: strings, drums, brass, amps and rooms are all code.

| Command (from the repository root) | Does |
|---|---|
| `dotnet run -c Release --project Tools/SoundForge -- render` | Writes all WAV files to `Assets/Audio` (about half a minute) |
| `... -- render music.title` | Renders only ids starting with the given text |
| `... -- analyze [id-prefix]` | Checks peaks, loudness, DC, loop seams, spectrum, rhythm and key |
| `... -- selftest` | Checks that every pitched instrument is in tune |

Then in Unity run **Funky Monkey > Content > Build Audio** to refresh import settings and `Resources/AudioLibrary`.

- `Songs.cs`, `Songs.Goat.cs`, `Songs.Hawk.cs`, `Songs.Crow.cs`, `Songs.Dub.cs`, `Songs.Rap.cs`: the compositions. Notes are text: `step:NOTE:length` plus flags, 16 steps a bar (see `Track.cs`).
- `Sfx.cs`: effects and ambience. Seeds follow list order, so add new effects after the existing ones. A file named `id_1.wav`, `id_2.wav` is a variation of `id`.
- `Sfx.Hawk.cs`: Synth Hawk, the remixes of his moves, critical hit, relic, guard release and rain. It has its own seeds, so it never changes older files.
- `Sfx.Crow.cs`: Kurt Crowbain, the remixes of his moves, the garage door and the sea. Own seeds. Render his sounds with `sfx.crow.` (with the dot): `sfx.crow` also matches `sfx.crowd`.
- `Sfx.Dub.cs`: Bass Peacock, the remixes of his moves, Showtime, the echo passive, the festival field and the stagger sounds of all bosses (`sfx.boss.`). Own seeds. His remix files start with the move, not with its first hit; boss impact files start with the blow, except `the_drop.impact`, which starts with the attack and holds all three beats.
- `Sfx.Rap.cs`: MC Bamboo, the remixes of his moves, the parry, the answered word, the train and the empty station. Own seeds. Render with `music.rap`, `sfx.rap.`, `sfx.remix.rap`, `sfx.dialogue.rap`, `sfx.player.word_return`, `sfx.ambience.train` and `sfx.ambience.subway`. Boss impact files start with the blow and play once per hit window; `spit_bars`, `tag_wall`, `flow_state`, `headspin` and `last_train` are one file for the whole attack. Remix files start with the move and hold all its hits. `freestyle`, `freestyle_2` and `freestyle_3` are three separate ids, not variations: `AudioContentBuilder` makes that exception.
- `Instruments.cs`, `Instruments.Synth.cs`, `Instruments.Grunge.cs`, `Instruments.Dub.cs`, `Instruments.Rap.cs`, `Dsp.cs`: the synthesizer. `Track.Mix` sets each part's level in dB.
- In-game volume, pitch variation and voice limits are set in `AudioContentBuilder.Tune`.

Rendering is seeded, so the same code gives the same files.
