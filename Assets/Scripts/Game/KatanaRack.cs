using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FunkyMonkey.UI;

namespace FunkyMonkey
{
    /// <summary>
    /// The rack in the Shrine: a giant record with the ten katanas around it. Every one Funky owns has the quiet light of its boss,
    /// the others are dark outlines. While he uses it, the wheel turns the chosen katana down to his hand.
    /// New ones come with light the first time he walks up to it, all in one short show, and never again.
    /// </summary>
    public class KatanaRack : MonoBehaviour
    {
        public const float ArrivalSeconds = 1.3f;
        private const float Px = 1f / 32f, Turn = 36f;

        /// <summary>The one in this scene, or null.</summary>
        public static KatanaRack Current { get; private set; }
        /// <summary>It starts to turn: places to go, less than 0 is back. Again for every new choice on the way.</summary>
        public static event Action<int> Turning;
        /// <summary>It stands still again with this katana below.</summary>
        public static event Action<Katana> Settled;
        /// <summary>He has taken this one.</summary>
        public static event Action<Katana> Taken;
        /// <summary>He reached for one that he does not own.</summary>
        public static event Action<Katana> Refused;

        public KatanaPictures pictures;

        [Header("Shape, in pixels of its picture")]
        [Tooltip("Middle of the record above the foot.")] public int hub = 140;
        [Tooltip("From there to the middle of a katana.")] public int bladeAt = 82;
        [Tooltip("From the hub to the small light that marks the katana he wears.")] public int markAt = 26;
        [Tooltip("The chosen one comes out this far.")] public int slide = 6;

        [Header("Tuning (provisional)")]
        [Tooltip("New katanas wait until Funky is this near.")] public float near = 8f;
        [Tooltip("From one blade to the next when several arrive in one show.")] public float ripple = 0.07f;
        [Tooltip("Where he stands while he uses it.")] public float standAt = -1.6f;
        [Tooltip("Middle of the view while he uses it. The panel covers the left.")] public float viewAt = -4.8f;
        public float takeSeconds = 0.55f;

        /// <summary>One katana on the wheel.</summary>
        private sealed class Slot
        {
            public Transform Home;
            public Katana Katana;
            public KatanaGlow Glow;
            public KatanaPictures.Entry Art;
            public SpriteRenderer Blade, Shine, Flash;
            public SpriteRenderer[] Motes;
            public bool Hangs;
            public float ArrivedAt = -100f;
        }

        private readonly List<Slot> slots = new List<Slot>();
        private readonly List<Slot> coming = new List<Slot>();
        private readonly WheelMotion wheel = new WheelMotion(10);
        private PlayerController funky;
        private ArenaCamera view;
        private SpriteRenderer label, mark;
        private readonly SpriteRenderer[] lights = new SpriteRenderer[KatanaGlow.Lights];   // only the chosen one has them lit
        private Coroutine steps;
        private bool shines;   // its light has been built
        private float reach, takenAt = -100f;

        /// <summary>Seconds of this frame. Whoever films it frame by frame puts his own here.</summary>
        public Func<float> Clock = () => Time.unscaledDeltaTime;

        /// <summary>How many katanas hang there now.</summary>
        public int Hanging => slots.FindAll(s => s.Hangs).Count;
        /// <summary>New ones that wait for Funky to come near.</summary>
        public int Waiting => coming.Count;
        /// <summary>How many shows have been played since the Shrine was entered.</summary>
        public int Arrivals { get; private set; }
        /// <summary>Funky stands at it and chooses.</summary>
        public bool InUse { get; private set; }
        public bool Resting => wheel.Resting;
        /// <summary>The katana below, or on its way there.</summary>
        public Katana Chosen => Katanas.All[wheel.Chosen];
        /// <summary>Places turned so far, with fractions while it moves.</summary>
        public float Position => wheel.Position;
        public Vector2 Middle => (Vector2)transform.position + new Vector2(0f, hub * Px);

