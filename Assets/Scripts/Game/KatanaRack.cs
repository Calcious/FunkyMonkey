using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FunkyMonkey.UI;

namespace FunkyMonkey
{
    /// <summary>
    /// The rack in the Shrine: a record with the ten katanas around it, each as long as the one in Funky's hand. While he uses it the
    /// camera comes twice as near, finer pictures take the place of the small ones, and the wheel turns the chosen katana down to him.
    /// The one he wears is not there: its place shows a sword of light. The ones he has not won are dark outlines.
    /// New ones come with light the first time he walks up to it, all in one short show, and never again.
    /// </summary>
    public class KatanaRack : MonoBehaviour
    {
        public const float ArrivalSeconds = 1.3f;
        /// <summary>How near the camera comes. A whole number, so every pixel stays a square, and the finer pictures are drawn for it.</summary>
        public const int Nearer = 2;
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

        [Header("Shape, in pixels of its small picture")]
        [Tooltip("Middle of the record above the foot.")] public int hub = 70;
        [Tooltip("From there to the middle of a katana.")] public int bladeAt = 41;
        [Tooltip("The chosen one comes out this far.")] public int slide = 3;

        [Header("Tuning (provisional)")]
        [Tooltip("New katanas wait until Funky is this near.")] public float near = 6f;
        [Tooltip("From one blade to the next when several arrive in one show.")] public float ripple = 0.07f;
        [Tooltip("Where he stands while he uses it.")] public float standAt = -1.3f;
        [Tooltip("Middle of the view while he uses it, from the foot of the wheel. The panel covers the left. Whole pixels.")] public Vector2 viewAt = new Vector2(-2.40625f, 2.125f);
        public float zoomSeconds = 0.45f;
        [Tooltip("One leaves for his hand, the other comes back.")] public float takeSeconds = 0.6f;
        [Tooltip("The glint in which the pictures change.")] public float glintSeconds = 0.26f;

        /// <summary>One katana on the wheel.</summary>
        private sealed class Slot
        {
            public Transform Home;
            public Katana Katana;
            public KatanaGlow Glow;
            public KatanaPictures.Entry Art;
            public SpriteRenderer Blade, Shine, Light, Flash;
            public SpriteRenderer[] Motes;
            /// <summary>He has it and it has arrived.</summary>
            public bool Hangs;
            public float ArrivedAt = -100f;
        }

        private readonly List<Slot> slots = new List<Slot>();
        private readonly List<Slot> coming = new List<Slot>();
        private readonly WheelMotion wheel = new WheelMotion(10);
        private readonly SpriteRenderer[] lights = new SpriteRenderer[KatanaGlow.Lights];   // only the chosen one has them lit
        private PlayerController funky;
        private ArenaCamera view;
        private Camera lens;
        private SpriteRenderer body, fine, label, glint;
        private Coroutine steps;
        private Slot worn, back;   // in his hand, and on its way home
        private bool shines;   // its light has been built
        private float reach, takenAt = -100f;
        private float approach, startZoom = 1f, glintAt = -100f;
        private Vector2 startAt;

        /// <summary>Seconds of this frame. Whoever films it frame by frame puts his own here.</summary>
        public Func<float> Clock = () => Time.unscaledDeltaTime;

        /// <summary>How many of the ten he has, with the one in his hand.</summary>
        public int Hanging => slots.FindAll(s => s.Hangs).Count;
        /// <summary>New ones that wait for Funky to come near.</summary>
        public int Waiting => coming.Count;
        /// <summary>How many shows have been played since the Shrine was entered.</summary>
        public int Arrivals { get; private set; }
        /// <summary>Funky stands at it and chooses.</summary>
        public bool InUse { get; private set; }
        public bool Resting => wheel.Resting;
        /// <summary>The finer pictures are shown.</summary>
        public bool CloseUp { get; private set; }
        /// <summary>The camera has arrived.</summary>
        public bool IsNear => InUse && approach >= 1f;
        /// <summary>The katana below, or on its way there.</summary>
        public Katana Chosen => Katanas.All[wheel.Chosen];
        /// <summary>The one whose place is only light.</summary>
        public Katana InHand => worn?.Katana;
        /// <summary>Places turned so far, with fractions while it moves.</summary>
        public float Position => wheel.Position;
        public Vector2 Middle => (Vector2)transform.position + new Vector2(0f, hub * Px);
        private float Fine => CloseUp ? 1f / Nearer : 1f;

        private void Awake() => Current = this;
        private void OnDestroy() { if (Current == this) Current = null; }
        /// <summary>Whatever happens to the wheel, nobody stays locked.</summary>
        private void OnDisable() { if (InUse) { InUse = false; LetGo(); } }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() { Current = null; Turning = null; Settled = Taken = Refused = null; }

