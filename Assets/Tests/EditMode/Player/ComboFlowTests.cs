using System.Linq;
using NUnit.Framework;

namespace FunkyMonkey.Tests
{
    /// <summary>What the attribute of every move does, alone and with its neighbours.</summary>
    public class ComboFlowTests
    {
        private ComboFlow flow;
        private readonly FunkyNow fresh = new FunkyNow { HealthShare = 1f };

        [SetUp] public void SetUp() => flow = new ComboFlow { Roll = () => 0.99f };

        private void Play(string id, int hits = 1, float damage = 10f, bool committed = false)
        {
            MoveTrait trait = MoveTraits.Of(id);
            ComboSlot slot = (ComboSlot)(System.Array.IndexOf(MoveTraits.All, trait) / (MoveTraits.All.Length / 5));
            flow.Begin(id, slot, fresh);
            flow.SetSpeed(1f + flow.TempoSpeed);
            for (int i = 0; i < hits; i++) flow.Land(damage, committed);
        }

        private float Power(bool air = false, bool staggered = false) => flow.DamageTimes(air, staggered);

        [Test]
        public void EveryMoveHasItsOwnAttribute()
        {
            CollectionAssert.AreEquivalent(MoveIds.All, MoveTraits.All.Select(t => t.MoveId));
            CollectionAssert.AllItemsAreUnique(MoveTraits.All.Where(t => !MoveIds.IsTrue(t.MoveId)).Select(t => t.Kind));
            CollectionAssert.AllItemsAreUnique(MoveTraits.All.Where(t => !MoveIds.IsTrue(t.MoveId)).Select(t => t.Name));
            for (int i = 0; i < 5; i++) Assert.AreEqual(MoveTraits.KindOf(MoveIds.Starting[i]), MoveTraits.KindOf(MoveIds.True[i]), "the true style keeps the attribute");
            Assert.AreEqual(Trait.Improvisation, MoveTraits.KindOf(MoveIds.FreestyleAirflare), "a routine shares the attribute of its move");
        }

        [Test]
        public void QuickDrawMakesOnlyTheNextMoveCritical()
        {
            Play(MoveIds.QuickDraw);
            Assert.IsFalse(flow.SureCritical);
            Play(MoveIds.Rake);
            Assert.IsTrue(flow.SureCritical);
            Play(MoveIds.BananaBoogie);
            Assert.IsFalse(flow.SureCritical);
        }

        [Test]
        public void VolumeBuildsUpAndEndsWithTheCombo()
        {
            Play(MoveIds.BassDropRemix, 8);
            Assert.AreEqual(8, flow.Volume);
            Play(MoveIds.Rake);
            Assert.AreEqual(10, flow.Volume, "an Opener by somebody else is no harmony");
            Assert.AreEqual(0.3f, flow.VolumeDamage, 1e-4f);
            Play(MoveIds.WubWubWaltzRemix);
            Assert.AreEqual(0.9f, flow.VolumeDamage, 1e-4f, "it counts three times");
            Play(MoveIds.EarthshakerRemix);
            Assert.AreEqual(10 * 0.07f, flow.VolumeDamage, 1e-4f);
            flow.End();
            Assert.AreEqual(0, flow.Volume);
        }

        [Test]
        public void ACancelledOpenerKeepsWhatWasStoredForIt()
        {
            flow.StoreVolume(10);
            Play(MoveIds.QuickDraw);
            flow.TakeBack();
            flow.End();
            Assert.AreEqual(10, flow.Volume, "the promise still stands");
            Play(MoveIds.QuickDraw);
            Assert.AreEqual(10, flow.Volume);
            flow.End();
            Assert.AreEqual(0, flow.Volume, "and is paid once");
        }

        [Test]
        public void CancellingAMoveDoesNotRenewDiscord()
        {
            flow.MarkDiscord();
            flow.Tick(ComboRules.DiscordSeconds - 0.1f);
            Play(MoveIds.ApocalypseRemix, 0);
            flow.TakeBack();
            Assert.IsTrue(flow.HasDiscord);
            flow.Tick(0.2f);
            Assert.IsFalse(flow.HasDiscord);
        }

