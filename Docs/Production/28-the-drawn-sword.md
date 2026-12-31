# The drawn sword (0.17)

Asked for by the owner: one button draws and sheathes the katana, each katana with a flourish, and in a duel the blade stays out. It is style only: no bonus, no safety, no damage, and no attack changes by a single step.

## Rules
- Middle mouse, or press the right stick. On the ground, while he may act, in the Shrine and in duels.
- The press decides at once, the picture only shows it. A flourish that is cut short leaves the blade out; a sheathing that is cut short leaves it in, without the click.
- Attack, jump, Move Tech, off-hand, heal, a blow, a Remix Attack and walking all end the picture at once. Pressed while he walks, the blade is out or in without a picture.
- Every scene starts with the blade in, and so does a new attempt after a defeat.
- A move leaves the blade as its last picture shows it. So the first swing brings it out, and Execution, Laser Draw, Silent Wing and Final Goodbye put it away. A clip without a blade changes nothing. After a Remix Attack its last picture counts.
- The win sheathes by itself. With the blade out its pose begins at the first picture that shows the blade, with the blade in at the start, and it clicks when that pose puts the blade away. The timing of the encounter does not change. Looking up at the rack shows no blade: there he sheathes first.
- `GameEvents.SwordDrawn`: the button brought the blade out, sent with the first picture of the flourish that shows it, or at once when he walks. Not for an attack, and not if the flourish is cut short before. `GameEvents.SwordSheathed`: the blade clicks into the sheath, by the button or in the win.
- With the blade out he does not fidget.

## Who does what
- `PlayerController.Sword.cs` alone knows whether the blade is out (`SwordOut`), and its `Look` alone picks the clip. Everything else watches.
- Clips: `X_drawn` is the twin of `X`, with the same number of pictures, speed and loop. `sheathe` clicks at its picture 6, counted from 0. `flourish_<art of the katana>`; without one of its own a katana uses `flourish_funky`. If a twin is missing he shows `X`.
- In a flourish a blade share above 1 in the pose table asks for a longer blade: 1.5 is the length of a swing.

## Tests
`DrawnSwordTests` (rules, and every step of every combo compared with the blade in and out), `DrawnSwordSceneTests` (real buttons, menus, a duel, the win), `DrawnClipsTests` (which clips of a duel would sheathe the blade, with the agreed exceptions).
