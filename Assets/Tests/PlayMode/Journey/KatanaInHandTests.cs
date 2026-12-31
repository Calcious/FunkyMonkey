using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using FunkyMonkey.UI;

namespace FunkyMonkey.Tests
{
    /// <summary>All ten katanas in Funky's hand in the real game: photographed, and checked for what must never happen.</summary>
    public class KatanaInHandTests
    {
        private static readonly string[] All = { KatanaIds.Funky, KatanaIds.Goat, KatanaIds.Hawk, KatanaIds.Crow, KatanaIds.Dub, KatanaIds.Rap, KatanaIds.Punk, KatanaIds.Owl, KatanaIds.Pop, KatanaIds.Mantis };
        private const string Folder = "Logs/shots/katana/";
        private string save;
        private PlayerController player;
        private ScriptedPlayerInput input;
        private BossController boss;
        private CalmOption calm;

        [SetUp]
        public void SetUp()
        {
            save = Path.Combine(Application.temporaryCachePath, "katana_hand.json");
            if (File.Exists(save)) File.Delete(save);
            GameProgress.UseStore(new ProgressStore(save, save + ".none"));
            GameProgress.NewGame();
            foreach (string id in BossIds.Standard) GameProgress.RecordVictory(id);
            GameProgress.RememberGathering();
            GameProgress.RecordVictory(BossIds.MainstreamMantis);
            Directory.CreateDirectory(Folder);
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            calm?.Dispose();
            calm = null;
            Time.timeScale = 1f;
            Time.captureDeltaTime = 0f;
            yield return EmptyStage.Clear();
            GameProgress.UseStore(null);
            if (File.Exists(save)) File.Delete(save);
        }

        private IEnumerator Enter(string bossId)
        {
            EncounterDirector before = Object.FindFirstObjectByType<EncounterDirector>(), director = null;
            UiServices.Navigation.RetryBoss(bossId);
            yield return new WaitForSeconds(1f);
            for (float t = 0f; t < 60f && (director == null || director == before || director.State != EncounterState.Fighting); t += Time.unscaledDeltaTime)
            {
                director = Object.FindFirstObjectByType<EncounterDirector>();
                yield return null;
            }
            Assert.IsNotNull(director, "the arena has opened");
            Assert.That(director.State, Is.EqualTo(EncounterState.Fighting));
            player = Object.FindFirstObjectByType<PlayerController>();
            player.Input = input = new ScriptedPlayerInput();
            Camera.main.aspect = 16f / 9f;
            boss = director.boss;
            boss.enabled = false;
            player.CriticalRoll = player.EchoRoll = () => 1f;
        }

        /// <summary>The part of the screen around Funky, one picture pixel for every pixel of his.</summary>
        private Texture2D Look(int width = 160, int height = 112, Vector3? around = null)
        {
            Vector3 middle = around ?? player.transform.position;
            Camera cam = Camera.main;
            var small = new GameObject("Katana Camera").AddComponent<Camera>();
            small.CopyFrom(cam);
            small.transform.position = new Vector3(PixelMath.Snap(middle.x), PixelMath.Snap(middle.y) + 1.4f, cam.transform.position.z);
            small.orthographicSize = height / 64f;
            var target = new RenderTexture(width, height, 24);
            small.targetTexture = target;
            small.Render();
            RenderTexture.active = target;
            var image = new Texture2D(width, height, TextureFormat.RGB24, false);
            image.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            image.Apply();
            RenderTexture.active = null;
            small.targetTexture = null;
            Object.Destroy(small.gameObject);
            Object.Destroy(target);
            return image;
        }