        [Test]
        public void FunkysOwnOpenerHarmonizesWithRake()
        {
            Play(MoveIds.QuickDraw);
            Play(MoveIds.Rake);
            Assert.AreEqual(5, flow.Volume);
        }

        [Test]
        public void TempoFeedsArpeggioKeyChangeAndSignalBoost()
        {
            Play(MoveIds.LaserDrawRemix);
            Assert.AreEqual(2, flow.Tempo);
            Play(MoveIds.NeonCrossRemix, 2);
            Assert.AreEqual(2, flow.Tempo, "two cuts are not three");
            flow.Land(5f, false);
            Assert.AreEqual(5, flow.Tempo);
            Play(MoveIds.AfterimageArrayRemix);
            Assert.AreEqual(2f, Power(), 1e-4f, "15% attack speed");
            Play(MoveIds.PrismSpiralRemix);
            Assert.AreEqual(10, flow.Volume);
            Play(MoveIds.FinalTransmissionRemix);
            Assert.AreEqual(1f + 0.15f * 1.5f, Power(), 1e-4f);
            flow.SetSpeed(3f);
            Assert.AreEqual(1.6f, Power(), 1e-4f, "it has a limit");
        }

        [Test]
        public void DiscordIsMarkedRenewedAndSpent()
        {
            Play(MoveIds.RustCutRemix);
            Assert.IsTrue(flow.HasDiscord);
            flow.Tick(4f);
            Play(MoveIds.FeedbackRemix, 0);
            Assert.AreEqual(3f, flow.StaggerTimes(0f), 1e-4f);
            flow.Land(5f, false);
            flow.Tick(4f);
            Assert.IsTrue(flow.HasDiscord, "Feedback started it over");
            Play(MoveIds.ApocalypseRemix, 0);
            Assert.IsFalse(flow.HasDiscord);
            Assert.AreEqual(1.6f, Power(), 1e-4f);
            Assert.AreEqual(1.6f, flow.StaggerTimes(0f), 1e-4f);
            Play(MoveIds.RustCutRemix);
            flow.Tick(ComboRules.DiscordSeconds + 0.1f);
            Assert.IsFalse(flow.HasDiscord);
        }

        [Test]
        public void BrokenChordCountsTheOtherStyles()
        {
            Play(MoveIds.LaserDrawRemix);
            Play(MoveIds.Rake);
            Play(MoveIds.BrokenChordRemix, 0);
            Assert.AreEqual(1.4f, Power(), 1e-4f);
            flow.End();
            Play(MoveIds.RustCutRemix);
            Play(MoveIds.FeedbackRemix);
            Play(MoveIds.BrokenChordRemix, 0);
            Assert.AreEqual(1f, Power(), 1e-4f, "his own style is no dissonance");
        }

        [Test]
        public void TheCloserAnswersTheCall()
        {
            Play(MoveIds.MicCheckRemix, 2, 6f);
            Play(MoveIds.Rake);
            Assert.AreEqual(0f, flow.ClaimAnswer());
            Play(MoveIds.Execution, 0);
            Assert.AreEqual(12f, flow.ClaimAnswer(), 1e-4f);
            Assert.AreEqual(0f, flow.ClaimAnswer(), "once");
        }

        [Test]
        public void DumpsterDivePlaysTheOpenersAttributeAgain()
        {
            Play(MoveIds.BassDropRemix, 8);
            Play(MoveIds.IronCleaveRemix);
            Play(MoveIds.DumpsterDiveRemix, 4);
            Assert.AreEqual(12, flow.Volume);
            flow.End();
            Play(MoveIds.QuickDraw);
            Play(MoveIds.IronCleaveRemix);
            Play(MoveIds.DumpsterDiveRemix);
            Play(MoveIds.FunkyCyclone);
            Assert.IsTrue(flow.SureCritical);
        }

