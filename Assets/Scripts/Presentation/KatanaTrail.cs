using UnityEngine;
using UnityEngine.Rendering;

namespace FunkyMonkey
{
    /// <summary>
    /// The light that a swing leaves behind: a thin streak along the path of its point, white-hot at the blade, then in the color of the katana, and running out to nothing. It is
    /// only ever added to what is behind it, so it can never look like paint. Every katana has its own. Drawn in whole pixels behind Funky and behind the slash of his move, and never further out than the blade has been.
    /// </summary>
    public sealed class KatanaTrail
    {
        /// <summary>Lights in the blade itself.</summary>
        public const int Lights = 9;
        private const int Memory = 10, MaxDots = 8000, Grid = 256;
        /// <summary>Units in a second at the point. The slow beginning of a swing stays below.</summary>
        private const float Fast = 7f;
        private const float Seconds = 0.22f, CalmSeconds = 0.16f, Pixel = 1f / PixelMath.PixelsPerUnit;
        /// <summary>Pixels: the streak with its soft edges, the record with its grooves, and what stays free between the light and the blade.</summary>
        private const float Widest = 8f, Record = 17f, Gap = 2f;

        private struct Place
        {
            public Vector2 Hand, Along;
            public float Tip, Age, Way, Left, Right, Floor, Front;
            public bool Joined;
        }

        private readonly Place[] places = new Place[Memory];
        private readonly Vector3[] corners = new Vector3[MaxDots * 4];
        private readonly Color32[] colors = new Color32[MaxDots * 4];
        private readonly int[] taken = new int[Grid * Grid], held = new int[Grid * Grid], all = new int[MaxDots * 6];
        private readonly Mesh mesh;
        private readonly MeshRenderer picture;
        private readonly GameObject home;
        private KatanaLook look;
        private Style style;
        private Color hot, glow, tail;
        private int count, round;
        private bool broken;

        public KatanaTrail(UnityEngine.SceneManagement.Scene scene, Material material)
        {
            home = new GameObject("Katana Trail");
            UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(home, scene);
            home.transform.position = new Vector3(0f, 0f, 0.01f);   // behind whatever shares its place in the order
            mesh = new Mesh { name = "Katana Trail" };
            mesh.MarkDynamic();
            for (int i = 0; i < MaxDots; i++)
            {
                int v = i * 4, t = i * 6;
                all[t] = v; all[t + 1] = v + 1; all[t + 2] = v + 2; all[t + 3] = v; all[t + 4] = v + 2; all[t + 5] = v + 3;
            }
            home.AddComponent<MeshFilter>().sharedMesh = mesh;
            picture = home.AddComponent<MeshRenderer>();
            picture.sharedMaterial = material;
            picture.shadowCastingMode = ShadowCastingMode.Off;
            picture.enabled = false;
        }

        /// <summary>Pixels that shine now.</summary>
        public int Dots { get; private set; }
        public Bounds Bounds => mesh.bounds;
        public int Order => picture.sortingOrder;

        public void Wear(KatanaLook next) { look = next; style = Of(next.Art); (hot, glow, tail) = Colors(style); Clear(); }

        /// <summary>All light goes out at once.</summary>
        public void Clear()
        {
            count = 0;
            Dots = 0;
            broken = false;
            if (picture != null) picture.enabled = false;
        }

        /// <summary>What shines goes on fading, but the next place is not joined to it: another move, a leap, the end of a swing.</summary>
        public void Break() => broken = true;

        /// <summary>A new picture of Funky in a swing, or he has moved: where the sword is now.</summary>
        /// <param name="tip">From the hand to the point, in units.</param>
        /// <param name="left">The light keeps between these two, as the blow reaches no further. The blade itself may have been beyond.</param>
        public void Move(Vector2 hand, Vector2 along, float tip, bool newPicture, float left = float.MinValue, float right = float.MaxValue, float floor = float.MinValue, float front = 1f)
        {
            // between two pictures he only slides: the next place follows once he is far enough from the one before
            if (count > 0 && !newPicture && !broken && (hand - places[0].Hand).sqrMagnitude < 0.09f) return;
            var now = new Place { Hand = hand, Along = along, Tip = tip, Left = left, Right = right, Floor = floor, Front = front };
            if (count > 0)
            {
                Place last = places[0];
                float way = Vector2.Distance(hand + along * tip, last.Hand + last.Along * last.Tip);
                now.Joined = !broken && way / Mathf.Max(last.Age, 0.012f) > Fast && (Vector2.Dot(along, last.Along) > -0.9f || !Level(along, last.Along));
                now.Way = now.Joined ? last.Way + way * PixelMath.PixelsPerUnit : 0f;
            }
            broken = false;
            for (int i = Mathf.Min(count, Memory - 1); i > 0; i--) places[i] = places[i - 1];
            places[0] = now;
            if (count < Memory) count++;
        }

