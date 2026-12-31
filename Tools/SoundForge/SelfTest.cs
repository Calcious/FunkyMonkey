using static SoundForge.Dsp;
namespace SoundForge;

/// <summary>Measures how far each pitched instrument lands from its written note, by autocorrelation of the sustained part.</summary>
public static class SelfTest
{
    public static int Run()
    {
        var r = new Random(3); int bad = 0;
        var ins = new (string, int[], Func<double, float[]>)[]
        {
            ("slap bass", new[] { 28, 33, 40, 50 }, m => Ins.SlapBass(r, m, 0.8, 0.8, false, false)), ("finger bass", new[] { 28, 36, 45 }, m => Ins.FingerBass(r, m, 0.8, 0.7)),
            ("clav", new[] { 52, 62, 69, 76 }, m => Ins.Clav(r, m, 0.5, 0.8, false)), ("electric piano", new[] { 53, 64, 76 }, m => Ins.EPiano(m, 0.8, 0.6)),
            ("brass", new[] { 55, 67, 76, 81 }, m => Ins.Brass(r, m, 0.5, 0.8)), ("koto", new[] { 69, 76, 81, 88 }, m => Ins.Koto(r, m, 0.8, 0.7, false)),
            ("flute", new[] { 67, 76, 79 }, m => Ins.Flute(r, m, 0.6, 0.7)), ("organ", new[] { 62, 70 }, m => Ins.Organ(m, 0.6, 0.7, r)), ("pad", new[] { 69, 74 }, m => Ins.Pad(r, m, 0.8, 0.7, 0.1, 2500)),
            ("crowd voice", new[] { 52, 59, 64, 69 }, m => Ins.Shout(r, m, 0.8, 0.8, 0)), ("electric guitar", new[] { 40, 47, 52, 64, 76, 88 }, m => Ins.Electric(r, m, 0.8, 0.8, false, false)),
            ("synth bass", new[] { 28, 33, 45 }, m => Syn.Bass(m, 0.8, 0.8, 1000)), ("synth arp", new[] { 57, 69, 88 }, m => Syn.Arp(m, 0.8, 0.8, 4000)), ("synth lead", new[] { 69, 81, 88 }, m => Syn.Lead(m, 0.8, 0.8)),
            ("synth pad", new[] { 53, 64, 69 }, m => Syn.Pad(r, m, 0.8, 0.8, 0.05, 2500)), ("synth stab", new[] { 57, 69 }, m => Syn.Stab(r, m, 0.8, 0.8, 3500)), ("fm bell", new[] { 76, 88 }, m => Syn.Bell(m, 0.8, 0.8)), ("drone choir", new[] { 57, 64, 69 }, m => Syn.Robot(r, m, 0.8, 0.8)),
            ("wobble bass", new[] { 41, 48, 53 }, m => Dub.Wub(m, 0.8, 0.8, _ => 0.6)), ("growl", new[] { 41, 48 }, m => Dub.Growl(m, 0.8, 0.8, _ => 0.6)), ("sub", new[] { 29, 36 }, m => Dub.Sub(m, 0.8, 0.8)), ("music box", new[] { 72, 77, 84 }, m => Dub.Box(r, m, 0.8)), ("peacock cry", new[] { 65, 77, 84 }, m => Dub.Cry(r, m, 0.8, 0.8)),
            ("upright bass", new[] { 31, 36, 43 }, m => Bap.Upright(r, m, 0.8, 0.8)), ("old piano", new[] { 55, 62, 70, 82 }, m => Bap.Piano(r, m, 0.8, 0.7)), ("record slice", new[] { 58, 67, 74 }, m => Bap.Chop(r, new[] { (double)m }, 0.8, 0.8)),
            ("punk string", new[] { 45, 50, 57 }, m => Pnk.String(r, m, 0.8, 0.8)), ("picked bass", new[] { 33, 40, 45 }, m => Pnk.Bass(r, m, 0.8, 0.8)), ("shamisen", new[] { 57, 69, 76, 81 }, m => Pnk.Shamisen(r, m, 0.8, 0.8)),
            ("punk guitar through amp", new[] { 45, 50, 57 }, m => { var x = Pnk.String(r, m, 0.8, 0.8); Dsp.Run(x, false, new PunkAmp(30).P); return x; }),
            ("slack string", new[] { 38, 45, 57 }, m => Gru.Slack(r, m, 0.8, 0.8)), ("clean guitar", new[] { 43, 57, 65, 74 }, m => Gru.Clean(r, m, 0.8, 0.6)), ("feedback", new[] { 65, 77 }, m => Gru.Howl(r, m, 0.8, 0.8, 0.05)),
            ("guitar through amp", new[] { 40, 52, 76, 84 }, m => { var x = Ins.Electric(r, m, 0.8, 0.8, false, false); Dsp.Run(x, false, new Amp(20).P); return x; }),
            ("owl string", new[] { 40, 47, 59, 71, 78 }, m => Owl.String(r, m, 0.8, 0.8)), ("owl through amp", new[] { 47, 59, 71, 78 }, m => { var x = Owl.String(r, m, 0.8, 0.8); Dsp.Run(x, false, new OwlAmp(17).P); return x; }), ("owl bass", new[] { 28, 35, 42 }, m => Owl.Bass(r, m, 0.8, 0.8)), ("owl koto", new[] { 59, 71, 83 }, m => Owl.Koto(r, m, 0.8, 0.8)),
            ("pop stack", new[] { 45, 57, 69, 81 }, m => Pop.Super(r, m, 0.8, 0.8, 4000)), ("pop pluck", new[] { 57, 71, 83 }, m => Pop.Pluck(r, m, 0.8, 0.8, 4000, 0.085, 0.8)), ("pop voice", new[] { 57, 64, 71, 78 }, m => Pop.Vox(r, m, 0.8, 0.8)), ("pop glass", new[] { 71, 83, 95 }, m => Pop.Glass(r, m, 0.8, 0.8, 0.8)), ("pop sub", new[] { 33, 40 }, m => Pop.Sub(m, 0.8, 0.8)), ("pop rubber", new[] { 45, 52 }, m => Pop.Rubber(r, m, 0.8, 0.8)),
            ("harmonic", new[] { 71, 78, 86 }, m => Owl.Harmonic(r, m, 0.8, 0.8)), ("church piano", new[] { 47, 59, 71, 78 }, m => Owl.Piano(r, m, 0.8, 0.7)), ("bowed section", new[] { 47, 59, 71, 78 }, m => Owl.Bowed(r, m, 0.9, 0.8)), ("church choir", new[] { 54, 62, 66 }, m => Owl.Choir(r, m, 0.9, 0.8)),
        };
        foreach (var (name, notes, f) in ins)
        {
            var cents = notes.Select(m => 1200 * Math.Log2(Pitch(f(m), Hz(m)) / Hz(m))).ToArray(); bool fail = cents.Any(c => Math.Abs(c) > 12); if (fail) bad++;
            Console.WriteLine($"{name,-20} cents off: {string.Join("  ", cents.Select(c => c.ToString("+0.0;-0.0")))}{(fail ? "  FAIL" : "")}");
        }
        return bad + Sfx.CheckRemixes() + Sfx.CheckTravel() + Sfx.CheckOffHand() + Sfx.CheckGrown() + Sfx.CheckOwl() + Sfx.CheckPop() + Sfx.CheckMantis() + Sfx.CheckShrine() + Sfx.CheckParade() + Sfx.CheckFinish() + Sfx.CheckShows() + Sfx.CheckKatanas() + ShowMix.Check() + Songs.CheckGates();
    }
    // Best lag within 80 cents of the target, averaged over several periods for precision.
    static double Pitch(float[] x, double target)
    {
        double best = double.MinValue, at = target;
        // at most 6 periods: more would let the search slip onto a neighbouring period
        int s = SR / 6, w = SR / 6, periods = Math.Clamp((int)(0.06 * target), 1, 6);
        for (double c = -80; c <= 80; c += 0.5)
        {
            double f = target * Math.Pow(2, c / 1200), lag = periods * SR / f; int L = (int)lag; double fr = lag - L, sum = 0, en = 1e-9;
            for (int i = 0; i < w; i++) { double y = x[s + i + L] * (1 - fr) + x[s + i + L + 1] * fr; sum += x[s + i] * y; en += y * y; }
            sum /= Math.Sqrt(en);
            if (sum > best) { best = sum; at = f; }
        }
        return at;
    }
}
