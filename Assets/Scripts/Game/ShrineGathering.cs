using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using FunkyMonkey.UI;

namespace FunkyMonkey
{
    /// <summary>
    /// The Shrine once all eight are beaten: evening light, the rivals on the terrace and the door to Mainstream Mantis.
    /// The first visit plays their arrival. However it ends, played out or skipped, Settle leaves the same Shrine behind.
    /// Before that the home wall closes the terrace and nothing of this is loaded.
    /// </summary>
    public class ShrineGathering : MonoBehaviour
    {
        public const float SpotWidth = 2f;
        private const float RiseSeconds = 1.5f;   // sfx.shrine.door shuts at this moment

        [Header("Scene")]
        public PlayerController player;
        public ArenaCamera view;
        public ShrineUi ui;
        public GameObject homeWall;
        public Light2D sun;
        public SpriteRenderer sky, far;
        [Tooltip("Middle of the terrace, where the door stands.")] public float doorX = 62f;
        [Tooltip("What the camera may show with the terrace open.")] public Rect wideBounds;

        [Header("Tuning (provisional)")]
        [Tooltip("Funky enters the terrace here when the scene plays.")] public float entryX = 49.6f;
        public Color duskLight = new Color(1f, 0.86f, 0.7f);
        public float duskSeconds = 6f;

        /// <summary>One rival: where he stands and what he says.</summary>
        public sealed class Rival
        {
            public readonly string BossId, Line;
            /// <summary>Units from the door.</summary>
            public readonly float Offset;
            public Rival(string bossId, float offset, string line) { BossId = bossId; Offset = offset; Line = line; }
        }

        /// <summary>From left to right.</summary>
        public static readonly Rival[] Rivals =
        {
            new Rival(BossIds.MetalGoat, -8.8f, "I bang my head for nobody. Today I make an exception. Go flatten him."),
            new Rival(BossIds.PunkRat, -6.8f, "Stole the sign off his parking spot. The rest is yours, mate."),
            new Rival(BossIds.KurtCrowbain, -5.1f, "He played my song on the radio once. Cut out all the quiet parts."),
            new Rival(BossIds.EmoOwl, -3.2f, "He asked me to smile for the cover. Please do not lose."),
            new Rival(BossIds.ElectroPopFlamingo, 3.2f, "He taught me every step he knows, darling. There were four."),
            new Rival(BossIds.SynthHawk, 5.1f, "His signal is perfectly clean. There is nothing on it."),
            new Rival(BossIds.McBamboo, 7.2f, "He read my verse off a card. Take your time and say your own."),
            new Rival(BossIds.BassPeacock, 9.1f, "I know a drop when I see one. His is long overdue.")
        };

        /// <summary>What is said at the end of the scene.</summary>
        public static readonly (string who, string text)[] Words =
        {
            ("Metal Goat", "You beat every one of us on our own stage. He never did. He only signed us."),
            ("Funky", "And now he hums my song."),
            ("Electro Pop Flamingo", "Then go and take it back, darling. We will be right here.")
        };

        /// <summary>The door must never lead into nothing: without his scene in the build the Shrine stays as it was. Tests replace it.</summary>
        public static Func<bool> CanEnter = () => Application.CanStreamedLevelBeLoaded(BossIds.MainstreamMantis);

        /// <summary>The scene plays or a rival talks: no spot answers.</summary>
        public static bool Busy { get; private set; }
        public bool Playing { get; private set; }
        /// <summary>The changed Shrine stands: rivals, light and door.</summary>
        public bool Settled { get; private set; }
        public int Arrived { get; private set; }
        public Color LightColor => sun.color;

        private sealed class Guest
        {
            public Rival Rival;
            public Transform At;
            public SpriteRenderer Picture;
            public SpriteAnimator Animator;
        }

        private readonly List<Guest> guests = new List<Guest>();
        private readonly List<SpriteRenderer> evening = new List<SpriteRenderer>();
        private ShrineGuests staying, arrivals;
        private SpriteRenderer door;
        private SkipHint hint;
        private bool advanced;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => Busy = false;

        private void OnEnable() => UiSignals.DialogueAdvanced += OnAdvanced;
        private void OnDisable() { UiSignals.DialogueAdvanced -= OnAdvanced; Busy = false; }
        private void OnAdvanced() => advanced = true;

