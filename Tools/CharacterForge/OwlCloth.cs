using ForgeCore;
using static CharacterForge.Geo;
namespace CharacterForge;

/// <summary>Where one piece of cloth or one feather hangs, where it would like to point, and how hard it insists.</summary>
public readonly record struct Hang(Pt Root, double Dir, double Length, double Stiff, double Weight);

/// <summary>Scarf, coat tails and wing feathers are chains with weight. They are pulled along by the body, so they always arrive after it.</summary>
public static class OwlCloth
{
    public const int Links = 7;
    const double Gravity = .062, Air = .945;

    /// <summary>Fills Cloth in every pose. Only the scarf swings right across him in a turn; the coat turns with him. A loop runs a few times first, so that its end meets its beginning.</summary>
    public static void Run(OwlPose[] poses, int fps, bool loop)
    {
        int n = poses.Length, sub = Math.Clamp((int)Math.Round(100.0 / fps), 4, 9); var hang = poses.Select(p => p == null ? null : OwlRig.Measure(p).Hangs()).ToArray(); int first = Array.FindIndex(hang, h => h != null); if (first < 0) return;
        Pt[][] now = null, old = null; void Reset(int i) { now = hang[i].Select(Rest).ToArray(); old = now.Select(c => (Pt[])c.Clone()).ToArray(); for (int k = 0; k < 90; k++) Step(hang[i], hang[i], 1, poses[i], k * .01); }
        void Step(Hang[] a, Hang[] b, double t, OwlPose p, double clock)
        {
            for (int s = 0; s < now.Length; s++)
            {
                var c = now[s]; var o = old[s]; Hang x = a[s], y = b[s]; double turn = Joints.Wrap(y.Dir - x.Dir, -180), dir = x.Dir + turn * t, len = (x.Length + (y.Length - x.Length) * t) / (Links - 1), stiff = x.Stiff + (y.Stiff - x.Stiff) * t; c[0] = o[0] = Mix(x.Root, y.Root, t); Pt want = Dir(dir, len);
                for (int j = 1; j < Links; j++)
                {
                    Pt v = (c[j] - o[j]) * Air; o[j] = c[j]; double flutter = Math.Sin(clock * 9 - j * .8 + s * 1.7) * p.Flutter * .02 * j;
                    Pt q = c[j] + v + new Pt(p.WindX * .05, Gravity * y.Weight * p.Fall + p.WindY * .05 + flutter); q += (c[j - 1] + want - q) * (stiff * (1.25 - j * .09));
                    Pt d = q - c[j - 1]; double l = Math.Max(.001, d.Length); q = c[j - 1] + d * (len / l); if (q.Y > OwlRig.Ground - 2 && !p.Through) q = q with { Y = OwlRig.Ground - 2 }; c[j] = q;
                }
            }
        }
        Reset(first); double time = 0;
        for (int pass = 0; pass < (loop ? 4 : 1); pass++) for (int i = 0; i < n; i++)
        {
            if (hang[i] == null) continue; int b = loop ? (i + n - 1) % n : Math.Max(0, i - 1);
            if (hang[b] == null) Reset(i);
            else if (poses[b].Flip != poses[i].Flip) { for (int s = OwlRig.Tails; s < now.Length; s++) for (int j = 0; j < Links; j++) { now[s][j] = Mirror(now[s][j]); old[s][j] = Mirror(old[s][j]); } }
            else if (i != b || loop) for (int k = 1; k <= sub; k++) { double clock = loop ? (i * sub + k) * Math.PI * 2 * Math.Max(1, Math.Round(n * sub * .09 / (Math.PI * 2))) / (n * sub * 9) : time += .01; Step(hang[b], hang[i], k / (double)sub, poses[i], clock); }
            poses[i].Cloth = now.Select(c => (Pt[])c.Clone()).ToArray();
        }
    }
    static Pt Mirror(Pt p) => new(OwlRig.W - p.X, p.Y);
    static Pt[] Rest(Hang h) => Enumerable.Range(0, Links).Select(j => h.Root + Geo.Dir(h.Dir, h.Length * j / (Links - 1))).ToArray();
}