        /// <summary>The newest place was not shown in a picture and lies this long back.</summary>
        public void Older(float seconds) => places[0].Age += seconds;

        public void Tick(float delta, SpriteRenderer body)
        {
            bool calm = PresentationSettings.ReducedFlashing;
            float life = calm ? CalmSeconds : Seconds;
            for (int i = 0; i < count; i++) places[i].Age += delta;
            while (count > 1 && places[count - 1].Age > life && places[count - 2].Age > life) count--;

            Dots = 0;
            if (++round == int.MaxValue) round = 1;
            for (int i = 0; i < count - 1 && Dots < MaxDots; i++) if (places[i].Joined) Sweep(places[i], places[i + 1], life, calm, i == 0);
            bool show = Dots > 0;
            if (picture.enabled != show) picture.enabled = show;
            if (!show) return;
            mesh.Clear();
            mesh.SetVertices(corners, 0, Dots * 4);
            mesh.SetColors(colors, 0, Dots * 4);
            mesh.SetTriangles(all, 0, Dots * 6, 0);
            picture.sortingLayerID = body.sortingLayerID;
            picture.sortingOrder = body.sortingOrder - 1;
        }

        private static bool Level(Vector2 a, Vector2 b) => Mathf.Abs(a.y) < 0.6f && Mathf.Abs(b.y) < 0.6f && Mathf.Abs(a.y - b.y) < 0.7f;

        private void Sweep(in Place now, in Place before, float life, bool calm, bool atBlade)
        {
            float turn = Vector2.SignedAngle(before.Along, now.Along) * Mathf.Deg2Rad, start = Mathf.Atan2(before.Along.y, before.Along.x);
            Vector2 a = now.Hand + now.Along * now.Tip, b = before.Hand + before.Along * before.Tip;
            float floor = now.Floor;
            bool wall = now.Right < 1e6f && before.Right < 1e6f;   // from blow to blow the edge moves along, so that the path has no kink
            float length = (Mathf.Abs(turn) * Mathf.Max(now.Tip, before.Tip) + Vector2.Distance(now.Hand, before.Hand)) * PixelMath.PixelsPerUnit;
            // from one side to the other he spins with a level blade: its point runs along a flat ring, not over his head
            Vector2 from = before.Along * before.Tip, to = now.Along * now.Tip;
            bool flat = Mathf.Abs(turn) > 1.9f && Level(before.Along, now.Along);
            // half a circle between two pictures: he cuts in front of him, not behind his back
            if (!flat && Mathf.Abs(turn) > 2.4f && Mathf.Cos(start + turn / 2f) * now.Front < 0f)
            {
                turn -= Mathf.Sign(turn) * Mathf.PI * 2f;
                length = (Mathf.Abs(turn) * Mathf.Max(now.Tip, before.Tip) + Vector2.Distance(now.Hand, before.Hand)) * PixelMath.PixelsPerUnit;
            }
            if (flat) length = Vector2.Distance(a, b) * PixelMath.PixelsPerUnit * 1.15f;
            int steps = Mathf.Clamp(Mathf.CeilToInt(length / 0.8f), 1, 260);
            for (int s = 0; s < steps; s++)
            {
                float t = (s + 0.5f) / steps, age = Mathf.Lerp(before.Age, now.Age, t) / life;
                if (age >= 1f || atBlade && (1f - t) * length < Gap) continue;
                float angle = start + turn * t, way = Mathf.Lerp(now.Way - length, now.Way, t), tip = Mathf.Lerp(before.Tip, now.Tip, t);
                var along = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                if (flat)
                {
                    float round = Mathf.PI * t;
                    Vector2 level = Vector2.Lerp(from, to, 0.5f - 0.5f * Mathf.Cos(round)) + Vector2.down * (0.24f * Mathf.Sin(round) * tip);
                    tip = Mathf.Max(level.magnitude, Pixel);
                    along = level / tip;
                }
                Vector2 end = Vector2.Lerp(before.Hand, now.Hand, t) + along * (tip - Pixel);
                float left = wall ? Mathf.Lerp(before.Left, now.Left, t) : now.Left, right = wall ? Mathf.Lerp(before.Right, now.Right, t) : now.Right, middle = Mathf.Lerp(before.Hand.x, now.Hand.x, t);
                end.x = end.x > middle ? middle + Within(end.x - middle, right - middle, tip) : middle - Within(middle - end.x, middle - left, tip);
                float full = Mathf.Min(style == Style.Record ? Record : Widest, tip * PixelMath.PixelsPerUnit * 0.45f) * (1f - age * age) * (1f - age * 0.35f);
                float wide = Width(full, way);
                if (wide < 0.8f) continue;
                for (int depth = 0; depth < wide; depth++)
                {
                    Vector2 at = end - along * (depth * Pixel);
                    if (at.y < floor) continue;
                    int x = Mathf.FloorToInt(at.x * PixelMath.PixelsPerUnit), y = Mathf.FloorToInt(at.y * PixelMath.PixelsPerUnit), cell = (y & Grid - 1) * Grid + (x & Grid - 1);
                    if (!Shines(depth, wide, way, age, x, y, out Color tint, out float level)) continue;
                    tint.a = level * (age < 0.3f ? 1f : age < 0.55f ? 0.9f : age < 0.8f ? 0.75f : 0.55f) * (calm ? 0.6f : 1f);   // clear steps, no soft fade
                    if (taken[cell] == round)   // where the streak meets itself the brighter light counts
                    {
                        int v = held[cell] * 4;
                        if (colors[v].a < (byte)(tint.a * 255f)) colors[v] = colors[v + 1] = colors[v + 2] = colors[v + 3] = tint;
                        continue;
                    }
                    taken[cell] = round;
                    held[cell] = Dots;
                    Dot(x, y, tint);
                    if (Dots == MaxDots) return;
                }
            }
        }

