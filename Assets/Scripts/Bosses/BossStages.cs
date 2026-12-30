using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>How the fight reaches a place.</summary>
    public enum StageEntrance
    {
        /// <summary>The fighters travel there through a passage. Nothing ever covers the screen.</summary>
        Travel,
        /// <summary>Same spot: it catches fire around the fighters, who keep moving.</summary>
        Ignite,
        /// <summary>Same spot: the picture quietly turns into another one, for example without its color.</summary>
        Drain
    }

    /// <summary>One place of a fight and the act that opens it.</summary>
    [Serializable]
    public class BossStage
    {
        public int act;
        [Tooltip("Shown to the player.")] public string displayName = "";
        public GameObject root;
        public BossArena arena;
        public Rect cameraBounds;
        public StageEntrance entrance;
        [Tooltip("The way there. Without one the fight is simply moved.")] public Passage passage;
        [Tooltip("Optional: happens in the old place first.")] public StagePrelude prelude;
        [Tooltip("For a passage Funky runs through: how far he is inside when the act begins.")] public float runIn = 7f;
        public Vector2 playerSpawn, bossSpawn;
        [Tooltip("Zero uses the duel framing. Otherwise the camera sits this far ahead of the player.")] public float cameraLead;
    }

    /// <summary>
    /// Moves a fight between places when an act begins. Only the current place is active.
    /// The boss asks for the move and waits until Busy is false.
    /// </summary>
    public class BossStages : MonoBehaviour
    {
        public List<BossStage> stages = new List<BossStage>();
        [Tooltip("The place where the fight starts.")] public GameObject firstRoot;
        public ArenaCamera view;
        [Header("Travel")]
        [Tooltip("The boss gets into place while everything starts to shake.")] public float prepareSeconds = 0.55f;
        public float settleSeconds = 0.4f;
        [Tooltip("The same when the floor is blown away under them.")] public float plungePrepare = 0.12f;
        [Tooltip("On the run he stays this far behind, at this speed.")] public float chaseGap = 6.5f, chaseSpeed = 11f;
        [Tooltip("How much faster Funky runs on the way.")] public float rush = 1.4f;
        [Tooltip("The sign to run stays until Funky has come this far.")] public float signDistance = 6f;

        [Header("Ignite")]
        public float igniteSeconds = 0.7f, burnAwaySeconds = 0.5f;
        [Tooltip("Blasts run outward from the boss: units and seconds between them.")] public float blastSpacing = 2.6f, blastInterval = 0.12f;
        public int blasts = 5;

        public bool Busy { get; private set; }
        /// <summary>The passage the fight is going through right now, or null.</summary>
        public Passage Under
        {
            get => under;
            private set
            {
                under = value;
                PlayerController funky = Funky();
                if (funky != null) funky.Travelling = value != null;
            }
        }
        private Passage under;

        private GameObject currentRoot;

        private void Awake()
        {
            foreach (BossStage stage in stages) stage.root.SetActive(false);
        }

        public bool Has(int act) => stages.Exists(s => s.act == act);

        public void Enter(int act, BossController boss)
        {
            BossStage next = stages.Find(s => s.act == act);
            if (next == null || Busy) return;
            Busy = true;
            if (currentRoot == null) currentRoot = firstRoot;
            IEnumerator way = next.entrance == StageEntrance.Ignite || next.entrance == StageEntrance.Drain ? Ignite(next, boss) : next.passage == null ? Cut(next, boss) : next.passage.kind == PassageKind.Run ? Run(next, boss) : Travel(next, boss);
            StartCoroutine(next.prelude == null ? way : After(next, boss, way));
        }

        private IEnumerator After(BossStage next, BossController boss, IEnumerator way)
        {
            yield return next.prelude.Open(currentRoot, boss, view);
            yield return way;
            next.prelude.Arrived(next.root, boss);
        }

        // ---------------------------------------------------------------- to another place

        /// <summary>Colliders of a place that stand in the way while it moves or is entered.</summary>
        private static List<Collider2D> Loosen(GameObject root, Predicate<Collider2D> which)
        {
            var loose = new List<Collider2D>();
            foreach (Collider2D c in root.GetComponentsInChildren<Collider2D>(true))
                if (c.enabled && which(c)) { c.enabled = false; loose.Add(c); }
            return loose;
        }

        /// <summary>A long course is laid over the ground of places left long ago, where a closed gate still stands. Those let him through meanwhile.</summary>
        private static List<Collider2D> LoosenWay(Rect along, params GameObject[] keep)
        {
            var loose = new List<Collider2D>();
            foreach (Collider2D c in Physics2D.OverlapAreaAll(along.min, along.max, 1 << 8 | 1 << 11))
            {
                if (Array.Exists(keep, k => c.transform.IsChildOf(k.transform))) continue;
                c.enabled = false;
                loose.Add(c);
            }
            return loose;
        }

        private static void HideForeground(GameObject root)
        {
            foreach (SpriteRenderer r in root.GetComponentsInChildren<SpriteRenderer>(true)) if (r.sortingOrder >= 12) r.enabled = false;
        }

        /// <summary>The wall in front of the opening they come through. It stays open.</summary>
        private static void HideEdge(GameObject root, float x)
        {
            foreach (SpriteRenderer r in root.GetComponentsInChildren<SpriteRenderer>(true)) if (r.sortingOrder >= 20 && Mathf.Abs(r.transform.position.x - x) < 2f) r.enabled = false;
        }

        private static Rect Around(float x, Rect heights) => Rect.MinMaxRect(x - 10f, heights.yMin, x + 10f, heights.yMax);

        private Rect Seen()
        {
            Camera cam = view != null ? view.GetComponent<Camera>() : Camera.main;
            if (cam == null) return new Rect(-10f, -5.6f, 20f, 11.25f);
            var half = new Vector2(cam.orthographicSize * cam.aspect, cam.orthographicSize);
            return new Rect((Vector2)cam.transform.position - half, half * 2f);
        }

        private void Arrive(BossStage next)
        {
            foreach (BossStage other in stages) if (other != next) other.root.SetActive(false);
            if (firstRoot != null && firstRoot != next.root) firstRoot.SetActive(false);
            currentRoot = next.root;
            if (view != null) { view.arenaBounds = next.cameraBounds; view.Lead = next.cameraLead; }
        }

        private void Announce(BossStage next)
        {
            if (!string.IsNullOrEmpty(next.displayName)) GameEvents.LocationEntered?.Invoke(next.displayName);
        }

        private void Break(float x, float floor, float reach)
        {
            for (int i = -1; i <= 1; i++) GameEvents.SceneryBroken?.Invoke(new Vector2(x + i * reach, floor + 0.3f));
        }

        private PlayerController Funky()
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            return player != null ? player.GetComponent<PlayerController>() : null;
        }

        /// <summary>A scene without a passage.</summary>
        private IEnumerator Cut(BossStage next, BossController boss)
        {
            PlayerController funky = Funky();
            next.root.SetActive(true);
            Arrive(next);
            boss.MoveTo(next.bossSpawn, next.arena);
            if (funky != null) funky.Carry(next.playerSpawn - (Vector2)funky.transform.position);
            if (view != null) view.Snap();
            Announce(next);
            Physics2D.SyncTransforms();
            yield return null;
            Under = null;
            Busy = false;
        }

        /// <summary>
        /// Fall, Launch and Ride. The fighters stand on something that moves; to them it stands still and the world goes by.
        /// Halfway, where only the passage is in sight, everything they can see is moved to the coordinates of the next place.
        /// Funky keeps control all the way.
        /// </summary>
        private IEnumerator Travel(BossStage next, BossController boss)
        {
            Passage passage = Under = next.passage;
            PlayerController funky = Funky();
            Rect from = view != null ? view.arenaBounds : next.cameraBounds, to = next.cameraBounds;
            Vector2 way = passage.Way;
            float floor = boss.FloorY, half = passage.halfRide, middle = Mathf.Clamp(funky != null ? funky.transform.position.x : boss.Position.x, from.xMin + half, from.xMax - half);
            GameObject old = currentRoot;
            float prepare = passage.plunge ? plungePrepare : prepareSeconds;
            passage.gameObject.SetActive(true);
            GameEvents.TravelStarted?.Invoke(passage.kind);
            if (view != null) view.Rumble(0.4f, prepare);
            if (passage.plunge && view != null) view.AddTrauma(0.8f);

            // He jumps on; whatever carries them arrives.
            Vector2 start = boss.Position;
            float me = funky != null ? funky.transform.position.x : middle, side = start.x < me ? -1f : 1f, room = half - 0.8f;
            float land = Landing(me, side, middle, room);
            if (passage.kind != PassageKind.Fall) passage.Board(new Vector2(middle, floor));
            Vector2 coming = passage.kind == PassageKind.Ride ? -way * 24f : new Vector2(0f, -7f);
            for (float t = 0f; t < prepare; t += Time.deltaTime)
            {
                float share = t / prepare;
                if (passage.kind == PassageKind.Fall && funky != null)
                {
                    // The floor breaks under him wherever he runs or dashes to until then.
                    me = funky.transform.position.x;
                    middle = Mathf.Clamp(me, from.xMin + half, from.xMax - half);
                    land = Landing(me, side, middle, room);
                }
                boss.Carry(ArcTo(start, new Vector2(land, floor), passage.plunge ? 0.6f : 2.2f, share), passage.plunge ? Tumble(boss) : "phase", (int)Mathf.Sign(me - land));
                passage.ShowRide(coming * (1f - share) * (1f - share));
                yield return null;
            }
            passage.ShowRide(Vector2.zero);
            boss.Carry(new Vector2(land, floor), passage.plunge ? Tumble(boss) : "idle", (int)Mathf.Sign(me - land));
            if (passage.plunge && funky != null) funky.Plunging = true;

            if (passage.kind == PassageKind.Fall) passage.Board(new Vector2(middle, floor));
            float edge = way.x < 0f ? from.xMin : from.xMax, farEdge = way.x < 0f ? to.xMax : to.xMin, arriveAt = to.center.x;
            Vector2 origin = passage.Upright ? new Vector2(middle, floor) : new Vector2(edge, floor);
            passage.Lay(origin);
            float length = passage.Upright ? passage.Length : Mathf.Abs(middle - edge) + passage.Length + Mathf.Abs(arriveAt - farEdge);
            passage.Scatter(Seen(), 16);
            Break(middle, floor, half * 0.8f);
            Loosen(old, c => true);
            // Nothing in the old place moves by itself any more; it would come loose from the picture.
            foreach (CollapsingPlatform beam in old.GetComponentsInChildren<CollapsingPlatform>()) beam.enabled = false;
            HideForeground(old);

            Vector3 oldHome = old.transform.position, newHome = Vector3.zero, passageHome = origin;
            List<Collider2D> waiting = null;
            float gone = 0f, start0 = middle;
            for (float t = 0f; t < passage.seconds; t += Time.deltaTime)
            {
                float before = gone;
                gone = length * TravelMath.Way(t / passage.seconds, passage.gain, passage.brake);
                if (waiting == null && gone >= length * 0.5f)
                {
                    var by = new Vector2(arriveAt - middle, next.arena.floorY - floor);
                    if (funky != null) funky.Carry(by);
                    boss.MoveTo(boss.Position + by, next.arena);
                    if (view != null) view.Carry(by);
                    passage.Carry(by);
                    passageHome += (Vector3)by;
                    old.SetActive(false);
                    old.transform.position = oldHome;
                    next.root.SetActive(true);
                    newHome = next.root.transform.position;
                    waiting = Loosen(next.root, c => true);
                    if (passage.kind == PassageKind.Ride) HideEdge(next.root, farEdge);
                    Arrive(next);
                    if (view != null) { view.arenaBounds = Around(arriveAt, to); view.Lead = 0f; }
                    Announce(next);
                    middle = arriveAt;
                }
                if (passage.plunge) Tumbling(passage, boss, land + (waiting != null ? arriveAt - start0 : 0f), t);
                passage.transform.position = passageHome - (Vector3)(way * gone);
                if (waiting != null) next.root.transform.position = newHome + (Vector3)(way * (length - gone));
                else
                {
                    old.transform.position = oldHome - (Vector3)(way * gone);
                    if (gone > 14f && view != null) view.arenaBounds = Around(middle, from);
                }
                passage.Fly(-way * ((gone - before) / Mathf.Max(0.0001f, Time.deltaTime)), Seen(), Time.deltaTime);
                if (view != null) view.Rumble(0.22f, 0.1f);
                yield return null;
            }

            passage.transform.position = passageHome - (Vector3)(way * length);
            next.root.transform.position = newHome;
            foreach (Collider2D c in waiting) if (c != null) c.enabled = true;
            passage.Unboard();
            if (funky != null) funky.Plunging = false;
            if (passage.plunge) boss.Carry(new Vector2(boss.Position.x, next.arena.floorY), null, 0);
            // Whatever went wrong on the way, he arrives.
            if (funky != null && funky.transform.position.y < next.arena.floorY - 1f) funky.Carry(new Vector2(arriveAt, next.arena.floorY + 1f) - (Vector2)funky.transform.position);
            Physics2D.SyncTransforms();
            if (view != null) { view.arenaBounds = to; view.Lead = next.cameraLead; view.AddTrauma(0.7f); }
            Break(middle, next.arena.floorY, half * 0.8f);
            GameEvents.TravelEnded?.Invoke(passage.kind);
            for (float t = 0f; t < settleSeconds; t += Time.deltaTime)
            {
                float share = t / settleSeconds;
                if (passage.kind == PassageKind.Launch) passage.FadeFinish(1f - share);
                passage.ShowRide(passage.kind == PassageKind.Ride ? way * 26f * share * share : new Vector2(0f, -8f * share));
                yield return null;
            }
            passage.Clear(passage.Upright);
            passage.transform.SetParent(next.root.transform, true);   // the broken wall they came through stays
            Under = null;
            Busy = false;
        }

        /// <summary>
        /// The wall breaks and Funky runs through by himself, the boss behind him. The old place is put next to the new one first,
        /// with everybody in it, so the way is really there.
        /// </summary>
        private IEnumerator Run(BossStage next, BossController boss)
        {
            Passage passage = Under = next.passage;
            PlayerController funky = Funky();
            if (funky == null) { yield return Cut(next, boss); yield break; }
            Rect from = view != null ? view.arenaBounds : next.cameraBounds, to = next.cameraBounds;
            int way = passage.direction;
            float floor = next.arena.floorY, enter = way < 0 ? to.xMax : to.xMin, open = enter - way * passage.Length, oldEdge = way < 0 ? from.xMin : from.xMax;
            var by = new Vector2(open - oldEdge, floor - boss.FloorY);
            GameObject old = currentRoot;
            old.transform.position += (Vector3)by;
            funky.Carry(by);
            if (view != null) view.Carry(by);
            var wide = new GameObject("Way").AddComponent<BossArena>();
            wide.minX = -10000f;
            wide.maxX = 10000f;
            wide.floorY = floor;
            boss.MoveTo(boss.Position + by, wide);
            next.root.SetActive(true);
            Physics2D.SyncTransforms();   // the walls are found by where they are now
            HideForeground(old);
            HideEdge(next.root, enter);
            List<Collider2D> walls = Loosen(next.root, c => c.bounds.size.y > 15f);
            Loosen(old, c => c.bounds.size.y > 15f && Mathf.Abs(c.bounds.center.x - open) < 3f);
            passage.gameObject.SetActive(true);
            passage.Lay(new Vector2(open, floor));
            if (passage.course == null) passage.Pave();   // a course brings its own ground
            Physics2D.SyncTransforms();
            if (passage.course != null)
                walls.AddRange(LoosenWay(Rect.MinMaxRect(Mathf.Min(open, enter), floor - 12f, Mathf.Max(open, enter), floor + 30f), passage.gameObject, old, next.root));
            Rect all = Rect.MinMaxRect(Mathf.Min(to.xMin, from.xMin + by.x), to.yMin, Mathf.Max(to.xMax, from.xMax + by.x), to.yMax);
            if (view != null) { view.arenaBounds = all; view.Lead = way * 3.2f; view.Rumble(0.4f, prepareSeconds); }
            GameEvents.TravelStarted?.Invoke(PassageKind.Run);
            if (passage.course is PlantCourse) Announce(next);   // an act of its own, so its name comes with the first step
            GameEvents.SceneryBroken?.Invoke(new Vector2(open, floor + 1.2f));
            GameEvents.SceneryBroken?.Invoke(new Vector2(open, floor + 3.4f));
            GameEvents.RunSignal?.Invoke(way);

            // He leaps behind Funky and comes after him.
            Vector2 start = boss.Position;
            for (float t = 0f; t < prepareSeconds; t += Time.deltaTime)
            {
                float at = funky.transform.position.x - way * chaseGap;
                boss.Carry(ArcTo(start, new Vector2(at, floor), 2.6f, t / prepareSeconds), "phase", way);
                yield return null;
            }
            float begin = funky.transform.position.x, goal = enter + way * next.runIn, him = funky.transform.position.x - way * chaseGap;
            bool told = true;
            float still = 0f, last = begin;
            funky.Rush = rush;
            if (passage.course != null)
            {
                yield return Cross(passage, funky, boss, passage.Length + next.runIn);
                told = false;
            }
            else while ((funky.transform.position.x - goal) * way < 0f)
            {
                float mine = funky.transform.position.x, target = mine - way * chaseGap;
                bool runs = (target - him) * way > 0.05f;
                if (runs) him = Mathf.MoveTowards(him, target, chaseSpeed * Time.deltaTime);
                boss.Carry(new Vector2(him, floor), runs ? "walk" : "idle", way);
                still = (mine - last) * way > 0.01f ? 0f : still + Time.deltaTime;
                last = mine;
                if (told && still == 0f && (mine - begin) * way > signDistance) { told = false; GameEvents.RunSignal?.Invoke(0); }
                else if (!told && still > 1f) { told = true; GameEvents.RunSignal?.Invoke(way); }
                yield return null;
            }
            funky.Rush = 1f;
            if (told) GameEvents.RunSignal?.Invoke(0);
            foreach (Collider2D c in walls) if (c != null) c.enabled = true;
            if (!(passage.course is PlantCourse)) Announce(next);
            GameEvents.TravelEnded?.Invoke(PassageKind.Run);
            old.transform.position -= (Vector3)by;
            Arrive(next);
            passage.transform.SetParent(next.root.transform, true);
            if (next.cameraLead == 0f)
            {
                // Past him in one leap, head first.
                start = boss.Position;
                float inside = way < 0 ? next.arena.minX : next.arena.maxX, land = funky.transform.position.x + way * 6.5f;
                land = way < 0 ? Mathf.Max(land, inside) : Mathf.Min(land, inside);
                for (float t = 0f; t < prepareSeconds; t += Time.deltaTime)
                {
                    boss.Carry(ArcTo(start, new Vector2(land, floor), 4.5f, t / prepareSeconds), "phase", way);
                    yield return null;
                }
                boss.MoveTo(new Vector2(land, floor), next.arena);
                GameEvents.SceneryBroken?.Invoke(new Vector2(land, floor + 0.3f));
            }
            else boss.MoveTo(boss.Position, next.arena);
            Destroy(wide.gameObject);
            Physics2D.SyncTransforms();
            Under = null;
            Busy = false;
        }

        /// <summary>
        /// The way comes down behind Funky while he runs over it. The course says where the boss is and what it costs to be slow.
        /// </summary>
        private IEnumerator Cross(Passage passage, PlayerController funky, BossController boss, float goal)
        {
            BridgeCourse course = passage.course;
            int way = passage.direction;
            bool told = true;
            float still = 0f, last = funky.transform.position.x, begin = last;
            course.Begin(funky, boss, goal);
            var plant = course as PlantCourse;
            int stamps = 0;
            while (!course.Finished)
            {
                if (plant != null && plant.Stamps != stamps)
                {
                    stamps = plant.Stamps;
                    if (view != null) view.AddTrauma(0.12f);
                }
                // On the bridge he runs as he always does: the jumps are measured for that.
                funky.Rush = Mathf.MoveTowards(funky.Rush, course.Along(funky.transform.position.x) > -4f ? 1f : rush, 1.6f * Time.deltaTime);
                course.Tick(Time.deltaTime);
                if (view != null) view.Rumble(0.09f, 0.1f);
                float mine = funky.transform.position.x;
                // Counted from the last place he left for good, so it does not matter how short a frame is.
                bool onward = Mathf.Abs(mine - last) > 0.05f;
                still = onward ? 0f : still + Time.deltaTime;
                if (onward) last = mine;
                if (told && still == 0f && (mine - begin) * way > signDistance) { told = false; GameEvents.RunSignal?.Invoke(0); }
                else if (!told && still > 1f) { told = true; GameEvents.RunSignal?.Invoke(way); }
                yield return null;
            }
            if (told) GameEvents.RunSignal?.Invoke(0);
        }

        /// <summary>A few steps beside Funky, on the near side if there is room.</summary>
        private static string Tumble(BossController boss) => boss.animator != null && boss.animator.set != null && boss.animator.set.Find("tumble") != null ? "tumble" : "caught";

        /// <summary>Free fall: he drifts up and down beside Funky, and what broke the floor overtakes them.</summary>
        private static void Tumbling(Passage passage, BossController boss, float x, float time)
        {
            float rise = Mathf.Sin(Mathf.Clamp01(time / passage.seconds) * Mathf.PI);
            boss.Carry(new Vector2(x + Mathf.Sin(time * 5f) * 0.35f * rise, boss.FloorY + rise * (1.3f + 0.35f * Mathf.Sin(time * 7f))), Tumble(boss), 0);
            // In from above, beside them for most of the way, then ahead of them through the next floor.
            float share = Mathf.Clamp01(time / passage.seconds), over = Mathf.Clamp01((share - 0.68f) / 0.32f);
            passage.ShowCompanion(Mathf.Lerp(9f, 4.6f, Mathf.SmoothStep(0f, 1f, share / 0.22f)) - 1.2f * share + 0.3f * Mathf.Sin(time * 3f) - 13f * over * over, 12f * Mathf.Sin(time * 4f));
        }

        private static float Landing(float him, float side, float middle, float room)
        {
            float land = Mathf.Clamp(him + side * 3.6f, middle - room, middle + room);
            return Mathf.Abs(land - him) >= 2.4f ? land : Mathf.Clamp(him - side * 3.6f, middle - room, middle + room);
        }

        private static Vector2 ArcTo(Vector2 from, Vector2 to, float height, float t)
        {
            t = Mathf.Clamp01(t);
            return Vector2.Lerp(from, to, t) + new Vector2(0f, 4f * height * t * (1f - t));
        }

        // ---------------------------------------------------------------- the same place, on fire

        /// <summary>The burning scenery appears over the old one, then the old one goes. Nobody is moved and nobody loses control.</summary>
        private IEnumerator Ignite(BossStage next, BossController boss)
        {
            GameObject old = currentRoot;
            Vector2 center = boss.Position;
            next.root.SetActive(true);
            Physics2D.SyncTransforms();
            currentRoot = next.root;
            boss.MoveTo(boss.Position, next.arena);
            if (view != null) { view.arenaBounds = next.cameraBounds; view.Lead = next.cameraLead; }
            if (!string.IsNullOrEmpty(next.displayName)) GameEvents.LocationEntered?.Invoke(next.displayName);

            var arriving = new Tint(next.root);
            var leaving = old != null ? new Tint(old) : null;
            if (old != null) old.transform.position += Vector3.forward * 0.5f; // equal layers: the farther one is drawn first
            float blastAt = 0f;
            int blast = 0;
            for (float t = 0f; t < igniteSeconds + burnAwaySeconds; t += Time.deltaTime)
            {
                arriving.Set(t / igniteSeconds);
                leaving?.Set(1f - (t - igniteSeconds) / burnAwaySeconds);
                if (next.entrance == StageEntrance.Ignite && blast < blasts && t >= blastAt)
                {
                    blastAt += blastInterval;
                    blast++;
                    for (int side = -1; side <= 1; side += 2)
                    {
                        float x = center.x + side * blast * blastSpacing;
                        if (x > boss.MinX - 1f && x < boss.MaxX + 1f) GameEvents.SceneryBroken?.Invoke(new Vector2(x, boss.FloorY + 0.3f));
                    }
                }
                yield return null;
            }
            arriving.Set(1f);
            if (old != null)
            {
                leaving.Set(1f);
                old.transform.position -= Vector3.forward * 0.5f;
                old.SetActive(false);
            }
            Under = null;
            Busy = false;
        }

        /// <summary>Fades every picture of a place without losing its own transparency.</summary>
        private sealed class Tint
        {
            private readonly SpriteRenderer[] pictures;
            private readonly float[] alpha;

            public Tint(GameObject root)
            {
                pictures = root.GetComponentsInChildren<SpriteRenderer>(true);
                alpha = Array.ConvertAll(pictures, p => p.color.a);
            }

            public void Set(float share)
            {
                share = Mathf.Clamp01(share);
                for (int i = 0; i < pictures.Length; i++)
                {
                    if (pictures[i] == null) continue;
                    Color c = pictures[i].color;
                    c.a = alpha[i] * share;
                    pictures[i].color = c;
                }
            }
        }
    }
}