        private void Start()
        {
            funky = FindFirstObjectByType<PlayerController>();
            view = FindFirstObjectByType<ArenaCamera>();
            if (view != null) lens = view.GetComponent<Camera>();
            bool blades = pictures != null && pictures.HasBlades;
            shines = blades && pictures.HasLight;
            if (!shines) Debug.LogError(blades ? "The katanas hang without their light: pictures are missing. Build the Hub again (SceneAssembler.BuildHub)." : "The katana wheel stays empty: pictures are missing. Build the Hub again (SceneAssembler.BuildHub).", this);
            if (!blades) return;
            body = GetComponent<SpriteRenderer>();
            fine = Picture(transform, "Fine", pictures.wheelLarge, 0);
            fine.transform.localScale = Vector3.one / Nearer;
            fine.enabled = false;
            label = Picture(transform, "Label", null, 1);
            label.transform.position = Middle;
            glint = Picture(transform, "Glint", pictures.glint, 7);
            glint.enabled = false;
            for (int i = 0; i < lights.Length; i++) lights[i] = Picture(transform, "Light", null, 4);
            foreach (Katana katana in Katanas.All)
            {
                var home = new GameObject("Katana " + katana.Art).transform;
                home.SetParent(transform, false);
                var slot = new Slot { Home = home, Katana = katana, Glow = KatanaGlow.Of(katana.Art), Art = pictures.Find(katana.Art), Motes = new SpriteRenderer[KatanaGlow.Motes] };
                slot.Shine = Picture(home, "Shine", null, 2);
                slot.Light = Picture(home, "Hologram", null, 3);
                slot.Blade = Picture(home, "Blade", null, 3);
                for (int m = 0; m < slot.Motes.Length; m++) slot.Motes[m] = Picture(transform, "Mote", pictures.mote, 5);
                slot.Flash = Picture(home, "Flash", null, 6);
                slots.Add(slot);
                bool owned = KatanaShelf.Current.Owns(katana.Id), fresh = owned && KatanaShelf.Current.IsNew(katana.Id);
                slot.Hangs = owned && !fresh;
                if (fresh) coming.Add(slot);
            }
            Wear();
            Show();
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

        /// <summary>The katana he wears was changed elsewhere, or he has just come in: everything is where it belongs at once.</summary>
        private void Wear()
        {
            worn = slots[Index(KatanaShelf.Current.Worn)];
            back = null;
            takenAt = -100f;
            if (!InUse) wheel.Set(slots.IndexOf(worn));
        }

        // ---------------------------------------------------------------- use

        /// <summary>Funky steps up to it and the view comes near.</summary>
        public void Enter()
        {
            if (InUse || slots.Count == 0) return;
            InUse = true;
            approach = 0f;
            if (view != null)
            {   // From wherever the camera is now, also when it is still on its way back.
                if (!view.IsStaged) usual = lens.orthographicSize;
                startAt = view.transform.position;
                startZoom = usual / lens.orthographicSize;
            }
            if (funky != null) steps = StartCoroutine(StepUp());
        }
        private float usual = 5.625f;

        /// <summary>He has done. The view goes back to him, he may walk again, and the wheel turns to the place of the katana he wears.</summary>
        public void Leave()
        {
            if (!InUse) return;
            InUse = false;
            Choose(Index(KatanaShelf.Current.Worn));
            LetGo();
        }

        private void LetGo()
        {
            if (view != null) view.Release();
            if (steps != null) StopCoroutine(steps);
            steps = null;
            if (funky == null) return;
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
            if (far < bladeAt - 26f || far > bladeAt + 28f) return -1;
            float place = (Mathf.Atan2(from.y, from.x) * Mathf.Rad2Deg + 90f) / Turn + wheel.Position;
            return Mathf.RoundToInt(Mathf.Repeat(place, 10f)) % 10;
        }

        /// <summary>He takes the chosen one: it leaps to his hand, and the one he had flies back to its place.</summary>
        public void Take()
        {
            Slot taken = slots[wheel.Chosen];
            if (taken == worn) return;
            back = worn;
            worn = taken;
            takenAt = Time.time;
            Taken?.Invoke(Chosen);
        }

        public void Refuse() => Refused?.Invoke(Chosen);

        // ---------------------------------------------------------------- frame

        private void Update()
        {
            if (slots.Count == 0) return;
            if (worn.Katana.Id != KatanaShelf.Current.Worn) Wear();   // by a saved loadout
            if (coming.Count > 0 && !UiScreen.BlocksGameplay && !ShrineGathering.Busy && Away() <= near) Arrive();
            ComeNear();
            bool settled = wheel.Tick(Clock());
            reach = Mathf.MoveTowards(reach, InUse && wheel.Resting ? 1f : 0f, Clock() * 8f);
            if (settled) Settled?.Invoke(Chosen);
            Show();
        }

        private float Away() => funky == null ? Mathf.Infinity : Mathf.Abs(funky.transform.position.x - transform.position.x);

        /// <summary>Everything that waits, at once: an older save may bring nine.</summary>
        private void Arrive()
        {
            Arrivals++;
            for (int i = 0; i < coming.Count; i++)
            {
                coming[i].ArrivedAt = Time.time + i * ripple;
                coming[i].Hangs = true;
                KatanaShelf.Current.Remember(coming[i].Katana.Id);   // at once: whoever leaves now has seen it
            }
            coming.Clear();
            AudioDirector.Play(AudioRoutes.KatanasArrive);
        }

        /// <summary>The way of the camera, and the glint in which small and fine pictures change places. They are the same size, so only the detail changes.</summary>
        private void ComeNear()
        {
            approach = InUse ? Mathf.MoveTowards(approach, 1f, Time.deltaTime / Mathf.Max(0.01f, zoomSeconds)) : 0f;
            if (InUse && view != null)
            {
                float share = Mathf.SmoothStep(0f, 1f, approach);
                view.Perform(Vector2.Lerp(startAt, (Vector2)transform.position + viewAt, share), Mathf.Lerp(startZoom, Nearer, share), 0f);
            }
            float half = glintSeconds * 0.5f, age = Time.time - glintAt;
            bool wanted = InUse && approach >= 1f - half / Mathf.Max(0.01f, zoomSeconds);   // its height is the moment the camera stands
            if (wanted != CloseUp && age >= glintSeconds) { glintAt = Time.time; age = 0f; }
            if (wanted != CloseUp && age >= half)
            {
                CloseUp = wanted;
                fine.enabled = CloseUp;
                body.enabled = !CloseUp;
            }
            glint.enabled = age < glintSeconds;
            if (glint.enabled) glint.color = Tint(new Color(1f, 0.95f, 0.8f), (1f - Mathf.Abs(age / half - 1f)) * (PresentationSettings.ReducedFlashing ? 0.3f : 0.85f));
        }

        /// <summary>Puts everything where the wheel has it. At rest each piece uses the picture drawn for that angle, on whole pixels.</summary>
        private void Show()
        {
            bool still = wheel.Resting, calm = PresentationSettings.ReducedFlashing;
            int rest = ((-wheel.Chosen % 10) + 10) % 10;
            label.sprite = (CloseUp ? pictures.label : pictures.labelSmall)[still ? rest : 0];
            label.transform.localScale = Vector3.one * Fine;
            label.transform.rotation = Quaternion.Euler(0f, 0f, still ? 0f : -Turn * wheel.Position);
            foreach (SpriteRenderer one in lights) one.enabled = false;
            for (int i = 0; i < slots.Count; i++)
            {
                Slot slot = slots[i];
                float angle = -90f + Turn * (i - wheel.Position), far = bladeAt + (i == wheel.Chosen ? slide * reach : 0f);
                var away = new Vector3(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad), 0f) * far;
                if (still) away = new Vector3(Mathf.Round(away.x / Fine), Mathf.Round(away.y / Fine), 0f) * Fine;
                slot.Home.position = (Vector3)Middle + away * Px;
                slot.Home.rotation = Quaternion.Euler(0f, 0f, angle + 180f);   // the tip looks at the hub
                Dress(slot, still ? (i + rest) % 10 : KatanaPictures.Flat, still);
                Shine(slot, calm, i == wheel.Chosen, InUse && i != wheel.Chosen ? 0.85f : 1f);   // the others step back a little while he looks at one
            }
        }

