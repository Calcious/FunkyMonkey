using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using FunkyMonkey.UI;
using Object = UnityEngine.Object;

namespace FunkyMonkey.Tests
{
    /// <summary>The Shrine before the final fight: closed, the one scene, skipped at any moment, and what stays.</summary>
    public class ShrineGatheringTests
    {
        private string save;
        private Func<bool> usual;
        private PlayerController player;
        private ShrineGathering gathering;
        private ShrineUi ui;
        private ScriptedPlayerInput input;

        [SetUp]
        public void SetUp()
        {
            usual = ShrineGathering.CanEnter;
            ShrineGathering.CanEnter = () => true;
            save = Path.Combine(Application.temporaryCachePath, "gathering.json");
            if (File.Exists(save)) File.Delete(save);
            GameProgress.UseStore(new ProgressStore(save, save + ".none"));
            GameProgress.NewGame();
        }

        [TearDown]
        public void TearDown()
        {
            Time.timeScale = 1f;
            ShrineGathering.CanEnter = usual;
            GameProgress.UseStore(null);
            if (File.Exists(save)) File.Delete(save);
        }

        private static void Beat(int count) { foreach (string boss in BossIds.Standard.Take(count)) GameProgress.RecordVictory(boss); }

        private IEnumerator Visit()
        {
            SceneManager.LoadScene("Hub");
            yield return null;
            yield return null;
            player = Object.FindFirstObjectByType<PlayerController>();
            gathering = Object.FindFirstObjectByType<ShrineGathering>();
            ui = Object.FindFirstObjectByType<ShrineUi>();
            player.Input = input = new ScriptedPlayerInput();
            Camera.main.aspect = 16f / 9f;
        }

        private static IEnumerator Until(Func<bool> done, float limit, string what)
        {
            float end = Time.realtimeSinceStartup + limit;
            while (!done()) { if (Time.realtimeSinceStartup > end) Assert.Fail("Timed out: " + what); yield return null; }
        }

        private IEnumerator Walk(float x)
        {
            float side = Mathf.Sign(x - player.transform.position.x), end = Time.realtimeSinceStartup + 20f;
            input.Move = new Vector2(side, 0f);
            while ((x - player.transform.position.x) * side > 0f)
            {
                if (Time.realtimeSinceStartup > end) Assert.Fail($"Stuck at {player.transform.position} on the way to {x}");
                yield return null;
            }
            input.Move = Vector2.zero;
            yield return new WaitForSeconds(0.2f);
        }

        private static List<ShrineSpot> Spots(ShrineSpotKind kind) => Object.FindObjectsByType<ShrineSpot>(FindObjectsSortMode.None).Where(s => s.kind == kind).OrderBy(s => s.transform.position.x).ToList();

        /// <summary>What a player would find, in words that can be compared.</summary>
        private string State()
        {
            var parts = new List<string>();
            foreach (SpriteRenderer r in gathering.GetComponentsInChildren<SpriteRenderer>(true).OrderBy(r => r.name))
                parts.Add($"{r.name} {r.enabled} {r.transform.position} {r.flipX} {r.color} {(r.TryGetComponent(out SpriteAnimator a) ? a.Current : "")}");
            foreach (ShrineSpot s in Object.FindObjectsByType<ShrineSpot>(FindObjectsSortMode.None).OrderBy(s => s.transform.position.x)) parts.Add($"{s.kind} {s.prompt} {s.transform.position}");
            parts.Add($"{gathering.LightColor} {gathering.homeWall.activeSelf} {gathering.view.outerBounds} {ShrineGathering.Busy} {ui.Pause.CanPause} {GameProgress.GatheringSeen}");
            return string.Join("\n", parts);
        }

        private void Settled(string when)
        {
            Assert.IsTrue(gathering.Settled, when);
            Assert.IsFalse(gathering.Playing, when);
            Assert.AreEqual(8, Spots(ShrineSpotKind.Rival).Count, when);
            Assert.AreEqual(1, Spots(ShrineSpotKind.Mantis).Count, when);
            Assert.AreEqual(1, Object.FindObjectsByType<DialogueBox>(FindObjectsSortMode.None).Length);
            Assert.IsFalse(Object.FindFirstObjectByType<DialogueBox>().IsOpen, when + ": nobody is talking");
            SkipHint hint = Object.FindFirstObjectByType<SkipHint>();
            Assert.IsTrue(hint == null || !hint.IsOpen, when);
        }

