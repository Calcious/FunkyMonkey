using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>
    /// Light and lines around a Remix Attack in the arena: the dark behind the fighters, after-images and copies of Funky, cuts that hang
    /// in the air, and streaks that rush past. Drawn with one white pixel and Funky's own sprites, so it needs no pictures. Runs on the show's clock.
    /// </summary>
    [DefaultExecutionOrder(150)] // after the camera has moved
    public class ShowFx : MonoBehaviour
    {
        private const int Ghosts = 18, Lines = 16, Streaks = 22, Copies = 6;
        private const float GhostEvery = 0.028f, GhostLife = 0.34f, FadeOut = 0.3f;

        private struct Line { public Vector2 From, To; public float Width, Age, Life; }

        private Transform root;
        private SpriteRenderer dark;
        private SpriteRenderer[] ghosts, copies, edges, cores, streaks;
        private MeshRenderer[] ghostBlades, copyBlades;   // the katana he wears, drawn over the plain one of the picture
        private SpriteRenderer handOf;
        private KatanaInHand hand;
        private readonly float[] ghostAge = new float[Ghosts];
        private readonly Line[] lines = new Line[Lines];
        private readonly Vector3[] streakAt = new Vector3[Streaks];   // across -1 to 1, along 0 to 1, speed
        private int nextGhost, nextLine, nextCopy;
        private float untilGhost, dim, dimFrom, dimTo, dimAge, dimSeconds, streaksLeft, streakAngle, streakWay;
        private Color tint, second, shade;
        private bool on;

        public float Darkness => dim;
        public int CopiesShown { get { int n = 0; if (copies != null) foreach (SpriteRenderer c in copies) if (c.enabled) n++; return n; } }

        private bool Prepare()
        {
            if (root != null) return true;
            VfxLibrary library = VfxLibrary.Load();
            if (library == null || library.solidMaterial == null || library.effectMaterial == null) return false;
            root = new GameObject("Show").transform;
            root.SetParent(transform, false);
            Sprite pixel = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
            dark = Make("Dark", pixel, library.effectMaterial, FxOrder.Dim);
            ghosts = Many(Ghosts, "Ghost", null, library.solidMaterial, RemixPerformance.FunkyOrder - 2);
            copies = Many(Copies, "Copy", null, library.solidMaterial, RemixPerformance.FunkyOrder - 1);
            ghostBlades = Blades(ghosts);
            copyBlades = Blades(copies);
            edges = Many(Lines, "Edge", pixel, library.effectMaterial, FxOrder.Slash + 3);
            cores = Many(Lines, "Core", pixel, library.effectMaterial, FxOrder.Slash + 4);
            streaks = Many(Streaks, "Streak", pixel, library.effectMaterial, FxOrder.Dim + 1);
            return true;
        }

        private SpriteRenderer[] Many(int count, string label, Sprite sprite, Material material, int order)
        {
            var made = new SpriteRenderer[count];
            for (int i = 0; i < count; i++) made[i] = Make(label + " " + i, sprite, material, order);
            return made;
        }

        private static MeshRenderer[] Blades(SpriteRenderer[] owners)
        {
            var made = new MeshRenderer[owners.Length];
            for (int i = 0; i < made.Length; i++)
            {
                var go = new GameObject("Blade", typeof(MeshFilter));
                go.transform.SetParent(owners[i].transform, false);
                made[i] = go.AddComponent<MeshRenderer>();
                made[i].sortingOrder = owners[i].sortingOrder;
                made[i].enabled = false;
            }
            return made;
        }

        private SpriteRenderer Make(string label, Sprite sprite, Material material, int order)
        {
            var go = new GameObject(label);
            go.transform.SetParent(root, false);
            var r = go.AddComponent<SpriteRenderer>();
            r.sprite = sprite;
            r.sharedMaterial = material;
            r.sortingOrder = order;
            r.enabled = false;
            return r;
        }

        public void Begin(RemixShow show, float way)
        {
            if (!Prepare()) return;
            Clear();
            on = true;
            tint = show.Tint;
            second = show.Second;
            shade = show.Shade;
            streakWay = way;
        }

        public void Dim(float darkness, float seconds)
        {
            dimFrom = dim;
            dimTo = darkness;
            dimAge = 0f;
            dimSeconds = Mathf.Max(0.01f, seconds);
        }

        /// <summary>The fight goes on: the light comes back, what hangs in the air fades.</summary>
        public void End()
        {
            on = false;
            streaksLeft = 0f;
            Dim(0f, FadeOut);
            if (copies != null) for (int i = 0; i < Copies; i++) copies[i].enabled = copyBlades[i].enabled = false;
        }

        public void Clear()
        {
            on = false;
            dim = dimTo = dimFrom = streaksLeft = 0f;
            if (root == null) return;
            foreach (Renderer r in root.GetComponentsInChildren<Renderer>(true)) r.enabled = false;
        }

        public void Cut(Vector2 from, Vector2 to, float width, float seconds)
        {
            if (!Prepare()) return;
            lines[nextLine] = new Line { From = from, To = to, Width = width, Life = seconds };
            nextLine = (nextLine + 1) % Lines;
        }

        public void Rush(float seconds, float angle)
        {
            if (!Prepare()) return;
            streaksLeft = seconds;
            streakAngle = angle * streakWay;
            for (int i = 0; i < Streaks; i++) streakAt[i] = new Vector3(Hash(i, 1) * 2f - 1f, Hash(i, 2), 1.6f + Hash(i, 3) * 1.8f);
        }

        public void Copy(SpriteRenderer funky, Color color)
        {
            if (!Prepare() || funky == null) return;
            Match(copies[nextCopy], copyBlades[nextCopy], funky, Palette.Alpha(color, 0.75f));
            nextCopy = (nextCopy + 1) % Copies;
        }

        /// <summary>Call every frame of the show.</summary>
        public void Trail(SpriteRenderer funky, bool ghostly, float dt)
        {
            untilGhost -= dt;
            if (!ghostly || untilGhost > 0f || funky == null || !funky.enabled || !Prepare()) return;
            untilGhost = GhostEvery;
            Match(ghosts[nextGhost], ghostBlades[nextGhost], funky, nextGhost % 2 == 0 ? tint : second);
            ghostAge[nextGhost] = 0f;
            nextGhost = (nextGhost + 1) % Ghosts;
        }

        private void Match(SpriteRenderer copy, MeshRenderer blade, SpriteRenderer funky, Color color)
        {
            copy.sprite = funky.sprite;
            copy.flipX = funky.flipX;
            copy.transform.SetPositionAndRotation(funky.transform.position, funky.transform.rotation);
            copy.transform.localScale = funky.transform.lossyScale;
            copy.color = color;
            copy.enabled = true;
            if (handOf != funky || hand == null) { handOf = funky; hand = funky.GetComponent<KatanaInHand>(); }
            if (hand == null) blade.enabled = false;
            else hand.Stamp(blade, blade.GetComponent<MeshFilter>(), color);
        }

        private static float Hash(int a, int b) => Mathf.Repeat(Mathf.Sin(a * 12.9898f + b * 78.233f) * 43758.547f, 1f);

        private void LateUpdate()
        {
            if (root == null) return;
            float dt = PixelMath.ShowDelta;
            Camera view = Camera.main;
            if (view == null) return;
            float high = view.orthographicSize * 2f, wide = high * view.aspect;
            Vector2 middle = view.transform.position;

            dimAge += dt;
            dim = Mathf.Lerp(dimFrom, dimTo, dimAge / Mathf.Max(0.01f, dimSeconds));
            dark.enabled = dim > 0.01f;
            dark.transform.position = middle;
            dark.transform.localScale = new Vector3(wide * 1.6f, high * 2f, 1f);
            dark.color = Palette.Alpha(shade, dim);

            for (int i = 0; i < Ghosts; i++)
            {
                if (!ghosts[i].enabled) continue;
                ghostAge[i] += dt;
                float t = ghostAge[i] / GhostLife;
                if (t >= 1f) { ghosts[i].enabled = ghostBlades[i].enabled = false; continue; }
                ghosts[i].color = Palette.Alpha(ghosts[i].color, t < 0.33f ? 0.7f : t < 0.66f ? 0.45f : 0.2f);   // stepped, as everywhere
                if (ghostBlades[i].enabled) KatanaInHand.Fade(ghostBlades[i], ghosts[i].color);
            }
            for (int i = 0; i < Lines; i++) DrawLine(i, dt);
            DrawStreaks(dt, middle, wide, high);
        }

        // Opens in an instant, holds, and closes to nothing.
        private void DrawLine(int i, float dt)
        {
            ref Line l = ref lines[i];
            if (l.Life <= 0f) return;
            l.Age += dt;
            float t = l.Age / l.Life;
            if (t >= 1f) { l.Life = 0f; edges[i].enabled = cores[i].enabled = false; return; }
            float open = Mathf.Clamp01(l.Age / 0.06f), shut = 1f - Mathf.Clamp01((t - 0.55f) / 0.45f);
            Vector2 way = l.To - l.From, tip = l.From + way * open;
            float width = l.Width * (0.35f + 0.65f * shut), angle = Mathf.Atan2(way.y, way.x) * Mathf.Rad2Deg;
            Stretch(edges[i], l.From, tip, width, angle, i % 2 == 0 ? tint : second);
            Stretch(cores[i], l.From, tip, width * 0.4f, angle, Color.white);
        }

        private static void Stretch(SpriteRenderer r, Vector2 from, Vector2 to, float width, float angle, Color color)
        {
            r.enabled = true;
            r.transform.SetPositionAndRotation((from + to) * 0.5f, Quaternion.Euler(0f, 0f, angle));
            r.transform.localScale = new Vector3(Mathf.Max(0.01f, Vector2.Distance(from, to)), Mathf.Max(1f / PixelMath.PixelsPerUnit, width), 1f);
            r.color = color;
        }

        private void DrawStreaks(float dt, Vector2 middle, float wide, float high)
        {
            streaksLeft -= dt;
            bool show = on && streaksLeft > 0f;
            var turn = Quaternion.Euler(0f, 0f, streakAngle);
            for (int i = 0; i < Streaks; i++)
            {
                streaks[i].enabled = show;
                if (!show) continue;
                Vector3 s = streakAt[i];
                s.y = Mathf.Repeat(s.y - s.z * dt, 1f);
                streakAt[i] = s;
                Vector2 at = turn * new Vector2((s.y - 0.5f) * (wide + 8f) * streakWay, s.x * high * 0.62f);
                streaks[i].transform.SetPositionAndRotation(PixelMath.Snap((Vector3)(middle + at)), turn);
                streaks[i].transform.localScale = new Vector3(2.5f + s.z * 1.5f, i % 3 == 0 ? 0.09375f : 0.0625f, 1f);
                streaks[i].color = Palette.Alpha(i % 2 == 0 ? tint : second, 0.55f);
            }
        }
    }
}
