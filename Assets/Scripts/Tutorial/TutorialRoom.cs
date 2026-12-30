using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>
    /// The pieces of the rehearsal room. Each track asks for what it needs, and the room is rebuilt in plain view:
    /// platforms come down on chains, the wall and the model of the Shrine rise from the floor.
    /// </summary>
    public class TutorialRoom : MonoBehaviour
    {
        public const int Devices = 5;
        private const float FirstDevice = 9.8f, DeviceStep = 2.1f, DeviceY = 0.625f;
        public static float DeviceX(int index) => FirstDevice + index * DeviceStep;

        [Header("Art, filled by SceneAssembler")]
        public Sprite platform;
        public Sprite chain, wall, rail, modelBase;
        public Sprite[] cassette, marker, devices;
        public BossGate gate;

        private const float MoveSeconds = 0.6f, WallHeight = 7f, WallWidth = 1.5f, PlatformWidth = 4f, Above = 9f, Below = 4.6f, WallBelow = 9.6f;
        private const int BehindFloor = -6;

        /// <summary>Something that slides into the room and out again. It is only solid while it stands still in its place.</summary>
        private sealed class Piece
        {
            public Transform root;
            public Collider2D solid;
            public Vector2 home, away;
            public float place;      // 0 away, 1 home
            public bool wanted;
            public string leaves, arrives;   // what it sounds like, or null

            public void Tick(float dt)
            {
                float goal = wanted ? 1f : 0f;
                if (!Mathf.Approximately(place, goal))
                {
                    if (leaves != null && (place <= 0f || place >= 1f)) AudioDirector.Play(AudioRoutes.Tutorial(leaves));
                    place = Mathf.MoveTowards(place, goal, dt / MoveSeconds);
                    if (arrives != null && place >= 1f) AudioDirector.Play(AudioRoutes.Tutorial(arrives));
                }
                root.position = Vector2.Lerp(away, home, Mathf.SmoothStep(0f, 1f, place));
                bool there = wanted && place >= 1f;
                if (solid != null && solid.enabled != there) solid.enabled = there;
                bool visible = place > 0f;
                if (root.gameObject.activeSelf != visible) root.gameObject.SetActive(visible);
            }
        }

        private readonly List<Piece> pieces = new List<Piece>();
        private Piece low, high, bricks, model;
        private SpriteRenderer railView, arrow, tape;
        private readonly SpriteRenderer[] lit = new SpriteRenderer[Devices];
        private Vector2 arrowAt, tapeAt;
        private float tapeGone = 1f;
        private bool railWanted;

        /// <summary>Everything stands where it belongs.</summary>
        public bool Settled => pieces.TrueForAll(p => p.place >= 1f == p.wanted && (p.wanted || p.place <= 0f));
        public bool GateOpen => gate != null && gate.IsOpen;
        public bool ShowsMarker => arrow != null && arrow.enabled;
        public Vector2 MarkerAt => arrowAt;

        private void Awake()
        {
            low = Riser("Low platform");
            high = Riser("High platform");

            bricks = Make("Wall", 8);
            Picture(bricks.root, wall, BehindFloor, Vector2.zero);
            var box = bricks.root.gameObject.AddComponent<BoxCollider2D>();
            box.size = new Vector2(WallWidth, WallHeight);
            box.offset = new Vector2(0f, WallHeight * 0.5f);
            bricks.solid = box;
            bricks.arrives = "settle";

            model = Make("Model of the Shrine", 0);
            Picture(model.root, modelBase, BehindFloor - 2, Vector2.zero);
            model.arrives = "settle";
            model.home = new Vector2(DeviceX(2), 0f);
            model.away = model.home + Vector2.down * Below;
            for (int i = 0; i < Devices; i++) lit[i] = Picture(model.root, Frame(devices, i * 2), BehindFloor - 1, new Vector2(DeviceX(i) - DeviceX(2), DeviceY));

            railView = Picture(transform, rail, -3, new Vector2(15f, 0f));
            railView.color = Color.clear;
            arrow = Picture(transform, Frame(marker, 0), 20, Vector2.zero);
            tape = Picture(transform, Frame(cassette, 0), 9, Vector2.zero);
            arrow.enabled = tape.enabled = false;
            foreach (Piece p in pieces) p.Tick(0f);
        }

        private static Sprite Frame(Sprite[] strip, int index) => strip != null && strip.Length > 0 ? strip[index % strip.Length] : null;

        private Piece Make(string label, int layer)
        {
            var go = new GameObject(label) { layer = layer };
            go.transform.SetParent(transform, false);
            var piece = new Piece { root = go.transform };
            pieces.Add(piece);
            return piece;
        }

        private static SpriteRenderer Picture(Transform parent, Sprite sprite, int order, Vector2 at)
        {
            var go = new GameObject(sprite != null ? sprite.name : "Picture");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = at;
            var r = go.AddComponent<SpriteRenderer>();
            r.sprite = sprite;
            r.sortingOrder = order;
            return r;
        }

        private Piece Riser(string label)
        {
            Piece piece = Make(label, 11);
            piece.leaves = "chain";
            Picture(piece.root, platform, 2, Vector2.zero);
            foreach (float x in new[] { -1.625f, 1.625f })
                for (int i = 0; i < 6; i++) Picture(piece.root, chain, 1, new Vector2(x, i * 2f - 0.05f));
            var box = piece.root.gameObject.AddComponent<BoxCollider2D>();
            box.size = new Vector2(PlatformWidth, 0.25f);
            box.offset = new Vector2(0f, -0.125f);
            box.usedByEffector = true;
            var effector = piece.root.gameObject.AddComponent<PlatformEffector2D>();
            effector.useOneWay = true;
            effector.surfaceArc = 160f;
            effector.useSideFriction = false;
            piece.solid = box;
            return piece;
        }

        // ---------------------------------------------------------------- requests

        public void SetCourse(Vector2 lowAt, Vector2 highAt, float wallX)
        {
            Place(low, lowAt, lowAt + Vector2.up * Above);
            Place(high, highAt, highAt + Vector2.up * Above);
            Place(bricks, new Vector2(wallX, 0f), new Vector2(wallX, -WallBelow));
        }

        private static void Place(Piece piece, Vector2 home, Vector2 away) { piece.home = home; piece.away = away; piece.wanted = true; }

        public void ShowModel(bool on)
        {
            model.wanted = on;
            for (int i = 0; i < Devices; i++) Light(i, false);
        }

        public void ShowRail(bool on) => railWanted = on;
        public void Light(int device, bool on) { if (lit[device] != null) lit[device].sprite = Frame(devices, device * 2 + (on ? 1 : 0)); }

        /// <param name="point">What it points at; it hovers above.</param>
        public void ShowMarker(Vector2 point) { arrowAt = point; arrow.enabled = true; }
        public void HideMarker() => arrow.enabled = false;
        public void ShowCassette(Vector2 at) { tapeAt = at; tapeGone = 0f; tape.color = Color.white; tape.enabled = true; }
        public void TakeCassette() { if (tape.enabled && tapeGone <= 0f) tapeGone = 0.001f; }
        public void OpenGate() { if (gate != null) gate.Open(); }
        public void CloseGate() { if (gate != null) gate.Close(); }

        /// <summary>An empty room.</summary>
        public void Clear()
        {
            foreach (Piece p in pieces) p.wanted = false;
            railWanted = false;
            HideMarker();
            tape.enabled = false;
            CloseGate();
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            foreach (Piece p in pieces) p.Tick(dt);
            railView.color = new Color(1f, 1f, 1f, Mathf.MoveTowards(railView.color.a, railWanted ? 1f : 0f, dt * 3f));
            int frame = Mathf.FloorToInt(Time.time * 8f);
            if (arrow.enabled)
            {
                arrow.sprite = Frame(marker, frame);
                arrow.transform.position = arrowAt + new Vector2(0f, 2.9f + 0.12f * Mathf.Sin(Time.time * 4f));
            }
            if (!tape.enabled) return;
            tape.sprite = Frame(cassette, frame);
            if (tapeGone > 0f)
            {
                tapeGone += dt * 2.5f;
                tape.color = Palette.Alpha(Color.white, 1f - tapeGone);
                if (tapeGone >= 1f) tape.enabled = false;
            }
            tape.transform.position = tapeAt + new Vector2(0f, 0.1f * Mathf.Sin(Time.time * 3f) + tapeGone * 1.2f);
        }
    }
}