        [UnityTest, Timeout(60000)]
        public IEnumerator BeforeTheEighthVictoryThereIsNoDoorAndNothingIsLoaded()
        {
            Beat(7);
            yield return Visit();
            Assert.IsFalse(gathering.Playing || gathering.Settled);
            Assert.IsEmpty(Spots(ShrineSpotKind.Mantis));
            Assert.IsEmpty(Spots(ShrineSpotKind.Rival));
            Assert.IsNull(GameObject.Find("MantisDoor"));
            float edge = gathering.view.outerBounds.xMax;
            Assert.That(edge - JourneyTests.SpotX(ShrineSpotKind.Venture), Is.InRange(2f, 6f), "the view ends behind the gate");
            Assert.Less(edge, gathering.doorX - 8f, "and before the terrace");
            player.transform.position = new Vector3(edge - 2f, 0.05f);
            input.Move = Vector2.right;
            yield return new WaitForSeconds(1.5f);
            Assert.Less(player.transform.position.x, edge + 0.1f, "the wall holds");
            yield return JourneyTests.Capture("gather_0_closed");
        }

        [UnityTest, Timeout(60000)]
        public IEnumerator WithoutHisSceneTheShrineStaysAsItWasAndTheMomentIsKept()
        {
            Beat(8);
            ShrineGathering.CanEnter = () => false;
            yield return Visit();
            Assert.IsFalse(gathering.Playing || gathering.Settled);
            Assert.IsFalse(GameProgress.GatheringSeen, "the scene is not used up");
            Assert.IsEmpty(Spots(ShrineSpotKind.Mantis));
        }

        [UnityTest, Timeout(120000)]
        public IEnumerator TheSceneIsPlayedOnceAndWaitsForAClick()
        {
            Beat(8);
            yield return Visit();
            Assert.IsTrue(gathering.Playing);
            Assert.IsFalse(ui.Pause.CanPause);
            float start = Time.time;
            for (int k = 0; k < 9 && gathering.Arrived < 8; k++)
            {
                yield return JourneyTests.Capture("gather_1_scene_" + k);
                float next = Time.time + 1.7f;
                while (Time.time < next) yield return null;
                Assert.IsEmpty(Spots(ShrineSpotKind.Mantis), "no door to use while the scene plays");
            }
            var box = Object.FindFirstObjectByType<DialogueBox>();
            yield return Until(() => box.IsOpen, 20f, "the first words");
            Debug.Log($"Gathering: first words after {Time.time - start:F1} s");
            Assert.Less(Time.time - start, 24f);
            yield return Until(() => !box.IsTyping, 10f, "typed");
            yield return JourneyTests.Capture("gather_2_words");
            yield return new WaitForSeconds(3f);
            Assert.IsTrue(gathering.Playing && box.IsOpen, "words never go on by themselves");
            for (int k = 0; k < ShrineGathering.Words.Length; k++)
            {
                Assert.IsTrue(gathering.Playing, "line " + k);
                UiSignals.DialogueAdvanced?.Invoke();
                yield return null;
                yield return null;
            }
            yield return new WaitForSeconds(0.2f);
            Settled("played out");
            string played = State();
            yield return JourneyTests.Capture("gather_3_after");
            Assert.IsTrue(new ProgressStore(save, save + ".none").Load().gatheringSeen, "written down");
            float from = player.transform.position.x;
            input.Move = Vector2.left;
            yield return new WaitForSeconds(0.5f);
            Assert.Less(player.transform.position.x, from - 1f, "he can walk again");
            input.Move = Vector2.zero;

            yield return Visit();
            Assert.IsFalse(gathering.Playing, "only once");
            Settled("second visit");
            Assert.AreEqual(played, State(), "the same Shrine as after the scene");
            Assert.Less(player.transform.position.x, 30f, "he starts where he always does");
            yield return JourneyTests.Capture("gather_4_second_visit");
        }

