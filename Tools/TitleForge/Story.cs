using ForgeCore;
using UiForge;
using static EnvironmentForge.Kit;
namespace TitleForge;

/// <summary>The three pictures of the New Game story, 400x190, out of the same pieces as the title.</summary>
public static class Story
{
    public const int W = 400, H = 190;
    static Rgba C(string hex) => Rgba.Hex(hex);

    public static PixelCanvas[] Cards(PixelCanvas sky, PixelCanvas far, string art)
    {
        PixelCanvas Strip(string file, int frame, int w) { var s = PngReader.Load(Path.Combine(art, file)); var o = new PixelCanvas(w, s.Height); for (int y = 0; y < o.Height; y++) for (int x = 0; x < w; x++) o.Px[y * w + x] = s.Get(frame * w + x, y); return o; }
        // x, y: the place on the title picture that lands in the upper left corner
        PixelCanvas Land(int x, int y, int moonX, int moonY) { var c = new PixelCanvas(W, H); c.Blit(sky, -328 - x, -160 - y); c.Blit(Scenery.MoonFrame(3), moonX - Scenery.MoonR - 1, moonY - Scenery.MoonR - 1); c.Blit(far, -328 - x, 40 - y); return c; }
        void Stand(PixelCanvas c, PixelCanvas s, int x, int y, bool flip = false, int foot = 8) => c.Blit(s, x - s.Width / 2, y - s.Height + foot, flip);
        void Petals(PixelCanvas c, int seed) { var fx = Fx.Sheet(); for (int i = 0; i < 16; i++) { int px = (int)(Hash(i, 1, seed) * W), py = (int)(Hash(i, 2, seed) * H); var b = FunkyMonkey.UI.TitleMotion.PetalBox(i % 4); for (int y = 0; y < 7; y++) for (int x = 0; x < 7; x++) if (fx.Get((int)b.X + x, (int)b.Y + y).A > 0) c.Set(px + x, py + y, C(i % 2 == 0 ? "FF8EB2" : "EC5C8C")); } }

        // 1: one small wanderer in a wide land
        var one = Land(-250, 62, 268, 96);
        Columns(one, x => 158 - Math.Pow(Math.Max(0, 1 - Math.Abs(x - 268) / 150.0), 1.4) * 30 + (Fbm(x / 26.0, .5, 7, 3) - .5) * 10, (x, y, d) => d < 1.5 ? C("E2A24A") : d < 4 ? C("4A2C44") : Pick(Ramp("2A1C34 1C1426 120C1A"), d / 34, x, y));
        for (int i = 0; i < 210; i++) { int x = (int)(Hash(i, 5, 3) * W), y = 0; while (y < H - 1 && one.Get(x, y) != C("E2A24A")) y++; int t = 2 + (int)(Hash(i, 6, 3) * 4); for (int k = 0; k < t; k++) one.Set(x + (k > 2 ? 1 : 0), y - k, C("2A1C34")); }
        Stand(one, Strip("Characters/funky/funky_idle.png", 0, 192), 270, 129); Petals(one, 21);

        // 2: his face in front, eight shapes in the dusk behind it
        var two = Land(120, 20, 200, 104); PixelCanvas Shape(PixelCanvas s, string body) { var o = new PixelCanvas(s.Width, s.Height); for (int y = 0; y < s.Height; y++) for (int x = 0; x < s.Width; x++) if (s.Get(x, y).A > 127) o.Px[y * s.Width + x] = s.Get(x, y - 1).A < 128 ? C("FF7A58") : C(body); return o; }
        void Rival(string b, string clip, int w, int x, int y, bool flip) => Stand(two, Shape(Strip($"Characters/{b}/{b}_{clip}.png", 0, w), y < 180 ? "3C1E4C" : "1A0C26"), x, y, flip);
        Rival("hawk", "idle", 192, 34, 150, false); Rival("goat", "solo", 160, 96, 146, false); Rival("dub", "idle", 256, 312, 146, true); Rival("owl", "idle", 256, 366, 150, true);
        for (int y = 128; y < H; y++) for (int x = 0; x < W; x++) if ((y - 128) / 50.0 > PixelCanvas.Bayer(x, y)) two.Set(x, y, C("180E24"));
        Rival("crow", "idle", 192, 40, 196, false); Rival("punk", "idle", 192, 104, 196, false); Rival("rap", "idle", 256, 308, 200, true); Rival("pop", "idle", 256, 368, 196, true);
        two.Blit(Hero.Frame(0), 32, 2); Petals(two, 5);

        // 3: the gate of the Shrine
        var three = Land(120, 26, 200, 92);
        three.Blit(Scenery.torii, 200 - Scenery.torii.Width / 2, 160 - Scenery.torii.Height + 0);
        var box = Strip("Environments/shrine/speaker_stack.png", 0, 80); Stand(three, box, 44, 160, false, 0); Stand(three, box, 356, 160, true, 0);
        Stand(three, Scenery.lantern, 104, 160, false, 0); Stand(three, Scenery.lantern, 296, 160, true, 0);
        Scenery.Floor(three, 158, 0); Stand(three, Strip("Characters/funky/funky_idle.png", 0, 192), 200, 160); Petals(three, 12);
        return [one, two, three];
    }
}