        /// <summary>Pictures side by side, larger.</summary>
        private static void Save(Texture2D[] pictures, int columns, int scale, string name)
        {
            int w = pictures[0].width, h = pictures[0].height, rows = (pictures.Length + columns - 1) / columns;
            var sheet = new Texture2D(w * columns * scale, h * rows * scale, TextureFormat.RGB24, false);
            var pixels = new Color32[sheet.width * sheet.height];
            for (int n = 0; n < pictures.Length; n++)
            {
                Color32[] from = pictures[n].GetPixels32();
                int left = n % columns * w * scale, low = (rows - 1 - n / columns) * h * scale;
                for (int y = 0; y < h * scale; y++) for (int x = 0; x < w * scale; x++) pixels[(low + y) * sheet.width + left + x] = from[y / scale * w + x / scale];
                Object.Destroy(pictures[n]);
            }
            sheet.SetPixels32(pixels);
            File.WriteAllBytes(Folder + name + ".png", sheet.EncodeToPNG());
            Object.Destroy(sheet);
        }

        /// <summary>Put there by PresentationRoot, not by the test.</summary>
        private KatanaInHand Hand => player.spriteRenderer.GetComponent<KatanaInHand>();

        private IEnumerator Wear(string id)
        {
            Assert.IsNotNull(Hand, "PresentationRoot hooks the katana up");
            GameServices.WearKatana(id);
            yield return null;
            yield return null;
            Assert.AreEqual(Katanas.Find(id).Art, Hand.Art);
        }

        private IEnumerator Swing()
        {
            for (float t = 0f; t < 2f && player.CurrentMoveId != null; t += Time.deltaTime) yield return null;
            KatanaInHand hand = Hand;
            input.PressAttack();
            for (float t = 0f; t < 1f && hand.Heat < 0.9f; t += Time.deltaTime) yield return null;
            Assert.Greater(hand.Heat, 0.5f, "the blade shines while a slash is active");
            yield return null;
        }

        [UnityTest, Timeout(300000)]
        public IEnumerator TenKatanasAtRestAndInASlash([Values(BossIds.EmoOwl, BossIds.BassPeacock)] string arena)
        {
            yield return Enter(arena);
            Time.captureDeltaTime = 1f / 60f;
            boss.transform.position += Vector3.right * 30f;
            var rest = new Texture2D[All.Length];
            var slash = new Texture2D[All.Length];
            for (int i = 0; i < All.Length; i++)
            {
                yield return Wear(All[i]);
                yield return new WaitForSeconds(1.2f);
                KatanaInHand hand = Hand;
                Assert.IsTrue(hand.Shown);
                rest[i] = Look();
                yield return Swing();
                yield return null;
                yield return null;
                slash[i] = Look();
                yield return new WaitForSeconds(0.9f);
            }
            Save(rest, 5, 3, "rest_" + arena);
            Save(slash, 5, 3, "slash_" + arena);
        }