        private void Start()
        {
            if (!GameProgress.MantisUnlocked || !CanEnter()) return;
            staying = ShrineGuests.Load(ShrineGuests.StayingPath);
            if (staying == null) return;
            homeWall.SetActive(false);
            view.outerBounds = wideBounds;
            Prepare();
            if (GameProgress.GatheringSeen) { Settle(); return; }
            arrivals = ShrineGuests.Load(ShrineGuests.ArrivalsPath);
            if (arrivals == null) { Finish(); return; }
            Playing = Busy = true;
            ui.Pause.CanPause = false;
            hint = ui.gameObject.AddComponent<SkipHint>();
            hint.Open();
            Place(player, entryX);
            view.Snap();
            StartCoroutine(Play());
        }

        private void Update()
        {
            if (Playing && UiInput.TakeBack()) Finish();
        }

        // ---------------------------------------------------------------- the pieces

        private void Prepare()
        {
            evening.Add(Evening(sky, staying.duskSky));
            evening.Add(Evening(far, staying.duskFar));
            door = Picture("MantisDoor", new Vector3(doorX, 0f, 0f), -20);
            door.enabled = false;
            foreach (Rival rival in Rivals)
            {
                SpriteRenderer picture = Picture(rival.BossId, new Vector3(doorX + rival.Offset, 0f, 0f), -3);
                picture.enabled = false;
                guests.Add(new Guest { Rival = rival, At = picture.transform, Picture = picture, Animator = picture.gameObject.AddComponent<SpriteAnimator>() });
            }
        }

        private SpriteRenderer Picture(string name, Vector3 at, int order)
        {
            var go = new GameObject(name);
            go.transform.SetParent(transform, false);
            go.transform.position = at;
            var r = go.AddComponent<SpriteRenderer>();
            r.sharedMaterial = sky.sharedMaterial;
            r.sortingOrder = order;
            return r;
        }

        /// <summary>The evening version of a layer, right over the layer itself.</summary>
        private SpriteRenderer Evening(SpriteRenderer layer, Sprite dusk)
        {
            SpriteRenderer r = Picture(layer.name + "_dusk", layer.transform.position, layer.sortingOrder + 1);
            r.transform.SetParent(layer.transform, true);
            r.sprite = dusk;
            r.color = new Color(1f, 1f, 1f, 0f);
            return r;
        }

        private void Light(float share)
        {
            foreach (SpriteRenderer r in evening) r.color = new Color(1f, 1f, 1f, share);
            sun.color = Color.Lerp(Color.white, duskLight, share);
        }

        private void Wear(Guest guest, SpriteClip clip)
        {
            var set = ScriptableObject.CreateInstance<SpriteAnimSet>();
            if (guest.Animator.set != null) Destroy(guest.Animator.set);
            set.clips.Add(clip);
            guest.Animator.set = set;
            guest.Animator.Play(clip.name, 0f, true);
        }

        /// <summary>He stands at his place, looking to the middle.</summary>
        private void Rest(Guest guest)
        {
            guest.At.position = new Vector3(doorX + guest.Rival.Offset, 0f, 0f);
            guest.Picture.flipX = guest.Rival.Offset > 0f;
            guest.Picture.color = Color.white;
            guest.Picture.enabled = true;
            SpriteClip clip = staying.Find(guest.Rival.BossId);
            if (clip != null) Wear(guest, clip);
        }

        private static void Place(PlayerController who, float x)
        {
            var at = new Vector2(x, 0.05f);
            who.transform.position = at;
            if (who.TryGetComponent(out Rigidbody2D body)) { body.position = at; body.linearVelocity = Vector2.zero; }
            who.Face(1f);
        }

        // ---------------------------------------------------------------- the end state

        /// <summary>Everything as it stays from now on.</summary>
        private void Settle()
        {
            Settled = true;
            Arrived = guests.Count;
            Light(1f);
            foreach (Guest guest in guests)
            {
                Rest(guest);
                ShrineSpot spot = Spot(guest.At, SpotWidth, ShrineSpotKind.Rival, "Talk");
                Guest speaker = guest;
                spot.Used = () => StartCoroutine(Talk(speaker));
            }
            door.enabled = true;
            door.sprite = staying.doorOpening[0];
            var gate = door.gameObject.AddComponent<BossGate>();
            var art = door.gameObject.AddComponent<GateArt>();
            art.gate = gate;
            art.opening = staying.doorOpening;
            art.openLoop = staying.doorOpen;
            Spot(door.transform, 3f, ShrineSpotKind.Mantis, "Face the Mantis").gate = gate;
        }

