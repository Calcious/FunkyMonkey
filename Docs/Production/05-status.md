# Status: M1 vertical slice (Metal Goat)

## Play it
- Built game: `Builds/Windows/FunkyMonkey.exe` (not in git; rebuild with menu Funky Monkey > Build Windows Player).
- In Unity: open `Assets/Scenes/MainMenu.unity` and press Play.

| Action | Keyboard | Gamepad |
|---|---|---|
| Move / jump | A D / Space | Left stick / South |
| Attack | J, Enter or left mouse | West |
| Dodge | K | East |
| Drink flask | Q | LB |
| Interact | E | North |
| Pause | Esc | Start |

## Working and tested
Title, story, Shrine, loadout screen, Venture, boss select, green room, gate, three-act duel, victory, defeat, save.
`Tools/verify.sh` rebuilds content and scenes and runs all tests. `JourneyTests` plays the real scenes with a simulated keyboard.

`BotDuel` (category Balance, run on request) is a rough difficulty probe. Last run: careful bot won in 118 s with no flasks left;
average bot lost at 45% goat health; careless bot lost in act 3.

## Not verified
- Nobody has listened to the music and effects. Levels, loops and pitch were only measured.
- Nobody has played it by hand, and no real gamepad has been tried.
- Forge Hammer's shockwave hit the bots nearly every time. It can be jumped, but may feel too tight.

## Rebuilding scenes
Funky Monkey > Rebuild Content And Scenes replaces MainMenu, Hub, LevelSelect and Metal, the goat's data and the effect library.
Hand edits to those are lost. Change the layouts, `MetalGoatContent.cs` or `SceneAssembler.cs` instead.

## Behaviour kept or assumed until decided
- Beaten bosses stay locked, as in the prototype. Victory records the clear but unlocks nothing yet.
- Each starting move fits only its own combo slot.
- Flasks refill at the start of each attempt. All combat numbers are provisional.
- The seven other bosses show "Not ready yet". Their prototype scenes are kept but are out of the build list.
- Prototype scripts are kept. Removing them is part of M5.