        [UnityTest, Timeout(200000)]
        public IEnumerator InTheShrineAndInTheMirror()
        {
            SceneManager.LoadScene("Hub");
            yield return new WaitForSecondsRealtime(3f);
            player = Object.FindFirstObjectByType<PlayerController>();
            var shots = new System.Collections.Generic.List<Texture2D>();
            var mirrors = new System.Collections.Generic.List<Texture2D>();
            // batch runs have no screen: the menu is drawn by a camera of its own, far from the Shrine
            var stage = new GameObject("Mirror Stage");
            stage.transform.position = new Vector3(5000f, 0f, 0f);
            Camera eye = new GameObject("Mirror Camera").AddComponent<Camera>();
            eye.transform.SetParent(stage.transform, false);
            eye.orthographic = true;
            eye.clearFlags = CameraClearFlags.SolidColor;
            eye.enabled = false;
            var target = new RenderTexture(420, 320, 24);
            eye.targetTexture = target;
            Canvas canvas = new GameObject("Mirror Canvas").AddComponent<Canvas>();
            canvas.transform.SetParent(stage.transform, false);
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = eye;
            canvas.planeDistance = 5f;
            var back = new GameObject("Back").AddComponent<UnityEngine.UI.Image>();
            back.transform.SetParent(canvas.transform, false);
            back.rectTransform.sizeDelta = new Vector2(420f, 320f);
            back.color = new Color(0.16f, 0.2f, 0.31f);
            var mirror = new GameObject("Mirror").AddComponent<UnityEngine.UI.Image>();
            mirror.transform.SetParent(back.transform, false);
            mirror.rectTransform.sizeDelta = new Vector2(384f, 288f);
            var over = new KatanaOnPicture(mirror);
            SpriteAnimSet set = player.animator.set;
            foreach (string id in All)
            {
                yield return Wear(id);
                yield return new WaitForSecondsRealtime(0.5f);
                shots.Add(Look());
                foreach ((string clip, int frame) in new[] { ("idle", 0), ("victory", 9), ("quick_draw", 5) })
                {
                    mirror.sprite = set.Find(clip).frames[frame];
                    over.Show(set, id);
                    Assert.IsTrue(over.Shown);
                    yield return null;
                    Canvas.ForceUpdateCanvases();
                    eye.Render();
                    RenderTexture.active = target;
                    var part = new Texture2D(420, 320, TextureFormat.RGB24, false);
                    part.ReadPixels(new Rect(0, 0, 420, 320), 0, 0);
                    part.Apply();
                    RenderTexture.active = null;
                    mirrors.Add(part);
                }
            }
            Save(shots.ToArray(), 5, 3, "rest_Shrine");
            Save(mirrors.ToArray(), 6, 1, "mirror");
            over.Destroy();
            eye.targetTexture = null;
            Object.Destroy(stage);
            Object.Destroy(target);
        }

        [UnityTest, Timeout(300000)]
        public IEnumerator OnTheStageOfTheEnding()
        {
            var shots = new System.Collections.Generic.List<Texture2D>();
            foreach ((string katana, string outfit) in new[] { (KatanaIds.Hawk, OutfitIds.Classic), (KatanaIds.Owl, OutfitIds.Nocturne) })
            {
                GameProgress.SetKatana(katana);
                UiServices.Wardrobe.Wear(outfit);
                SceneManager.LoadScene(EndingDirector.SceneName);
                yield return null;
                yield return null;
                EndingDirector show = Object.FindFirstObjectByType<EndingDirector>();
                show.view.aspect = 16f / 9f;
                show.FollowMusic = false;
                show.Holding = () => false;
                KatanaInHand hand = show.funky.picture.GetComponent<KatanaInHand>();
                Assert.IsNotNull(hand, "the ending hooks the katana up");
                Assert.IsNull(show.funky.picture.GetComponentInParent<PlayerController>());
                var seen = new System.Collections.Generic.HashSet<Sprite>();
                Sprite last = null;
                float next = 0f, end = Time.realtimeSinceStartup + 90f;
                int first = shots.Count, missing = 0;
                Time.timeScale = 3f;
                while (Time.realtimeSinceStartup < end && show.Beat < 130f)
                {
                    yield return null;
                    Sprite now = show.funky.picture.sprite;
                    if (!show.funky.OnStage) continue;
                    if (now == last && !hand.Shown) missing++;   // the picture has stood for a whole frame without its sword
                    bool settled = now == last;   // a test wakes up before LateUpdate: a picture that has just changed has no sword yet
                    last = now;
                    if (settled && seen.Add(now) && Time.time > next && shots.Count - first < 12) { shots.Add(Look(160, 112, show.funky.picture.transform.position)); next = Time.time + 1.5f; }
                }
                Time.timeScale = 1f;
                Assert.AreEqual(Katanas.Find(katana).Art, hand.Art);
                Assert.AreEqual(0, missing, "he never stands there without it");
                Assert.Greater(seen.Count, 8);
            }
            Save(shots.ToArray(), 6, 2, "ending");
        }