        [Test]
        public void ARefrainKeepsWhatTheComboBuiltAndComesTwiceAtMost()
        {
            flow.Roll = () => 0f;
            int volume = 0;
            for (int round = 0; round < 3; round++)
            {
                Play(MoveIds.QuickDraw);
                if (round > 0) Assert.AreEqual(volume, flow.Volume, "the Opener does not start over");
                Play(MoveIds.Rake);
                volume = flow.Volume;
                Play(MoveIds.BananaBoogie, 2);
                Assert.AreEqual(round < ComboRules.MaxRefrains, flow.Refraining, "round " + round);
            }
            Assert.AreEqual(ComboRules.MaxVolume, flow.Volume);
        }

        [Test]
        public void ACancelledMoveLeavesNothingBehind()
        {
            Play(MoveIds.LaserDrawRemix);
            for (int i = 0; i < 5; i++)
            {
                flow.Begin(MoveIds.Rake, ComboSlot.Groove, fresh);
                flow.TakeBack();
            }
            Assert.AreEqual(0, flow.Volume, "starting and cancelling is no way to get loud");
            Play(MoveIds.Rake);
            Assert.AreEqual(2, flow.Volume);
        }

        [Test]
        public void SolosReadTheMoment()
        {
            flow.Begin(MoveIds.FunkyCyclone, ComboSlot.Solo, new FunkyNow { UnhitSeconds = 6f, HealthShare = 1f });
            Assert.AreEqual(1.6f, Power(), 1e-4f);
            flow.Begin(MoveIds.StreetRiotRemix, ComboSlot.Solo, new FunkyNow { HealthShare = 0.49f });
            Assert.AreEqual(1.7f, Power(), 1e-4f);
            flow.Begin(MoveIds.StreetRiotRemix, ComboSlot.Solo, new FunkyNow { HealthShare = 0.5f });
            Assert.AreEqual(1f, Power(), 1e-4f);
            Play(MoveIds.SteelTempestRemix);
            Assert.IsTrue(flow.IsWallOfSound);
            Play(MoveIds.MeltdownRemix);
            Assert.IsTrue(flow.CostsHealth && !flow.IsWallOfSound);
            Assert.AreEqual(1.8f, Power(), 1e-4f);
        }

        [Test]
        public void FreestyleImprovisesOneOfThree()
        {
            flow.Roll = () => 0f;
            Play(MoveIds.FreestyleRemix);
            Assert.AreEqual(5, flow.Volume);
            flow.End();
            flow.Roll = () => 0.5f;
            Play(MoveIds.FreestyleToprock);
            Assert.AreEqual(3, flow.Tempo);
            flow.End();
            flow.Roll = () => 0.9f;
            Play(MoveIds.FreestyleRemix);
            Play(MoveIds.Execution);
            Assert.IsTrue(flow.SureCritical);
        }

        [Test]
        public void ClosersCashIn()
        {
            Play(MoveIds.Execution, 0);
            Assert.AreEqual(2f, Power(staggered: true), 1e-4f);
            Assert.AreEqual(1f, Power(), 1e-4f);
            flow.Begin(MoveIds.AnarchyRemix, ComboSlot.Closer, new FunkyNow { HealthShare = 1f, FlasksGone = 3 });
            Assert.AreEqual(1.75f, Power(), 1e-4f);
            flow.End();
            Play(MoveIds.BassDropRemix, 7);
            Play(MoveIds.LastEncoreRemix);
            flow.End();
            Assert.AreEqual(4, flow.Volume, "half of it, rounded up, waits");
            Play(MoveIds.QuickDraw);
            Assert.AreEqual(4, flow.Volume);
            flow.End();
            Assert.AreEqual(0, flow.Volume, "one encore only");
        }

        [Test]
        public void AFullVerseNeedsEveryStep()
        {
            foreach (string id in MoveIds.McBamboo.Take(4)) Play(id);
            Play(MoveIds.FinalVerseRemix, 0);
            Assert.AreEqual(1.4f, Power(), 1e-4f);
            Assert.AreEqual(2f * 1.6f, flow.StaggerTimes(0f), 1e-4f, "with the backbeat of the vault");
            flow.End();
            Play(MoveIds.MicCheckRemix);
            Play(MoveIds.FlowStateRemix, 0);
            Play(MoveIds.BarBreakerRemix);
            Play(MoveIds.FreestyleRemix);
            Play(MoveIds.FinalVerseRemix, 0);
            Assert.AreEqual(1f, Power(), 1e-4f, "one step missed");
        }

