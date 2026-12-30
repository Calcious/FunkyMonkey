using System;
using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>Art for one kind of hazard. The warning frames show until it becomes dangerous.</summary>
    [Serializable]
    public class HazardArt
    {
        public BossHazardKind kind;
        public Sprite[] warning = new Sprite[0];
        public Sprite[] frames = new Sprite[0];
        public float fps = 13f;
        [Tooltip("Size of the picture. The danger does not change.")] public float scale = 1f;
        public Color placeholder = Color.white;
    }

    /// <summary>
    /// Owns a boss's projectiles and floor dangers. Art hooks: fill the art list, or listen to
    /// Spawned / Launched / Ended and decorate the hazard's GameObject.
    /// </summary>
    public class BossHazardPool : MonoBehaviour
    {
        public List<HazardArt> art = new List<HazardArt>();
        public string sortingLayerName = "Default";
        public int sortingOrder = 20;

        public Action<BossHazard> Spawned, Launched, Ended;
        /// <summary>A hazard met Funky: which one, and what came of it.</summary>
        public Action<BossHazard, HitOutcome> Struck;
        /// <summary>A word that was knocked back reached the boss.</summary>
        public Action<BossHazard> Answered;
        [Tooltip("What a word looks like on its way back.")] public Sprite[] returnedWord = new Sprite[0];
        [Tooltip("Where words come home to, from his feet.")] public Vector2 mouth = new Vector2(0f, 1.6f);
        internal Vector2 Mouth => (Vector2)transform.position + mouth;
        private int wordsSpoken;

        public bool Paused { get; set; }
        /// <summary>True while everything is being removed at once, so nothing should leave a trace behind.</summary>
        public bool Clearing { get; private set; }
        public int ActiveCount { get; private set; }
        public IReadOnlyList<BossHazard> All => all;

        private readonly List<BossHazard> all = new List<BossHazard>();
        private Transform root;

        public BossHazard Spawn(in BossHazardSpec spec)
        {
            BossHazard hazard = null;
            for (int i = 0; i < all.Count && hazard == null; i++)
                if (!all[i].InUse) hazard = all[i];
            if (hazard == null) hazard = Create();

            HazardArt look = Look(spec.Kind);
            bool drawn = look != null && look.frames.Length > 0;
            SpriteRenderer sr = hazard.spriteRenderer;
            sr.sprite = drawn ? look.frames[0] : PlaceholderSprite.Square;
            sr.color = drawn ? Color.white : Palette.Ember;
            // A feather points where it flies; everything else is only mirrored.
            bool aims = spec.Kind == BossHazardKind.Feather || spec.Kind == BossHazardKind.Quill;
            sr.flipX = !aims && spec.Kind != BossHazardKind.Word && (spec.Flip || spec.Velocity.x < 0f);
            sr.flipY = aims && spec.Velocity.x < 0f;
            hazard.transform.rotation = aims ? Quaternion.Euler(0f, 0f, Mathf.Atan2(spec.Velocity.y, spec.Velocity.x) * Mathf.Rad2Deg) : spec.Kind == BossHazardKind.Print ? Quaternion.identity : Quaternion.Euler(0f, 0f, spec.Angle);   // drawn as a diagonal already
            hazard.transform.localScale = drawn ? Vector3.one * (look.scale > 0f ? look.scale : 1f) : new Vector3(spec.Size.x, spec.Size.y, 1f);
            // Light that fills the screen stays behind the fighters, so nobody disappears in it.
            bool wide = spec.Kind == BossHazardKind.Column || spec.Kind == BossHazardKind.Lane || spec.Kind == BossHazardKind.Thunder || spec.Kind == BossHazardKind.Beam
                || spec.Kind == BossHazardKind.Ring || spec.Kind == BossHazardKind.Surge || spec.Kind == BossHazardKind.BarTall || spec.Kind == BossHazardKind.BarLow
                || spec.Kind == BossHazardKind.Tag || spec.Kind == BossHazardKind.Fist || spec.Kind == BossHazardKind.Train
                || spec.Kind == BossHazardKind.ArcH || spec.Kind == BossHazardKind.ArcV || spec.Kind == BossHazardKind.Dark || spec.Kind == BossHazardKind.Shade || spec.Kind == BossHazardKind.Ghost
                || spec.Kind == BossHazardKind.BinRat || spec.Kind == BossHazardKind.BinBomb || spec.Kind == BossHazardKind.Geyser || spec.Kind == BossHazardKind.Crash || spec.Kind == BossHazardKind.Billboard
                || spec.Kind == BossHazardKind.StarBurst || spec.Kind == BossHazardKind.Ray || spec.Kind == BossHazardKind.Searchlight || spec.Kind == BossHazardKind.NovaRay || spec.Kind == BossHazardKind.NovaMark || spec.Kind == BossHazardKind.Print;
            sr.sortingOrder = wide ? 6 : sortingOrder;
            if (spec.Kind == BossHazardKind.Word) Speak(hazard, look);
            else Show(hazard, look, spec.ArmDelay > 0f || IsOutline(in spec));
            hazard.Begin(this, in spec);
            hazard.SetSolid(spec.Kind == BossHazardKind.Word || spec.Kind == BossHazardKind.Moth || spec.Kind == BossHazardKind.Contract);
            Fit(hazard);
            hazard.gameObject.SetActive(true);
            ActiveCount++;
            Spawned?.Invoke(hazard);
            return hazard;
        }

        /// <summary>A ring is drawn as large as it reaches. Everything else has a fixed picture.</summary>
        internal void Fit(BossHazard hazard)
        {
            if (hazard.Spec.Kind != BossHazardKind.Ring && hazard.Spec.Kind != BossHazardKind.Tag || hazard.spriteRenderer.sprite == null) return;
            hazard.transform.localScale = Vector3.one * (hazard.Spec.Size.x / Mathf.Max(0.01f, hazard.spriteRenderer.sprite.bounds.size.x));
        }

        /// <summary>The thin line that runs ahead of a searchlight never turns into light.</summary>
        private static bool IsOutline(in BossHazardSpec spec) => spec.Kind == BossHazardKind.Searchlight && spec.Harmless;

        private HazardArt Look(BossHazardKind kind) => art.Find(a => a.kind == kind);

        private static void Show(BossHazard hazard, HazardArt look, bool warning)
        {
            var strip = hazard.GetComponent<LoopingStrip>();
            if (strip == null) return;
            strip.fps = look != null ? look.fps : 0f;
            strip.Play(look == null ? null : warning && look.warning.Length > 0 ? look.warning : look.frames);
        }

        /// <summary>The strip holds several words, two pictures each. They take turns.</summary>
        private void Speak(BossHazard hazard, HazardArt look)
        {
            int words = look != null ? look.frames.Length / 2 : 0;
            if (words == 0) { Show(hazard, look, false); return; }
            int first = wordsSpoken++ % words * 2;
            Strip(hazard, new[] { look.frames[first], look.frames[first + 1] }, look.fps);
        }

        private static void Strip(BossHazard hazard, Sprite[] frames, float fps)
        {
            var strip = hazard.GetComponent<LoopingStrip>();
            strip.fps = fps;
            strip.Play(frames);
        }

        internal void NotifyReturned(BossHazard hazard, GameObject by)
        {
            hazard.SetSolid(false);
            if (returnedWord.Length > 0) Strip(hazard, returnedWord, 14f);
            GameEvents.WordReturned?.Invoke(by, hazard.Position, Mouth.x >= hazard.Position.x ? 1f : -1f);
        }

        internal void NotifyAnswered(BossHazard hazard)
        {
            GameEvents.WordAnswered?.Invoke(hazard.Position);
            Answered?.Invoke(hazard);
        }

        internal void ShowStrike(BossHazard hazard) => Show(hazard, hazard.Look ?? Look(hazard.Spec.Kind), false);

        /// <summary>Gives this one a picture of its own, until it is gone.</summary>
        public void Dress(BossHazard hazard, HazardArt look)
        {
            if (hazard == null || look == null || look.frames.Length == 0) return;
            hazard.Look = look;
            Show(hazard, look, hazard.Spec.ArmDelay > 0f);
        }

        internal void NotifyLaunched(BossHazard hazard)
        {
            if (hazard.Spec.Lead <= 0f && hazard.Spec.Kind != BossHazardKind.Word && !IsOutline(hazard.Spec)) ShowStrike(hazard);
            Launched?.Invoke(hazard);
        }

        public void Release(BossHazard hazard)
        {
            if (!hazard.InUse) return;
            hazard.End();
            ActiveCount--;
            // Before the event: a listener may reuse this very object for the next hazard.
            hazard.gameObject.SetActive(false);
            Ended?.Invoke(hazard);
        }

        public void Clear()
        {
            Clearing = true;
            for (int i = 0; i < all.Count; i++)
                if (all[i] != null) Release(all[i]);
            Clearing = false;
        }

        public void Tick(float dt)
        {
            if (Paused) return;
            for (int i = 0; i < all.Count; i++) all[i].Tick(dt);
        }

        private void FixedUpdate() => Tick(Time.fixedDeltaTime);

        private BossHazard Create()
        {
            if (root == null) root = new GameObject(name + " Hazards").transform;
            var go = new GameObject("Hazard " + all.Count);
            go.transform.SetParent(root, false);
            var hazard = go.AddComponent<BossHazard>();
            hazard.spriteRenderer = go.AddComponent<SpriteRenderer>();
            hazard.spriteRenderer.sortingLayerName = sortingLayerName;
            hazard.spriteRenderer.sortingOrder = sortingOrder;
            go.AddComponent<LoopingStrip>();
            all.Add(hazard);
            return hazard;
        }

        private void OnDestroy()
        {
            if (root == null) return;
            if (Application.isPlaying) Destroy(root.gameObject);
            else DestroyImmediate(root.gameObject);
        }
    }
}
