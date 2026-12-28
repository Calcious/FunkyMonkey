# SoundForge

Synthesizes every sound in the game. No samples and no packages: strings, drums, brass, amps and rooms are all code.

| Command (from the repository root) | Does |
|---|---|
| `dotnet run -c Release --project Tools/SoundForge -- render` | Writes all WAV files to `Assets/Audio` (about half a minute) |
| `... -- render music.title` | Renders only ids starting with the given text |
| `... -- analyze` | Checks peaks, loudness, DC, loop seams, spectrum, rhythm and key |
| `... -- selftest` | Checks that every pitched instrument is in tune |

Then in Unity run **Funky Monkey > Content > Build Audio** to refresh import settings and `Resources/AudioLibrary`.

- `Songs.cs`, `Songs.Goat.cs`: the compositions. Notes are text: `step:NOTE:length` plus flags, 16 steps a bar (see `Track.cs`).
- `Sfx.cs`: effects and ambience. Seeds follow list order, so add new effects after the existing ones. A file named `id_1.wav`, `id_2.wav` is a variation of `id`.
- `Instruments.cs`, `Dsp.cs`: the synthesizer. `Track.Mix` sets each part's level in dB.
- In-game volume, pitch variation and voice limits are set in `AudioContentBuilder.Tune`.

Rendering is seeded, so the same code gives the same files.