        /// <summary>The blow reaches less far than the point swings: the path is pressed together softly towards that edge instead of running straight along it.</summary>
        private static float Within(float far, float allowed, float tip)
        {
            float knee = allowed * 0.7f;
            if (tip <= allowed || far <= knee || allowed <= Pixel) return Mathf.Min(far, Mathf.Max(allowed, 0f));
            return knee + (allowed - knee) * (1f - Mathf.Exp(-(far - knee) / (allowed - knee)));
        }

        // ---------------------------------------------------------------- every master lets the light die in his own way

        private enum Style { Stripes, Embers, Laser, Rust, Meter, Gold, Torn, Feather, Glitter, Record }

        private static Style Of(string art)
        {
            switch (art)
            {
                case "goat": return Style.Embers;
                case "hawk": return Style.Laser;
                case "crow": return Style.Rust;
                case "dub": return Style.Meter;
                case "rap": return Style.Gold;
                case "punk": return Style.Torn;
                case "owl": return Style.Feather;
                case "pop": return Style.Glitter;
                case "mantis": return Style.Record;
                default: return Style.Stripes;
            }
        }

        /// <summary>At the blade, behind it, and where it dies. No dark gold and no brown: weak light of these colors would look like dirt.</summary>
        private static (Color, Color, Color) Colors(Style style)
        {
            Color C(int rgb) => new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255);
            switch (style)
            {
                case Style.Embers: return (C(0xFFF4D0), C(0xFF7A1E), C(0xF02C48));
                case Style.Laser: return (C(0xE8FCFF), C(0x3CC8FF), C(0xFF4FC8));
                case Style.Rust: return (C(0xFFF0D8), C(0xFF8A30), C(0xE8344C));
                case Style.Meter: return (C(0xE8FFF8), C(0x28E0E0), C(0x2A8CFF));
                case Style.Gold: return (C(0xFFFFE4), C(0xFFE23C), C(0x58E070));
                case Style.Torn: return (C(0xF4FFD0), C(0x9BFF2E), C(0xC058FF));
                case Style.Feather: return (C(0xF4EEFF), C(0xA484FF), C(0x6450FF));
                case Style.Glitter: return (C(0xFFF0FA), C(0xFF6EC8), C(0x9AF2FF));
                case Style.Record: return (C(0xFFFBE0), C(0xFFE27A), C(0xF2C64C));
                default: return (C(0xFFF8DC), C(0xFFC83C), C(0xFF3C78));
            }
        }

        /// <summary>The same for the same place, so that nothing flickers.</summary>
        private static float Chance(int x, int y)
        {
            unchecked { uint h = (uint)(x * 374761393 + y * 668265263); h = (h ^ h >> 13) * 1274126177; return ((h ^ h >> 16) & 0xFFFF) / 65536f; }
        }

