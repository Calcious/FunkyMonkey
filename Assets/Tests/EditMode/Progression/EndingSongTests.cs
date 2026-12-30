using System.Linq;
using FunkyMonkey.UI;
using NUnit.Framework;

namespace FunkyMonkey.Tests
{
    public class EndingSongTests
    {
        [Test]
        public void BeatsAndSecondsAgreeAndTheTempoStaysHuman()
        {
            for (int beat = 0; beat <= 320; beat++)
            {
                Assert.AreEqual(beat, EndingSong.Beat(EndingSong.TimeOf(beat)), 0.01f);
                Assert.That(60f / (EndingSong.TimeOf(beat + 1) - EndingSong.TimeOf(beat)), Is.InRange(104f, 110f));
            }
        }

        [Test]
        public void EverythingHappensInOrderAndInsideTheRecording()
        {
            Assert.That(EndingSong.FirstJoin + 8 * EndingSong.JoinEvery, Is.LessThanOrEqualTo(EndingSong.FullLights));
            Assert.That(EndingSong.RollFrom, Is.GreaterThanOrEqualTo(EndingSong.FullLights));
            Assert.That(EndingSong.LastPicture, Is.GreaterThanOrEqualTo(EndingSong.RollTo));
            Assert.That(EndingSong.TimeOf(EndingSong.LastChord), Is.LessThan(EndingSong.Seconds));
            Assert.AreEqual(204f, EndingSong.Playing(206.5f), 0f, "nobody moves in a hush");
            Assert.AreEqual(EndingSong.LastChord, EndingSong.Playing(400f), 0f, "the last chord is held");
        }

        [Test]
        public void EverybodyIsNamedAndTheMakersAreTheOnesOfTheTitleScreen()
        {
            var lines = CreditsText.Concert();
            foreach (string boss in BossIds.Standard) Assert.That(lines.Count(l => l.Boss == boss && l.Text == BossCatalog.Find(boss).Name), Is.EqualTo(2), boss);
            Assert.That(lines.Take(CreditsText.Makers.Length), Is.EqualTo(CreditsText.Makers));
            Assert.IsFalse(lines.Concat(CreditsText.Thanks).Any(l => l.Text.Contains("@")));
        }

        [Test]
        public void ASaveFromBeforeTheConcertLoadsAndHasNotSeenIt()
        {
            string file = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "funky-ending-" + System.IO.Path.GetRandomFileName());
            try
            {
                System.IO.File.WriteAllText(file, "{\"version\":6,\"completedLevels\":[\"" + string.Join("\",\"", BossIds.Standard) + "\",\"" + BossIds.MainstreamMantis + "\"]}");
                GameProgress.UseStore(new ProgressStore(file));
                Assert.IsTrue(GameProgress.IsCleared(BossIds.MainstreamMantis));
                Assert.IsTrue(EndingDirector.Follows(BossIds.MainstreamMantis));
                Assert.IsFalse(EndingDirector.Follows(BossIds.MetalGoat));
                GameProgress.RememberEnding();
                GameProgress.UseStore(new ProgressStore(file));
                Assert.IsFalse(EndingDirector.Follows(BossIds.MainstreamMantis));
                Assert.AreEqual(BossIds.Standard.Length, GameProgress.ClearedCount);
            }
            finally
            {
                GameProgress.UseStore(null);
                System.IO.File.Delete(file);
                System.IO.File.Delete(file + ".bak");
            }
        }
    }
}
