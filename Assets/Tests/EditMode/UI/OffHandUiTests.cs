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
    public class OffHandUiLayoutTests
    {
        private static bool FitsLine(string text, UiRect r) => UiTheme.Body.Measure(text) <= r.W;

        [SetUp] public void SetUp() => UiTheme.EnsureLoaded();

        [Test]
        public void EveryOffHandHasItsIconsAndFitsTheInfoBox()
        {
            foreach (OffHand h in OffHands.All)
            {
                Assert.IsTrue(UiTheme.Has(h.Icon) && UiTheme.Has(h.Icon + "_16"), h.Icon);
                Assert.AreEqual(new Vector2(32, 32), UiTheme.Get(h.Icon).rect.size);
                Assert.IsTrue(FitsLine(h.Name, UiLayout.Loadout.RemixName), h.Name);
                Assert.LessOrEqual(UiTheme.Body.MeasureHeight(BonusText.Throws(h), UiLayout.Loadout.TraitText.W), UiLayout.Loadout.TraitText.H, h.Name);
                Assert.AreEqual(h.Boss, MoveBrand.Of(h.Id).BossId);
            }
        }

        [Test]
        public void ChargesAreToldInPlainWords()
        {
            Assert.AreEqual("3 throws. Every 2 moves that land bring one back.", BonusText.Throws(OffHands.Find(OffHands.Kunai)));
            Assert.AreEqual("1 throw. Every 5 moves that land bring it back.", BonusText.Throws(OffHands.Find(OffHands.MirrorBall)));
        }

        [Test]
        public void HudPlateStandsBetweenTheMoveTechAndTheBoss()
        {
            foreach (OffHand h in OffHands.All)
                foreach (InputKind kind in System.Enum.GetValues(typeof(InputKind)))
                {
                    int tech = UiLayout.Hud.TechKey.X + UiGlyph.Width(ControlsGuide.Hint(PromptAction.Dash, kind), kind) + 10;
                    UiRect plate = UiLayout.Hud.HandPlateFor(tech, h.Charges, UiGlyph.Width(ControlsGuide.Hint(PromptAction.OffHand, kind), kind));
                    Assert.LessOrEqual(plate.Right, UiLayout.Hud.Discord.X, h.Name + " " + kind);
                    Assert.GreaterOrEqual(plate.Y, UiLayout.Hud.BalancePip.Bottom);
                    Assert.LessOrEqual(plate.Bottom, UiLayout.Dialogue.Panel.Y);
                }
        }

        [TestCase(0f, 0)]
        [TestCase(.01f, 1)]
        [TestCase(.5f, 5)]
        [TestCase(1f, 9)] // never looks ready before it is
        public void NextChargeRises(float progress, int rows) => Assert.AreEqual(rows, UiLayout.Hud.HandFill(progress));

        [Test]
        public void FlamesExistGetHigherAndLoop()
        {
            for (int level = 1; level <= UiLayout.Flames.Levels; level++)
            {
                for (int f = 0; f < UiLayout.Flames.Frames; f++)
                    Assert.AreEqual(new Vector2(UiLayout.Flames.Width, UiLayout.Flames.Height(level)), UiTheme.Get("flame_" + level + "_" + f).rect.size);
                Assert.Less(UiLayout.Flames.Height(level), UiLayout.Select.Fire.Bottom);
                if (level > 1) Assert.Greater(UiLayout.Flames.Height(level), UiLayout.Flames.Height(level - 1));
            }
            for (int offset = 0; offset < 9; offset++)
                for (float t = 0f; t < 3f; t += .07f) Assert.That(UiFlames.FrameAt(t, offset, false), Is.InRange(0, UiLayout.Flames.Frames - 1));
            Assert.Less(UiFlames.FrameAt(.4f, 0, true), UiFlames.FrameAt(.4f, 0, false), "calmer with reduced flashing");
        }

        [Test]
        public void RumorFitsBesideTheHeading()
        {
            Assert.IsTrue(FitsLine(BossSelectScreen.Rumor, UiLayout.Select.Rumor));
            Assert.LessOrEqual(UiLayout.Heading.X + UiTheme.Display.Measure("Choose your duel") + 40, UiLayout.Select.Rumor.Right - UiTheme.Body.Measure(BossSelectScreen.Rumor));
            Assert.LessOrEqual(UiLayout.Select.Rumor.Bottom, UiLayout.Select.Details.Y);
        }

        [Test]
        public void EveryFirstWinFitsTheResultScreen()
        {
            var game = new GameServices();
            foreach (OffHand h in OffHands.All.Where(h => h.Boss != null))
            {
                string reward = game.RewardText(h.Boss), text = BossCatalog.Find(h.Boss).Name + " has been outplayed.\n" + reward;
                StringAssert.Contains(h.Name, reward);
                Assert.LessOrEqual(UiTheme.Body.MeasureHeight(text, UiLayout.Result.Line.W), UiLayout.Result.Line.H, text);
            }
        }

        [Test]
        public void ControlsRowsStayAboveTheBackButton() =>
            Assert.LessOrEqual(UiLayout.Controls.Name.Row(ControlsGuide.Rows.Length - 1, UiLayout.Controls.Step).Bottom, UiLayout.Controls.Back.Y);

        [Test]
        public void ControlsNameTheOffHandAndTheWall()
        {
            ControlRow row = ControlsGuide.Rows.Single(r => r.Name == "Off-hand");
            CollectionAssert.AreEquivalent(new[] { "<Keyboard>/l", "<Mouse>/rightButton" }, row.Keyboard.SelectMany(p => p.Paths));
            CollectionAssert.AreEquivalent(new[] { "<Gamepad>/rightTrigger" }, row.Gamepad.SelectMany(p => p.Paths));
            Assert.AreEqual(1, ControlsGuide.Rows.Count(r => r.Name.Contains("wall")));
        }
    }

    public class OffHandScreensTests
    {
        private GameObject host;
        private UiPreviewData data;
        private BattleHud listening;

        [SetUp]
        public void SetUp()
        {
            typeof(UiScreen).GetMethod("ResetStatics", BindingFlags.Static | BindingFlags.NonPublic).Invoke(null, null); // screens of earlier tests would count as open menus
            data = new UiPreviewData(true);
            UiServices.Progress = data; UiServices.Loadout = data; UiServices.Navigation = data; UiServices.Settings = data; UiServices.Wardrobe = data; UiServices.Relics = data; UiServices.MoveTech = data;
            host = new GameObject("Off-hand UI test");
        }

        [TearDown]
        public void TearDown()
        {
            if (listening != null) Call(listening, "OnDisable");
            listening = null;
            Object.DestroyImmediate(host);
            foreach (EventSystem system in Object.FindObjectsByType<EventSystem>(FindObjectsSortMode.None)) Object.DestroyImmediate(system.gameObject);
            UiServices.Progress = null; UiServices.Loadout = null; UiServices.Navigation = null; UiServices.Settings = null; UiServices.Wardrobe = null; UiServices.Relics = null; UiServices.MoveTech = null;
        }

        // Edit mode does not run Unity's own messages.
        private static void Call(MonoBehaviour target, string message) =>
            target.GetType().GetMethod(message, BindingFlags.Instance | BindingFlags.NonPublic).Invoke(target, null);

        private string[] Words() => host.GetComponentsInChildren<PixelText>().Where(t => t.enabled).Select(t => t.Text).ToArray();
        private int Drawn(string sprite) => host.GetComponentsInChildren<Image>().Count(i => i.enabled && i.sprite != null && i.sprite.name == sprite);
        private UiControl Control(string name) => host.GetComponentsInChildren<UiControl>().Single(c => c.name == name);

        private OffHandMeter OpenHud()
        {
            listening = host.AddComponent<BattleHud>();
            Call(listening, "OnEnable");
            listening.Open();
            return listening.Hand;
        }

        // ---------------------------------------------------------------- loadout

        [Test]
        public void EighthSlotOffersWhatFunkyCanThrow()
        {
            host.AddComponent<LoadoutScreen>().Show(false);
            Control("Slot 7").OnSelect(null);
            CollectionAssert.IsSubsetOf(new[] { "Off-hand", "Things to throw", "Kunai", "Funky's own", "3 throws. Every 2 moves that land bring one back." }, Words());
            Assert.AreEqual(1, Drawn("hand_kunai"));
        }

        [Test]
        public void OwnedOffHandsCanBeEquippedAndLockedOnesCannot()
        {
            var list = new LoadoutList(data);
            list.Fill(LoadoutList.OffHandSlot);
            Assert.AreEqual(data.OwnedOffHands.Count + data.LockedOffHands.Count, list.Count);
            Assert.IsNull(list[0].Locked, "his own come first");
            Assert.AreEqual(OffHands.Kunai, list[0].Move.Id);
            for (int i = 0; i < list.Count; i++) if (list[i].Locked != null) Assert.IsFalse(list.TryEquip(i));
            Assert.AreEqual(OffHands.Kunai, data.EquippedOffHand);
            Assert.IsTrue(list.TryEquip(Enumerable.Range(0, list.Count).First(i => list[i].Move?.Id == OffHands.Cowbell)));
            Assert.AreEqual(OffHands.Cowbell, list.EquippedId(LoadoutList.OffHandSlot));
        }

        [Test]
        public void SavedCombosRememberTheOffHand()
        {
            data.EquipOffHand(OffHands.Dubplate);
            data.SaveTo(0);
            host.AddComponent<SavedCombosScreen>().Show(false);
            Control("Saved 0").OnSelect(null);
            CollectionAssert.IsSubsetOf(new[] { "Off-hand", "Dubplate" }, Words());
            Assert.AreEqual(1, Drawn("hand_dubplate_16"));
        }

        [TestCase(null)]
        [TestCase("")]
        public void OldSavedCombosShowNoOffHandAndLeaveItAlone(string nothing)
        {
            data.SaveTo(0);
            data.Saved(0).offHand = nothing;
            data.EquipOffHand(OffHands.Cowbell);
            host.AddComponent<SavedCombosScreen>().Show(false);
            Control("Saved 0").OnSelect(null);
            Assert.IsFalse(SavedCombosScreen.HasUnknown(data.Saved(0)));
            CollectionAssert.DoesNotContain(Words(), "None");
            CollectionAssert.DoesNotContain(Words(), "No longer known");
            foreach (OffHand h in OffHands.All) Assert.AreEqual(0, Drawn(h.Icon + "_16"));
            Assert.IsTrue(data.LoadFrom(0));
            Assert.AreEqual(OffHands.Cowbell, data.EquippedOffHand);
        }

        // ---------------------------------------------------------------- HUD

        [Test]
        public void HudShowsOneMarkPerChargeAndFillsTheNext()
        {
            OffHandMeter hand = OpenHud();
            Assert.IsTrue(hand.Visible);
            Assert.AreEqual(3, hand.Max, "full until the fight reports");
            Assert.AreEqual(3, Drawn("hand_on"));
            Assert.AreEqual(1, Drawn("hand_kunai_16"));
            GameEvents.OffHandChanged?.Invoke(1, 3, .5f);
            Assert.AreEqual(1, Drawn("hand_on"));
            Assert.AreEqual(2, Drawn("hand_off"));
            Assert.AreEqual(1, Drawn("hand_fill"));
            GameEvents.OffHandChanged?.Invoke(1, 3, 0f);
            Assert.AreEqual(0, Drawn("hand_fill"));
        }

        [Test]
        public void ReturningChargePopsButTheFirstReportDoesNot()
        {
            OffHandMeter hand = OpenHud();
            GameEvents.OffHandChanged?.Invoke(2, 3, 0f);
            Assert.IsFalse(hand.Popping);
            GameEvents.OffHandChanged?.Invoke(3, 3, 0f);
            Assert.IsTrue(hand.Popping);
            hand.Tick(1f);
            Assert.IsFalse(hand.Popping);
            GameEvents.OffHandChanged?.Invoke(2, 3, 0f);
            Assert.IsFalse(hand.Popping, "throwing is not winning one back");
        }

        [Test]
        public void EmptyHandShakesBriefly()
        {
            OffHandMeter hand = OpenHud();
            GameEvents.OffHandDenied?.Invoke(host);
            Assert.IsTrue(hand.Shaking);
            hand.Tick(1f);
            Assert.IsFalse(hand.Shaking);
        }

        [Test]
        public void HudFollowsAnotherOffHandAndEarlyReports()
        {
            listening = host.AddComponent<BattleHud>();
            Call(listening, "OnEnable");
            data.EquipOffHand(OffHands.MirrorBall);
            GameEvents.OffHandChanged?.Invoke(0, 1, .4f); // before the HUD was ever shown
            GameEvents.OffHandDenied?.Invoke(host);
            listening.Open();
            Assert.AreEqual(1, Drawn("hand_mirror_ball_16"));
            Assert.AreEqual(1, listening.Hand.Max);
            Assert.AreEqual(0, listening.Hand.Left);
        }

        // ---------------------------------------------------------------- growing bosses

        private static readonly string[] Board = { BossIds.MetalGoat, BossIds.BassPeacock, BossIds.McBamboo, BossIds.PunkRat };

        private BossSelectScreen OpenBoard(System.Func<string, int> growth)
        {
            data.Playable = Board;
            data.Cleared = new[] { BossIds.McBamboo };
            data.GrowthOf = growth;
            var screen = host.AddComponent<BossSelectScreen>();
            screen.Open();
            return screen;
        }

        [Test]
        public void OnlyPlayableBossesBurnEachAtItsOwnLevel()
        {
            OpenBoard(id => id == BossIds.ElectroPopFlamingo ? 3 : System.Array.IndexOf(Board, id)); // the flamingo is not on the board
            CollectionAssert.AreEquivalent(new[] { 1, 2, 3 }, host.GetComponentsInChildren<UiFlames>().Select(f => f.Level));
            Assert.AreEqual(1, Words().Count(w => w == BossSelectScreen.Rumor));
        }

        [Test]
        public void NobodyBurnsAndNobodyTalksAtTheStart()
        {
            OpenBoard(id => System.Array.IndexOf(Board, id) < 0 ? 2 : 0);
            Assert.IsEmpty(host.GetComponentsInChildren<UiFlames>());
            CollectionAssert.DoesNotContain(Words(), BossSelectScreen.Rumor);
        }

        [Test]
        public void FireStaysBehindThePortraitAndTheWords()
        {
            OpenBoard(id => 3);
            foreach (UiFlames fire in host.GetComponentsInChildren<UiFlames>())
            {
                Transform cell = fire.transform.parent;
                Assert.AreEqual(1, fire.transform.GetSiblingIndex(), "right on top of the frame");
                foreach (PixelText t in cell.GetComponentsInChildren<PixelText>()) Assert.Greater(t.transform.GetSiblingIndex(), fire.transform.GetSiblingIndex());
            }
        }

        [Test]
        public void JukeboxSleeveBurnsWithItsBoss()
        {
            data.Playable = data.Cleared = new[] { BossIds.MetalGoat, BossIds.McBamboo };
            data.GrowthOf = id => id == BossIds.McBamboo ? 3 : 0;
            var screen = host.AddComponent<RematchScreen>();
            screen.Open();
            Assert.IsTrue(host.GetComponentsInChildren<UiFlames>().All(f => f.Level == 0));
            screen.Browse(1);
            CollectionAssert.AreEquivalent(new[] { 3, 3, 1, 1 }, host.GetComponentsInChildren<UiFlames>().Select(f => f.Level));
        }
    }
}