        [UnityTest, Timeout(300000), Category("Quiet")]
        public IEnumerator WhatItCostsInAFight()
        {
            yield return Enter(BossIds.MetalGoat);
            boss.transform.position += Vector3.right * 30f;
            yield return Wear(KatanaIds.Goat);
            KatanaInHand hand = Hand;
            Renderer[] pictures = hand.GetComponentsInChildren<Renderer>(true).Where(r => r.name.Contains("Katana")).ToArray();
            var times = new double[2];
            for (int round = 0; round < 8; round++)
            {
                bool on = round % 2 == 1;
                hand.enabled = on;
                if (!on) foreach (Renderer r in pictures) r.enabled = false;
                for (int i = 0; i < 30; i++) yield return null;
                var watch = System.Diagnostics.Stopwatch.StartNew();
                for (int i = 0; i < 240; i++) { if (i % 10 == 0) input.PressAttack(); yield return null; }
                times[on ? 1 : 0] += watch.Elapsed.TotalMilliseconds / 960.0;
            }
            long Size(System.Func<Texture2D, bool> which) => Resources.FindObjectsOfTypeAll<Texture2D>().Where(which).Sum(t => UnityEngine.Profiling.Profiler.GetRuntimeMemorySizeLong(t)) / 1024;
            Debug.Log($"KATANA whole frame without {times[0]:0.000} ms, with {times[1]:0.000} ms; swords {Size(t => t.name.StartsWith("sword_"))} KB, motes {Size(t => t.name.StartsWith("motes_"))} KB, look_up {Size(t => t.name.EndsWith("look_up"))} KB, all pictures {Size(t => true)} KB, driver {UnityEngine.Profiling.Profiler.GetAllocatedMemoryForGraphicsDriver() / 1048576} MB");
            Assert.Less(times[1] - times[0], 1.0);
        }

        [UnityTest, Timeout(300000)]
        public IEnumerator ARealFight()
        {
            yield return Enter(BossIds.MetalGoat);
            boss.enabled = true;
            player.GetComponent<PlayerVitals>().enabled = true;
            yield return Wear(KatanaIds.Hawk);
            var shots = new System.Collections.Generic.List<Texture2D>();
            float next = 0f;
            for (float t = 0f; t < 25f && shots.Count < 12; t += Time.deltaTime)
            {
                float gap = boss.transform.position.x - player.transform.position.x;
                input.Move = Vector2.right * (Mathf.Abs(gap) > 2.2f ? Mathf.Sign(gap) : 0f);
                if (Mathf.Abs(gap) < 3f && Time.frameCount % 8 == 0) input.PressAttack();
                if (Hand.Heat > 0.6f && t > next) { shots.Add(Wide()); next = t + 0.35f; }
                yield return null;
            }
            input.Move = Vector2.zero;
            Assert.Greater(shots.Count, 2, "he gets to strike");
            Save(shots.ToArray(), 3, 2, "fight_goat");
            Debug.Log($"KATANA memory: textures {UnityEngine.Profiling.Profiler.GetAllocatedMemoryForGraphicsDriver() / 1048576} MB, sword pictures {Resources.FindObjectsOfTypeAll<Texture2D>().Where(t => t.name.StartsWith("sword_") || t.name.StartsWith("motes_")).Sum(t => UnityEngine.Profiling.Profiler.GetRuntimeMemorySizeLong(t)) / 1024} KB");
        }

