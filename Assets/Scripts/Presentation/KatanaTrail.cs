using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace FunkyMonkey
{
    /// <summary>
    /// The lights of the blade stay on the screen for a moment, like on an old arcade monitor. Drawn in whole pixels from the last few
    /// places of the sword, behind Funky and behind the arc of his move, and never further out than the blade has been.
    /// </summary>
    public sealed class KatanaTrail
    {
        public const int Lights = 9;
        private const int Memory = 5, MaxDots = 1600;
        /// <summary>Units in a second. Walking and standing stay below, slashes and dashes are above.</summary>
        private const float Fast = 13f;
        private const float Seconds = 0.15f, Pixel = 1f / PixelMath.PixelsPerUnit;

        private struct Place { public Vector2 Hand, Along; public float Tip, Age; public bool Joined; }

        private readonly Place[] places = new Place[Memory];
        private readonly List<Vector3> corners = new List<Vector3>(MaxDots * 4);
        private readonly List<Color32> colors = new List<Color32>(MaxDots * 4);
        private readonly HashSet<int> taken = new HashSet<int>(MaxDots);
        private readonly Mesh mesh;
        private readonly MeshRenderer picture;
        private readonly GameObject home;
        private KatanaLook look;
        private int count;
        private bool drawn;

        public KatanaTrail(UnityEngine.SceneManagement.Scene scene, Material material)
        {
            home = new GameObject("Katana Trail");
            UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(home, scene);
            mesh = new Mesh { name = "Katana Trail" };
            mesh.MarkDynamic();
            var triangles = new int[MaxDots * 6];
            for (int i = 0; i < MaxDots; i++)
            {
                int v = i * 4, t = i * 6;
                triangles[t] = v; triangles[t + 1] = v + 1; triangles[t + 2] = v + 2; triangles[t + 3] = v; triangles[t + 4] = v + 2; triangles[t + 5] = v + 3;
            }
            all = triangles;
            home.AddComponent<MeshFilter>().sharedMesh = mesh;
            picture = home.AddComponent<MeshRenderer>();
            picture.sharedMaterial = material;
            picture.shadowCastingMode = ShadowCastingMode.Off;
            picture.enabled = false;
        }

        private readonly int[] all;

        public int Dots { get; private set; }
        public Bounds Bounds => mesh.bounds;

        public void Wear(KatanaLook next) { look = next; Clear(); }

        public void Clear()
        {
            count = 0;
            Dots = 0;
            if (picture != null) picture.enabled = false;
        }

        /// <summary>A new picture of Funky, or he has moved: where the sword is now.</summary>
        /// <param name="tip">Length of the blade in units, 0 in the sheath.</param>
        public void Move(Vector2 hand, Vector2 along, float tip, bool newPicture)
        {
            if (count > 0 && !newPicture)
            {
                // between two pictures he only slides: the newest place follows once he is far enough from the one before
                if ((hand - places[0].Hand).sqrMagnitude < 0.09f) return;
            }
            bool joined = false;
            if (count > 0)
            {
                Place last = places[0];
                float time = Mathf.Max(last.Age, 0.012f), way = Vector2.Distance(hand + along * tip, last.Hand + last.Along * last.Tip);
                joined = way / time > Fast && last.Tip > 0f == tip > 0f && Vector2.Dot(along, last.Along) > -0.9f;
            }
            for (int i = Mathf.Min(count, Memory - 1); i > 0; i--) places[i] = places[i - 1];
            places[0] = new Place { Hand = hand, Along = along, Tip = tip, Joined = joined };
            if (count < Memory) count++;
        }

        /// <param name="order">Behind Funky as a rule, over the slash while he strikes.</param>
        public void Tick(float delta, SpriteRenderer body, int order)
        {
            for (int i = 0; i < count; i++) places[i].Age += delta;
            float life = PresentationSettings.ReducedFlashing ? Seconds * 0.5f : Seconds;
            while (count > 1 && places[count - 1].Age > life && places[count - 2].Age > life) count--;

            corners.Clear(); colors.Clear(); taken.Clear();
            Dots = 0;
            for (int i = 0; i < count - 1; i++) if (places[i].Joined) Sweep(places[i], places[i + 1], life);
            bool show = Dots > 0;
            if (picture.enabled != show) picture.enabled = show;
            if (!show) return;
            mesh.Clear();
            mesh.SetVertices(corners);
            mesh.SetColors(colors);
            mesh.SetTriangles(all, 0, Dots * 6, 0);
            picture.sortingLayerID = body.sortingLayerID;
            picture.sortingOrder = order;
        }

        private void Sweep(in Place now, in Place before, float life)
        {
            float turn = Vector2.SignedAngle(before.Along, now.Along) * Mathf.Deg2Rad;
            int first = 0, lights = Lights;
            if (now.Tip <= 0f) { first = 4; lights = 5; }   // a dash with the sword in its sheath: one thin line
            string art = look.Art;
            float start = Mathf.Atan2(before.Along.y, before.Along.x);
            for (int light = first; light < lights; light++)
            {
                if (art == "mantis" && light % 4 != 0 || art == "rap" && light % 2 != 0) continue;
                float share = now.Tip <= 0f ? 0f : (7f + light * 4f) / 42f;
                float far = Mathf.Max(now.Tip, before.Tip) * share;
                int steps = Mathf.Clamp(Mathf.CeilToInt((Mathf.Abs(turn) * far + Vector2.Distance(now.Hand, before.Hand)) * PixelMath.PixelsPerUnit), 1, 90);
                for (int s = 0; s < steps && Dots < MaxDots; s++)
                {
                    float t = s / (float)steps, age = Mathf.Lerp(before.Age, now.Age, t) / life;
                    if (age >= 1f) continue;
                    float angle = start + turn * t;
                    Vector2 at = Vector2.Lerp(before.Hand, now.Hand, t) + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * (Mathf.Lerp(before.Tip, now.Tip, t) * share);
                    int x = Mathf.RoundToInt(at.x * PixelMath.PixelsPerUnit), y = Mathf.RoundToInt(at.y * PixelMath.PixelsPerUnit);
                    if (!Style(art, light, s, x, ref y, age, out Color32 color)) continue;
                    if (!taken.Add((y & 0xFFFF) << 16 | (x & 0xFFFF))) continue;
                    Dot(x, y, color);
                }
            }
        }

        /// <summary>Every master lets the light die in his own way.</summary>
        private bool Style(string art, int light, int step, int x, ref int y, float age, out Color32 color)
        {
            float level = age < 0.25f ? 0.75f : age < 0.5f ? 0.5f : age < 0.75f ? 0.3f : 0.16f;   // clear steps, no soft fade
            if (PresentationSettings.ReducedFlashing) level *= 0.5f;
            Color tint = age < 0.4f ? look.Wire : age < 0.7f ? look.Near : look.Far;
            bool shown = true;
            switch (art)
            {
                case "goat": tint = age < 0.25f ? look.Wire : age < 0.6f ? look.Near : look.Far; shown = age < 0.5f || (step + light) % 3 != 0; break;   // embers that go out
                case "hawk": shown = (y & 1) == 0; tint = light % 3 == 0 ? look.Wire : look.Near; break;                                                 // scan lines
                case "crow": shown = age > 0.35f && age < 0.75f; level = 0.35f; tint = look.Near; break;                                                 // late, and only once
                case "dub": shown = step % 4 < 2; break;
                case "punk": shown = (step * 7 + light * 13) % 11 > 3; tint = light % 3 == 1 ? look.Far : look.Near; break;
                case "owl": shown = (step + light * 5) % 7 >= (int)(age * 6f); tint = age < 0.5f ? look.Near : look.Far; break;                          // ink that thins out
                case "pop": tint = light % 3 == 0 ? look.Wire : light % 3 == 1 ? look.Near : look.Far; break;
                case "funky": tint = light % 3 == 1 ? look.Far : look.Wire; break;
            }
            tint.a = level;
            color = tint;
            return shown;
        }

        private void Dot(int x, int y, Color32 color)
        {
            float left = x * Pixel, low = y * Pixel;
            corners.Add(new Vector3(left, low)); corners.Add(new Vector3(left, low + Pixel)); corners.Add(new Vector3(left + Pixel, low + Pixel)); corners.Add(new Vector3(left + Pixel, low));
            colors.Add(color); colors.Add(color); colors.Add(color); colors.Add(color);
            Dots++;
        }

        public void Destroy()
        {
            if (home != null) Object.Destroy(home);
            if (mesh != null) Object.Destroy(mesh);
        }
    }
}