        [UnityTest, Timeout(180000)]
        public IEnumerator SkippedAtAnyMomentItLeavesTheSameShrine()
        {
            string first = null;
            foreach (float moment in new[] { 0f, 0.7f, 2.8f, 5f, 8.3f, 11f, 14f, 17f })
            {
                GameProgress.NewGame();
                Beat(8);
                yield return Visit();
                Assert.IsTrue(gathering.Playing);
                yield return new WaitForSeconds(moment);
                gathering.Finish();
                yield return new WaitForSeconds(0.3f);
                Settled("skipped after " + moment);
                string state = State() + player.State + Mathf.Round(player.transform.position.x * 10f);
                first ??= state;
                Assert.AreEqual(first, state, "skipped after " + moment);
                Assert.Less(Mathf.Abs(Camera.main.transform.position.x - gathering.doorX), 2f, "the camera is with him");
                Assert.AreEqual(0f, player.Led);
            }
        }

        [UnityTest, Timeout(120000)]
        public IEnumerator EveryRivalSaysHisLineAndTheWayThereWorks()
        {
            Beat(8);
            GameProgress.RememberGathering();
            yield return Visit();
            var box = Object.FindFirstObjectByType<DialogueBox>();
            var said = new List<string>();
            void Hear(string who, string text) { if (!string.IsNullOrEmpty(text)) said.Add(who + ": " + text); }
            GameEvents.DialogueLine += Hear;
            try
            {
                List<ShrineSpot> rivals = Spots(ShrineSpotKind.Rival);
                yield return Walk(rivals[0].transform.position.x);   // from his usual start, through the open wall
                for (int k = 0; k < rivals.Count; k++)
                {
                    if (k > 0) yield return Walk(rivals[k].transform.position.x - 0.3f);
                    Assert.AreEqual(rivals[k], ShrineSpot.Current, "rival " + k);
                    ShrineSpot.Current.Use();
                    yield return null;
                    yield return null;
                    Assert.IsTrue(ShrineGathering.Busy && box.IsOpen);
                    Assert.IsNull(ShrineSpot.Current, "no prompt under his words");
                    yield return Until(() => !box.IsTyping, 10f, "typed");
                    yield return JourneyTests.Capture("gather_5_rival_" + k);
                    yield return new WaitForSeconds(0.5f);
                    Assert.IsTrue(box.IsOpen);
                    UiSignals.DialogueAdvanced?.Invoke();
                    yield return new WaitForSeconds(0.2f);
                    Assert.IsFalse(box.IsOpen || ShrineGathering.Busy);
                    Assert.AreEqual(rivals[k], ShrineSpot.Current, "he can be asked again");
                }
            }
            finally { GameEvents.DialogueLine -= Hear; }
            Assert.AreEqual(8, said.Distinct().Count());
            foreach (string line in said) Assert.IsNotNull(BossCatalog.FindByName(line.Split(':')[0]), line);
        }

        [UnityTest, Timeout(60000)]
        public IEnumerator TheDoorLeadsToHim()
        {
            Beat(8);
            GameProgress.RememberGathering();
            yield return Visit();
            player.transform.position = new Vector3(gathering.doorX, 0.05f);
            yield return new WaitForSeconds(0.4f);
            Assert.AreEqual(ShrineSpotKind.Mantis, ShrineSpot.Current?.kind);
            Assert.AreEqual("Face the Mantis", ShrineSpot.Current.prompt);
            yield return JourneyTests.Capture("gather_6_door");
            string asked = null;
            INavigation real = UiServices.Navigation;
            UiServices.Navigation = new Listening(real, id => asked = id);
            try
            {
                ShrineSpot.Current.Use();
                yield return new WaitForSeconds(1f);
                yield return JourneyTests.Capture("gather_7_opening");
                yield return Until(() => asked != null, 12f, "the way to him");
            }
            finally { UiServices.Navigation = real; }
            Assert.AreEqual(BossIds.MainstreamMantis, asked);
            MainstreamMantisTests.Load();
            yield return null;
            yield return null;
            Assert.AreEqual("Main", SceneManager.GetActiveScene().name);
            Assert.IsNotNull(Object.FindFirstObjectByType<MainstreamMantisBoss>(FindObjectsInactive.Include));
        }

