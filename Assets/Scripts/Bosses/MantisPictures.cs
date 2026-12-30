using System;
using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>The records that say whom he covers, the marks of the final cut, torn contracts, and the flash in which the suit bursts. Only pictures.</summary>
    public class MantisPictures : MonoBehaviour
    {
        [Serializable]
        public class Record
        {
            public string bossId;
            public Sprite[] flip = new Sprite[0], loop = new Sprite[0], away = new Sprite[0];
        }

        public MainstreamMantisBoss boss;
        public ArenaCamera view;
        public List<Record> records = new List<Record>();
        public Sprite[] glint = new Sprite[0], torn = new Sprite[0];
        [Tooltip("The record appears with the snap of his fingers, at this share of the warning.")] public float snapAt = 0.33f;
        [Tooltip("The suit bursts at this share of the change to act 7.")] public float burstAt = 0.45f;
        public float burstSeconds = 0.3f;

        private const int RecordOrder = 11, MarkOrder = 41, FlashOrder = 880;

        private sealed class Shown
        {
            public SpriteRenderer picture;
            public Record record;
            public Sprite[] strip;
            public float wait, time, fps, until;
            public bool leaving;
        }

        private readonly List<Shown> shown = new List<Shown>();
        private readonly Stack<SpriteRenderer> free = new Stack<SpriteRenderer>();
        private SpriteRenderer flash;
        private float untilBurst = -1f, burst, down;

        public int RecordsShown { get { int n = 0; foreach (Shown s in shown) if (s.record != null && !s.leaving) n++; return n; } }

        private void OnEnable()
        {
            GameEvents.MantisRecordShown += OnRecord;
            GameEvents.MantisMarked += OnMark;
            GameEvents.MantisContractTorn += OnTorn;
            GameEvents.BossPhaseChanged += OnAct;
        }

        private void OnDisable()
        {
            GameEvents.MantisRecordShown -= OnRecord;
            GameEvents.MantisMarked -= OnMark;
            GameEvents.MantisContractTorn -= OnTorn;
            GameEvents.BossPhaseChanged -= OnAct;
        }

        [Tooltip("The stolen record breaks this long after his defeat, as drawn.")] public float breakAfter = 1.63f;
        private bool bowed;

        /// <summary>He bows after every hook. Only the awards have an audience.</summary>
        private void TickBow()
        {
            bool bows = boss != null && boss.State == BossState.Recovering && boss.CurrentAttackId == MainstreamMantisBoss.Hook;
            if (bows && !bowed)
            {
                AudioDirector.Play("sfx.mantis.bow");
                if (boss.Act == MainstreamMantisBoss.SideAAct) AudioDirector.Play("sfx.mantis.applause", 0.2f);
            }
            bowed = bows;
        }

        private void TickBreak(float dt)
        {
            float before = down;
            down = boss != null && boss.State == BossState.Defeated ? down + dt : 0f;
            if (before < breakAfter && down >= breakAfter) AudioDirector.Play("sfx.mantis.record_break");
        }

        private bool Plays => boss != null && (boss.State == BossState.Telegraph || boss.State == BossState.Attacking)
            && (MainstreamMantisBoss.IsCover(boss.CurrentAttackId) || boss.CurrentAttackId == MainstreamMantisBoss.Medley);

        private void OnRecord(GameObject who, string original, Vector2 at, float seconds)
        {
            Record record = records.Find(r => r.bossId == original);
            if (record == null) { Debug.LogError("Mantis has no record of " + original); return; }
            Shown s = Show(at, record.flip, 20f, RecordOrder);
            s.record = record;
            s.wait = seconds * snapAt;
        }

        private void OnMark(GameObject who, Vector2 at, float seconds)
        {
            Shown s = Show(at + new Vector2(0f, 1.8f), glint, 24f, MarkOrder);
            s.until = seconds;
        }

        private void OnTorn(Vector2 at) => Show(at, torn, 14f, RecordOrder);

        private void OnAct(string bossId, int act)
        {
            if (bossId != BossIds.MainstreamMantis) return;
            foreach (Shown s in shown) Release(s);
            shown.Clear();
            if (act == MainstreamMantisBoss.FinaleAct) untilBurst = boss.definition.transitionSeconds * burstAt;
        }

        private Shown Show(Vector2 at, Sprite[] strip, float fps, int order)
        {
            SpriteRenderer picture = free.Count > 0 ? free.Pop() : Picture("Picture");
            picture.transform.position = at;
            picture.sortingOrder = order;
            picture.enabled = false;
            var s = new Shown { picture = picture, strip = strip, fps = fps };
            shown.Add(s);
            return s;
        }

        private SpriteRenderer Picture(string label)
        {
            var go = new GameObject(label);
            go.transform.SetParent(transform, false);
            var r = go.AddComponent<SpriteRenderer>();
            VfxLibrary library = VfxLibrary.Load();
            if (library != null && library.effectMaterial != null) r.sharedMaterial = library.effectMaterial;
            return r;
        }

        private void Release(Shown s)
        {
            s.picture.enabled = false;
            free.Push(s.picture);
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            bool plays = Plays;
            for (int i = shown.Count - 1; i >= 0; i--)
                if (!Tick(shown[i], plays, dt)) { Release(shown[i]); shown.RemoveAt(i); }
            TickBurst(dt);
            TickBow();
            TickBreak(dt);
        }

        private static bool Tick(Shown s, bool plays, float dt)
        {
            if (s.wait > 0f) { s.wait -= dt; return s.record == null || plays; }
            int frame = Mathf.FloorToInt(s.time * s.fps);
            s.time += dt;
            if (s.record == null)
            {
                bool loops = s.until > 0f;
                if (loops ? s.time > s.until : frame >= s.strip.Length) return false;
                // Brightest when it appears and again just before the blow; it stands still in between.
                if (loops) frame = !PresentationSettings.ReducedFlashing && (s.time < 0.25f || s.time > s.until - 0.25f) ? frame % s.strip.Length : 1;
            }
            else
            {
                if (!s.leaving && !plays) { s.leaving = true; s.strip = s.record.away; s.fps = 20f; s.time = dt; frame = 0; }
                else if (s.strip == s.record.flip && frame >= s.strip.Length) { s.strip = s.record.loop; s.fps = 12f; s.time = dt; frame = 0; }
                if (s.leaving && frame >= s.strip.Length) return false;
            }
            if (s.strip.Length == 0) return false;
            s.picture.sprite = s.strip[Mathf.Min(frame, int.MaxValue) % s.strip.Length];
            s.picture.enabled = true;
            return true;
        }

        private void TickBurst(float dt)
        {
            if (untilBurst > 0f)
            {
                untilBurst -= dt;
                if (untilBurst <= 0f)
                {
                    burst = burstSeconds;
                    if (view != null) view.AddTrauma(0.8f);
                }
            }
            if (burst <= 0f) { if (flash != null) flash.enabled = false; return; }
            if (flash == null)
            {
                flash = Picture("Burst");
                flash.sprite = PlaceholderSprite.Square;
                flash.transform.localScale = new Vector3(60f, 30f, 1f);
                flash.sortingOrder = FlashOrder;
            }
            burst -= dt;
            float strength = PresentationSettings.ReducedFlashing ? 0.25f : 0.85f;
            flash.enabled = true;
            flash.color = new Color(1f, 0.97f, 0.9f, strength * Mathf.Clamp01(burst / burstSeconds));
            if (view != null) flash.transform.position = new Vector3(view.transform.position.x, view.transform.position.y, 0f);
        }
    }
}