        private void Awake() => Current = this;
        private void OnDestroy() { if (Current == this) Current = null; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() { Current = null; Turning = null; Settled = Taken = Refused = null; }

        private void Start()
        {
            funky = FindFirstObjectByType<PlayerController>();
            view = FindFirstObjectByType<ArenaCamera>();
            bool blades = pictures != null && pictures.HasBlades;
            shines = blades && pictures.HasLight;
            if (!shines) Debug.LogError(blades ? "The katanas hang without their light: pictures are missing. Build the Hub again (SceneAssembler.BuildHub)." : "The katana wheel stays empty: pictures are missing. Build the Hub again (SceneAssembler.BuildHub).", this);
            if (!blades) return;
            label = Picture(transform, "Label", pictures.label[0], 1);
            label.transform.position = Middle;
            mark = Picture(transform, "Worn", pictures.worn, 2);
            for (int i = 0; i < lights.Length; i++) lights[i] = Picture(transform, "Light", null, 4);
            for (int i = 0; i < Katanas.All.Length; i++)
            {
                Katana katana = Katanas.All[i];
                var home = new GameObject("Katana " + katana.Art).transform;
                home.SetParent(transform, false);
                var slot = new Slot { Home = home, Katana = katana, Glow = KatanaGlow.Of(katana.Art), Art = pictures.Find(katana.Art), Motes = new SpriteRenderer[KatanaGlow.Motes] };
                slot.Shine = Picture(home, "Shine", null, 2);
                slot.Blade = Picture(home, "Blade", null, 3);
                for (int m = 0; m < slot.Motes.Length; m++) slot.Motes[m] = Picture(home, "Mote", pictures.mote, 4);
                slot.Flash = Picture(home, "Flash", pictures.halo, 5);
                slot.Flash.enabled = false;
                slots.Add(slot);
                bool owned = KatanaShelf.Current.Owns(katana.Id), fresh = owned && KatanaShelf.Current.IsNew(katana.Id);
                Hang(slot, owned && !fresh);
                if (fresh) coming.Add(slot);
            }
            wheel.Set(Index(KatanaShelf.Current.Worn));
            Arrange();
        }

        private static int Index(string id) => Mathf.Max(0, Array.FindIndex(Katanas.All, k => k.Id == id));

        private SpriteRenderer Picture(Transform parent, string name, Sprite sprite, int over)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var r = go.AddComponent<SpriteRenderer>();
            if (TryGetComponent(out SpriteRenderer rack)) { r.sharedMaterial = rack.sharedMaterial; r.sortingOrder = rack.sortingOrder + over; }
            r.sprite = sprite;
            return r;
        }

        private static void Hang(Slot slot, bool there)
        {
            slot.Hangs = there;
            slot.Shine.enabled = there;
            foreach (SpriteRenderer mote in slot.Motes) mote.enabled = there;
        }

        // ---------------------------------------------------------------- use

        /// <summary>Funky steps up to it. The view makes room for the panel.</summary>
        public void Enter()
        {
            if (InUse) return;
            InUse = true;
            if (funky != null) steps = StartCoroutine(StepUp());
        }

        /// <summary>He has done. The wheel turns back to the katana he wears.</summary>
        public void Leave()
        {
            if (!InUse) return;
            InUse = false;
            Choose(Index(KatanaShelf.Current.Worn));
            if (view != null) view.Lead = 0f;
            if (funky == null) return;
            if (steps != null) StopCoroutine(steps);
            funky.Led = 0f;
            funky.SetControlEnabled(true);
        }

        private IEnumerator StepUp()
        {
            float x = transform.position.x + standAt, side = Mathf.Sign(x - funky.transform.position.x), limit = Time.time + 1.5f;
            funky.SetControlEnabled(true);
            while ((x - funky.transform.position.x) * side > 0.1f && Time.time < limit) { funky.Led = side; yield return new WaitForFixedUpdate(); }
            funky.Led = 0f;
            funky.SetControlEnabled(false);
            funky.Face(-standAt);
            funky.SetLockedPose(funky.animator != null && funky.animator.set != null && funky.animator.set.Find("look_up") != null ? "look_up" : null);
        }

        /// <summary>Turns the wheel to this katana the short way, from wherever it is.</summary>
        public void Choose(int index)
        {
            int way = wheel.TurnTo(index);
            if (way != 0) Turning?.Invoke(way);
        }

