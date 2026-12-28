# Technical contract

## Assemblies and folders
All runtime code is in `Assets/Scripts` (assembly `FunkyMonkey.Game`); new code uses namespace `FunkyMonkey`. Older scripts have no namespace; keep their class names, files and .meta GUIDs because scenes reference them.

| Folder | System |
|---|---|
| Scripts/Core | Shared contracts: Ids, Combat, GameEvents, Palette, SpriteAnimSet/Animator. **Lead only.** |
| Scripts/Player | PlayerController, combo, Move Tech, PlayerVitals |
| Scripts/Bosses | BossController base, BossDefinition, one class per boss |
| Scripts/Encounter | EncounterDirector, gate, triggers |
| Scripts/Presentation | Camera, hitstop, particles, trails, telegraph visuals |
| Scripts/Audio | AudioDirector, library |
| Scripts/UI | HUD and menus |
| Scripts/Progression | Save data, rewards, loadout |
| Editor/ | Builders and importers. Tests/ has EditMode and PlayMode |
| Tools/ (outside Assets) | .NET art and audio generators; ForgeCore is lead only |

## Rules
- Gameplay raises `GameEvents`; presentation, audio and UI only listen. No gameplay class references UI, audio or VFX.
- Unsubscribe in OnDisable. Assign with += / -= only.
- Fighters are explicit state enums with timers, driven in FixedUpdate; input is buffered in Update.
- All tuning is serialized data with sensible defaults. Marked provisional; nothing hard-coded in logic.
- Only `HitstopController` (Presentation) and pause/menu code touch Time.timeScale; hitstop must never unpause.
- Physics layers: 8 Ground, 9 Player, 10 Boss, 11 OneWay. Player and Boss bodies do not collide with each other. Hits use overlap queries plus IDamageable, each target at most once per swing.
- Unity 6 API: `linearVelocity`, `FindFirstObjectByType`. C# 9. No new packages, no downloads.
- No logging in normal play except warnings for real misconfiguration.

## World scale
32 px per unit; ortho size 5.625; floor top at y = 0; fighter pivots at the feet. Funky's collider about 0.7 x 1.5 units; Goat about 1.6 x 2.6.

## Art delivery
`Assets/Art/Characters/<id>/<id>_<clip>.png` (one horizontal strip per clip) plus `<id>.anims.json`:
`{"id":"funky","frameWidth":96,"frameHeight":96,"footY":8,"clips":[{"name":"idle","file":"funky_idle.png","frames":8,"fps":10,"loop":true}]}`
The lead's importer turns these into a `SpriteAnimSet`.

Clip names - Funky: idle, run, jump, fall, land, dodge, hurt, death, heal, quick_draw, rake, banana_boogie, cyclone, execution, victory.
Goat: idle, walk, turn, telegraph_<attack>, attack_<attack>, recover, stagger, intro, phase, defeat, solo; attacks: horn_rush, iron_cleave, forge_hammer, steel_tempest, apocalypse, infernal_solo.

## Audio ids
Music: music.title, music.shrine, music.select, music.metal.lounge, music.metal.duel. Stingers: sting.victory, sting.defeat, sting.gate.
SFX: sfx.<area>.<name>; the audio library is the list of record.

## Checks
- Fast compile: `dotnet build Tools/CompileCheck -v q -nologo`. An error in a file you do not own: wait and retry, do not edit it.
- Unity runs: `Tools/unity.sh <log-name> ...`. Only the lead or an agent told to may run it.
