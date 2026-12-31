using System;
using System.Collections;
using System.IO;
using System.Linq;
using FunkyMonkey.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace FunkyMonkey.Tests
{
    /// <summary>The whole last evening through the real scene changes: the eighth victory, the door, the fight, the concert, the title, and a rematch.</summary>
    public class FinaleTests
    {
        private string save;
        private Keyboard keyboard;
        private InputSettings.BackgroundBehavior background;
        private InputSettings.EditorInputBehaviorInPlayMode editorInput;

        [SetUp]
        public void SetUp()
        {
            save = Path.Combine(Application.temporaryCachePath, "finale.json");
            if (File.Exists(save)) File.Delete(save);
            GameProgress.UseStore(new ProgressStore(save, save + ".none"));
            GameProgress.NewGame();
            foreach (string id in BossIds.Standard) GameProgress.RecordVictory(id);
            background = InputSystem.settings.backgroundBehavior;
            editorInput = InputSystem.settings.editorInputBehaviorInPlayMode;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            keyboard = InputSystem.AddDevice<Keyboard>("FinaleKeyboard");
            keyboard.MakeCurrent();
        }

        [TearDown]
        public void TearDown()
        {
            Time.timeScale = 1f;
            Time.captureDeltaTime = 0f;
            InputSystem.RemoveDevice(keyboard);
            InputSystem.settings.backgroundBehavior = background;
            InputSystem.settings.editorInputBehaviorInPlayMode = editorInput;
            GameProgress.UseStore(null);
            if (File.Exists(save)) File.Delete(save);
        }

        private static string Place => SceneManager.GetActiveScene().name;
        private static PlayerController Funky => Object.FindFirstObjectByType<PlayerController>();
        private void Hold(params Key[] keys) => InputSystem.QueueStateEvent(keyboard, new KeyboardState(keys));

        private static IEnumerator Until(Func<bool> done, float realSeconds, string what)
        {
            for (float end = Time.realtimeSinceStartup + realSeconds; Time.realtimeSinceStartup < end;)
            {
                if (done()) yield break;
                yield return null;
            }
            yield return JourneyTests.Capture("FIN_stuck");
            Assert.Fail($"Timed out in {Place}: {what}");
        }

        private IEnumerator TapUntil(Key key, Func<bool> done, float realSeconds, string what)
        {
            for (float end = Time.realtimeSinceStartup + realSeconds; Time.realtimeSinceStartup < end;)
            {
                Hold(key);
                yield return new WaitForSecondsRealtime(0.08f);
                Hold();
                yield return new WaitForSecondsRealtime(0.2f);
                if (done()) yield break;
            }
            yield return JourneyTests.Capture("FIN_stuck");
            Assert.Fail($"Timed out in {Place}: {what}");
        }

        [UnityTest, Timeout(600000)]
        public IEnumerator FromTheEighthVictoryToTheTitleAndBackForMore()
        {
            // From the title, as a player comes: a test before this one may have ended in the Shrine, and its old scene must not count.
            SceneManager.LoadScene(GameServices.TitleScene);
            yield return Until(() => Place == GameServices.TitleScene, 15f, "the title first");
            yield return null;
            int loads = 0;
            void Loaded(Scene scene, LoadSceneMode mode) { if (scene.name == "Hub") loads++; }
            SceneManager.sceneLoaded += Loaded;
            for (int i = 0; i < 3; i++) { UiServices.Navigation.Continue(); yield return null; }
            yield return Until(() => Place == "Hub", 15f, "the Shrine");
            yield return new WaitForSecondsRealtime(3f);
            SceneManager.sceneLoaded -= Loaded;
            Assert.AreEqual(1, loads, "an impatient Continue loads the Shrine once");
            var gathering = Object.FindFirstObjectByType<ShrineGathering>();
            Assert.IsTrue(gathering.Playing, "his scene is in the build, so the rivals come");
            yield return TapUntil(Key.Enter, () => gathering.Settled, 60f, "the gathering");
            yield return new WaitForSeconds(0.5f);

            // On foot to the door, then the real button.
            float gap = gathering.doorX - Funky.transform.position.x;
            Hold(gap > 0f ? Key.D : Key.A);
            yield return Until(() => Mathf.Abs(Funky.transform.position.x - gathering.doorX) < 0.6f, 25f, "walking to the door");
            Hold();
            yield return new WaitForSeconds(0.4f);
            Assert.AreEqual(ShrineSpotKind.Mantis, ShrineSpot.Current?.kind);
            yield return TapUntil(Key.E, () => Place == "Main", 25f, "through the door");
            yield return null;
            yield return JourneyTests.Capture("FIN_1_lobby");

            var director = Object.FindFirstObjectByType<EncounterDirector>();
            Hold(Key.D);
            yield return Until(() => director.State == EncounterState.Intro, 40f, "the gate and the arena");
            Hold();
            yield return TapUntil(Key.Enter, () => director.State == EncounterState.Fighting, 40f, "the introduction");

            yield return Fight(director);
            Assert.IsTrue(GameProgress.IsCleared(BossIds.MainstreamMantis));
            Assert.IsTrue(new ProgressStore(save, save + ".none").Load().completedLevels.Contains(BossIds.MainstreamMantis), "on disk before the concert");
            VictoryScreen Result() => Object.FindFirstObjectByType<VictoryScreen>();
            yield return TapUntil(Key.Enter, () => Result() != null && Result().IsOpen, 40f, "the result");
            yield return JourneyTests.ShowOver(Result());
            yield return JourneyTests.Capture("FIN_2_result");
            yield return TapUntil(Key.Enter, () => Place == EndingDirector.SceneName, 30f, "the concert");
            var show = Object.FindFirstObjectByType<EndingDirector>();
            yield return Until(() => show.Beat >= 6f, 30f, "the song");
            yield return JourneyTests.Capture("FIN_3_concert");
            Hold(Key.Space);
            yield return Until(() => Place == GameServices.TitleScene, 20f, "the title");
            Hold();
            yield return new WaitForSeconds(1f);
            Assert.IsTrue(GameProgress.EndingSeen);

            // The next day: the Shrine as he left it, and a rematch that leads home, not to the concert.
            UiServices.Navigation.Continue();
            yield return Until(() => Place == "Hub", 15f, "the Shrine again");
            yield return new WaitForSeconds(0.5f);
            Assert.IsFalse(Object.FindFirstObjectByType<ShrineGathering>().Playing, "only once");
            UiServices.Navigation.StartRematch(BossIds.MainstreamMantis, 0);
            yield return Until(() => Place == "Main", 15f, "the rematch");
            yield return null;
            Assert.AreEqual(0, Object.FindFirstObjectByType<EncounterSession>().Rivals(BossIds.MainstreamMantis));
            Assert.IsFalse(EndingDirector.Follows(BossIds.MainstreamMantis));
        }

        /// <summary>All seven acts, with blows that are stronger than his own; act changes, the plant and the chart are played for real.</summary>
        private IEnumerator Fight(EncounterDirector director)
        {
            var mantis = (MainstreamMantisBoss)director.boss;
            PlayerController player = Funky;
            IPlayerInputSource keys = player.Input;
            var input = new ScriptedPlayerInput();
            player.Input = input;
            player.RemixCinematics = false;
            var pilot = new MantisPilot(1f);
            Time.captureDeltaTime = 1f / 60f;
            float end = Time.time + 420f, nextBlow = 0f, nextPress = 0f;
            int seen = 0;
            while (director.State is EncounterState.Fighting or EncounterState.PhaseTransition)
            {
                if (Time.time > end) { yield return JourneyTests.Capture("FIN_stuck"); Assert.Fail($"Stuck in act {mantis.Act}, {mantis.State}, Funky {player.transform.position}"); }
                yield return null;
                seen |= 1 << mantis.Act;
                player.Vitals.RefillForEncounter();
                PlantCourse course = PlantPilot.On(mantis);
                if (course != null) { PlantPilot.Step(player, course, input); continue; }
                input.JumpHeld = false;
                if (mantis.stages != null && mantis.stages.Under != null)
                {
                    Passage way = mantis.stages.Under;
                    if (way.kind == PassageKind.Run) input.Move = new Vector2(way.direction, 0f);
                    continue;
                }
                float gap = mantis.Position.x - player.transform.position.x;
                input.Move = Mathf.Abs(gap) > 1.7f ? new Vector2(Mathf.Sign(gap), 0f) : Vector2.zero;
                if (pilot.Step(player, mantis, input) || mantis.IsInvulnerable) continue;
                if (Mathf.Abs(gap) > 2.2f) continue;
                if (Time.time >= nextPress) { input.PressAttack(); nextPress = Time.time + 0.14f; }
                if (Time.time < nextBlow) continue;
                nextBlow = Time.time + 0.5f;
                mantis.ReceiveHit(new DamageInfo { Amount = 120f, Source = player.gameObject, Team = Team.Player, AttackId = "test" });
            }
            pilot.Dispose();
            Time.captureDeltaTime = 0f;
            player.Input = keys;
            Assert.IsTrue(director.State is EncounterState.Victory or EncounterState.Leaving, director.State.ToString());
            Assert.AreEqual(7, Enumerable.Range(1, 7).Count(a => (seen >> a & 1) == 1), "all seven acts");
        }
    }
}