        private float Width(float full, float way)
        {
            switch (style)
            {
                case Style.Embers: return full * (0.75f + 0.25f * Chance(Mathf.FloorToInt(way / 2f), 1));
                case Style.Meter: return full * (0.55f + 0.45f * Chance(Mathf.FloorToInt(way / 6f), 2));        // the bars of a level meter
                case Style.Torn: return full * (0.4f + 0.45f * Chance(Mathf.FloorToInt(way / 5f), 3));
                case Style.Feather: return full * (0.6f + 0.4f * Mathf.Repeat(way / 8f, 1f));
                case Style.Gold: return Mathf.Repeat(way, 24f) < 7f ? full : full * 0.75f;                       // swells on every beat
                default: return full;
            }
        }

        /// <param name="depth">Pixels from the outer edge.</param>
        /// <param name="wide">Pixels here, soft edges included.</param>
        /// <param name="way">Pixels along the path.</param>
        private bool Shines(int depth, float wide, float way, float age, int x, int y, out Color tint, out float level)
        {
            // one soft pixel outside, the core, and a glow towards the hand; a thin end is all core
            int rim = wide > 3f ? 1 : 0;
            float core = Mathf.Max(1f, wide * 0.45f);
            bool bright = depth >= rim && depth < rim + core;
            float inner = Mathf.Clamp01((depth - rim - core) / Mathf.Max(1f, wide - rim - core));
            tint = bright ? age < 0.22f ? hot : age < 0.42f ? Color.Lerp(hot, glow, 0.55f) : age < 0.7f ? Color.Lerp(glow, tail, 0.12f) : Color.Lerp(glow, tail, 0.7f) : age < 0.5f ? glow : tail;
            level = bright ? 0.95f : depth < rim ? 0.3f : inner < 0.5f ? 0.34f : 0.16f;
            switch (style)
            {
                case Style.Stripes:   // the stripes of the seventies: hot, gold, pink
                    if (!bright && depth >= rim) { tint = inner < 0.34f ? glow : tail; level = inner < 0.34f ? 0.4f : 0.3f; }
                    return true;
                case Style.Embers:   // burns out in holes, and single sparks glow on
                {
                    float c = Chance(x, y);
                    if (c > 0.95f) { tint = hot; level = 0.95f; return true; }
                    return c > age * 1.1f - (bright ? 0.4f : 0.1f);
                }
                case Style.Laser:   // one exact line, a thin second one, scan lines between them
                    if (bright) return depth < rim + 2;
                    if (depth == Mathf.FloorToInt(wide) - 1 && wide > 4f) { tint = tail; level = 0.7f; return true; }
                    tint = glow;
                    return (y & 1) == 0;
                case Style.Rust:   // a dry brush: some hairs of it leave nothing
                    return Chance(depth, Mathf.FloorToInt(way / 9f)) > (bright ? age * 0.7f : 0.3f + age * 0.5f);
                case Style.Meter:
                    if (bright && depth == rim && age > 0.2f) tint = hot;
                    return Mathf.Repeat(way, 6f) >= 2f;
                case Style.Gold: return true;
                case Style.Torn:   // scratched: it skips, and a few sparks of the other color fly off
                    if (!bright && Chance(x, y) > 0.9f) { tint = tail; level = 0.95f; return true; }
                    if (Chance(Mathf.FloorToInt(way / 5f), 9) < 0.18f + age * 0.5f) return false;
                    if (!bright) { tint = glow; return Chance(x, y) > 0.35f; }
                    return Chance(Mathf.FloorToInt(way / 3f), depth) > 0.15f;
                case Style.Feather: return bright || Mathf.Repeat(way + depth * 0.9f, 4f) >= 1.6f;   // barbs that lean back
                case Style.Glitter:
                {
                    float c = Chance(x, y);
                    if (c > 0.92f) { tint = Color.white; level = 0.95f; return true; }
                    return c > age - (bright ? 0.35f : 0.1f);
                }
                default:   // the grooves of a record
                    tint = depth < 1 && age < 0.4f ? hot : glow;
                    level = depth < 1 ? 0.9f : 0.5f;
                    return depth % 4 == 0;
            }
        }

        private void Dot(int x, int y, Color32 color)
        {
            float left = x * Pixel, low = y * Pixel;
            int v = Dots * 4;
            corners[v] = new Vector3(left, low); corners[v + 1] = new Vector3(left, low + Pixel); corners[v + 2] = new Vector3(left + Pixel, low + Pixel); corners[v + 3] = new Vector3(left + Pixel, low);
            colors[v] = colors[v + 1] = colors[v + 2] = colors[v + 3] = color;
            Dots++;
        }

        public void Destroy()
        {
            if (home != null) Object.Destroy(home);
            if (mesh != null) Object.Destroy(mesh);
        }
    }
}
