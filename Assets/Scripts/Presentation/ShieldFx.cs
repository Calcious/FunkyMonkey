using System;
using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>Colors of one boss's barrier. The sheets are grey, so every genre can have its own.</summary>
    [Serializable]
    public class ShieldLook
    {
        [Tooltip("Boss id. Empty is the fallback for bosses without their own entry.")] public string bossId = "";
        public Color flame = Palette.Magenta;
        public Color metal = new Color32(0xC9, 0xD2, 0xE6, 255);
        [Tooltip("Color the boss glows while untouchable.")] public Color body = Palette.Gold;
        [Range(0f, 1f), Tooltip("How much of that glow. Low keeps his own colors.")] public float glow = 1f;
    }

    /// <summary>
    /// Makes "he cannot be hurt" obvious: a burning, plated dome, a glowing boss and motes streaming outwards.
    /// It only watches BossController. It draws under hazards (20) and telegraphs (40), so those stay readable.
    /// </summary>
    public class ShieldFx : MonoBehaviour
    {
        public List<ShieldLook> looks = new List<ShieldLook>
        {
            new ShieldLook { bossId = BossIds.MetalGoat, flame = new Color32(0xFF, 0x9C, 0x2E, 255), body = Palette.Ember },
            new ShieldLook { bossId = BossIds.SynthHawk, flame = Palette.NeonCyan, body = Palette.NeonViolet },
            new ShieldLook { bossId = BossIds.KurtCrowbain, flame = Palette.Rust, metal = new Color32(0xB9, 0xA6, 0x8E, 255), body = Palette.Bone, glow = 0.35f },
            new ShieldLook { bossId = BossIds.BassPeacock, flame = Palette.Aqua, metal = new Color32(0xC9, 0xBE, 0xEE, 255), body = Palette.Ultraviolet, glow = 0.4f },
            new ShieldLook { bossId = BossIds.McBamboo, flame = Palette.Gold, metal = new Color32(0xC9, 0xB0, 0x78, 255), body = Palette.Lime, glow = 0.3f },
            new ShieldLook { bossId = BossIds.PunkRat, flame = Palette.RiotPurple, metal = Palette.Ash, body = Palette.Toxic, glow = 0.3f },
            new ShieldLook { bossId = BossIds.EmoOwl, flame = Palette.Ultraviolet, metal = new Color32(0xB8, 0xB4, 0xD8, 255), body = Palette.Ultraviolet, glow = 0.1f },
            new ShieldLook { bossId = BossIds.ElectroPopFlamingo, flame = PopColors.Hot, metal = new Color32(0xF2, 0xD4, 0xEC, 255), body = PopColors.Pink, glow = 0.1f },
            new ShieldLook { bossId = BossIds.MainstreamMantis, flame = Palette.Gold, metal = new Color32(0xF4, 0xEE, 0xDC, 255), body = Palette.Gold, glow = 0.1f },
            new ShieldLook()
        };

        [Header("Dome")]
        [Range(0f, 1f), Tooltip("Dark hatch behind the boss.")] public float backAlpha = 0.4f;
        [Range(0f, 1f)] public float plateAlpha = 0.68f;
        [Range(0f, 1f)] public float flameAlphaMin = 0.45f;
        [Range(0f, 1f)] public float flameAlphaMax = 0.68f;
        [Tooltip("Slow pulses per second.")] public float pulseRate = 0.8f;
        [Tooltip("The loop appears once the plates have slammed shut.")] public float raiseSeconds = 0.25f;

        [Header("Boss glow")]
        [Range(0f, 1f)] public float bodyAlphaMin = 0.18f;
        [Range(0f, 1f)] public float bodyAlphaMax = 0.32f;

        [Range(0f, 1f), Tooltip("Least share of the glow while an act changes without a dome.")] public float bareGlow = 0.8f;

        [Header("Motes")]
        [Range(0, 40)] public int motes = 10;
        public float moteSpeed = 2.2f;
        public float moteLife = 0.9f;
        [Tooltip("Dome half width and height in units.")] public Vector2 domeSize = new Vector2(2.5f, 3.4f);

        public bool Active { get; private set; }

        private struct Mote { public Vector2 position, velocity; public float age; }

        private BossController boss;
        private FighterFlash bossFlash;
        private SpriteFx fx;
        private FlashBudget flashes;
        private Action<bool> changed;
        private ShieldLook look;

        private SpriteRenderer back, flame, plates;
        private VfxClip flameClip, plateClip, moteClip;
        private SpriteRenderer[] moteRenderers = new SpriteRenderer[0];
        private Mote[] moteState = new Mote[0];
        private float time;
        private int nextMoteAngle;

        private void Awake()
        {
            VfxLibrary library = VfxLibrary.Load();
            back = Layer("Back", library, FxOrder.Behind);
            flame = Layer("Flame", library, FxOrder.BossSlash);
            plates = Layer("Plates", library, FxOrder.Shield);
            if (library == null) return;
            back.sprite = library.Frame(Vfx.ShieldBack);
            flameClip = library.Find(Vfx.ShieldFlame);
            plateClip = library.Find(Vfx.ShieldPlates);
            moteClip = library.Find(Vfx.ShieldMote);
            if (moteClip == null) return;
            moteRenderers = new SpriteRenderer[motes];
            moteState = new Mote[motes];
            for (int i = 0; i < motes; i++) moteRenderers[i] = Layer("Mote", library, FxOrder.Shield + 1);
        }

        private SpriteRenderer Layer(string label, VfxLibrary library, int order)
        {
            var go = new GameObject(label);
            go.transform.SetParent(transform, false);
            var sr = go.AddComponent<SpriteRenderer>();
            if (library != null && library.effectMaterial != null) sr.sharedMaterial = library.effectMaterial;
            sr.sortingOrder = order;
            sr.enabled = false;
            return sr;
        }

        /// <param name="onChanged">Called with true when the barrier rises and false when it breaks open.</param>
        public void Bind(BossController controller, FighterFlash flash, SpriteFx effects, FlashBudget budget, Action<bool> onChanged)
        {
            if (Active) Hide();
            boss = controller;
            bossFlash = flash;
            fx = effects;
            flashes = budget;
            changed = onChanged;
        }

        /// <summary>A hit was refused: the wall rings and sparks fly back at the attacker.</summary>
        /// <param name="towardsAttacker">-1 left, 1 right.</param>
        public void Deflect(Vector2 point, float towardsAttacker)
        {
            if (!Active || fx == null) return;
            fx.Play(Vfx.ShieldRipple, boss.transform.position, 1f, FxOrder.Shield + 1, boss.transform, FirstFrame(Vfx.ShieldRipple), look.flame);
            fx.Play(Vfx.Deflect, point, towardsAttacker);
        }

        private int FirstFrame(string effect) => flashes == null || flashes.Allow(Time.unscaledTime) ? 0 : fx.CalmStart(effect);

        private void LateUpdate()
        {
            bool fighting = boss != null && boss.isActiveAndEnabled && boss.IsFighting && boss.IsAlive;
            bool up = fighting && boss.IsInvulnerable;
            if (up && !Active) Raise();
            else if (!up && Active)
            {
                Vector3 feet = boss != null ? boss.transform.position : transform.position;
                Hide();
                if (fighting) Break(feet); // a lost or finished fight just ends; only a real opening shatters
            }
            if (Active) Draw();
        }

        private void Raise()
        {
            Active = true;
            time = 0f;
            look = LookFor(boss.definition != null ? boss.definition.id : "");
            back.color = Palette.Alpha(Palette.Ink, backAlpha);
            plates.color = Palette.Alpha(look.metal, plateAlpha);
            for (int i = 0; i < moteState.Length; i++) moteState[i].age = -(i + 1) * moteLife / moteState.Length - raiseSeconds;
            if (fx != null) fx.Play(Vfx.ShieldUp, boss.transform.position, 1f, FxOrder.Shield, boss.transform, FirstFrame(Vfx.ShieldUp), look.metal);
            changed?.Invoke(true);
        }

        private void Break(Vector3 feet)
        {
            if (fx != null) fx.Play(Vfx.ShieldBreak, feet, 1f, FxOrder.Shield, null, FirstFrame(Vfx.ShieldBreak), look.metal);
            changed?.Invoke(false);
        }

        /// <summary>Removes the barrier without any effect.</summary>
        public void Hide()
        {
            Active = false;
            if (bossFlash != null) bossFlash.Steady = Color.clear;
            if (back == null) return;
            back.enabled = flame.enabled = plates.enabled = false;
            for (int i = 0; i < moteRenderers.Length; i++) if (moteRenderers[i] != null) moteRenderers[i].enabled = false;
        }

        private void OnDisable() => Hide();

        private void Draw()
        {
            time += Time.deltaTime;
            Vector3 feet = PixelMath.Snap(boss.transform.position);
            feet.z = 0f;
            transform.position = feet;

            float wave = PresentationSettings.ReducedFlashing ? 0.5f : Mathf.Round((Mathf.Sin(time * pulseRate * Mathf.PI * 2f) * 0.5f + 0.5f) * 5f) / 5f;
            // where the change of an act shows no dome, the glow has to say it alone
            float glow = !boss.ShowsBarrier && boss.State == BossState.PhaseTransition ? Mathf.Max(look.glow, bareGlow) : look.glow;
            if (bossFlash != null) bossFlash.Steady = Palette.Alpha(look.body, Mathf.Lerp(bodyAlphaMin, bodyAlphaMax, wave) * glow);

            if (!boss.ShowsBarrier)
            {
                back.enabled = flame.enabled = plates.enabled = false;
                foreach (SpriteRenderer mote in moteRenderers) mote.enabled = false;
                return;
            }
            bool closed = time >= raiseSeconds;
            back.enabled = back.sprite != null;
            flame.enabled = closed && flameClip != null;
            plates.enabled = closed && plateClip != null;
            if (closed)
            {
                if (flameClip != null) flame.sprite = flameClip.frames[(int)(time * flameClip.fps) % flameClip.frames.Length];
                if (plateClip != null) plates.sprite = plateClip.frames[(int)(time * plateClip.fps) % plateClip.frames.Length];
                flame.color = Palette.Alpha(look.flame, Mathf.Lerp(flameAlphaMin, flameAlphaMax, wave));
            }
            DrawMotes(feet);
        }

        private void DrawMotes(Vector3 feet)
        {
            float dt = Time.deltaTime;
            for (int i = 0; i < moteState.Length; i++)
            {
                float before = moteState[i].age;
                moteState[i].age += dt;
                if (moteState[i].age < 0f) continue;
                if (before < 0f || moteState[i].age >= moteLife)
                {
                    // Steps round the arch by a fixed odd angle, so neighbours never start together.
                    nextMoteAngle = (nextMoteAngle + 67) % 180;
                    float a = nextMoteAngle * Mathf.Deg2Rad;
                    var outward = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                    moteState[i].position = new Vector2(feet.x + outward.x * domeSize.x, feet.y + 0.4f + outward.y * domeSize.y);
                    moteState[i].velocity = outward * moteSpeed;
                    moteState[i].age = 0f;
                    moteRenderers[i].color = look.flame;
                    moteRenderers[i].enabled = true;
                }
                moteState[i].position += moteState[i].velocity * dt;
                int frame = Mathf.Min(moteClip.frames.Length - 1, (int)(moteState[i].age / moteLife * moteClip.frames.Length));
                moteRenderers[i].sprite = moteClip.frames[frame];
                moteRenderers[i].transform.position = PixelMath.Snap((Vector3)moteState[i].position);
            }
        }

        private ShieldLook LookFor(string bossId)
        {
            ShieldLook fallback = null;
            foreach (ShieldLook entry in looks)
            {
                if (entry.bossId == bossId) return entry;
                if (string.IsNullOrEmpty(entry.bossId)) fallback = entry;
            }
            return fallback ?? new ShieldLook();
        }
    }
}
