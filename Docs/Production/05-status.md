# Status: M1 vertical slice (Metal Goat), second pass after the owner's playtest

## Play it
- Built game: `Builds/Windows/FunkyMonkey.exe` (not in git; rebuild with menu Funky Monkey > Build Windows Player).
- In Unity: open `Assets/Scenes/MainMenu.unity` and press Play.
- The button list lives in `Assets/Scripts/UI/Shared/ControlsGuide.cs` and feeds the Controls screen and every on-screen hint. A test checks it against the real bindings.

## Added in this pass (owner requests, 2026-12-28)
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
- Open: the design document's "List of Attacks" is empty, so the remixes have no names, behaviour or slots. They show as "Unknown remix" and nothing unlocks yet.
- Open: the document says players may put moves in any order; CLAUDE.md says "eligible" slots. Today each starting move fits only its own slot.

## Testing
`Tools/verify.sh` rebuilds content and scenes and runs all tests. `JourneyTests` plays the real scenes with a simulated keyboard.
`BotDuel` (category Balance, run on request) is a rough difficulty probe.

## Not verified
- No real gamepad has been tried. Sound changes were not listened to.
- Holding one direction while double-tapping the opposite key can dash in the held direction.

## Rebuilding scenes
Funky Monkey > Rebuild Content And Scenes replaces MainMenu, Hub, LevelSelect and Metal, the goat's data and the effect library.
Hand edits to those are lost. Change the layouts, `MetalGoatContent.cs` or `SceneAssembler.cs` instead.

## Behaviour kept or assumed until decided
- Beaten bosses stay locked, as in the prototype.
- Flasks refill at the start of each attempt. All combat numbers are provisional.
- The seven other bosses show "Not ready yet". Their prototype scenes are kept but are out of the build list.
- Prototype scripts are kept. Removing them is part of M5.