        [Test]
        public void WhatItCosts()
        {
            ShrineGuests staying = ShrineGuests.Load(ShrineGuests.StayingPath), arrivals = ShrineGuests.Load(ShrineGuests.ArrivalsPath);
            HashSet<Texture2D> stay = Textures(staying), once = Textures(arrivals);
            Debug.Log($"Gathering memory: staying {stay.Count} textures {Mb(stay):F1} MB, arrivals {once.Count} textures {Mb(once):F1} MB");
            Assert.AreEqual(8, staying.guests.Count);
            Assert.Less(Mb(stay), 40f);
            Assert.Less(Mb(once), 30f);
            Assert.IsEmpty(stay.Intersect(once), "nothing is loaded twice");
#if UNITY_EDITOR
            // Before the eighth victory nobody pays: the scene knows none of these pictures.
            var scene = new HashSet<string>(UnityEditor.AssetDatabase.GetDependencies("Assets/Scenes/Hub.unity", true));
            foreach (Texture2D texture in stay.Concat(once)) Assert.IsFalse(scene.Contains(UnityEditor.AssetDatabase.GetAssetPath(texture)), texture.name);
#endif
        }

        private static HashSet<Texture2D> Textures(ShrineGuests g)
        {
            IEnumerable<Sprite> all = g.guests.SelectMany(x => x.clip.frames).Concat(g.doorOpening ?? new Sprite[0]).Concat(g.doorOpen ?? new Sprite[0]).Concat(g.doorRising ?? new Sprite[0]).Append(g.duskSky).Append(g.duskFar);
            return new HashSet<Texture2D>(all.Where(s => s != null).Select(s => s.texture));
        }

        /// <summary>On the graphics card, uncompressed, as they are imported.</summary>
        private static float Mb(IEnumerable<Texture2D> textures) => textures.Sum(t => t.width * (float)t.height * (t.format == TextureFormat.RGB24 || t.format == TextureFormat.RGBA32 ? 4f : throw new Exception(t.name + " is " + t.format))) / 1048576f;

        /// <summary>He is in the arcade cabinet once beaten, with the same levels as everybody.</summary>
        [Test]
        public void ARematchWithHimHasLevelsToo()
        {
            Beat(8);
            Assert.IsFalse(GameProgress.IsCleared(BossIds.MainstreamMantis));
            GameProgress.RecordVictory(BossIds.MainstreamMantis);
            Assert.IsTrue(GameProgress.MantisUnlocked);
            Assert.AreEqual(8, GameProgress.Rivals(BossIds.MainstreamMantis));
            List<BossCard> beaten = RematchScreen.Beaten(UiServices.Progress);
            Assert.AreEqual(1, beaten.Count(c => c.Id == BossIds.MainstreamMantis));
            RematchHeat.Choose(BossIds.MainstreamMantis, 1);
            Assert.AreEqual(2, RematchHeat.Rivals(BossIds.MainstreamMantis, 8));
            RematchHeat.Forget();
        }

        /// <summary>Notes where the door wants to go, for his scene is not in every build.</summary>
        private sealed class Listening : INavigation
        {
            private readonly INavigation real;
            private readonly Action<string> asked;
            public Listening(INavigation real, Action<string> asked) { this.real = real; this.asked = asked; }
            public void StartBoss(string bossId) => asked(bossId);
            public void NewGame() => real.NewGame();
            public void Continue() => real.Continue();
            public void GoToShrine() => real.GoToShrine();
            public void GoToTitle() => real.GoToTitle();
            public void GoToTutorial() => real.GoToTutorial();
            public void RetryBoss(string bossId) => real.RetryBoss(bossId);
            public void StartRematch(string bossId, int step) => real.StartRematch(bossId, step);
            public void Quit() => real.Quit();
        }
    }
}
