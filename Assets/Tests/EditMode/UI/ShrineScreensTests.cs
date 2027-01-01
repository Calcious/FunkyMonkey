using System.Linq;
using System.Reflection;
using FunkyMonkey.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FunkyMonkey.Tests
{
    public class MoveBrandTests
    {
        [Test]
        public void FunkysOwnMovesAreMagentaWithHisFace()
        {
            foreach (string id in MoveIds.Starting.Concat(new[] { MoveTechIds.Dodge, null, "unknown.move" }))
            {
                MoveBrand brand = MoveBrand.Of(id);
                Assert.AreSame(MoveBrand.Funky, brand, id);
                Assert.IsNull(brand.BossId);
                Assert.AreEqual((Color32)Palette.Magenta, (Color32)UiTheme.Rgb(brand.Color));
            }
        }

        [Test]
        public void RemixesCarryTheirBoss()
        {
            BossCard goat = BossCatalog.Find(BossIds.MetalGoat);
            foreach (string id in MoveIds.MetalGoat.Concat(new[] { MoveTechIds.IronGuard }))
            {
                MoveBrand brand = MoveBrand.Of(id);
                Assert.AreEqual(BossIds.MetalGoat, brand.BossId, id);
                Assert.AreEqual(goat.Color, brand.Color);
                Assert.AreEqual(goat.Icon + "_15", brand.Emblem);
            }
        }

        [Test]
        public void EveryOwnerHasItsOwnEmblemAndColorAndReadableText()
        {
            MoveBrand[] all = BossIds.Standard.Select(MoveBrand.OfBoss).Concat(new[] { MoveBrand.Funky }).ToArray();
            Assert.AreEqual(9, all.Select(b => b.Emblem).Distinct().Count());
            Assert.AreEqual(9, all.Select(b => b.Color).Distinct().Count());
            foreach (MoveBrand b in all)
            {
                Assert.IsTrue(UiTheme.Has(b.Emblem), b.Emblem);
                Assert.GreaterOrEqual(MoveBrand.Contrast(b.TextColor, 0x0B1418), 4.4, b.Name + " on a dark panel");
                Assert.GreaterOrEqual(MoveBrand.Contrast(b.DarkText ? 0x0B1418 : 0xF3E3C3, b.Color), 3.0, b.Name + " on a lit tab");
            }
        }

        [TestCase("Horn Rush Remix", "Horn Rush")]
        [TestCase("Iron Guard", "Iron Guard")]
        public void HeadlineDropsOnlyTheRemixTail(string name, string expected) => Assert.AreEqual(expected, MoveBrand.Headline(name));
    }

    public class ShrineScreensTests
    {
        private GameObject host;
        private UiPreviewData data;

        [SetUp]
        public void SetUp()
        {
            data = new UiPreviewData(true);
            UiServices.Progress = data; UiServices.Loadout = data; UiServices.Navigation = data; UiServices.Settings = data; UiServices.Wardrobe = data; UiServices.Relics = data;
            host = new GameObject("Shrine UI test");
        }

        [TearDown]
        public void TearDown()
        {
            foreach (BattleHud hud in host.GetComponents<BattleHud>()) Call(hud, "OnDisable");
            Object.DestroyImmediate(host);
            foreach (EventSystem system in Object.FindObjectsByType<EventSystem>(FindObjectsSortMode.None)) Object.DestroyImmediate(system.gameObject);
            UiServices.Progress = null; UiServices.Loadout = null; UiServices.Navigation = null; UiServices.Settings = null; UiServices.Wardrobe = null; UiServices.Relics = null;
        }

        // Edit mode does not run Unity's own messages.
        private static void Call(MonoBehaviour target, string message) =>
            target.GetType().GetMethod(message, BindingFlags.Instance | BindingFlags.NonPublic).Invoke(target, null);

        private string[] Words() => host.GetComponentsInChildren<PixelText>().Select(t => t.Text).ToArray();
        private bool Draws(string sprite) => host.GetComponentsInChildren<Image>().Any(i => i.enabled && i.sprite != null && i.sprite.name == sprite);

        private RematchScreen OpenRematch(string[] cleared, string[] playable)
        {
            data.Cleared = cleared;
            data.Playable = playable;
            var screen = host.AddComponent<RematchScreen>();
            screen.Open();
            return screen;
        }

        private JukeboxScreen OpenJukebox(params string[] cleared)
        {
            data.Cleared = data.Playable = cleared;
            var screen = host.AddComponent<JukeboxScreen>();
            screen.Open();
            return screen;
        }

        private static object Inner(UiScreen screen, string property) => typeof(UiScreen).GetProperty(property, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(screen);
        private static RectTransform RootOf(UiScreen screen) => (RectTransform)Inner(screen, "Root");
        private static bool OnTop(UiScreen screen) => (bool)Inner(screen, "IsTop");
        private UiControl Control(string name) => host.GetComponentsInChildren<UiControl>().Single(c => c.name == name);

        [Test]
        public void CabinetListsOnlyBeatenAndPlayableBosses()
        {
            RematchScreen screen = OpenRematch(new[] { BossIds.MetalGoat, BossIds.McBamboo, BossIds.PunkRat }, new[] { BossIds.MetalGoat, BossIds.McBamboo, BossIds.SynthHawk });
            CollectionAssert.AreEqual(new[] { BossIds.MetalGoat, BossIds.McBamboo }, screen.Records.Select(r => r.Id));
            foreach (BossCard card in BossCatalog.Bosses.Where(b => screen.Records.All(r => r.Id != b.Id)))
            {
                Assert.IsFalse(Words().Any(w => w.Contains(card.Name) || w.Contains(card.ShortName)), card.Name);
                Assert.IsFalse(Draws(card.Icon + "_32"), card.Name);
            }
        }

        [Test]
        public void CabinetBrowsesAroundAndPlaysTheShownBossOnce()
        {
            data.GrowthOf = id => 2;
            RematchScreen screen = OpenRematch(new[] { BossIds.MetalGoat, BossIds.McBamboo }, new[] { BossIds.MetalGoat, BossIds.McBamboo });
            Assert.AreEqual(BossIds.MetalGoat, screen.Shown.Id);
            screen.Browse(1);
            Assert.AreEqual(BossIds.McBamboo, screen.Shown.Id);
            screen.Browse(1);
            Assert.AreEqual(BossIds.MetalGoat, screen.Shown.Id);
            screen.Browse(-1);
            screen.Play();
            screen.GetComponent<BossShowcase>()?.Finish();   // the boss is introduced first
            Assert.AreEqual("Rematch " + BossIds.McBamboo + " 2", data.LastRequest);
            screen.Browse(1);
            Assert.AreEqual(BossIds.McBamboo, screen.Shown.Id, "nothing moves once the fight is on its way");
        }

        [Test]
        public void PracticeStartsAtWhatTheBossIsNowAndCanBeChosen()
        {
            data.GrowthOf = id => id == BossIds.McBamboo ? 3 : 1;
            data.RematchIntros = false;
            RematchScreen screen = OpenRematch(new[] { BossIds.MetalGoat, BossIds.McBamboo }, new[] { BossIds.MetalGoat, BossIds.McBamboo });
            Assert.AreEqual(1, screen.Heat);
            screen.Browse(1);
            Assert.AreEqual(3, screen.Heat);
            foreach (string name in RematchHeat.Names) Assert.IsNotNull(Control("Heat " + name));
            Call(Control("Heat Unrehearsed"), "Confirm");
            Assert.AreEqual(0, screen.Heat);
            screen.Play();
            Assert.AreEqual("Rematch " + BossIds.McBamboo + " 0", data.LastRequest);
        }

        [Test]
        public void MainstreamMantisPracticesToo()
        {
            data.GrowthOf = id => 3;
            data.RematchIntros = false;
            RematchScreen screen = OpenRematch(new[] { BossIds.MainstreamMantis }, new[] { BossIds.MainstreamMantis });
            Assert.AreEqual(3, screen.Heat);
            foreach (string name in RematchHeat.Names) Assert.IsTrue(Control("Heat " + name).gameObject.activeInHierarchy);
            Call(Control("Heat Rehearsed"), "Confirm");
            screen.Play();
            Assert.AreEqual("Rematch " + BossIds.MainstreamMantis + " 1", data.LastRequest);
        }

        [Test]
        public void WithoutIntrosTheFightLoadsAtOnce()
        {
            RematchScreen screen = OpenRematch(new[] { BossIds.MetalGoat }, new[] { BossIds.MetalGoat });
            Assert.IsTrue(data.RematchIntros, "they play unless somebody skips them");
            Call(Control("Button Boss intros"), "Confirm");
            Assert.IsFalse(data.RematchIntros);
            Assert.IsTrue(Words().Contains("Boss intros: Skip"));
            screen.Play();
            StringAssert.StartsWith("Rematch " + BossIds.MetalGoat, data.LastRequest);
            Assert.IsNull(host.GetComponent<BossShowcase>());
        }

        [Test]
        public void TheIntroStandsAboveTheCabinetAndHidesAllOfIt()
        {
            RematchScreen screen = OpenRematch(new[] { BossIds.MetalGoat }, new[] { BossIds.MetalGoat });
            screen.Play();
            var show = host.GetComponent<BossShowcase>();
            Assert.IsTrue(show != null && show.IsOpen, "the boss is introduced");
            Assert.IsNull(data.LastRequest, "the fight waits for the introduction");
            int Order(UiScreen s) => RootOf(s).GetComponent<Canvas>().sortingOrder;
            Assert.Greater(Order(show), Order(screen));
            Assert.IsTrue(OnTop(show) && !OnTop(screen), "the introduction has the input");
            RectTransform cover = RootOf(show).GetComponentsInChildren<Image>().Select(i => i.rectTransform).First(r => r.anchorMin == Vector2.zero && r.anchorMax == Vector2.one);
            Assert.AreEqual(1f, cover.GetComponent<Image>().color.a, "nothing shines through");
            show.Finish();
            StringAssert.StartsWith("Rematch " + BossIds.MetalGoat, data.LastRequest);
        }

        [Test]
        public void VentureAlwaysIntroducesTheBoss()
        {
            data.RematchIntros = false;
            data.Playable = new[] { BossIds.MetalGoat };
            var select = host.AddComponent<BossSelectScreen>();
            select.Open();
            Call(host.GetComponentsInChildren<UiControl>().First(c => c.GetComponentsInChildren<PixelText>().Any(t => t.Text == "Metal Goat")), "Confirm");
            var show = host.GetComponentInChildren<BossShowcase>();
            Assert.IsTrue(show != null && show.IsOpen);
            Assert.Greater(RootOf(show).GetComponent<Canvas>().sortingOrder, RootOf(select).GetComponent<Canvas>().sortingOrder);
            show.Finish();
            Assert.AreEqual("Boss " + BossIds.MetalGoat, data.LastRequest);
        }

        [Test]
        public void CabinetWithOneBossHasNoArrows()
        {
            RematchScreen screen = OpenRematch(new[] { BossIds.MetalGoat }, new[] { BossIds.MetalGoat });
            screen.Browse(1);
            Assert.AreEqual(BossIds.MetalGoat, screen.Shown.Id);
            Assert.IsFalse(Draws("arrow_left") || Draws("arrow_right"));
        }

        [Test]
        public void EveryOutfitHangsInTheClosetAsItself()
        {
            foreach (System.Reflection.FieldInfo f in typeof(OutfitIds).GetFields().Where(f => f.IsLiteral)) Assert.IsTrue(UiTheme.Has("robe_" + f.GetRawConstantValue()), f.Name);
        }

        [Test]
        public void NoNameIsBrokenInTheMiddleOfAWord()
        {
            foreach (BossCard card in BossIds.Standard.Append(BossIds.MainstreamMantis).Select(BossCatalog.Find))
                foreach (string word in card.Name.Split(' '))
                    Assert.LessOrEqual(UiTheme.Display.Measure(word.ToUpperInvariant()), UiLayout.Jukebox.Name.W, word);
        }

        [Test]
        public void JukeboxPlaysTheSongsOfBeatenBosses()
        {
            var asked = new System.Collections.Generic.List<string>();
            UiSignals.MusicRequested = id => asked.Add(id ?? "shrine");
            JukeboxScreen screen = OpenJukebox(BossIds.MetalGoat, BossIds.McBamboo);
            Assert.IsEmpty(asked, "opening it changes no song");
            CollectionAssert.AreEqual(TrackCatalog.Of(BossIds.MetalGoat).Select(t => t.Name).Append(JukeboxScreen.ShrineLine), screen.TrackRows.Select(r => r.Text));
            screen.PlayTrack("music.metal.lounge");
            Assert.IsTrue(screen.TrackRows[0].Playing);
            screen.PlayTrack("music.metal.inferno");
            Assert.IsTrue(screen.TrackRows[4].Playing && !screen.TrackRows[0].Playing);
            screen.Browse(1);
            Assert.AreEqual(2, asked.Count, "browsing does not change the song");
            Assert.AreEqual("music.metal.inferno", screen.PlayingTrack);
            Assert.AreEqual(6 + 1, screen.TrackRows.Count);
            screen.StopTrack();
            Assert.IsNull(screen.PlayingTrack);
            Assert.AreEqual("shrine", asked.Last());
            Assert.IsNull(data.LastRequest, "listening starts no fight");
            UiSignals.MusicRequested = null;
        }

        [Test]
        public void TheOwlsBridgeAndTheFlamingosSixSongsAreOnTheirRecords()
        {
            CollectionAssert.Contains(TrackCatalog.Of(BossIds.EmoOwl).Select(t => t.Id), "music.owl.bridge");
            CollectionAssert.AreEquivalent(new[] { "lounge", "duel", "floor", "prism", "sky", "encore" }.Select(s => "music.pop." + s), TrackCatalog.Of(BossIds.ElectroPopFlamingo).Select(t => t.Id));
            JukeboxScreen screen = OpenJukebox(BossIds.EmoOwl);
            Assert.AreEqual(8, screen.TrackRows.Count, "seven songs and the way back");
            Assert.IsTrue(screen.TrackRows.Any(r => r.TrackId == "music.owl.bridge"));
            foreach (string boss in BossIds.Standard)
            {
                int rows = TrackCatalog.Of(boss).Length + 1;
                Assert.LessOrEqual(UiLayout.Jukebox.TrackRow(rows - 1, rows).Bottom, UiLayout.Jukebox.Tracks.Bottom, boss);
            }
        }

        [Test]
        public void FunkysOwnRecordIsAlwaysThereWithTheMainMenuSong()
        {
            JukeboxScreen screen = OpenJukebox();
            Assert.AreEqual(BossCatalog.ShrineId, screen.Shown.Id);
            CollectionAssert.Contains(screen.TrackRows.Select(r => r.TrackId), "music.title");
            screen.PlayTrack("music.title");
            Assert.IsTrue(screen.TrackRows[0].Playing);
            screen.Close();
            Assert.IsFalse(screen.IsOpen);
            Object.DestroyImmediate(screen);
            screen = OpenJukebox(BossIds.MetalGoat);
            CollectionAssert.AreEqual(new[] { BossIds.MetalGoat, BossCatalog.ShrineId }, screen.Records.Select(r => r.Id), "bosses first, Funky last");
        }

        [Test]
        public void EmptyCabinetExplainsItselfAndStartsNothing()
        {
            RematchScreen screen = OpenRematch(new string[0], new[] { BossIds.MetalGoat });
            Assert.IsNull(screen.Shown);
            Assert.IsTrue(Words().Any(w => w.Contains("Venture")));
            CollectionAssert.AreEqual(new[] { "Back" }, host.GetComponentsInChildren<UiButton>().Select(b => b.Text));
            screen.Play();
            Assert.IsNull(data.LastRequest);
            screen.Close();
            Assert.IsFalse(screen.IsOpen);
        }

        [Test]
        public void ClosetWearsTheChosenOutfit()
        {
            var screen = host.AddComponent<ClosetScreen>();
            screen.Open();
            Assert.AreEqual(OutfitIds.Classic, screen.Shown.Id, "opens on what he wears");
            Assert.IsTrue(Words().Contains("Worn"));
            screen.Browse(1);
            Assert.AreEqual(OutfitIds.Classic, data.Worn, "looking is not wearing");
            Assert.IsFalse(Words().Contains("Worn"));
            screen.Wear();
            Assert.AreEqual(OutfitIds.SaturdayNight, data.Worn);
            Assert.IsTrue(Words().Contains("Worn"));
            Assert.AreEqual("icon_funky_saturday_32", UiTheme.Badge().name);
        }

        [Test]
        public void LockedClothesCanBeSeenButNotWorn()
        {
            var screen = host.AddComponent<ClosetScreen>();
            screen.Open();
            screen.Browse(2);
            Assert.AreEqual(OutfitIds.TourShirt, screen.Shown.Id);
            screen.Wear();
            Assert.AreEqual(OutfitIds.Classic, data.Worn);
            Assert.IsTrue(Words().Any(w => w.Contains("Beat Metal Goat")));
        }

        [Test]
        public void ChosenSlotStaysPutWhileThePointerPassesOverOthers()
        {
            var screen = host.AddComponent<LoadoutScreen>();
            screen.Show(false);
            UiControl[] slots = Enumerable.Range(0, 6).Select(i => host.GetComponentsInChildren<UiControl>().Single(c => c.name == "Slot " + i)).ToArray();
            UiControl row = host.GetComponentsInChildren<UiControl>().First(c => c.name == "Move 0");
            slots[2].OnSelect(null);
            Assert.AreEqual(2, screen.CurrentSlot);
            row.OnSelect(null);
            Assert.IsTrue(screen.Choosing);
            foreach (UiControl s in slots) Assert.IsTrue(s.IgnoresHover);
            slots[4].OnSelect(null);   // a click still moves on
            Assert.AreEqual(4, screen.CurrentSlot);
            Assert.IsFalse(screen.Choosing);
            Assert.IsFalse(slots[1].IgnoresHover);
        }

        [Test]
        public void ClosetCopesWithMoreOutfitsThanTheRailHolds()
        {
            data.Outfits = Enumerable.Range(0, 7).Select(i => new OutfitView("test_" + i, "Outfit " + i, "")).ToArray();
            var screen = host.AddComponent<ClosetScreen>();
            screen.Open();
            for (int i = 0; i < 7; i++)
            {
                Assert.AreEqual("test_" + i, screen.Shown.Id);
                screen.Browse(1);
            }
            Assert.AreEqual("test_0", screen.Shown.Id);
        }

        [Test]
        public void EndScreensShowFlasksRegainedAndPerfectDodges([Values(true, false)] bool won)
        {
            var run = new DuelRun { stats = new DuelStats { seconds = 100f, hitsTaken = 4, flasksUsed = 3, flasksRegained = 1, perfectDodges = 17, act = 5 }, grade = won ? DuelGrade.A : DuelGrade.None };
            var result = new DuelResult { Run = run };
            if (won) host.AddComponent<VictoryScreen>().Show(BossIds.MetalGoat, true, result, null); else host.AddComponent<DefeatScreen>().Show(result, null, null);
            string[] words = Words();
            Assert.AreEqual("1", words[System.Array.IndexOf(words, "Flasks regained") + 1]);
            Assert.AreEqual("17", words[System.Array.IndexOf(words, "Perfect dodges") + 1]);
        }

        [Test]
        public void HudShowsWhoseMovesAreEquippedAndFollowsChanges()
        {
            var hud = host.AddComponent<BattleHud>();
            Call(hud, "OnEnable");
            hud.Open();
            foreach (ComboSlot slot in System.Enum.GetValues(typeof(ComboSlot))) Assert.AreSame(MoveBrand.Funky, hud.BrandOf(slot));

            var list = new LoadoutList(data);
            list.Fill((int)ComboSlot.Groove);
            Assert.IsTrue(list.TryEquip(Enumerable.Range(0, list.Count).First(i => list[i].Move?.Id == MoveIds.IronCleaveRemix)));
            Assert.AreEqual(BossIds.MetalGoat, hud.BrandOf(ComboSlot.Groove).BossId);
            Assert.AreSame(MoveBrand.Funky, hud.BrandOf(ComboSlot.Opener));

            list.Fill(LoadoutList.TechSlot);
            Assert.IsTrue(list.TryEquip(Enumerable.Range(0, list.Count).First(i => list[i].Move?.Id == MoveTechIds.IronGuard)));
            Assert.AreEqual(BossIds.MetalGoat, hud.TechBrand.BossId);
            Assert.IsTrue(Draws("icon_metal_15"));
        }

        [Test]
        public void HudFillsTheEmptyFlaskOnlyWhileItCanBeEarned()
        {
            var hud = host.AddComponent<BattleHud>();
            Call(hud, "OnEnable");
            hud.Open();
            GameEvents.FlasksChanged?.Invoke(0, 3);
            GameEvents.FlaskCharge?.Invoke(.5f, true);
            Assert.IsTrue(Draws("flask_gold"));
            Assert.IsTrue(Draws("flask_earn"));
            GameEvents.FlasksChanged?.Invoke(1, 3);
            GameEvents.FlaskCharge?.Invoke(0f, false);
            Assert.IsFalse(Draws("flask_gold") || Draws("flask_earn"));
            Assert.IsTrue(Draws("flask_burst"), "the earned flask is highlighted");
            GameEvents.FlasksChanged?.Invoke(0, 3);
            Assert.IsFalse(Draws("flask_burst") || Draws("flask_earn"));
        }

        [TestCase(0f, 0)]
        [TestCase(.01f, 3)]
        [TestCase(1f, 10)]
        [TestCase(5f, 10)]
        public void FlaskGoldRises(float fraction, int rows) => Assert.AreEqual(rows, UiLayout.Hud.FlaskRows(fraction));

        [Test]
        public void LearnedMovesFollowFunkysOwnAndComeBeforeLockedOnes()
        {
            var list = new LoadoutList(data);
            list.Fill(0);
            int[] order = Enumerable.Range(0, list.Count).Select(i => list[i].Move != null ? MoveBrand.Of(list[i].Move.Id).Order : 100).ToArray();
            CollectionAssert.IsOrdered(order);
            Assert.AreEqual(0, order[0]);
        }
    }
}
