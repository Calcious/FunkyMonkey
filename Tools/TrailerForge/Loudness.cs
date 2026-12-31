/// <summary>Loudness as video sites measure it (ITU-R BS.1770: K-weighted, 0.4 s blocks, gated) and the true peak between the samples. Stereo, 48 kHz.</summary>
public static class Loudness
{
    /// <summary>Power of each block of 0.4 s, one every 0.1 s.</summary>
    private static double[] Blocks(float[] s)
    {
        int n = s.Length / 2, hop = 4800;
        var tenth = new double[n / hop];
        for (int ch = 0; ch < 2; ch++)
        {
            double a1 = 0, a2 = 0, b1 = 0, b2 = 0, c1 = 0, c2 = 0, d1 = 0, d2 = 0;
            for (int i = 0; i < tenth.Length * hop; i++)
            {
                double x = s[i * 2 + ch];
                double y = 1.53512485958697 * x - 2.69169618940638 * a1 + 1.19839281085285 * a2 + 1.69065929318241 * b1 - .73248077421585 * b2;
                a2 = a1; a1 = x; b2 = b1; b1 = y;
                double z = y - 2 * c1 + c2 + 1.99004745483398 * d1 - .99007225036621 * d2;
                c2 = c1; c1 = y; d2 = d1; d1 = z;
                tenth[i / hop] += z * z / hop;
            }
        }
        return [.. Enumerable.Range(0, Math.Max(0, tenth.Length - 3)).Select(i => (tenth[i] + tenth[i + 1] + tenth[i + 2] + tenth[i + 3]) / 4)];
    }

    private static double Lufs(double power) => power <= 0 ? -99 : -.691 + 10 * Math.Log10(power);
    private static double Mean(IEnumerable<double> p) => p.Any() ? p.Average() : 0;

    public static double Of(float[] s)
    {
        double[] loud = [.. Blocks(s).Where(p => Lufs(p) > -70)];
        double gate = Lufs(Mean(loud)) - 10;
        return Lufs(Mean(loud.Where(p => Lufs(p) > gate)));
    }

    public static double Part(float[] s, double from, double to) => Lufs(Mean(Blocks(s[((int)(from * 48000) * 2)..Math.Min(s.Length, (int)(to * 48000) * 2)])));

    public static double TruePeak(float[] s)
    {
        double most = 0;
        for (int ch = 0; ch < 2; ch++)
            for (int i = 12; i < s.Length / 2 - 12; i++)
            {
                if (Math.Abs(s[i * 2 + ch]) < .5 && Math.Abs(s[i * 2 + 2 + ch]) < .5) { most = Math.Max(most, Math.Abs(s[i * 2 + ch])); continue; }
                for (int q = 0; q < 4; q++)
                {
                    double at = q / 4.0, sum = 0;
                    if (q == 0) sum = s[i * 2 + ch];
                    else for (int k = -11; k <= 12; k++) { double d = Math.PI * (at - k); sum += s[(i + k) * 2 + ch] * Math.Sin(d) / d * (.5 + .5 * Math.Cos(d / 12.5)); }
                    most = Math.Max(most, Math.Abs(sum));
                }
            }
        return most <= 0 ? -99 : 20 * Math.Log10(most);
    }

    /// <summary>Song, game and both together: over the whole film, and every five seconds.</summary>
    public static void Report(float[] song, float[] game, float[] mix)
    {
        Console.WriteLine($"loudness: song {Of(song):0.0} LUFS, game {Of(game):0.0} LUFS, together {Of(mix):0.0} LUFS, true peak {TruePeak(mix):0.0} dBTP");
        for (double t = 0; t < song.Length / 96000.0 - 1; t += 5)
            Console.WriteLine($"  {t,4:0} s: song {Part(song, t, t + 5),6:0.0}  game {Part(game, t, t + 5),6:0.0}  game under song by {Part(song, t, t + 5) - Part(game, t, t + 5),5:0.0} dB");
    }
}
