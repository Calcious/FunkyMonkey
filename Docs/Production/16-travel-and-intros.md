# Travel between places, and boss showcases

Answers points 3, 7 and 8 of `15-escalation-and-travel-request.md`. Timings are provisional.

## Travel

No phase change covers or fades the screen any more. The two places are joined by a passage, and the camera, Funky and the boss really move through it. Funky keeps control: he can steer, jump and strike on the way. About 3 to 4.5 seconds.

- **Fall**: the floor breaks, both drop down a shaft and land in the next place.
- **Launch**: something throws both up on a vehicle, through a shaft, and out through the floor of the next place.
- **Ride**: a vehicle carries both sideways through a tunnel.
- **Run**: the wall breaks and Funky runs through himself, with an arrow at the edge of the screen and the boss behind him.

Places keep the camera between y -2 and 10 (12 units, 384 px at 32 px a unit); the floor is y 0, 64 px above the lower edge.

### Art contract, `Assets/Art/Passages/<id>/`

Vertical (Fall, Launch), all 960 wide:
- `shaft.png` 960x720, opaque, tiles vertically without a seam. The inner faces of the side walls are at x 180 and 780. The middle is background, darker and lower in contrast than fighters.
- `top.png` 960x192: the broken floor of the upper place. Its top edge sits on the floor line (y 0), hangs over the old ground and is ragged; from 64 px down it is opaque and continues into `shaft.png`.
- `bottom.png` 960x160: the end of the shaft, hanging from the ceiling of the lower place. Its first row continues from the last row of `shaft.png`, its lower edge is ragged or arched and transparent below.
Horizontal (Run, Ride), all 384 high, floor line 64 px above the bottom:
- `tunnel.png` 1440x384, opaque, tiles horizontally.
- `left.png` and `right.png` 160x384: the ends, opaque on the tunnel side and continuing into it, broken and transparent on the other side.
Vehicle (Launch, Ride): `vehicle.png`, 4 looping frames in a row, 384x160 each for Launch, 768x192 each for Ride, transparent. Fighters stand on a flat top exactly 48 px below the upper edge of the frame.
All: `debris.png`, 6 different loose pieces in a row, 48x48 each, that fly along.

| id | kind | from, to | what it is |
|---|---|---|---|
| goat_break | Run left | metal_arena, metal_chase | he smashed the wall: torn concrete, amps, cables, embers |
| goat_stage | Run left | metal_chase, metal_concert | the tunnel to the stage: ramp, light from the end, roadie cases |
| hawk_drop | Fall | hawk_roof, hawk_lift | glass roof breaks, a neon elevator shaft |
| hawk_rise | Launch | hawk_lift, hawk_spire | the elevator tears loose and shoots up the spire |
| crow_sink | Fall | crow_drained, crow_undertow | rotten boards, flooded floors, rain |
| crow_flood | Ride right | crow_undertow, crow_dock | a flood carries both on a raft of planks through a storm drain |
| dub_drop | Fall | dub_blackout, dub_mirrors | a throat of mirrors and speaker cones |
| dub_rise | Launch | dub_mirrors, dub_festival | a tower of speakers blasts both up on one bass note |
| rap_board | Ride right | rap_cypher, rap_train | the dojo wall bursts, both end up on the roof of the train in the tunnel |
| rap_crash | Ride right | rap_train, rap_ring | the train leaves the rails, sparks, brakes |
| punk_fall | Fall | punk_bins, punk_sewer | the street gives way: asphalt, pipes, wires |
| punk_blast | Launch | punk_sewer, punk_pit | a geyser of green sludge throws both up on a manhole cover |

## Boss showcase

After choosing a boss: about 3.6 seconds, skippable from 0.4 s. The boss, full body, large, in a scene of his genre, lands in a power pose on the beat; his name slams in beside him.

Contract, `Assets/Art/Intros/<goat|hawk|crow|dub|rap|punk>/`: `back.png` 640x360 opaque; `boss.png` 8 frames of 320x320 (transparent, feet 16 px above the bottom): 0 to 2 the entrance, 3 to 5 the build-up, 6 the power pose, 7 a held variation of it; `front.png` 640x360 transparent, a layer that slides; `flash.png` 4 frames of 640x360, transparent, bursting behind the boss on the pose. The boss stands left of the middle (feet at x 220), the right third stays calm for the name.
Time: 0 the scene slides in, 0.2 entrance (0 to 2), 0.8 build-up (3 to 5), 1.4 the pose and the flash, 1.6 the name, 3.2 leaving, 3.6 gone. Sound `sfx.intro.<voice>`: a 3.6 s stinger in his genre, with its hit exactly at 1.40 s.
