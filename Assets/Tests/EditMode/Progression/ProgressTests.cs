using System.IO;
using NUnit.Framework;

namespace FunkyMonkey.Tests
{
    public class ProgressTests
    {
        private string folder, file, legacy;

        [SetUp]
        public void SetUp()
        {
            folder = Path.Combine(Path.GetTempPath(), "funky-tests-" + Path.GetRandomFileName());
            Directory.CreateDirectory(folder);
            file = Path.Combine(folder, "progress.json");
            legacy = Path.Combine(folder, "gamesave.json");
            GameProgress.UseStore(new ProgressStore(file, legacy));
        }

        [TearDown]
        public void TearDown()
        {
            GameProgress.UseStore(null);
            Directory.Delete(folder, true);
        }

        private void Restart() => GameProgress.UseStore(new ProgressStore(file, legacy));

        [Test]
        public void VictoryIsRecordedOnceAndSurvivesRestart()
        {
            GameProgress.NewGame();
            Assert.IsTrue(GameProgress.RecordVictory(BossIds.MetalGoat));
            Assert.IsFalse(GameProgress.RecordVictory(BossIds.MetalGoat));
            Restart();
            Assert.IsTrue(GameProgress.IsCleared(BossIds.MetalGoat));
            Assert.IsFalse(GameProgress.RecordVictory(BossIds.MetalGoat));
            Assert.AreEqual(1, GameProgress.ClearedCount);
        }

        [Test]
        public void EveryStandardBossCanBeSaved()
        {
            GameProgress.NewGame();
            foreach (string id in BossIds.Standard) Assert.IsTrue(GameProgress.RecordVictory(id), id);
            Restart();
            Assert.AreEqual(8, GameProgress.ClearedCount);
        }

        [Test]
        public void NewGameClearsProgress()
        {
            GameProgress.RecordVictory(BossIds.McBamboo);
            GameProgress.NewGame();
            Restart();
            Assert.AreEqual(0, GameProgress.ClearedCount);
        }

        [Test]
        public void UnknownBossIsRejected() => Assert.IsFalse(GameProgress.RecordVictory("Level1"));

        [Test]
        public void VersionOneSaveMigratesAndOriginalIsKept()
        {
            const string old = "{\"currentScene\":\"Hub\",\"completedLevels\":[\"Metal\",\"Level1\"],\"selectedEmblem\":\"\"}";
            File.WriteAllText(legacy, old);
            Restart();
            Assert.IsTrue(GameProgress.IsCleared(BossIds.MetalGoat));
            Assert.AreEqual(1, GameProgress.ClearedCount);
            GameProgress.Save();
            Assert.AreEqual(old, File.ReadAllText(legacy));
        }

        [Test]
        public void NewGameOverOldSaveStillKeepsOriginal()
        {
            const string old = "{\"completedLevels\":[\"Emo\"]}";
            File.WriteAllText(legacy, old);
            GameProgress.NewGame();
            Assert.AreEqual(old, File.ReadAllText(legacy));
        }

        [Test]
        public void DamagedSaveFallsBackToBackup()
        {
            GameProgress.NewGame();
            GameProgress.RecordVictory(BossIds.PunkRat);
            GameProgress.Save();
            File.WriteAllText(file, "{ not json");
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
            Restart();
            Assert.IsTrue(GameProgress.HasSave);
            Assert.IsTrue(GameProgress.IsCleared(BossIds.PunkRat));
        }

        [Test]
        public void LoadoutSurvivesRestartAndBadLoadoutIsRepaired()
        {
            GameProgress.SetLoadout(new[] { MoveIds.Rake, MoveIds.Rake });
            Restart();
            Assert.AreEqual(MoveIds.Rake, GameProgress.Loadout[1]);
            Assert.AreEqual(MoveIds.Execution, GameProgress.Loadout[4]);
        }
    }
}