        private void Dress(Slot slot, int picture, bool still)
        {
            KatanaPictures.Hung art = CloseUp ? slot.Art.large : slot.Art.small;
            slot.Blade.sprite = (slot.Hangs ? art.blade : art.empty)[picture];
            slot.Light.sprite = art.worn[picture];
            if (shines) slot.Shine.sprite = art.glow[picture];
            slot.Flash.sprite = CloseUp ? pictures.halo : pictures.haloSmall;
            Quaternion turn = still ? Quaternion.identity : slot.Home.rotation;
            Lay(slot.Blade.transform, turn);
            Lay(slot.Light.transform, turn);
            Lay(slot.Shine.transform, turn);
        }

        private void Lay(Transform one, Quaternion turn) { one.rotation = turn; one.localScale = Vector3.one * Fine; }

        private void Shine(Slot slot, bool calm, bool chosen, float light)
        {
            float took = Mathf.Clamp01((Time.time - takenAt) / takeSeconds), age = Mathf.Max(0f, (Time.time - slot.ArrivedAt) / ArrivalSeconds);   // still 0 while it waits for its turn
            bool there = slot.Hangs, his = there && slot == worn, home = there && slot == back && took < 1f, arriving = there && age < 1f;
            // How much of the sword and of its light can be seen, how bright it bursts, how far that has grown.
            float solid = 1f, glows = 0f, burst = 0f, grown = 0f;
            Vector3 from = Vector3.zero, hand = funky == null ? Vector3.zero : funky.transform.position + new Vector3(0.4f * funky.Facing, 0.9f, 0f) - slot.Home.position;
            if (his)
            {   // To his hand. Its place begins to glow as soon as it is gone.
                float leap = Mathf.Clamp01(took / 0.4f);
                from = hand * (leap * leap);
                solid = took < 0.4f ? 1f : 0f;
                glows = Mathf.InverseLerp(0.3f, 0.8f, took);
                burst = 1f - took;
                grown = took;
            }
            else if (home)
            {   // From his hand in a small arc, a moment later, and it puts out the light in its place.
                float way = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.15f, 0.8f, took));
                from = hand * (1f - way) + new Vector3(0f, Mathf.Sin(way * Mathf.PI) * 0.4f, 0f);
                solid = Mathf.InverseLerp(0.1f, 0.25f, took);
                glows = 1f - Mathf.InverseLerp(0.7f, 0.9f, took);
                burst = took > 0.75f ? (1f - took) * 2.4f : 0f;
                grown = Mathf.InverseLerp(0.75f, 1f, took);
            }
            if (arriving)
            {   // It slides into its place from outside, out of a light in the colour of its boss.
                from -= slot.Home.right * (Mathf.Pow(1f - Mathf.Clamp01(age / 0.5f), 3f) * 12f * Px);
                if (!his) solid = Mathf.Clamp01(age / 0.25f);
                burst = 1f - age;
                grown = age;
            }
            burst = Mathf.Clamp01(burst) * (calm ? 0.35f : 0.95f);

