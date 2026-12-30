using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using FunkyMonkey.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FunkyMonkey.Tests
{
    public class RemixUiLayoutTests
    {
        private static bool Inside(UiRect r, UiRect box) => r.X >= box.X && r.Y >= box.Y && r.X + r.W <= box.X + box.W && r.Y + r.H <= box.Y + box.H;
        private static UiRect Size(UiRect r) => new UiRect(0, 0, r.W, r.H);
        private static bool FitsLine(string text, UiRect r) => UiTheme.Body.Measure(text) <= r.W;
        private static bool FitsBox(string text, UiRect r) => UiTheme.Body.MeasureHeight(text, r.W) <= r.H;

        [SetUp] public void SetUp() => UiTheme.EnsureLoaded();

        [Test]
        public void LoadoutPartsStayInsideTheCanvasAndApart()
        {
            UiRect last = UiLayout.Loadout.Slot(LoadoutList.OffHandSlot);
            Assert.LessOrEqual(last.Y + last.H, UiLayout.Loadout.Bonus.Y);
            foreach (UiRect r in new[] { last, UiLayout.Loadout.Bonus, UiLayout.Loadout.ListPanel, UiLayout.Loadout.Info, UiLayout.Loadout.Dice, UiLayout.Loadout.Saves }) Assert.IsTrue(Inside(r, UiLayout.Full));
            Assert.LessOrEqual(UiLayout.Loadout.ListPanel.Y + UiLayout.Loadout.ListPanel.H, UiLayout.Loadout.Info.Y);
            Assert.LessOrEqual(UiLayout.Loadout.Info.Y + UiLayout.Loadout.Info.H, UiLayout.Footer.Y);
            Assert.LessOrEqual(UiLayout.Loadout.Bonus.Y + UiLayout.Loadout.Bonus.H, UiLayout.Footer.Y);
            UiRect row = UiLayout.Loadout.List.Row(UiLayout.Loadout.ListRows - 1, UiLayout.Loadout.ListStep);
            Assert.IsTrue(Inside(row, UiLayout.Loadout.ListPanel));
            foreach (UiRect r in new[] { UiLayout.Loadout.InfoText, UiLayout.Loadout.TraitName, UiLayout.Loadout.TraitText, UiLayout.Loadout.InfoBonus }) Assert.IsTrue(Inside(r, Size(UiLayout.Loadout.Info)));
        }

        [Test]
        public void EveryMoveFitsTheInfoBox()
        {
            MoveLibrary library = MoveLibrary.CreateStarting();
            string[] ids = MoveIds.Starting.Concat(MoveIds.True).Concat(BossIds.Standard.Append(BossIds.MainstreamMantis).SelectMany(b => RemixAttacks.OfBoss(b) != null ? MoveTraits.All.Where(t => MoveIds.BossOf(t.MoveId) == b).Select(t => t.MoveId) : new string[0])).ToArray();
            Assert.AreEqual(MoveIds.All.Length, ids.Length);
            foreach (string id in ids)
            {
                MoveTrait trait = MoveTraits.Of(id);
                Assert.IsNotNull(trait, id);
                Assert.IsTrue(FitsLine(trait.Name, UiLayout.Loadout.TraitName), trait.Name);
                Assert.IsTrue(FitsBox(trait.Text, UiLayout.Loadout.TraitText), trait.Text);
                string text = library.Find(id).description, shown = BonusText.Fit(text, UiTheme.Body, UiLayout.Loadout.InfoText.W, UiLayout.Loadout.TextLines);
                Assert.IsNotEmpty(shown, id);
                Assert.IsTrue(FitsBox(shown, UiLayout.Loadout.InfoText), shown);
            }
            Object.DestroyImmediate(library);
        }

        [Test]
        public void EveryRemixAttackAndSetFits()
        {
            foreach (RemixAttack a in RemixAttacks.All)
            {
                Assert.IsTrue(FitsLine(a.Name, UiLayout.Loadout.RemixName), a.Name);
                Assert.IsTrue(FitsBox(a.Extra, UiLayout.Loadout.TraitText), a.Extra);
                Assert.IsTrue(UiTheme.Has(a.Icon) && UiTheme.Has(a.Icon + "_16"), a.Icon);
                Assert.Less(UiTheme.Display.Measure(a.Name) + UiLayout.Cinema.TitleX + 40, UiLayout.Width, a.Name);
                Assert.AreEqual(a.Boss, MoveBrand.Of(a.Id).BossId);
            }
            foreach (BuildConfig set in System.Enum.GetValues(typeof(BuildConfig)))
            {
                Assert.IsTrue(FitsLine(BonusText.Config(set), UiLayout.Loadout.ConfigText), set.ToString());
                Assert.IsTrue(FitsLine("If you equip this move  " + BuildConfigs.Name(set), UiLayout.Loadout.BonusTitle), set.ToString());
            }
        }

        [Test]
        public void LongTextsAreCutAtASentence()
        {
            string text = "Short one. " + string.Concat(Enumerable.Repeat("Words that go on and on ", 12)) + "to the end.";
            Assert.AreEqual("Short one.", BonusText.Fit(text, UiTheme.Body, 284, 2));
            Assert.AreEqual("Short one.", BonusText.Fit("Short one.", UiTheme.Body, 284, 2));
            Assert.LessOrEqual(UiTheme.Body.LineCount(BonusText.Fit(text.Substring(11), UiTheme.Body, 284, 2), 284), 2);
        }

        [Test]
        public void EveryRelicHasItsIconsAndFitsItsRow()
        {
            foreach (RelicDefinition r in Relics.All)
            {
                foreach (int size in new[] { 15, 48, 96 }) Assert.IsTrue(UiTheme.Has(r.Icon + "_" + size), r.Icon + "_" + size);
                Assert.Less(UiTheme.Body.Measure(r.Name), 144, r.Name);
                Assert.IsTrue(FitsBox("+ " + r.Gain, UiLayout.Relics.Gain) && FitsBox("- " + r.Cost, UiLayout.Relics.Cost) && FitsLine(r.Condition, UiLayout.Relics.Goal), r.Name);
            }
        }

        [Test]
        public void EmblemsBesideTextAreAQuarterSmaller()
        {
            foreach (string boss in BossIds.Standard.Append(null))
            {
                Sprite s = UiTheme.Emblem(MoveBrand.OfBoss(boss));
                Assert.AreEqual(new Vector2(15, 15), s.rect.size, s.name);
            }
        }

        [Test]
        public void CinemaBarsLeaveAWideScreenPicture()
        {
            Assert.AreEqual(44, UiLayout.Cinema.BarHeight(640, 360));
            Assert.AreEqual(0, UiLayout.Cinema.BarHeight(860, 360));
        }

        [Test]
        public void CinemaFollowsTheTimetable()
        {
            const float blow = RemixPerformance.CinematicImpact;
            Assert.AreEqual(0, RemixCinema.Frame6(0f, blow, false));
            Assert.AreEqual(3, RemixCinema.Frame6(1.55f, blow, false));
            Assert.AreEqual(4, RemixCinema.Frame6(1.65f, blow, false));
            Assert.AreEqual(4, RemixCinema.Frame6(blow, blow, false), "waits for the blow itself");
            Assert.AreEqual(5, RemixCinema.Frame6(.5f, blow, true), "a skip goes straight to the blow");
        }

        [Test]
        public void RingFillsAndNeverLooksReadyTooEarly()
        {
            Assert.AreEqual(0, MoveTechRing.Step(0f, true));
            Assert.AreEqual(6, MoveTechRing.Step(.5f, true));
            Assert.AreEqual(UiLayout.Callout.RingFrames - 1, MoveTechRing.Step(1f, true));
            Assert.AreEqual(UiLayout.Callout.RingFrames, MoveTechRing.Step(1f, false));
            for (int i = 0; i <= UiLayout.Callout.RingFrames; i++) Assert.IsTrue(UiTheme.Has("tech_ring_" + i));
        }
    }

    public class RemixScreensTests
    {
        private GameObject host;
        private UiPreviewData data;
        private readonly List<MonoBehaviour> listening = new List<MonoBehaviour>();

        [SetUp]
        public void SetUp()
        {
            typeof(UiScreen).GetMethod("ResetStatics", BindingFlags.Static | BindingFlags.NonPublic).Invoke(null, null); // screens of earlier tests would count as open menus
            data = new UiPreviewData(true);
            UiServices.Progress = data; UiServices.Loadout = data; UiServices.Navigation = data; UiServices.Settings = data; UiServices.Wardrobe = data; UiServices.Relics = data; UiServices.MoveTech = data;
            host = new GameObject("Remix UI test");
        }

        [TearDown]
        public void TearDown()
        {
            foreach (MonoBehaviour m in listening) Call(m, "OnDisable");
            listening.Clear();
            Object.DestroyImmediate(host);
            foreach (EventSystem system in Object.FindObjectsByType<EventSystem>(FindObjectsSortMode.None)) Object.DestroyImmediate(system.gameObject);
            UiServices.Progress = null; UiServices.Loadout = null; UiServices.Navigation = null; UiServices.Settings = null; UiServices.Wardrobe = null; UiServices.Relics = null; UiServices.MoveTech = null;
        }

        // Edit mode does not run Unity's own messages.
        private static void Call(MonoBehaviour target, string message) =>
            target.GetType().GetMethod(message, BindingFlags.Instance | BindingFlags.NonPublic).Invoke(target, null);

        // A screen only takes input a frame after it opened, and frames do not pass in edit mode.
        private static void Press(UiControl control)
        {
            Assert.IsFalse(control.Locked, control.name);
            Call(control, "Confirm");
        }

        private T Listen<T>() where T : UiScreen
        {
            var screen = host.AddComponent<T>();
            Call(screen, "OnEnable");
            listening.Add(screen);
            screen.Open();
            return screen;
        }

        private string[] Words() => host.GetComponentsInChildren<PixelText>().Where(t => t.enabled).Select(t => t.Text).ToArray();
        private bool Draws(string sprite) => host.GetComponentsInChildren<Image>().Any(i => i.enabled && i.sprite != null && i.sprite.name == sprite);
        private UiControl Control(string name) => host.GetComponentsInChildren<UiControl>().Single(c => c.name == name);

        [Test]
        public void SeventhSlotOffersTheRemixAttacks()
        {
            host.AddComponent<LoadoutScreen>().Show(false);
            Control("Slot 6").OnSelect(null);
            CollectionAssert.Contains(Words(), "Remix Attacks");
            CollectionAssert.Contains(Words(), RemixAttacks.Find(RemixAttacks.HellOfASolo).Extra);
            Assert.IsTrue(Draws("remix_goat"));
        }

        [Test]
        public void MovesShowTheirAttribute()
        {
            host.AddComponent<LoadoutScreen>().Show(false);
            MoveTrait trait = MoveTraits.Of(data.MoveIn(ComboSlot.Opener));
            CollectionAssert.IsSubsetOf(new[] { trait.Name, trait.Text, "Solo Act" }, Words());
        }

        [Test]
        public void DiceShufflesOnlyAtTheShrine([Values(true, false)] bool viewOnly)
        {
            var sounds = new List<string>();
            UiSignals.SoundRequested = sounds.Add;
            host.AddComponent<LoadoutScreen>().Show(viewOnly);
            string before = data.MoveIn(ComboSlot.Opener);
            UiControl dice = host.GetComponentsInChildren<UiControl>().FirstOrDefault(c => c.name == "Button Shuffle");
            Assert.AreEqual(viewOnly, dice == null);
            if (dice != null) Press(dice);
            Assert.AreEqual(viewOnly, before == data.MoveIn(ComboSlot.Opener));
            CollectionAssert.AreEqual(viewOnly ? new string[0] : new[] { AudioRoutes.Dice }, sounds);
            UiSignals.SoundRequested = null;
        }

        [Test]
        public void TenCombosCanBeKept()
        {
            data.SaveTo(3);
            host.AddComponent<SavedCombosScreen>().Show(false);
            Assert.AreEqual(10, host.GetComponentsInChildren<UiControl>().Count(c => c.name.StartsWith("Saved ")));
            Assert.AreEqual(9, Words().Count(w => w == "Empty") - 1, "one of them in the panel");
            Control("Saved 3").OnSelect(null);
            CollectionAssert.IsSubsetOf(new[] { "Combo 4", "Quick Draw", "Dodge", "Hell of a Solo" }, Words());
            Assert.IsFalse(Control("Button Load").Locked);
            Control("Saved 0").OnSelect(null);
            Assert.IsTrue(Control("Button Load").Locked && Control("Button Delete").Locked);
            Press(Control("Button Save here"));
            Assert.IsNotNull(data.Saved(0));
        }

        [Test]
        public void ReplacingAndDeletingAsksFirst([Values("Button Save here", "Button Delete")] string button)
        {
            data.SaveTo(0);
            SavedLoadout kept = data.Saved(0);
            host.AddComponent<SavedCombosScreen>().Show(false);
            Control("Saved 0").OnSelect(null);
            Press(Control(button));
            Assert.AreSame(kept, data.Saved(0), "nothing happens before the answer");
            Assert.IsTrue(host.GetComponent<ConfirmDialog>().IsOpen);
        }

        [Test]
        public void SavedCombosAreViewOnlyAwayFromTheShrineAndMarkLostMoves()
        {
            data.SaveTo(0);
            data.Saved(0).moves[2] = "gone.move";
            host.AddComponent<SavedCombosScreen>().Show(true);
            Control("Saved 0").OnSelect(null);
            Assert.IsTrue(Control("Saved 0").Locked);
            Assert.IsFalse(host.GetComponentsInChildren<UiButton>().Any());
            CollectionAssert.IsSubsetOf(new[] { "!", "No longer known" }, Words());
        }

        [Test]
        public void RelicListReachesTheLastOne()
        {
            var screen = host.AddComponent<RelicScreen>();
            screen.Show(false);
            UiControl[] rows = host.GetComponentsInChildren<UiControl>().Where(c => c.name.StartsWith("Relic ")).ToArray();
            Assert.AreEqual(UiLayout.Relics.Rows, rows.Length);
            UiControl last = rows[rows.Length - 1];
            last.OnSelect(null);
            for (int i = 0; i < Relics.All.Length - rows.Length; i++) Assert.IsTrue(last.MoveOverride(MoveDirection.Down));
            Assert.AreEqual(Relics.All.Length - 1, screen.Current);
            CollectionAssert.Contains(Words(), Relics.All[Relics.All.Length - 1].Condition);
        }

        [Test]
        public void OptionsOfferTheCinematics()
        {
            host.AddComponent<OptionsMenu>().Open();
            Press(Control("Remix cinematics"));
            Assert.IsFalse(data.RemixCinematics);
        }

        [Test]
        public void OptionsSwitchTheDamageNumbers()
        {
            host.AddComponent<OptionsMenu>().Open();
            Assert.IsTrue(data.DamageNumbers, "on unless somebody turns them off");
            Press(Control("Damage numbers"));
            Assert.IsFalse(data.DamageNumbers);
        }

        [Test]
        public void MeterIsHiddenUntilARemixAttackIsOwned()
        {
            var hud = Listen<BattleHud>();
            Assert.IsFalse(hud.ShowsRemixMeter);
            GameEvents.RemixMeterChanged?.Invoke(0f, false);
            Assert.IsFalse(hud.ShowsRemixMeter);
            GameEvents.RemixMeterChanged?.Invoke(.4f, true);
            Assert.IsTrue(hud.ShowsRemixMeter);
            Assert.IsFalse(Draws("remix_glow"));
            GameEvents.RemixMeterChanged?.Invoke(0f, false);
            GameEvents.RemixMeterChanged?.Invoke(1f, true);
            Assert.IsTrue(Draws("remix_glow") && Draws("remix_goat"));
        }

        [Test]
        public void BalanceShowsOnlyAboveZero()
        {
            Listen<BattleHud>();
            Assert.IsFalse(Draws("balance_on") || Draws("balance_off"));
            GameEvents.PlayerBalanceChanged?.Invoke(.5f);
            Assert.IsTrue(Draws("balance_on") && Draws("balance_off"));
            GameEvents.PlayerBalanceChanged?.Invoke(0f);
            Assert.IsFalse(Draws("balance_on") || Draws("balance_off"));
        }

        [Test]
        public void FlowAndAttributesObeyTheOption([Values(true, false)] bool wanted)
        {
            data.ComboCallouts = wanted;
            var callout = Listen<MoveCallout>();
            GameEvents.PlayerAttackStarted?.Invoke(host, MoveIds.QuickDraw, ComboSlot.Opener);
            GameEvents.ComboFlowChanged?.Invoke(4, 0);
            GameEvents.TraitFired?.Invoke(host, MoveIds.QuickDraw);
            Assert.AreEqual(wanted, callout.ShowsFlow);
            Assert.AreEqual(wanted, Words().Contains(MoveTraits.Of(MoveIds.QuickDraw).Name));
            GameEvents.ComboFlowChanged?.Invoke(0, 0);
            Assert.IsFalse(callout.ShowsFlow);
        }

        [Test]
        public void AttributeFiringJustBeforeItsAttackStillShows()
        {
            Listen<MoveCallout>();
            GameEvents.TraitFired?.Invoke(host, MoveIds.QuickDraw);
            GameEvents.PlayerAttackStarted?.Invoke(host, MoveIds.QuickDraw, ComboSlot.Opener);
            Assert.AreEqual(1, Words().Count(w => w == MoveTraits.Of(MoveIds.QuickDraw).Name));
        }

        [Test]
        public void SceneWithoutPicturesFallsBackToACard()
        {
            var cinema = Listen<RemixCinema>();
            GameEvents.RemixAttackStarted?.Invoke(host, RemixAttacks.HellOfASolo, RemixPerformance.CinematicImpact, true);
            Assert.IsTrue(cinema.ShowsScene);
            CollectionAssert.Contains(Words(), "Hell of a Solo");
            GameEvents.RemixAttackImpact?.Invoke(host, RemixAttacks.HellOfASolo);
            Assert.IsTrue(cinema.Struck);
            Assert.AreEqual(5, cinema.FunkyFrame);
            GameEvents.RemixAttackEnded?.Invoke(host, RemixAttacks.HellOfASolo);
            Assert.IsFalse(cinema.ShowsScene);
        }

        [Test]
        public void WithoutCinematicsOnlyTheStreakAndNameShow()
        {
            var cinema = Listen<RemixCinema>();
            GameEvents.RemixAttackStarted?.Invoke(host, RemixAttacks.HellOfASolo, RemixPerformance.ShortImpact, false);
            Assert.IsFalse(cinema.ShowsScene);
            Assert.IsTrue(Draws("remix_streak"));
        }

        [Test]
        public void UnknownRemixAttackIsHarmless()
        {
            var cinema = Listen<RemixCinema>();
            Assert.DoesNotThrow(() => GameEvents.RemixAttackStarted?.Invoke(host, "special.nobody", 2f, true));
            Assert.IsTrue(cinema.ShowsScene);
        }

        [Test]
        public void RingStaysAwayWhileTheTechniqueIsReady()
        {
            Assert.IsFalse(Listen<MoveTechRing>().Showing);
        }
    }
}