        /// <summary>The katana at a point of the world, or -1.</summary>
        public int At(Vector2 point)
        {
            Vector2 from = point - Middle;
            float far = from.magnitude / Px;
            if (far < bladeAt - 52f || far > bladeAt + 56f) return -1;
            float place = (Mathf.Atan2(from.y, from.x) * Mathf.Rad2Deg + 90f) / Turn + wheel.Position;
            return Mathf.RoundToInt(Mathf.Repeat(place, 10f)) % 10;
        }

        /// <summary>He takes the chosen one: it leaps to his hand in its light. The wheel keeps its picture.</summary>
        public void Take() { takenAt = Time.time; Taken?.Invoke(Chosen); }

        public void Refuse() => Refused?.Invoke(Chosen);

        // ---------------------------------------------------------------- frame

        private void Update()
        {
            if (slots.Count == 0) return;
            if (coming.Count > 0 && !UiScreen.BlocksGameplay && !ShrineGathering.Busy && Away() <= near) Arrive();
            if (InUse && view != null && funky != null) view.Lead = transform.position.x + viewAt - funky.transform.position.x;
            bool moved = !wheel.Resting, settled = wheel.Tick(Clock());
            float want = InUse && wheel.Resting ? 1f : 0f;
            bool slides = reach != want;
            reach = Mathf.MoveTowards(reach, want, Clock() * 8f);
            if (moved || slides) Arrange();
            if (settled) Settled?.Invoke(Chosen);
            float toWorn = (-90f + Turn * (Index(KatanaShelf.Current.Worn) - wheel.Position)) * Mathf.Deg2Rad;   // on the edge of the label, before its tip
            mark.transform.position = PixelMath.Snap((Vector3)Middle + new Vector3(Mathf.Cos(toWorn), Mathf.Sin(toWorn), 0f) * (markAt * Px));
            bool calm = PresentationSettings.ReducedFlashing;
            mark.color = Tint(Color.white, calm ? 0.9f : 0.8f + 0.2f * Mathf.Sin(Time.time * 2f));
            foreach (SpriteRenderer one in lights) one.enabled = shines && slots[wheel.Chosen].Hangs;
            for (int i = 0; i < slots.Count; i++) Shine(slots[i], calm, i == wheel.Chosen && wheel.Resting, InUse && i != wheel.Chosen ? 0.85f : 1f);
        }

        private float Away() => funky == null ? Mathf.Infinity : Mathf.Abs(funky.transform.position.x - transform.position.x);

        /// <summary>Everything that waits, at once: an older save may bring nine.</summary>
        private void Arrive()
        {
            Arrivals++;
            for (int i = 0; i < coming.Count; i++)
            {
                coming[i].ArrivedAt = Time.time + i * ripple;
                Hang(coming[i], true);
                KatanaShelf.Current.Remember(coming[i].Katana.Id);   // at once: whoever leaves now has seen it
            }
            coming.Clear();
            Arrange();
            AudioDirector.Play(AudioRoutes.KatanasArrive);
        }

        /// <summary>Puts everything where the wheel has it. At rest each piece uses the picture drawn for that angle, on whole pixels.</summary>
        private void Arrange()
        {
            bool still = wheel.Resting;
            int rest = ((-wheel.Chosen % 10) + 10) % 10;
            label.sprite = pictures.label[still ? rest : 0];
            label.transform.rotation = Quaternion.Euler(0f, 0f, still ? 0f : -Turn * wheel.Position);
            for (int i = 0; i < slots.Count; i++)
            {
                Slot slot = slots[i];
                float angle = -90f + Turn * (i - wheel.Position), far = bladeAt + (i == wheel.Chosen ? slide * reach : 0f);
                var away = new Vector3(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad), 0f) * far;
                if (still) away = new Vector3(Mathf.Round(away.x), Mathf.Round(away.y), 0f);
                slot.Home.position = (Vector3)Middle + away * Px;
                slot.Home.rotation = Quaternion.Euler(0f, 0f, angle + 180f);   // the tip looks at the hub
                Sprite[] turned = slot.Hangs ? slot.Art.turned : slot.Art.turnedEmpty;
                slot.Blade.sprite = still ? turned[(i + rest) % 10] : slot.Hangs ? slot.Art.rack : slot.Art.empty;
                slot.Blade.transform.localRotation = still ? Quaternion.Inverse(slot.Home.rotation) : Quaternion.identity;
                if (shines) slot.Shine.sprite = still ? slot.Art.glowTurned[(i + rest) % 10] : slot.Art.glow;
                slot.Shine.transform.localRotation = slot.Blade.transform.localRotation;
            }
        }