            slot.Blade.enabled = solid > 0f;
            slot.Blade.transform.position = slot.Home.position + from;
            slot.Blade.color = new Color(light, light, light, solid);
            float breath = calm ? 0.8f : 0.81f + 0.19f * Mathf.Sin(Time.time * 2.2f);
            slot.Light.enabled = glows > 0f;
            slot.Light.color = Tint(Color.white, glows * breath);
            slot.Shine.enabled = there && shines && solid > 0f;
            slot.Shine.transform.position = slot.Blade.transform.position;
            slot.Shine.color = Tint(Color.white, Mathf.Clamp01(slot.Glow.Strength(Time.time, calm) * (chosen && InUse ? 1f : 0.35f) + burst) * solid);
            if (chosen && CloseUp && slot.Shine.enabled) Kindle(slot, solid, calm);
            slot.Flash.enabled = there && burst > 0f;
            if (slot.Flash.enabled)
            {
                slot.Flash.transform.position = slot.Blade.transform.position;
                slot.Flash.color = Tint(Color.Lerp(Color.white, slot.Glow.Halo, grown * 1.5f), burst);
                slot.Flash.transform.localScale = new Vector3(1f + grown * 0.5f, 1f + grown * 1.4f, 1f) * Fine;
            }
            for (int i = 0; i < slot.Motes.Length; i++)
            {
                slot.Motes[i].enabled = there && !his;
                if (!slot.Motes[i].enabled) continue;
                Vector3 at = slot.Glow.Mote(i, Time.time, calm), place = slot.Home.position + slot.Home.right * (at.x * 23f * Px) + new Vector3(0f, at.y * 8f * Px, 0f);
                slot.Motes[i].transform.position = PixelMath.Snap(place);   // up and down stay up and down
                slot.Motes[i].transform.localScale = Vector3.one * Fine;
                slot.Motes[i].color = Tint(i % 2 == 0 ? slot.Glow.First : slot.Glow.Second, at.z * light * (InUse || i == 0 ? 1f : 0.5f));
            }
        }

        /// <summary>The nine lights in the steel of the chosen one.</summary>
        private void Kindle(Slot slot, float shown, bool calm)
        {
            for (int i = 0; i < lights.Length; i++)
            {
                lights[i].enabled = true;
                lights[i].sprite = slot.Art.lights[i];
                lights[i].transform.localScale = Vector3.one * Fine;
                lights[i].transform.SetPositionAndRotation(slot.Blade.transform.position, slot.Home.rotation);
                lights[i].color = Tint(Color.white, KatanaGlow.Light(i, Time.time, calm) * shown);
            }
        }

        private static Color Tint(Color c, float alpha) => new Color(c.r, c.g, c.b, alpha);
    }
}
