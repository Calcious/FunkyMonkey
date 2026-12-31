# Katanas, outfit bonuses and Funky's own Remix Attack (0.15)

Asked for by the owner: katanas styled after the bosses and unlocked by beating them; a global stat bonus on every outfit; a katana rack in the Shrine that fills up; a Remix Attack Funky has from the start. Every katana, Funky's too, has a glow or particle effect that shows which boss it comes from. They must look lethal and elegant.

The owner named: goat = extra stagger, hawk = attack speed, funky = extra critical, and confirmed owl = stronger Closer and all ten names. **Everything else in the tables, and every number, is a proposal and provisional.**

## Katanas
One is always worn. Funky's is owned from the start, the others come with the first win over their boss, like outfits. Changing the katana never changes moves, reach, hitboxes or timing (except attack speed).

| Id | Boss | Name | Bonus | Look of the effect |
|---|---|---|---|---|
| `katana.funky` | - | Soul Cutter | +8% critical chance | gold shimmer running along the blade, small magenta and gold sparkles |
| `katana.goat` | Metal Goat | Hellforged | +30% stagger | molten edge, embers rising |
| `katana.hawk` | Synth Hawk | Laser Edge | +10% attack speed on every step | cyan glow with pink core, thin scan-line trail |
| `katana.crow` | Kurt Crowbain | Rusted Hymn | +10% chance to echo | dull amber flicker, rust flakes, a delayed ghost of the blade |
| `katana.dub` | Bass Peacock | Thousand Eyes | Showtime: +3% damage a second without being hit, up to 5 seconds | eye spots pulse on the beat, blue rings |
| `katana.rap` | MC Bamboo | Golden Verse | Remix Meter fills 25% faster | gold glint, drifting bamboo leaves |
| `katana.punk` | Punk Rat | Safety Pin | Underdog: up to +30% damage the lower the health | toxic green drip, purple spray |
| `katana.owl` | Emo Owl | Last Quill | Closer deals 40% more damage | violet mist, falling black feathers, ink drops |
| `katana.pop` | Electro Pop Flamingo | Prism Diva | Spotlight: +20% damage for 4 seconds after a Move Tech | prism glints, pink star glitter |
| `katana.mantis` | Mainstream Mantis | Platinum Edition | Stillness: +25% damage for the combo after 1 second without attacking | pearl and gold sheen, a thin green line |

* Bonuses add to the same stat from the moves. The relic cap on move bonuses does not touch them. A relic that switches criticals off still does.

## Outfits
Outfits help with survival and movement, katanas with the attack, so the two choices stay different.

| Outfit | Bonus |
|---|---|
| Classic | Flasks heal 10% more |
| Saturday Night | Remix Meter fills 10% faster |
| Tour Shirt (goat) | 10% less damage from bosses |
| Neon Rider (hawk) | +8% movement speed |
| Flannel Drifter (crow) | 30% harder to stagger |
| Main Stage (peacock) | +10% damage in the air |
| Golden Era (bamboo) | +15% stagger |
| Riot Gear (rat) | 20% less damage from the stage |
| Nocturne (owl) | Heals 2% of the damage dealt |
| Headliner (flamingo) | Move Tech comes back 15% faster |
| Hitmaker (mantis) | +5% damage with everything |

## Funky's own Remix Attack
Id `special.funky`, name **Funky Explosion** (the name is in the original design document, the rest is a proposal). Known from the start and equipped on a new save. Same damage as the others. Extra: +20% critical chance for 6 seconds. It needs pictures for its scene, a performance (document 24) and sounds, at the quality of the other nine. The Remix Meter is therefore in use from the first fight.

## Save
Version 7 adds the katana. Older saves get every katana whose boss is beaten and wear Funky's. An empty Remix Attack becomes `special.funky`; a chosen one stays. Unknown ids fall back. Saved loadouts also remember the katana; older ones keep the current one.

## In Funky's hand
* No sheets per outfit and katana. Add at most about 10 MB to the installed game.
* The blade, its guard and its glow must be recognisable in every clip and outfit, correctly behind or in front of the body, also when held by the tail or foot. The effect must never look like a danger warning, and reduced flashing calms it.
* Master pictures (192x64, hilt left): `Tools/CharacterForge/katanas/*.png`.

## Shrine
A record on an ornate dark red and gold frame, about twice as high as Funky, with the ten katanas around it. Using it moves the camera in to twice the size and turns the wheel so that the chosen katana comes within Funky's reach; browsing turns it on, place by place. A panel at the side shows name, story and bonus. Empty places show a dark outline and name the boss. New katanas arrive once, together, with light.

**As built** (every number provisional, in `KatanaRack`, `WheelMotion` and `UiLayout.Katana`)
* The frame and the light on the grooves stand still; the label and the katanas turn, 36 degrees apart, the short way. A new press only moves the goal, so quick presses never queue. At rest each katana uses a picture drawn for that angle.
* Two sets of pictures: small ones for the room, detailed ones for the close-up. They change places behind a short glint while the camera moves. In the close-up Funky covers a part of the wheel; the chosen place stays visible.
* Keyboard, gamepad, or a mouse click on a katana, also while the camera still moves. The wheel opens at the worn one.
* The place of the worn katana shows its outline as a hologram in its own colors, with a soft pulse. Equipping makes the katana leap to Funky, and the one he wore flies back.
* Leaving works at any moment and returns camera, wheel and control as they were.
* Only the close-up has the nine lights and the full glow, and only on the chosen katana. Reduced flashing calms them, softens the glint and keeps the hologram steady.
* Sounds and other listeners use `KatanaRack.Turning`, `Settled`, `Taken` and `Refused`.
* The room keeps the 10 units it once grew by. The sky and the moon stand still.
* **After changing a katana picture:** run `dotnet run --project Tools/EnvironmentForge -c Release -- shrine`, then `SceneAssembler.BuildHub`. The game reads the pictures from `Assets/Resources/KatanaPictures.asset`, which only BuildHub writes. If something is missing there, the rack logs one error and hangs without its light, or stays empty.
* Tests: `ShrineRackTests` (PlayMode), `WheelMotionTests` (EditMode).

## Glow
Owner: the glow should look as if the blades were "forged with unknown arcade technology": crisp pixel light humming inside the metal. Later, not now: some of it in the bosses' armor.

**Arcade lights:** nine segment lights in the steel (approved by the owner, who loves them) and a slight trail behind the moving blade, in the katana's colours, behind Funky and behind the slash arc of the move. It never suggests more reach than the blade has.

**Who made them (owner):** each katana was forged by a master of this arcade world, one from every boss's region: the pinnacle of arcade technology and culture from their side of the world, "both ancient and state of the art". One shared technology, ten regional ways of building it.