        [Test]
        public void SmallerRulesOfOpenersAndGrooves()
        {
            Play(MoveIds.CheapShotRemix, 2, 5f, true);
            Assert.AreEqual(4, flow.Volume, "once per move");
            Play(MoveIds.FlowStateRemix);
            flow.Evade();
            flow.Evade();
            Assert.AreEqual(14, flow.Volume);
            flow.End();
            Play(MoveIds.HornRushRemix);
            Assert.AreEqual(1.25f, flow.StaggerTimes(0f), 1e-4f);
            Play(MoveIds.SubwooferSwingRemix);
            Play(MoveIds.ForgeHammerRemix, 0);
            Assert.AreEqual(1.4f, Power(air: true), 1e-4f);
            Assert.AreEqual(1f, Power(), 1e-4f);
            Assert.AreEqual(2.5f, flow.StaggerTimes(0.5f), 1e-4f);
            flow.End();
            Play(MoveIds.QuickDraw);
            Play(MoveIds.GnawRemix, 6);
            Assert.AreEqual(30f, flow.CriticalChance, 1e-4f);
            Play(MoveIds.ResonanceSpinRemix, 0);
            Assert.AreEqual(1f + 0.04f * 7, Power(), 1e-4f);
        }

        [Test]
        public void HushPaysOnceWhenItLands()
        {
            Play(MoveIds.SilentWingRemix, 0);
            Assert.AreEqual(0, flow.Volume, "it has to land");
            flow.End();
            Play(MoveIds.SilentWingRemix, 3);
            Assert.AreEqual(ComboRules.HushVolume, flow.Volume);
            Play(MoveIds.DumpsterDiveRemix);
            Assert.AreEqual(2 * ComboRules.HushVolume, flow.Volume, "a sample repeats it");
        }

        [Test]
        public void CueHastensTheMoveTechOnceAMove()
        {
            float hastened = 0f;
            flow.TechHastened += seconds => hastened += seconds;
            Play(MoveIds.SpotlightStepRemix, 0);
            Assert.AreEqual(0f, hastened);
            Play(MoveIds.SpotlightStepRemix, 2);
            Assert.AreEqual(ComboRules.CueSeconds, hastened);
            Play(MoveIds.DumpsterDiveRemix, 4);
            Assert.AreEqual(2f * ComboRules.CueSeconds, hastened, "a sample repeats it");
        }

        [Test]
        public void StrobeFeedsTheBigFinish()
        {
            Play(MoveIds.FlashDanceRemix, 4);
            Assert.AreEqual(4, flow.Tempo);
            Play(MoveIds.SupernovaFinaleRemix, 0);
            Assert.AreEqual(1f + 4 * 0.12f, Power(), 1e-4f);
        }

        [Test]
        public void SparkleShinesUntilTheComboEnds()
        {
            Play(MoveIds.GlitterBurstRemix, 0);
            Assert.AreEqual(10f, flow.CriticalChance);
            flow.TakeBack();
            Assert.AreEqual(0f, flow.CriticalChance, "a cancelled move leaves nothing behind");
            Play(MoveIds.GlitterBurstRemix);
            Play(MoveIds.StarSpinRemix);
            Assert.AreEqual(10f, flow.CriticalChance);
            flow.End();
            Assert.AreEqual(0f, flow.CriticalChance);
        }

        [Test]
        public void CenterStageNeedsAMoveTechThatRecharges()
        {
            Play(MoveIds.StarSpinRemix, 0);
            Assert.AreEqual(1f, Power(), 1e-4f);
            flow.TechRecharging = true;
            Assert.AreEqual(1.4f, Power(), 1e-4f);
            Play(MoveIds.SupernovaFinaleRemix, 0);
            Assert.AreEqual(1f, Power(), 1e-4f);
        }

