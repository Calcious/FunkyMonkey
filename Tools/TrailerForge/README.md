# TrailerForge

Cuts the trailer from real gameplay. Nothing here is part of the game or its build.

1. **Film.** `Assets/Tests/PlayMode/Trailer/TrailerShots.cs` plays the scenes on a throwaway save and records takes with `FilmRecorder`: 1920x1080, 60 pictures a second, the sounds of the game without its music, and a list of what happened on which frame. Run a test by name:
   `Tools/unity.sh film -runTests -testPlatform PlayMode -testFilter "FunkyMonkey.Tests.Trailer.TrailerShots.A_"`. Takes land in `Logs/trailer/takes`.
2. **Cut.** `Trailer.cs` is the cut list: which take, which event of it, on which second of the song. A take that is missing becomes a card "To be filmed".
   `dotnet run --project Tools/TrailerForge -c Release -- cut trailer <song.wav>` writes `Logs/trailer/trailer.film`, `.wav` and a contact sheet, and counts bright flashes (three a second at most).
   `strip out.png every from to take...` shows a take, `still out.png seconds` one picture of the film.
3. **Encode.** `Tools/unity.sh encode -quit -executeMethod FunkyMonkey.Tests.Trailer.FilmEncoder.FromCommandLine -film trailer` writes the MP4 (H.264, 28 Mbit/s).
   Then **always** `fix file.mp4`: without it browsers refuse the film (see `Mp4Header.cs`).
   `mp4 file.mp4` checks length and start of both tracks.

Takes need about 12 MB a second. Delete `Logs/trailer/takes` when the film is done.

`cut` also prints how far every cut is from a beat (`beats.txt` beside the song) and the loudness of song, game and mix (LUFS, true peak). `frame out.png take number [x y w h zoom]` saves one picture of a take.
Captions stay out of the lowest tenth of the picture: video sites put their buttons there.