        /// <param name="light">The others step back a little while he looks at one.</param>
        private void Shine(Slot slot, bool calm, bool chosen, float light)
        {
            if (!slot.Hangs) { slot.Blade.color = new Color(light, light, light); return; }
            float age = Mathf.Max(0f, (Time.time - slot.ArrivedAt) / ArrivalSeconds);   // still 0 while it waits for its turn
            bool arriving = age < 1f;
            float strength = slot.Glow.Strength(Time.time, calm) * (slot.Katana == Chosen ? 1f : 0.35f);
            float burst = arriving ? (1f - age) * (calm ? 0.35f : 0.9f) : 0f, shown = arriving ? Mathf.Clamp01(age / 0.25f) : 1f, grown = age;
            // It slides into its place from outside, out of a light in the colour of its boss.
            Vector3 from = slot.Home.right * (-Mathf.Pow(1f - Mathf.Clamp01(age / 0.5f), 3f) * 14f * Px);

            float took = (Time.time - takenAt) / takeSeconds;
            if (chosen && took < 1f)
            {   // To his hand, gone for a moment, and there is one on the wheel again.
                float leap = Mathf.Clamp01(took / 0.35f);
                if (funky != null) from = Vector3.Lerp(Vector3.zero, funky.transform.position + new Vector3(0.4f, 0.9f, 0f) - slot.Home.position, leap);
                if (took > 0.6f) from = Vector3.zero;
                shown = took < 0.6f ? 1f - leap : (took - 0.6f) / 0.4f;
                burst = (1f - took) * (calm ? 0.35f : 0.9f);
                grown = took;
            }
            slot.Blade.transform.position = slot.Home.position + from;
            slot.Blade.color = new Color(light, light, light, shown);
            slot.Shine.transform.position = slot.Blade.transform.position;
            slot.Shine.color = Tint(Color.white, Mathf.Clamp01(strength + burst) * shown);
            if (shines && slot.Katana == Chosen) Kindle(slot, shown, calm);
            slot.Flash.enabled = burst > 0f;
            if (burst > 0f)
            {
                slot.Flash.transform.position = slot.Home.position + from;
                slot.Flash.color = Tint(Color.Lerp(Color.white, slot.Glow.Halo, grown * 1.5f), burst);
                slot.Flash.transform.localScale = new Vector3(1f + grown * 0.5f, 1f + grown * 1.4f, 1f);
            }
            for (int i = 0; i < slot.Motes.Length; i++)
            {
                Vector3 at = slot.Glow.Mote(i, Time.time, calm);
                slot.Motes[i].transform.SetPositionAndRotation(PixelMath.Snap(slot.Home.position + slot.Home.right * (at.x * 44f * Px) + new Vector3(0f, at.y * 14f * Px, 0f)), Quaternion.identity);   // up and down stay up and down
                slot.Motes[i].color = Tint(i % 2 == 0 ? slot.Glow.First : slot.Glow.Second, at.z * light);
            }
        }

        /// <summary>The nine lights in the steel of the chosen one.</summary>
        private void Kindle(Slot slot, float shown, bool calm)
        {
            for (int i = 0; i < lights.Length; i++)
            {
                lights[i].sprite = slot.Art.lights[i];
                lights[i].transform.SetPositionAndRotation(slot.Blade.transform.position, slot.Home.rotation);
                lights[i].color = Tint(Color.white, KatanaGlow.Light(i, Time.time, calm) * shown);
            }
        }

        private static Color Tint(Color c, float alpha) => new Color(c.r, c.g, c.b, alpha);
    }
}