        private ShrineSpot Spot(Transform parent, float width, ShrineSpotKind kind, string prompt)
        {
            var go = new GameObject(kind + "Spot");
            go.transform.SetParent(parent, false);
            var box = go.AddComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.size = new Vector2(width, 3f);
            box.offset = new Vector2(0f, 1.5f);
            var spot = go.AddComponent<ShrineSpot>();
            spot.kind = kind;
            spot.prompt = prompt;
            spot.ui = ui;
            return spot;
        }

        /// <summary>Ends the scene at any moment, always in the same place.</summary>
        public void Finish()
        {
            if (Settled) return;
            StopAllCoroutines();
            GameEvents.DialogueLine?.Invoke("", "");
            if (hint != null) { hint.Close(); Destroy(hint); }
            Settle();
            arrivals = null;
            player.Led = 0f;
            Place(player, doorX);
            view.Snap();
            Playing = Busy = false;
            player.SetControlEnabled(true);
            ui.Pause.CanPause = true;
            GameProgress.RememberGathering();
        }

        // ---------------------------------------------------------------- the scene

        private IEnumerator Play()
        {
            StartCoroutine(Walk());
            StartCoroutine(Sunset());
            yield return new WaitForSeconds(2.4f);
            // Every one of them in his own way (seconds until the next one starts).
            foreach (var (boss, wait) in new[]
            {
                (BossIds.MetalGoat, 1.8f), (BossIds.EmoOwl, 1.4f), (BossIds.McBamboo, 1.2f), (BossIds.PunkRat, 1.8f),
                (BossIds.SynthHawk, 1.7f), (BossIds.KurtCrowbain, 1.6f), (BossIds.BassPeacock, 1.8f), (BossIds.ElectroPopFlamingo, 1.8f)
            })
            {
                StartCoroutine(Arrive(guests.Find(g => g.Rival.BossId == boss)));
                yield return new WaitForSeconds(wait);
            }
            while (Arrived < guests.Count) yield return null;
            yield return Rise();
            yield return new WaitForSeconds(0.6f);
            foreach (var (who, text) in Words)
            {
                advanced = false;
                GameEvents.DialogueLine?.Invoke(who, text);
                while (!advanced) yield return null;
            }
            Finish();
        }

        private IEnumerator Walk()
        {
            player.Led = 1f;
            float limit = Time.time + 6f;
            while (player.transform.position.x < doorX - 0.2f && Time.time < limit) yield return new WaitForFixedUpdate();
            player.Led = 0f;
            player.SetControlEnabled(false);
        }

        private IEnumerator Sunset()
        {
            yield return new WaitForSeconds(1f);
            AudioDirector.Play("sfx.shrine.dusk");
            for (float t = 0f; t < duskSeconds; t += Time.deltaTime)
            {
                Light(Mathf.SmoothStep(0f, 1f, t / duskSeconds));
                yield return null;
            }
            Light(1f);
        }

        private IEnumerator Rise()
        {
            AudioDirector.Play("sfx.shrine.door");
            view.Rumble(0.25f, RiseSeconds);
            door.enabled = true;
            Sprite[] frames = arrivals.doorRising;
            for (float t = 0f; t < RiseSeconds; t += Time.deltaTime)
            {
                door.sprite = frames[Mathf.Min(frames.Length - 1, (int)(t / RiseSeconds * frames.Length))];
                yield return null;
            }
            door.sprite = staying.doorOpening[0];
            view.AddTrauma(0.35f);
        }