        [UnityTest, Timeout(300000)]
        public IEnumerator OneComboWithFourKatanas([Values(BossIds.EmoOwl, BossIds.BassPeacock)] string arena)
        {
            yield return Enter(arena);
            Time.captureDeltaTime = 1f / 60f;
            boss.transform.position += Vector3.right * 30f;
            foreach (string id in new[] { KatanaIds.Funky, KatanaIds.Hawk, KatanaIds.Goat, KatanaIds.Owl })
            {
                yield return Wear(id);
                yield return new WaitForSeconds(1f);
                KatanaInHand hand = Hand;
                var strip = new System.Collections.Generic.List<Texture2D>();
                int most = 0;
                float farthest = 0f;
                input.PressAttack();
                for (int f = 0; f < 200 && strip.Count < 24; f++)
                {
                    if (f % 6 == 0) input.PressAttack();
                    yield return null;
                    most = Mathf.Max(most, hand.Trail.Dots);
                    if (hand.Trail.Dots > 0) farthest = Mathf.Max(farthest, ((Vector2)hand.Trail.Bounds.ClosestPoint(player.transform.position + Vector3.right * 99f) - (Vector2)player.transform.position).x);
                    if (f % 5 == 2) strip.Add(Look(144, 104));
                }
                Assert.Greater(most, 20, id + " leaves light behind");
                Assert.Less(farthest, 4f, id + " trail stays where the blade was");
                Save(strip.ToArray(), 6, 2, "combo_" + arena + "_" + Katanas.Find(id).Art);
                yield return new WaitForSeconds(1f);
                Assert.AreEqual(0, hand.Trail.Dots, "nothing trails while he stands");
            }
        }

        [UnityTest, Timeout(200000)]
        public IEnumerator ThreeOutfitsAndReducedFlashing()
        {
            yield return Enter(BossIds.EmoOwl);
            Time.captureDeltaTime = 1f / 60f;
            boss.transform.position += Vector3.right * 30f;
            var shots = new System.Collections.Generic.List<Texture2D>();
            foreach (string outfit in new[] { OutfitIds.TourShirt, OutfitIds.Nocturne, OutfitIds.Hitmaker })
                foreach (string id in new[] { KatanaIds.Goat, KatanaIds.Mantis })
                {
                    UiServices.Wardrobe.Wear(outfit);
                    yield return Wear(id);
                    yield return new WaitForSeconds(1f);
                    shots.Add(Look());
                    yield return Swing();
                    shots.Add(Look());
                    yield return new WaitForSeconds(0.8f);
                }
            Save(shots.ToArray(), 4, 3, "outfits");

            calm = new CalmOption();
            shots.Clear();
            foreach (string id in new[] { KatanaIds.Funky, KatanaIds.Hawk, KatanaIds.Punk, KatanaIds.Pop })
            {
                yield return Wear(id);
                yield return new WaitForSeconds(1f);
                yield return Swing();
                shots.Add(Look());
                yield return new WaitForSeconds(0.8f);
            }
            Save(shots.ToArray(), 4, 3, "reduced");
        }

        [UnityTest, Timeout(200000)]
        public IEnumerator TheKatanaFollowsHimIntoARemixPerformance()
        {
            yield return Enter(BossIds.EmoOwl);
            yield return Wear(KatanaIds.Hawk);
            KatanaInHand hand = Hand;
            player.FillRemixMeter();
            input.PressRemix();
            for (float t = 0f; t < 3f && !RemixPerformance.Playing; t += Time.unscaledDeltaTime) yield return null;
            Assert.IsTrue(RemixPerformance.Playing);
            var shots = new System.Collections.Generic.List<Texture2D>();
            float next = 0f, passed = 0f;
            while (RemixPerformance.Playing && passed < 12f)
            {
                passed += Time.unscaledDeltaTime;
                if (RemixPerformance.OnStage && passed >= next && shots.Count < 12) { shots.Add(Wide()); next = passed + 0.25f; }
                yield return null;
            }
            Assert.Greater(shots.Count, 2);
            Save(shots.ToArray(), 3, 2, "remix");
            Assert.IsNotNull(hand.Art);
        }

        private static Texture2D Wide()
        {
            Camera cam = Camera.main;
            var target = new RenderTexture(480, 270, 24);
            RenderTexture before = cam.targetTexture;
            cam.targetTexture = target;
            cam.Render();
            RenderTexture.active = target;
            var image = new Texture2D(480, 270, TextureFormat.RGB24, false);
            image.ReadPixels(new Rect(0, 0, 480, 270), 0, 0);
            image.Apply();
            RenderTexture.active = null;
            cam.targetTexture = before;
            Object.Destroy(target);
            return image;
        }

