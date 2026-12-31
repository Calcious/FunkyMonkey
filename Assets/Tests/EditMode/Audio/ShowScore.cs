namespace FunkyMonkey.Tests
{
    /// <summary>
    /// The timetable the performance sounds were written for. Tools/SoundForge compiles this file too and plays the shows from it;
    /// ShowAudioTests compares it with RemixShows, so a changed choreography is noticed.
    /// </summary>
    public sealed class ShowScore
    {
        public readonly string Voice, Title;
        public readonly double Strike, Length, ShortFrom;
        public readonly (double At, string Name)[] Cues;

        private ShowScore(string voice, string title, double strike, double length, double shortFrom, params (double, string)[] cues)
        {
            Voice = voice; Title = title; Strike = strike; Length = length; ShortFrom = shortFrom; Cues = cues;
        }

        public static readonly ShowScore[] All =
        {
            new ShowScore("goat", "Hell of a Solo", 2.5, 3.15, 1.75, (0.08, "goat.amps"), (0.55, "goat.slide"), (0.98, "goat.uppercut"), (1.36, "goat.hang"), (1.76, "goat.hammer"), (2.3, "goat.chord")),
            new ShowScore("hawk", "Midnight Convertible", 2.35, 2.95, 1.55, (0.05, "hawk.engine"), (0.36, "hawk.pass"), (0.84, "hawk.pass"), (1.24, "hawk.pass"), (1.66, "hawk.sheath"), (2.27, "hawk.click")),
            new ShowScore("crow", "Unplugged", 2.65, 3.3, 1.8, (0.05, "crow.bulb"), (0.32, "crow.pluck1"), (0.65, "crow.pluck2"), (0.98, "crow.pluck3"), (1.5, "crow.snap"), (1.72, "crow.slash1"), (1.87, "crow.slash2"), (2.02, "crow.slash3"), (2.2, "crow.leap")),
            new ShowScore("dub", "Guest List", 2.6, 3.25, 1.7, (0.12, "dub.leap"), (0.52, "dub.stomp1"), (0.92, "dub.stomp2"), (1.32, "dub.stomp3"), (1.78, "dub.silence"), (2.52, "dub.button")),
            new ShowScore("rap", "Last Word", 2.7, 3.3, 1.85, (0, "rap.scratch"), (0.25, "rap.kick1"), (0.46, "rap.kick2"), (0.67, "rap.kick3"), (0.88, "rap.kick4"), (1.1, "rap.freeze"), (1.95, "rap.hush"), (2.38, "rap.drop")),
            new ShowScore("punk", "Garbage Day", 2.35, 3, 1.55, (0.13, "punk.zip1"), (0.28, "punk.zip2"), (0.43, "punk.zip3"), (0.58, "punk.zip4"), (0.73, "punk.zip5"), (0.88, "punk.zip6"), (1.12, "punk.whistle"), (1.55, "punk.dumpster"), (2.1, "punk.crash")),
            new ShowScore("owl", "Dear Diary", 2.85, 3.5, 1.95, (0, "owl.moon"), (0.52, "owl.waltz1"), (0.9, "owl.waltz2"), (1.28, "owl.waltz3"), (1.62, "owl.apex"), (2.25, "owl.fall"), (2.8, "owl.goodbye")),
            new ShowScore("pop", "Costume Change", 2.45, 3.05, 1.6, (0, "pop.countin"), (0.14, "pop.pose1"), (0.41, "pop.pose2"), (0.68, "pop.pose3"), (0.95, "pop.pose4"), (1.22, "pop.pose5"), (1.55, "pop.hold"), (2.1, "pop.all")),
            new ShowScore("mantis", "Greatest Hits", 2.75, 3.4, 1.9, (0, "mantis.needle"), (0.12, "mantis.beat1"), (0.29, "mantis.beat2"), (0.46, "mantis.beat3"), (0.63, "mantis.beat4"), (0.8, "mantis.beat5"), (0.97, "mantis.beat6"), (1.14, "mantis.beat7"), (1.31, "mantis.beat8"), (1.5, "mantis.record"), (2.34, "mantis.sign")),
            new ShowScore("funky", "Funky Explosion", 2.7, 3.35, 1.85, (0, "funky.ball"), (0.3, "funky.floor"), (0.78, "funky.headspin"), (1.32, "funky.kick"), (1.6, "funky.sparkle"), (2.05, "funky.hush"), (2.34, "funky.toss"))
        };
    }
}