        private IEnumerator Arrive(Guest guest)
        {
            string boss = guest.Rival.BossId;
            Vector2 home = guest.At.position;
            float side = Mathf.Sign(guest.Rival.Offset);
            SpriteClip clip = arrivals.Find(boss) ?? staying.Find(boss);
            guest.Picture.flipX = side > 0f;
            guest.Picture.enabled = true;
            if (clip != null) Wear(guest, clip);
            switch (boss)
            {
                case BossIds.MetalGoat:   // charges in and stops dead
                    AudioDirector.Play("sfx.goat.stampede.telegraph");
                    yield return Move(guest, home + Vector2.left * 9f, home, 0.9f, 0f, t => t);
                    AudioDirector.Play("sfx.goat.crash");
                    view.AddTrauma(0.4f);
                    break;
                case BossIds.EmoOwl:      // without a sound, out of the evening sky
                    AudioDirector.Play("sfx.owl.glide");
                    yield return Move(guest, home + new Vector2(-9f, 7f), home, 1.8f, -1.2f, t => 1f - (1f - t) * (1f - t));
                    break;
                case BossIds.McBamboo:    // has all the time in the world
                    yield return Move(guest, home + Vector2.right * 6f, home, 3f, 0f, t => t);
                    AudioDirector.Play("sfx.rap.scratchback");
                    break;
                case BossIds.PunkRat:     // much too fast, past everybody, and back
                    Vector2 past = home + Vector2.right * 5f;
                    yield return Move(guest, home + Vector2.left * 6f, past, 0.75f, 0f, t => t);
                    AudioDirector.Play("sfx.punk.laugh");
                    guest.Picture.flipX = true;
                    yield return Move(guest, past, home, 0.5f, 0f, t => t);
                    break;
                case BossIds.SynthHawk:   // a dive that ends on a point
                    AudioDirector.Play("sfx.hawk.strafe");
                    yield return Move(guest, home + new Vector2(10f, 8f), home + Vector2.up * 0.6f, 0.8f, -1.5f, t => 1f - (1f - t) * (1f - t) * (1f - t));
                    yield return Move(guest, home + Vector2.up * 0.6f, home, 0.5f, 0f, t => t);
                    break;
                case BossIds.KurtCrowbain: // has been sitting there the whole time
                    AudioDirector.Play("sfx.crow.bird");
                    yield return Fade(guest, new Color(0.05f, 0.07f, 0.1f, 0f), 1.4f);
                    break;
                case BossIds.BassPeacock: // light first, then he
                    AudioDirector.Play("sfx.dub.gleam");
                    yield return Fade(guest, new Color(1f, 1f, 1f, 0f), 0.4f);
                    yield return new WaitForSeconds(clip != null ? Mathf.Min(clip.Length, 2f) : 0f);
                    break;
                default:                  // comes down in her beam
                    AudioDirector.Play("sfx.pop.spotlight_on");
                    yield return new WaitForSeconds(clip != null ? clip.Length : 0f);
                    break;
            }
            Rest(guest);
            Arrived++;
        }

        private static IEnumerator Move(Guest guest, Vector2 from, Vector2 to, float seconds, float bow, Func<float, float> ease)
        {
            for (float t = 0f; t < seconds; t += Time.deltaTime)
            {
                float share = ease(t / seconds);
                guest.At.position = PixelMath.Snap(Vector2.Lerp(from, to, share) + Vector2.up * (bow * 4f * share * (1f - share)));
                yield return null;
            }
            guest.At.position = to;
        }

        private static IEnumerator Fade(Guest guest, Color from, float seconds)
        {
            for (float t = 0f; t < seconds; t += Time.deltaTime)
            {
                guest.Picture.color = Color.Lerp(from, Color.white, t / seconds);
                yield return null;
            }
            guest.Picture.color = Color.white;
        }

        // ---------------------------------------------------------------- afterwards

        /// <summary>His one line. It goes when it is clicked, not before.</summary>
        private IEnumerator Talk(Guest guest)
        {
            Busy = true;
            ui.Pause.CanPause = false;
            player.SetControlEnabled(false);
            float way = player.transform.position.x - guest.At.position.x;
            if (Mathf.Abs(way) > 0.3f) { guest.Picture.flipX = way < 0f; player.Face(-way); }
            advanced = false;
            GameEvents.DialogueLine?.Invoke(BossCatalog.Find(guest.Rival.BossId).Name, guest.Rival.Line);
            while (!advanced) yield return null;
            GameEvents.DialogueLine?.Invoke("", "");
            guest.Picture.flipX = guest.Rival.Offset > 0f;
            player.SetControlEnabled(true);
            ui.Pause.CanPause = true;
            Busy = false;
        }
    }
}