        [UnityTest, Timeout(120000)]
        public IEnumerator NoLineShootsAcrossTheScreen()
        {
            yield return Enter(BossIds.EmoOwl);
            Time.captureDeltaTime = 1f / 60f;
            boss.transform.position += Vector3.right * 30f;
            yield return Wear(KatanaIds.Funky);
            KatanaInHand hand = Hand;
            yield return Swing();
            Rigidbody2D rigid = player.GetComponent<Rigidbody2D>();
            Vector3 away = player.transform.position + Vector3.right * 6f;
            player.transform.position = away;
            rigid.position = away;
            Physics2D.SyncTransforms();
            yield return null;
            yield return null;
            if (hand.Trail.Dots > 0) Assert.Less(hand.Trail.Bounds.size.x, 4f);
        }

        [UnityTest, Timeout(120000)]
        public IEnumerator AfterImagesKeepTheShapeOfTheBlade()
        {
            yield return Enter(BossIds.EmoOwl);
            Time.captureDeltaTime = 1f / 60f;
            boss.transform.position += Vector3.right * 30f;
            yield return Wear(KatanaIds.Hawk);
            KatanaInHand hand = Hand;
            yield return Swing();
            SpriteRenderer body = player.spriteRenderer;
            var ghost = new GameObject("Ghost").AddComponent<SpriteRenderer>();
            ghost.sharedMaterial = VfxLibrary.Load().solidMaterial;
            ghost.sprite = body.sprite; ghost.flipX = body.flipX; ghost.sortingOrder = 30;
            ghost.color = Palette.Alpha(Palette.BrightTeal, 0.6f);
            ghost.transform.position = body.transform.position;
            var blade = new GameObject("Blade");
            blade.transform.SetParent(ghost.transform, false);
            var copy = blade.AddComponent<MeshRenderer>();
            Assert.IsTrue(hand.Stamp(copy, blade.AddComponent<MeshFilter>(), ghost.color));
            copy.sortingOrder = 30;
            Texture2D now = Look();
            yield return new WaitForSeconds(1f);
            Texture2D later = Look();
            KatanaInHand.Fade(copy, Palette.Alpha(Palette.BrightTeal, 0.2f));
            ghost.color = Palette.Alpha(Palette.BrightTeal, 0.2f);
            Texture2D faded = Look();
            Save(new[] { now, later, faded }, 3, 4, "ghost");
            KatanaInHand.Fade(copy, Color.clear);
            Assert.IsFalse(copy.enabled);
            Object.Destroy(ghost.gameObject);
        }

        [UnityTest, Timeout(120000), Category("Quiet")]
        public IEnumerator PaintingCostsNoGarbageAndLittleTime()
        {
            yield return Enter(BossIds.EmoOwl);
            boss.transform.position += Vector3.right * 30f;
            yield return Wear(KatanaIds.Goat);
            KatanaInHand hand = Hand;
            var paint = (System.Action)System.Delegate.CreateDelegate(typeof(System.Action), hand, typeof(KatanaInHand).GetMethod("LateUpdate", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic));
            yield return Swing();
            for (int i = 0; i < 200; i++) paint();
            var watch = new System.Diagnostics.Stopwatch();
            using (var garbage = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC.Alloc", 1, ProfilerRecorderOptions.SumAllSamplesInFrame | ProfilerRecorderOptions.CollectOnlyOnCurrentThread))
            {
                long before = garbage.CurrentValue;
                watch.Start();
                for (int i = 0; i < 1000; i++) paint();
                watch.Stop();
                long made = garbage.CurrentValue - before;
                Debug.Log($"KATANA one frame costs {watch.Elapsed.TotalMilliseconds / 1000.0:0.0000} ms, garbage in 1000 frames {made}");
                Assert.Less(made, 1000, "at most a one-time object, never one per frame");
                Assert.Less(watch.Elapsed.TotalMilliseconds / 1000.0, 0.3);
            }
        }
    }
}
