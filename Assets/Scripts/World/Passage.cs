using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>How the fight travels to its next place.</summary>
    public enum PassageKind
    {
        /// <summary>The floor breaks: down a shaft on a piece of it.</summary>
        Fall,
        /// <summary>Something throws both up through a shaft and out of the floor above.</summary>
        Launch,
        /// <summary>A vehicle carries both sideways through a tunnel.</summary>
        Ride,
        /// <summary>The wall is open: Funky runs through himself.</summary>
        Run
    }

    /// <summary>Where a trip is, as plain numbers.</summary>
    public static class TravelMath
    {
        /// <summary>Share of the way after a share of the time: speeds up over "gain", brakes over "brake", even in between.</summary>
        public static float Way(float t, float gain, float brake)
        {
            t = Mathf.Clamp01(t);
            gain = Mathf.Max(0.001f, gain);
            brake = Mathf.Max(0.001f, brake);
            float top = 1f / (1f - gain * 0.5f - brake * 0.5f);
            if (t < gain) return top * t * t / (2f * gain);
            if (t <= 1f - brake) return top * (t - gain * 0.5f);
            float left = 1f - t;
            return 1f - top * left * left / (2f * brake);
        }
    }

    /// <summary>
    /// The way between two places: painted ends, a tile that repeats, and for most kinds something to stand on.
    /// Everything is laid out along the way from 0, where it leaves the old place, to Length, where it enters the next.
    /// BossStages moves it.
    /// </summary>
    public class Passage : MonoBehaviour
    {
        public PassageKind kind;
        [Tooltip("Ride and Run: -1 left, 1 right.")] public int direction = -1;
        public Sprite tile, startEnd, finishEnd;
        public Sprite[] vehicle, debris;
        [Tooltip("How often the tile repeats.")] public int tiles = 2;
        [Tooltip("Length of a tile and how much of an end lies over its place.")] public float tileLength = 22.5f, overlap = 3f;
        public float seconds = 3.6f;
        [Range(0.01f, 0.9f)] public float gain = 0.3f, brake = 0.05f;
        [Tooltip("Fall only: free fall at once, without a platform to stand on.")] public bool plunge;
        [Tooltip("Something big that falls with them, such as a bell.")] public Sprite companion;
        [Tooltip("Half of what they can stand on.")] public float halfRide = 5.6f;
        [Tooltip("Run only: a course to get over instead of a plain floor. It has a backdrop of its own, so there is no tile.")] public BridgeCourse course;

        public bool Upright => kind == PassageKind.Fall || kind == PassageKind.Launch;
        /// <summary>Which way the fighters go.</summary>
        public Vector2 Way => kind == PassageKind.Fall ? Vector2.down : kind == PassageKind.Launch ? Vector2.up : new Vector2(direction, 0f);

        private const int PictureOrder = 5, RideOrder = 7, DebrisOrder = 13;
        /// <summary>Above the floor, where the ceiling of a place begins to hide.</summary>
        public const float Ceiling = 9.6f;

        private readonly List<SpriteRenderer> pictures = new List<SpriteRenderer>();
        private readonly List<Flying> pieces = new List<Flying>();
        private Transform ride;
        private SpriteRenderer rideView;
        private readonly List<Collider2D> rideSolids = new List<Collider2D>();
        private sealed class Flying { public Transform at; public SpriteRenderer view; public float speed, spin; }

        /// <summary>How far apart the places are. The floors for Fall and Launch, the facing edges for Ride and Run.</summary>
        public float Length => kind == PassageKind.Fall || kind == PassageKind.Launch
            ? Height(startEnd) + Height(finishEnd) + tiles * tileLength + Ceiling
            : Wide(startEnd) + Wide(finishEnd) + tiles * tileLength - 2f * overlap;

        private static float Height(Sprite s) => s != null ? s.bounds.size.y : 0f;
        private static float Wide(Sprite s) => s != null ? s.bounds.size.x : 0f;

        /// <summary>Paints the way. "origin" is the middle of the old floor for Fall and Launch, the open edge of the old place at floor height for Ride and Run.</summary>
        public void Lay(Vector2 origin)
        {
            transform.position = origin;
            if (pictures.Count > 0) return;
            if (Upright)
            {
                // Built from the top down, whichever way they travel.
                Sprite top = kind == PassageKind.Fall ? startEnd : finishEnd, bottom = kind == PassageKind.Fall ? finishEnd : startEnd;
                float y = kind == PassageKind.Fall ? 0f : Length;
                y = Down(top, y);
                for (int i = 0; i < tiles; i++) y = Down(tile, y);
                Down(bottom, y);
            }
            else
            {
                // Pictures are 2 units deeper than the floor line.
                float at = -overlap;
                at = Along(startEnd, at);
                for (int i = 0; i < tiles; i++) at = course != null ? at + tileLength : Along(tile, at);
                Along(finishEnd, at);
            }
        }

        private float Down(Sprite s, float top)
        {
            if (s == null) return top;
            Vector2 size = s.bounds.size;
            Picture(s, new Vector2(0f, top - size.y * 0.5f));
            return top - size.y;
        }

        private float Along(Sprite s, float from)
        {
            if (s == null) return from;
            Vector2 size = s.bounds.size;
            Picture(s, new Vector2(direction * (from + size.x * 0.5f), size.y * 0.5f - 2f));
            return from + size.x;
        }

        private SpriteRenderer Picture(Sprite s, Vector2 middle)
        {
            var go = new GameObject(s.name);
            go.transform.SetParent(transform, false);
            go.transform.localPosition = middle - (Vector2)s.bounds.center;
            var r = go.AddComponent<SpriteRenderer>();
            r.sprite = s;
            r.sortingOrder = PictureOrder;
            pictures.Add(r);
            return r;
        }

        /// <summary>Opacity of the end that lies over the next place, for closing the hole they came through.</summary>
        public void FadeFinish(float alpha)
        {
            SpriteRenderer end = pictures.Find(p => p.sprite == finishEnd);
            if (end != null) end.color = new Color(1f, 1f, 1f, Mathf.Clamp01(alpha));
        }

        public void HidePictures()
        {
            foreach (SpriteRenderer p in pictures) p.enabled = false;
        }

        // ---------------------------------------------------------------- what carries them

        /// <summary>Puts the vehicle under the fighters. It is a floor with a wall at each end.</summary>
        public void Board(Vector2 floor)
        {
            ride = new GameObject("Ride").transform;
            ride.position = floor;
            Solid(new Vector2(0f, -1.25f), new Vector2(halfRide * 2f + 2f, 2.5f));
            for (int side = -1; side <= 1; side += 2) Solid(new Vector2(side * (halfRide + 0.5f), 8f), new Vector2(1f, 24f));
            if (vehicle == null || vehicle.Length == 0) return;
            var go = new GameObject("Picture");
            go.transform.SetParent(ride, false);
            Bounds b = vehicle[0].bounds;
            go.transform.localPosition = new Vector3(-b.center.x, 1.5f - b.max.y, 0f);   // the flat top is 48 px below the upper edge
            rideView = go.AddComponent<SpriteRenderer>();
            rideView.sprite = vehicle[0];
            rideView.sortingOrder = RideOrder;
            var strip = go.AddComponent<LoopingStrip>();
            strip.frames = vehicle;
            strip.fps = 12f;
            strip.randomStart = false;
        }

        private void Solid(Vector2 middle, Vector2 size)
        {
            var box = new GameObject("Solid") { layer = 8 }.AddComponent<BoxCollider2D>();
            box.transform.SetParent(ride, false);
            box.offset = middle;
            box.size = size;
            rideSolids.Add(box);
        }

        /// <summary>Something big that comes down between them, passes and falls on below. Height is seen from the fighters.</summary>
        public void ShowCompanion(float height, float turn)
        {
            if (companion == null || ride == null) return;
            if (falling == null)
            {
                falling = new GameObject("Companion").AddComponent<SpriteRenderer>();
                falling.transform.SetParent(ride, false);
                falling.sprite = companion;
                falling.sortingOrder = PictureOrder + 1;
            }
            falling.transform.localPosition = new Vector3(0f, height, 0f);
            falling.transform.localRotation = Quaternion.Euler(0f, 0f, turn);
        }
        private SpriteRenderer falling;

        /// <summary>The picture of the vehicle, apart from the floor it stands for: it drives in and out.</summary>
        public void ShowRide(Vector2 offset)
        {
            if (rideView == null) return;
            Bounds b = vehicle[0].bounds;
            rideView.transform.localPosition = new Vector3(-b.center.x + offset.x, 1.5f - b.max.y + offset.y, 0f);
        }

        public void Unboard()
        {
            foreach (Collider2D c in rideSolids) if (c != null) c.enabled = false;
        }

        /// <summary>Everything that stays with the fighters goes along when the world is exchanged around them.</summary>
        public void Carry(Vector2 by)
        {
            transform.position += (Vector3)by;
            if (ride != null) ride.position += (Vector3)by;
            foreach (Flying f in pieces) f.at.position += (Vector3)by;
        }

        // ---------------------------------------------------------------- loose pieces

        public void Scatter(Rect view, int count)
        {
            if (debris == null || debris.Length == 0) return;
            for (int i = 0; i < count; i++)
            {
                var go = new GameObject("Debris");
                go.transform.SetParent(transform.parent, false);
                go.transform.position = new Vector3(Random.Range(view.xMin, view.xMax), Random.Range(view.yMin, view.yMax), 0f);
                var r = go.AddComponent<SpriteRenderer>();
                r.sprite = debris[i % debris.Length];
                bool near = i % 4 == 0;
                r.sortingOrder = near ? DebrisOrder : PictureOrder + 1;
                go.transform.localScale = Vector3.one * (near ? 1.5f : 1f);
                pieces.Add(new Flying { at = go.transform, view = r, speed = Random.Range(0.15f, near ? 0.7f : 0.45f), spin = 90f * Random.Range(1, 4) * (i % 2 == 0 ? 1f : -1f) });
            }
        }

        /// <param name="worldSpeed">How fast the scenery passes, in the direction it moves.</param>
        public void Fly(Vector2 worldSpeed, Rect view, float dt)
        {
            foreach (Flying f in pieces)
            {
                Vector3 p = f.at.position + (Vector3)(worldSpeed * f.speed * dt);
                const float edge = 1.2f;
                if (p.x < view.xMin - edge) p.x = view.xMax + edge; else if (p.x > view.xMax + edge) p.x = view.xMin - edge;
                if (p.y < view.yMin - edge) p.y = view.yMax + edge; else if (p.y > view.yMax + edge) p.y = view.yMin - edge;
                f.at.position = p;
                // Quarter turns keep the pixels square.
                f.at.rotation = Quaternion.Euler(0f, 0f, Mathf.Floor(Time.time * f.spin / 90f) * 90f);
            }
        }

        /// <param name="everything">Also the painted way. Otherwise the opening in the wall stays.</param>
        public void Clear(bool everything)
        {
            foreach (Flying f in pieces) if (f.at != null) Destroy(f.at.gameObject);
            pieces.Clear();
            if (ride != null) Destroy(ride.gameObject);
            rideSolids.Clear();
            if (everything) HidePictures();
        }

        /// <summary>A floor to run on, from inside the old place to inside the new one.</summary>
        public void Pave()
        {
            var box = new GameObject("Floor") { layer = 8 }.AddComponent<BoxCollider2D>();
            box.transform.SetParent(transform, false);
            box.offset = new Vector2(direction * Length * 0.5f, -1.25f);
            box.size = new Vector2(Length + 2f, 2.5f);
        }
    }
}