        [Test]
        public void SuspensionLiftsTheNextMoveAndOnlyThatOne()
        {
            Play(MoveIds.FallingFeatherRemix, 0);
            Play(MoveIds.MoonlitLamentRemix, 0);
            Assert.AreEqual(1f, Power(), 1e-4f, "it has to land");
            flow.End();
            Play(MoveIds.FallingFeatherRemix, 2);
            Assert.AreEqual(1f, Power(), 1e-4f, "not itself");
            Play(MoveIds.MoonlitLamentRemix, 0);
            Assert.AreEqual(1.35f, Power(), 1e-4f);
            flow.TakeBack();
            Play(MoveIds.MoonlitLamentRemix, 0);
            Assert.AreEqual(1.35f, Power(), 1e-4f, "a cancelled move does not use it up");
            Play(MoveIds.MidnightWaltzRemix, 0);
            Assert.AreEqual(1f, Power(), 1e-4f);
        }

        [Test]
        public void MinorKeyMarksTheBossOrTurnsUpTheVolume()
        {
            Play(MoveIds.MoonlitLamentRemix, 3);
            Assert.IsTrue(flow.HasDiscord);
            Assert.AreEqual(0, flow.Volume, "its own mark does not pay");
            Play(MoveIds.MoonlitLamentRemix, 3);
            Assert.AreEqual(4, flow.Volume, "once a move");
        }

        [Test]
        public void RubatoCountsEveryHitAndFadeOutEveryWound()
        {
            Play(MoveIds.MidnightWaltzRemix, 4);
            Assert.AreEqual(8, flow.Volume);
            Play(MoveIds.FinalGoodbyeRemix, 0);
            Assert.AreEqual(1f, flow.DamageTimes(false, false, 1f), 1e-4f);
            Assert.AreEqual(1.3f, flow.DamageTimes(false, false, 0.5f), 1e-4f);
            Assert.AreEqual(1.6f, flow.DamageTimes(false, false, 0f), 1e-4f);
        }
    }

    public class BuildConfigTests
    {
        private static string[] Mix(params (string[] from, int count)[] parts)
        {
            var moves = new string[5];
            int at = 0;
            foreach (var (from, count) in parts) for (int i = 0; i < count; i++, at++) moves[at] = from[at];
            return moves;
        }

        [Test]
        public void EveryDivisionHasItsName()
        {
            string[] own = MoveIds.Starting, goat = MoveIds.MetalGoat, hawk = MoveIds.SynthHawk, crow = MoveIds.KurtCrowbain, rap = MoveIds.McBamboo;
            Assert.AreEqual(BuildConfig.SoloAct, BuildConfigs.Of(own));
            Assert.AreEqual(BuildConfig.Featuring, BuildConfigs.Of(Mix((own, 4), (goat, 1)), out string guest));
            Assert.AreEqual(goat[4], guest);
            Assert.AreEqual(BuildConfig.Duet, BuildConfigs.Of(Mix((own, 3), (goat, 2))));
            Assert.AreEqual(BuildConfig.PowerTrio, BuildConfigs.Of(Mix((own, 3), (goat, 1), (hawk, 1))));
            Assert.AreEqual(BuildConfig.Supergroup, BuildConfigs.Of(Mix((own, 1), (goat, 1), (hawk, 1), (crow, 1), (rap, 1))));
            Assert.AreEqual(BuildConfig.None, BuildConfigs.Of(Mix((own, 2), (goat, 2), (hawk, 1))));
            Assert.AreEqual(BuildConfig.None, BuildConfigs.Of(new string[5]));
        }

        [Test]
        public void ASoloActMakesItsStyleStronger()
        {
            Assert.AreEqual(6, BuildBonuses.Total(MoveIds.Starting, BonusStat.CriticalChance));
            Assert.AreEqual(12, BuildBonuses.Total(MoveIds.SynthHawk, BonusStat.AttackSpeed));
            Assert.AreEqual(48, BuildBonuses.Total(MoveIds.McBamboo, BonusStat.Stagger));
        }
    }
}
