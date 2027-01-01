using System.Collections;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using FunkyMonkey.UI;

namespace FunkyMonkey.Tests
{
    /// <summary>Whoever meets a boss sees all of him, through the gate and on a retry, until the fight has begun. Pictures: entrance_*.</summary>
    public class BossEntranceTests
    {
        private string save;

        [SetUp]
        public void SetUp()
        {
            save = Path.Combine(Application.temporaryCachePath, "entrances.json");
            if (File.Exists(save)) File.Delete(save);
            GameProgress.UseStore(new ProgressStore(save, save + ".none"));
            GameProgress.NewGame();
        }

        [TearDown]
        public void TearDown()
        {
            Time.captureDeltaTime = 0f;
            Time.timeScale = 1f;
            GameProgress.UseStore(null);
            if (File.Exists(save)) File.Delete(save);
        }

        [UnityTest, Timeout(120000)]
        public IEnumerator AllOfHimIsInThePicture(
            [Values("Metal", "Synth", "Grunge", "Dub", "Rap", "Punk", "Emo", "Pop", "Main")] string scene, [Values(false, true)] bool retry)
        {
            SceneManager.LoadScene("Hub");   // nothing is left of the visit before
            yield return new WaitForSecondsRealtime(0.7f);
            if (retry) UiServices.Navigation.RetryBoss(scene); else SceneFlow.Load(scene);
            for (float end = Time.realtimeSinceStartup + 30f; !(SceneManager.GetActiveScene().name == scene && Object.FindFirstObjectByType<EncounterDirector>() is { } there && there.StartInArena == retry) && Time.realtimeSinceStartup < end;) yield return null;
            var arrived = Object.FindFirstObjectByType<EncounterDirector>();
            Assert.IsTrue(arrived != null && arrived.StartInArena == retry, "the scene is there");
            yield return null;
            var director = Object.FindFirstObjectByType<EncounterDirector>();
            var player = Object.FindFirstObjectByType<PlayerController>();
            var view = Object.FindFirstObjectByType<ArenaCamera>().GetComponent<Camera>();
            var input = new ScriptedPlayerInput { Move = Vector2.right };
            player.Input = input;
            view.aspect = 16f / 9f;   // the window of a test is narrower than the game
            Time.captureDeltaTime = 1f / 60f;
            for (float end = Time.time + 25f; director.State != EncounterState.Intro && director.State != EncounterState.Fighting && Time.time < end;) yield return null;
            input.Move = Vector2.zero;
            Time.captureDeltaTime = 0f;
            BossController boss = director.boss;
            // Time for the view to get there, then the lines, then the first moments of the fight.
            for (float end = Time.time + 1.1f; Time.time < end;) yield return null;
            yield return JourneyTests.Capture("entrance_" + scene + (retry ? "_retry" : ""));
            string first = Cut(view, boss, player);
            for (float end = Time.time + 10f; director.State == EncounterState.Intro && Time.time < end;) { director.SkipDialogue(); yield return null; }
            for (float end = Time.time + 0.25f; Time.time < end;) yield return null;
            string then = Cut(view, boss, player);
            Debug.Log($"[Entrance] {scene} retry {retry}: gap {boss.Position.x - player.transform.position.x:0.0}, meeting {first}; fight {then}");
            Assert.IsEmpty((first.StartsWith("ok") ? "" : "meeting " + first) + (then.StartsWith("ok") ? "" : " fight " + then), scene);
        }

        private static string Cut(Camera view, BossController boss, PlayerController player)
        {
            float half = view.orthographicSize * view.aspect, x = view.transform.position.x;
            (float left, float right) = Drawn(boss.spriteRenderer);
            float room = Mathf.Min(half - Mathf.Abs(player.transform.position.x - x) - 1f, left - (x - half), x + half - right);
            return $"{(room >= 0f ? "ok" : "cut")} room {room:0.0}, view {x - half:0.0} to {x + half:0.0}, drawn {left:0.0} to {right:0.0}";
        }

        /// <summary>The columns that really have something in them; the frames of the pictures are much wider.</summary>
        private static (float left, float right) Drawn(SpriteRenderer look)
        {
            Sprite sprite = look.sprite;
            Rect r = sprite.textureRect;
            r = Rect.MinMaxRect(Mathf.Floor(r.xMin), Mathf.Floor(r.yMin), Mathf.Ceil(r.xMax), Mathf.Ceil(r.yMax));
            var target = RenderTexture.GetTemporary((int)r.width, (int)r.height, 0);
            RenderTexture before = RenderTexture.active;
            var whole = new Vector2(sprite.texture.width, sprite.texture.height);
            Graphics.Blit(sprite.texture, target, r.size / whole, r.position / whole);
            RenderTexture.active = target;
            var copy = new Texture2D((int)r.width, (int)r.height, TextureFormat.RGBA32, false);
            copy.ReadPixels(new Rect(0f, 0f, r.width, r.height), 0, 0);
            RenderTexture.active = before;
            RenderTexture.ReleaseTemporary(target);
            Color32[] pixels = copy.GetPixels32();
            Object.Destroy(copy);
            int w = (int)r.width, min = w, max = -1;
            for (int i = 0; i < pixels.Length; i++) if (pixels[i].a > 40) { min = Mathf.Min(min, i % w); max = Mathf.Max(max, i % w); }
            Assert.GreaterOrEqual(max, 0, "he is drawn: " + sprite.name + " in " + sprite.texture.name + ", " + r + ", alpha " + look.color.a);
            float Side(int column) => (column + sprite.textureRectOffset.x - sprite.pivot.x) / sprite.pixelsPerUnit * (look.flipX ? -1f : 1f) + look.transform.position.x;
            float a = Side(min), b = Side(max + 1);
            return (Mathf.Min(a, b), Mathf.Max(a, b));
        }
    }
}
