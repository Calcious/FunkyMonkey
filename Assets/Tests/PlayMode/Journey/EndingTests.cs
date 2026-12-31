using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using FunkyMonkey.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.Profiling;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace FunkyMonkey.Tests
{
    /// <summary>The last concert from the final blow to the title screen, and every way out of it.</summary>
    public class EndingTests
    {
        private string save;
        private EndingDirector show;

        [SetUp]
        public void SetUp()
        {
            save = Path.Combine(Application.temporaryCachePath, "ending.json");
            if (File.Exists(save)) File.Delete(save);
            GameProgress.UseStore(new ProgressStore(save, save + ".none"));
            GameProgress.NewGame();
            foreach (string id in BossIds.Standard) GameProgress.RecordVictory(id);
        }

        [TearDown]
        public void TearDown()
        {
            Time.timeScale = 1f;
            GameProgress.UseStore(null);
            if (File.Exists(save)) File.Delete(save);
        }

        private ProgressData OnDisk => new ProgressStore(save, save + ".none").Load();
        private static string Place => SceneManager.GetActiveScene().name;

        private static IEnumerator Until(Func<bool> done, float realSeconds, string what)
        {
            for (float end = Time.realtimeSinceStartup + realSeconds; Time.realtimeSinceStartup < end;)
            {
                if (done()) yield break;
                yield return null;
            }
            Assert.Fail("Timed out: " + what);
        }

        private IEnumerator Open(bool follow = false)
        {
            SceneManager.LoadScene(EndingDirector.SceneName);
            yield return null;
            yield return null;
            show = UnityEngine.Object.FindFirstObjectByType<EndingDirector>();
            Assert.IsNotNull(show);
            show.view.aspect = 16f / 9f;
            show.FollowMusic = follow;
            show.Holding = () => false;
        }

        private IEnumerator Beat(float beat, string picture = null, float speed = 6f)
        {
            Time.timeScale = speed;
            yield return Until(() => show.Beat >= beat, 60f, "beat " + beat);
            if (picture != null) yield return Shot(picture);
        }

        private static IEnumerator Shot(string name)
        {
            float speed = Time.timeScale;
            Time.timeScale = 0f;
            yield return JourneyTests.Capture("END_" + name);
            Time.timeScale = speed;
        }

        [UnityTest, Timeout(300000)]
        public IEnumerator TheWholeConcertEndsAtTheTitle()
        {
            yield return Open();
            Time.timeScale = 1f;
            yield return new WaitForSeconds(1.4f);
            Assert.That(show.funky.OnStage);
            yield return Shot("00_dark");
            yield return new WaitForSeconds(1.4f);
            Assert.That(show.State, Is.EqualTo(EndingState.Record));
            yield return Shot("01_record");
            yield return Until(() => show.State == EndingState.Riff, 5f, "the record breaks");
            yield return new WaitForSeconds(0.12f);
            yield return Shot("02_cut");
            yield return Until(() => show.State == EndingState.Alone, 8f, "the song starts");
            yield return Beat(6.2f, "03_alone", 3f);
            foreach (EndingPlayer rival in show.rivals)
            {
                Assert.IsFalse(rival.OnStage, rival.bossId + " comes on beat " + rival.joinsAt);
                yield return Beat(rival.joinsAt + 1.6f, "04_join_" + rival.joinsAt, 3f);
                Assert.IsTrue(rival.OnStage && rival.Soloing && rival.picture.enabled);
            }
            yield return Beat(49.6f, "05_full_lights", 3f);
            Assert.That(show.State, Is.EqualTo(EndingState.Concert));
            Assert.That(show.confetti.Live, Is.GreaterThan(120), "a full stage of paper");
            var clock = System.Diagnostics.Stopwatch.StartNew();
            for (int i = 0; i < 1000; i++) show.confetti.Tick(0f, 0f, false);
            Debug.Log($"ENDING confetti {show.confetti.Live} pieces, {clock.Elapsed.TotalMilliseconds / 1000.0:0.000} ms a frame");
            int inRoll = 0;
            var named = new HashSet<string>();
            foreach (int beat in new[] { 62, 75, 90, 105, 120, 135, 150, 163, 180, 195, 206, 220, 240, 260, 280 })
            {
                Time.timeScale = 6f;
                yield return Until(() => { if (show.Ui.Featured != null) named.Add(show.Ui.Featured); return show.Beat >= beat; }, 60f, "beat " + beat);
                inRoll = Mathf.Max(inRoll, show.confetti.Live);
                Assert.IsFalse(show.confetti.Views.Any(v => v.enabled && v.color.a > 0f && Mathf.Abs(v.transform.position.x - 12f) < 5.9f && v.transform.position.y > 4.7f), "no paper over the credits, beat " + beat);
                yield return Shot("06_beat_" + beat.ToString("000"));
            }
            Assert.That(inRoll, Is.InRange(5, 80), "a light fall while the credits roll");
            foreach (EndingPlayer rival in show.rivals) Assert.That(named, Has.Member(rival.bossId));
            Assert.That(named, Has.Member(BossCatalog.FunkyId));
            yield return Beat(302f, "07_last_picture");
            yield return Beat(EndingSong.LastChord + 1.5f, "08_last_chord", 3f);
            Assert.That(show.confetti.Live, Is.GreaterThan(120));
            Assert.IsFalse(GameProgress.EndingSeen, "not before it is over");
            Assert.That(show.State, Is.EqualTo(EndingState.LastPicture));
            yield return Until(() => Place == GameServices.TitleScene, 20f, "the title");
            yield return null;
            Assert.IsNotNull(UnityEngine.Object.FindFirstObjectByType<TitleScreen>());
            Assert.IsTrue(OnDisk.endingSeen, "heard to the end");
            Assert.That(Time.timeScale, Is.EqualTo(1f));
        }

        [UnityTest, Timeout(180000)]
        public IEnumerator HoldingAKeySkipsAtAnyMoment([Values(-1f, 30f, 200f)] float beat)
        {
            yield return Open();
            if (beat > 0f) yield return Beat(beat, null, 12f); else yield return new WaitForSeconds(1f);
            Time.timeScale = 1f;
            // A short press only shows how to do it.
            show.Holding = () => true;
            yield return new WaitForSeconds(0.4f);
            Assert.That(show.SkipShare, Is.InRange(0.2f, 0.8f));
            yield return Shot("09_skip_" + Mathf.Max(0f, beat).ToString("000"));
            show.Holding = () => false;
            yield return new WaitForSeconds(0.2f);
            Assert.That(show.SkipShare, Is.Zero);
            Assert.That(show.State, Is.Not.EqualTo(EndingState.Leaving));
            Assert.IsFalse(GameProgress.EndingSeen);
            show.Holding = () => true;
            yield return Until(() => Place == GameServices.TitleScene, 12f, "the title");
            Assert.IsTrue(OnDisk.endingSeen, "skipped");
        }

        [UnityTest, Timeout(120000)]
        public IEnumerator RealKeysSkipAndPauseStopsTheSong()
        {
            var background = InputSystem.settings.backgroundBehavior;
            var editorInput = InputSystem.settings.editorInputBehaviorInPlayMode;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            var keyboard = InputSystem.AddDevice<Keyboard>("EndingKeyboard");
            keyboard.MakeCurrent();
            try
            {
                SceneManager.LoadScene(EndingDirector.SceneName);
                yield return null;
                yield return null;
                show = UnityEngine.Object.FindFirstObjectByType<EndingDirector>();
                yield return Until(() => show.Beat >= 6f, 25f, "the song");
                float music = AudioDirector.Instance != null ? AudioDirector.Instance.MusicSeconds : -1f;
                Debug.Log($"ENDING song {show.Song:0.000} recording {music:0.000}");
                if (music > 0f) Assert.That(show.Song, Is.EqualTo(music).Within(0.08f), "picture and music together");

                InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.Escape));
                yield return new WaitForSecondsRealtime(0.2f);
                InputSystem.QueueStateEvent(keyboard, new KeyboardState());
                Assert.IsTrue(show.Pause.IsOpen);
                float at = show.Song, heard = AudioDirector.Instance != null ? AudioDirector.Instance.GetComponentsInChildren<AudioSource>().Where(s => s.clip != null && s.clip.name.Contains("credits")).Select(s => s.time).DefaultIfEmpty(0f).First() : 0f;
                yield return new WaitForSecondsRealtime(1f);
                yield return JourneyTests.Capture("END_10_pause");
                Assert.That(show.Song, Is.EqualTo(at));
                if (AudioDirector.Instance != null) Assert.That(AudioDirector.Instance.GetComponentsInChildren<AudioSource>().Where(s => s.clip != null && s.clip.name.Contains("credits")).Select(s => s.time).DefaultIfEmpty(0f).First(), Is.EqualTo(heard).Within(0.05f));
                InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.Escape));
                yield return new WaitForSecondsRealtime(0.2f);
                InputSystem.QueueStateEvent(keyboard, new KeyboardState());
                Assert.IsFalse(show.Pause.IsOpen);
                yield return new WaitForSeconds(1f);
                Assert.That(show.Song, Is.InRange(at + 0.7f, at + 1.6f), "it goes on where it stopped");

                InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.Space));
                yield return new WaitForSeconds(0.5f);
                Assert.That(show.SkipShare, Is.GreaterThan(0.2f));
                yield return Until(() => Place == GameServices.TitleScene, 12f, "the title");
            }
            finally
            {
                InputSystem.RemoveDevice(keyboard);
                InputSystem.settings.backgroundBehavior = background;
                InputSystem.settings.editorInputBehaviorInPlayMode = editorInput;
            }
        }

        [UnityTest, Timeout(120000)]
        public IEnumerator FunkyWearsWhatHeWoreAndTheSceneStaysSmall()
        {
            GameProgress.RecordVictory(BossIds.MainstreamMantis);
            foreach (OutfitView outfit in UiServices.Wardrobe.Outfits)
            {
                GameProgress.SetOutfit(outfit.Id);
                yield return Open();
                SpriteAnimSet set = OutfitLibrary.Load().Find(outfit.Id);
                yield return Beat(4f, null, 8f);
                Assert.That(set.Find("remix_feedback").frames, Has.Member(show.funky.picture.sprite), outfit.Id);
                yield return Shot("11_wears_" + outfit.Id);
            }
            var textures = new HashSet<Texture>();
            foreach (EndingPlayer rival in show.rivals) foreach (Sprite s in rival.groove.frames.Concat(rival.solo.frames)) textures.Add(s.texture);
            long band = textures.Sum(t => Profiler.GetRuntimeMemorySizeLong(t));
            var stage = new HashSet<Texture>(show.scenery.Concat(show.lamps).Concat(show.beams).Concat(show.confetti.Views).Select(r => (Texture)r.sprite.texture)) { show.recordTurns[0].texture, show.recordArrives[0].texture };
            Debug.Log($"ENDING memory: rivals {band / 1048576f:0.0} MB in {textures.Count} textures, stage {stage.Sum(t => Profiler.GetRuntimeMemorySizeLong(t)) / 1048576f:0.0} MB in {stage.Count}");
            Assert.That(band / 1048576f, Is.LessThan(90f));
            show.view.aspect = 4f / 3f;
            yield return null;
            Assert.That(show.view.orthographicSize * show.view.aspect, Is.GreaterThanOrEqualTo(9.99f), "a narrow screen shows the whole band");
        }

        /// <summary>The real scene, the real final blow. His later acts are cut from a copy of his data, nothing else.</summary>
        private IEnumerator Beat(string goal)
        {
            if (Application.CanStreamedLevelBeLoaded(BossIds.MainstreamMantis)) UiServices.Navigation.RetryBoss(BossIds.MainstreamMantis);
            else MainstreamMantisTests.Load();   // not in the build list yet
            EncounterDirector duel = null;
            yield return Until(() => (duel = UnityEngine.Object.FindFirstObjectByType<EncounterDirector>()) != null && Place == BossIds.MainstreamMantis, 20f, "his office");
            BossDefinition short1 = UnityEngine.Object.Instantiate(duel.boss.definition);
            short1.actThresholds.Clear();
            duel.boss.definition = short1;
            var player = UnityEngine.Object.FindFirstObjectByType<PlayerController>();
            var input = new ScriptedPlayerInput { Move = Vector2.right };
            player.Input = input;
            yield return Until(() => { if (duel.State == EncounterState.Intro) { input.Move = Vector2.zero; duel.SkipDialogue(); } return duel.State == EncounterState.Fighting; }, 40f, "the fight");
            yield return Until(() =>
            {
                player.Vitals.RefillForEncounter();
                duel.boss.ReceiveHit(new DamageInfo { Amount = 99999f, Source = player.gameObject, Team = Team.Player, AttackId = "test" });
                return !duel.boss.IsAlive;
            }, 15f, "the final blow");
            yield return Until(() => duel.State == EncounterState.Victory, 5f, "the victory");
            yield return null;
            Assert.That(new ProgressStore(save, save + ".none").Load().completedLevels, Has.Member(BossIds.MainstreamMantis), "written to the disk before anything else happens");
            yield return Until(() => { duel.SkipDialogue(); return UnityEngine.Object.FindFirstObjectByType<VictoryScreen>().IsOpen; }, 20f, "the result");
            yield return JourneyTests.ShowOver(UnityEngine.Object.FindFirstObjectByType<VictoryScreen>());
            yield return JourneyTests.Capture("END_12_victory_" + goal);
            UiButton next = UnityEngine.Object.FindObjectsByType<UiButton>(FindObjectsSortMode.None).First(b => b.Text == (goal == EndingDirector.SceneName ? "Take the stage" : "Return to Shrine"));
            next.OnSubmit(null);
            yield return Until(() => Place == goal, 15f, goal);
        }

        [UnityTest, Timeout(300000)]
        public IEnumerator EveryWinLeadsToTheStageUntilTheConcertWasSeen()
        {
            Assert.IsFalse(GameProgress.IsCleared(BossIds.MainstreamMantis));
            yield return Beat(EndingDirector.SceneName);
            Assert.IsTrue(GameProgress.IsCleared(BossIds.MainstreamMantis));
            yield return new WaitForSecondsRealtime(1.5f);
            // Out by the menu: not seen, so a rematch leads here again.
            UnityEngine.Object.FindFirstObjectByType<EndingDirector>().Leave();
            yield return Until(() => Place == GameServices.TitleScene, 12f, "the title");
            Assert.IsFalse(OnDisk.endingSeen);
            GameProgress.Continue();
            yield return new WaitForSecondsRealtime(1.5f);
            yield return Beat(EndingDirector.SceneName);
            yield return new WaitForSecondsRealtime(1.5f);
            var again = UnityEngine.Object.FindFirstObjectByType<EndingDirector>();
            again.Holding = () => false;
            yield return new WaitForSeconds(0.2f);
            again.Holding = () => true;
            yield return Until(() => Place == GameServices.TitleScene, 12f, "the title");
            Assert.IsTrue(OnDisk.endingSeen);
            GameProgress.Continue();
            yield return new WaitForSecondsRealtime(1.5f);
            yield return Beat(EncounterSession.ShrineScene);
        }
    }
}
