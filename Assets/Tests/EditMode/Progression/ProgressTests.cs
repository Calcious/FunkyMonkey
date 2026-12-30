using System.IO;
using System.Linq;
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
        public void RemixesAreLearnedByBeatingTheBoss()
        {
            GameProgress.NewGame();
            var services = new GameServices();
            Assert.IsFalse(services.CanAssign(ComboSlot.Opener, MoveIds.HornRushRemix));
            services.Assign(ComboSlot.Opener, MoveIds.HornRushRemix);
            services.EquipTech(MoveTechIds.IronGuard);
            Assert.AreEqual(MoveIds.QuickDraw, services.MoveIn(ComboSlot.Opener));
            Assert.AreEqual(MoveTechIds.Dodge, services.EquippedTech);
            Assert.AreEqual(5, services.OwnedMoves.Count);
            Assert.AreEqual(8, services.LockedMoves(ComboSlot.Opener).Count);

            GameProgress.RecordVictory(BossIds.MetalGoat);
            Assert.AreEqual(10, services.OwnedMoves.Count);
            Assert.AreEqual(2, services.OwnedTechs.Count);
            Assert.AreEqual(7, services.LockedMoves(ComboSlot.Opener).Count, "A learned move leaves the locked list");
            services.Assign(ComboSlot.Opener, MoveIds.HornRushRemix);
            services.Assign(ComboSlot.Groove, MoveIds.HornRushRemix);
            services.EquipTech(MoveTechIds.IronGuard);
            Restart();
            Assert.AreEqual(MoveIds.HornRushRemix, services.MoveIn(ComboSlot.Opener));
            Assert.AreEqual(MoveIds.Rake, services.MoveIn(ComboSlot.Groove), "An opener does not fit the Groove");
            Assert.AreEqual(MoveTechIds.IronGuard, services.EquippedTech);

            GameProgress.NewGame();
            Assert.AreEqual(MoveIds.QuickDraw, services.MoveIn(ComboSlot.Opener), "A new game starts from nothing");
        }

        [Test]
        public void ASaveCannotKeepMovesFromABossNeverBeaten()
        {
            var data = new ProgressData { equippedMoveTech = MoveTechIds.IronGuard };
            data.comboLoadout[4] = MoveIds.ApocalypseRemix;
            data.Sanitize();
            Assert.AreEqual(MoveIds.Execution, data.comboLoadout[4]);
            Assert.AreEqual(MoveTechIds.Dodge, data.equippedMoveTech);
        }

        [Test]
        public void EveryStandardBossCanBeSaved()
        {
            GameProgress.NewGame();
            foreach (string id in BossIds.Standard) Assert.IsTrue(GameProgress.RecordVictory(id), id);
            Restart();
            Assert.AreEqual(8, GameProgress.ClearedCount);
        }

        private static DuelStats Fight(float seconds, int hits, int flasks) => new DuelStats { seconds = seconds, hitsTaken = hits, flasksUsed = flasks, act = 5 };

        [TestCase(263f, 2, 0, DuelGrade.S)]
        [TestCase(300f, 1, 1, DuelGrade.S)]
        [TestCase(300f, 5, 1, DuelGrade.A)]
        [TestCase(300f, 10, 2, DuelGrade.B)]
        [TestCase(420f, 14, 3, DuelGrade.C)]
        [TestCase(3000f, 0, 0, DuelGrade.A)]
        [TestCase(3000f, 90, 3, DuelGrade.C)]
        public void GradesFollowTheScale(float seconds, int hits, int flasks, DuelGrade expected) =>
            Assert.AreEqual(expected, DuelGrading.Grade(DuelGrading.Score(Fight(seconds, hits, flasks), 300f)));

        [Test]
        public void AnEasyRematchNeverReplacesTheRecordOfAHardOne()
        {
            GameProgress.NewGame();
            try
            {
                RematchHeat.Choose(BossIds.MetalGoat, 3);
                Assert.IsTrue(GameProgress.RecordDuel(BossIds.MetalGoat, Fight(400f, 12, 3), true, 300f).NewBest);
                RematchHeat.Choose(BossIds.MetalGoat, 0);
                DuelResult easy = GameProgress.RecordDuel(BossIds.MetalGoat, Fight(150f, 0, 0), true, 300f);
                Assert.IsNull(easy.PreviousBest, "the first one of its own step");
                Assert.IsFalse(easy.NewFastest);
                Restart();
                DuelRecord r = GameProgress.Record(BossIds.MetalGoat);
                Assert.AreEqual(400f, r.At(4).best.stats.seconds);
                Assert.AreEqual(150f, r.At(1).best.stats.seconds);
                Assert.IsNull(r.At(2));
                Assert.AreEqual("Unrehearsed", RematchHeat.NameOf(r.best.step));
            }
            finally { RematchHeat.Forget(); }
        }

        [Test]
        public void ARecordFromBeforeTheStepsIsKeptWithoutOne()
        {
            var old = new DuelRecord { bossId = BossIds.MetalGoat, wins = 1, fastestSeconds = 200f, best = new DuelRun { stats = Fight(200f, 1, 0), score = 95, grade = DuelGrade.S }, steps = null };
            old.Sanitize();
            Assert.AreEqual(200f, old.At(0).best.stats.seconds);
            Assert.IsNull(old.At(1));
            Assert.AreEqual("", RematchHeat.NameOf(old.best.step));
        }

        [Test]
        public void RecordsKeepTheBestRunAndSurviveRestart()
        {
            GameProgress.NewGame();
            Assert.IsNull(GameProgress.Record(BossIds.MetalGoat));
            Assert.IsFalse(GameProgress.RecordDuel(BossIds.MetalGoat, Fight(60f, 9, 3), false, 300f).NewBest, "a loss is never a best run");
            Assert.IsTrue(GameProgress.RecordDuel(BossIds.MetalGoat, Fight(280f, 2, 0), true, 300f).NewBest);
            DuelResult quick = GameProgress.RecordDuel(BossIds.MetalGoat, Fight(200f, 12, 3), true, 300f);
            Assert.IsFalse(quick.NewBest);
            Assert.IsTrue(quick.NewFastest);
            Assert.AreEqual(DuelGrade.S, quick.PreviousBest.grade);
            for (int i = 0; i < 6; i++) GameProgress.RecordDuel(BossIds.MetalGoat, Fight(50f, 5, 0), false, 300f);
            Restart();
            DuelRecord r = GameProgress.Record(BossIds.MetalGoat);
            Assert.AreEqual(DuelGrade.S, r.best.grade);
            Assert.AreEqual(280f, r.best.stats.seconds);
            Assert.AreEqual(200f, r.fastestSeconds);
            Assert.AreEqual(2, r.wins);
            Assert.AreEqual(7, r.losses);
            Assert.AreEqual(DuelRecord.RecentLimit, r.recent.Count);
            Assert.IsNull(GameProgress.RecordDuel("Level1", Fight(1f, 0, 0), true, 300f));
        }

        [Test]
        public void SaveFromBeforeRecordsStillLoads()
        {
            File.WriteAllText(file, "{\"version\":2,\"completedLevels\":[\"" + BossIds.MetalGoat + "\"]}");
            Restart();
            Assert.IsTrue(GameProgress.IsCleared(BossIds.MetalGoat));
            Assert.IsNull(GameProgress.Record(BossIds.MetalGoat));
        }

        [Test]
        public void TrackerCountsOnlyTheFight()
        {
            GameEvents.ResetAll();
            GameProgress.NewGame();
            var host = new UnityEngine.GameObject("Tracker");
            var tracker = host.AddComponent<DuelTracker>();
            typeof(DuelTracker).GetMethod("OnEnable", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).Invoke(tracker, null);
            var hit = new DamageInfo { Team = Team.Boss, Amount = 5f };
            DuelResult result = null;
            GameEvents.DuelFinished += (id, r) => result = r;
            GameEvents.FlasksChanged(3, 3);
            GameEvents.HitResolved(hit, HitOutcome.Hit, host);
            GameEvents.EncounterStateChanged(BossIds.MetalGoat, EncounterState.Intro);
            GameEvents.EncounterStateChanged(BossIds.MetalGoat, EncounterState.Fighting);
            GameEvents.HitResolved(hit, HitOutcome.Hit, host);
            for (int dodge = 0; dodge < 2; dodge++)
            {
                GameEvents.MoveTechUsed(host, MoveTechIds.Dodge);
                for (int step = 0; step < 3; step++) GameEvents.HitResolved(hit, HitOutcome.Evaded, host);
            }
            GameEvents.MoveTechUsed(host, MoveTechIds.Dodge);   // avoided nothing
            GameEvents.FlasksChanged(2, 3);
            GameEvents.FlasksChanged(3, 3);
            GameEvents.BossPhaseChanged(BossIds.MetalGoat, 2);
            GameEvents.EncounterStateChanged(BossIds.MetalGoat, EncounterState.PhaseTransition);
            GameEvents.EncounterStateChanged(BossIds.MetalGoat, EncounterState.Fighting);
            GameEvents.EncounterStateChanged(BossIds.MetalGoat, EncounterState.Defeat);
            Assert.AreEqual(1, result.Run.stats.hitsTaken);
            Assert.AreEqual(1, result.Run.stats.flasksUsed);
            Assert.AreEqual(1, result.Run.stats.flasksRegained);
            Assert.AreEqual(2, result.Run.stats.perfectDodges, "One per dodge that avoided a hit");
            Assert.AreEqual(2, result.Run.stats.act);
            Assert.IsFalse(result.Run.Won);
            Assert.AreEqual(1, GameProgress.Record(BossIds.MetalGoat).losses);
            UnityEngine.Object.DestroyImmediate(host);
            GameEvents.ResetAll();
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
        public void BeatingTheOwlTeachesEverythingOfHis()
        {
            GameProgress.NewGame();
            var services = new GameServices();
            Assert.IsTrue(services.IsAvailable(BossIds.EmoOwl));
            Assert.IsFalse(GameProgress.Knows(MoveTechIds.ShadowGlide));
            GameProgress.RecordVictory(BossIds.EmoOwl);
            foreach (string id in MoveIds.EmoOwl) Assert.IsTrue(GameProgress.Knows(id), id);
            Assert.IsTrue(GameProgress.Knows(MoveTechIds.ShadowGlide));
            Assert.IsTrue(GameProgress.OwnsOffHand(OffHands.RavenQuill));
            Assert.AreEqual(RemixAttacks.DearDiary, RemixAttacks.OfBoss(BossIds.EmoOwl).Id);
            StringAssert.Contains("Shadow Glide", services.RewardText(BossIds.EmoOwl));
            Assert.IsTrue(services.Outfits.Any(o => o.Id == OutfitIds.Nocturne));
            Assert.IsTrue(services.OwnedTechs.Any(t => t.Id == MoveTechIds.ShadowGlide));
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
