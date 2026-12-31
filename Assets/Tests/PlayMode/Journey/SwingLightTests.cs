using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using FunkyMonkey.UI;

namespace FunkyMonkey.Tests
{
    /// <summary>The light behind a swing, the sword on his shoulder, and the aura of a boss who cannot be hurt: what each has to show, and what it must never do.</summary>
    public class SwingLightTests
    {
        private const string Folder = "Logs/shots/light/";
        private const int W = 240, H = 176;
        private string save;
        private PlayerController player;
        private ScriptedPlayerInput input;
        private BossController boss;
        private CalmOption calm;
        private System.Action watch;
        private Camera small;
        private RenderTexture target;
        private Texture2D page;

        [DefaultExecutionOrder(31000)]
        private sealed class Eye : MonoBehaviour
        {
            public System.Action Look;
            private void LateUpdate() => Look?.Invoke();
        }

        [SetUp]
        public void SetUp()
        {
            save = Path.Combine(Application.temporaryCachePath, "swing_light.json");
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
            watch = null;
            calm?.Dispose();
            calm = null;
            if (target != null) Object.Destroy(target);
            if (page != null) Object.Destroy(page);
            Time.timeScale = 1f;
            Time.captureDeltaTime = 0f;
            yield return EmptyStage.Clear();
            typeof(KatanaFrames).GetField("loaded", BindingFlags.Static | BindingFlags.NonPublic).SetValue(null, null);   // forget the made-up poses
            GameProgress.UseStore(null);
            if (File.Exists(save)) File.Delete(save);
        }

        private IEnumerator Enter(string bossId)
        {
            Time.captureDeltaTime = 0f;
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
            player.CriticalRoll = player.EchoRoll = player.Flow.Roll = () => 0.99f;
            new GameObject("Light Eye").AddComponent<Eye>().Look = () => watch?.Invoke();
        }

        private Color32[] Shoot(Vector2 middle)
        {
            if (small == null) small = new GameObject("Light Camera").AddComponent<Camera>();
            if (target == null) { target = new RenderTexture(W, H, 24); page = new Texture2D(W, H, TextureFormat.RGB24, false); }
            small.CopyFrom(Camera.main);
            small.enabled = false;
            small.transform.position = new Vector3(PixelMath.Snap(middle.x), PixelMath.Snap(middle.y), Camera.main.transform.position.z);
            small.orthographicSize = H / 64f;
            small.targetTexture = target;
            small.Render();
            RenderTexture.active = target;
            page.ReadPixels(new Rect(0, 0, W, H), 0, 0);
            RenderTexture.active = null;
            small.targetTexture = null;
            return page.GetPixels32();
        }

        private void Middle(float bossAt)
        {
            var spot = new Vector3((boss.MinX + boss.MaxX) / 2f - 1.2f, boss.FloorY, 0f);
            player.transform.position = spot;
            player.GetComponent<Rigidbody2D>().position = spot;
            boss.MoveTo(new Vector2(spot.x + bossAt, boss.Position.y), boss.arena);
            player.Face(1f);
        }

        private KatanaInHand Hand => player.spriteRenderer.GetComponent<KatanaInHand>();

        [UnityTest, Timeout(300000)]
        public IEnumerator EverySwingOfEveryKatanaLeavesLightThatPromisesNoReach([Values(false, true)] bool reduced)
        {
            if (reduced) calm = new CalmOption();
            yield return Enter(BossIds.EmoOwl);
            string[] moves = { MoveIds.QuickDraw, MoveIds.Rake, MoveIds.BananaBoogie, MoveIds.FunkyCyclone, MoveIds.Execution };
            var lines = new List<string>();
            foreach (Katana katana in reduced ? Katanas.All.Take(2) : Katanas.All)
            {
                Middle(30f);
                GameServices.WearKatana(katana.Id);
                Assert.That(player.SetLoadout(new ComboLoadout { moveIds = (string[])moves.Clone() }, out string error), error);
                yield return new WaitForSeconds(1.2f);
                Time.captureDeltaTime = 1f / 60f;
                KatanaInHand hand = Hand;
                KatanaTrail trail = hand.Trail;
                var most = new Dictionary<string, int>();
                var ends = new Queue<(float at, float x)>();
                float worst = -99f, deepest = 0f;
                string last = null;
                watch = () =>
                {
                    string id = player.CurrentMoveId;
                    float x = player.transform.position.x, end = hand.Bare ? hand.Point.x : x;
                    if (id != null) { last = id; end = Mathf.Max(end, x + player.library.Find(id).hits.Max(h => h.offset.x + h.size.x / 2f) + 16f / 32f); }
                    ends.Enqueue((Time.time, end));
                    while (ends.Peek().at < Time.time - 0.4f) ends.Dequeue();
                    if (trail.Dots == 0) return;
                    if (last != null) most[last] = Mathf.Max(trail.Dots, most.TryGetValue(last, out int m) ? m : 0);
                    deepest = Mathf.Max(deepest, boss.FloorY - trail.Bounds.min.y);
                    worst = Mathf.Max(worst, trail.Bounds.max.x - ends.Max(e => e.x));
                    Assert.Less(trail.Order, player.spriteRenderer.sortingOrder, "behind Funky, so also behind slashes and warnings");
                };
                for (int i = 0; i < 400 && last != MoveIds.Execution; i++) { if (i % 4 == 0) input.PressAttack(); yield return null; }
                yield return new WaitForSeconds(1.5f);
                watch = null;
                lines.Add(katana.Art + ": " + string.Join(", ", most.Select(m => m.Key + " " + m.Value)) + ", past the reach " + worst * 32f + ", below the floor " + deepest * 32f);
                Assert.LessOrEqual(deepest, 1.01f / 32f, katana.Art + ": the floor cuts the light");
                foreach (string id in moves.Take(4)) Assert.Greater(most.TryGetValue(id, out int dots) ? dots : 0, 100, katana.Art + " " + id);
                Assert.LessOrEqual(worst, 2f / 32f, katana.Art + ": no light further out than the blade or the blow");
                Assert.AreEqual(0, trail.Dots, "it has gone out");
                Time.captureDeltaTime = 0f;
            }
            Debug.Log("LIGHT " + string.Join("\n", lines));
        }

        /// <summary>However he stops, the light is gone a third of a second after the last picture of the move, and stays away.</summary>
        [UnityTest, Timeout(200000)]
        public IEnumerator TheLightGoesOutWithTheSwing([Values(60, 90, 120, 150)] int frames)
        {
            yield return Enter(BossIds.EmoOwl);
            Middle(30f);
            GameServices.WearKatana(KatanaIds.Funky);
            yield return new WaitForSeconds(1f);
            Time.captureDeltaTime = 1f / 60f;
            KatanaInHand hand = Hand;
            var story = new List<string>();
            for (int f = 0; f < frames; f++) { if (f % 6 == 0) input.PressAttack(); yield return null; }
            float still = 0f, clock = 0f;
            string late = null, before = null;
            watch = () =>
            {
                clock += Time.deltaTime;
                still = player.CurrentMoveId == null ? still + Time.deltaTime : 0f;
                string now = (player.CurrentMoveId ?? "-") + " " + player.animator.Current + (hand.Trail.Dots > 0 ? " light" : " dark");
                if (now != before) story.Add(clock.ToString("0.00") + " " + now + " " + hand.Trail.Dots);
                before = now;
                if (still > 0.34f && hand.Trail.Dots > 0) late ??= now;
            };
            yield return new WaitForSeconds(3f);
            watch = null;
            Debug.Log("OUT " + frames + ": " + string.Join(" | ", story));
            Assert.IsNull(player.CurrentMoveId);
            Assert.IsNull(late, "nothing trails while he stands");
        }

        /// <summary>The pictures of the carried sword say 2 to 2.5; here all of them are made to say so, whatever is drawn in them.</summary>
        [UnityTest, Timeout(200000)]
        public IEnumerator OnHisShoulderTheSwordLiesBehindHimAndLeavesNoLight()
        {
            yield return Enter(BossIds.EmoOwl);
            Middle(30f);
            GameServices.WearKatana(KatanaIds.Hawk);
            yield return new WaitForSeconds(0.5f);
            SpriteAnimSet set = player.animator.set;
            KatanaFrames frames = KatanaFrames.Load();
            frames.TryFind(set, player.spriteRenderer.sprite, out _);
            var tables = (Dictionary<int, Dictionary<int, KatanaPose>>)typeof(KatanaFrames).GetField("sets", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(frames);
            Dictionary<int, KatanaPose> table = tables[set.GetInstanceID()];
            var carried = new HashSet<string>();
            foreach (SpriteClip clip in set.clips.Where(c => c.name.EndsWith(PlayerController.DrawnClip) && !c.name.StartsWith("quick_draw") && !c.name.StartsWith("execution") && !c.name.StartsWith("victory")))
            {
                carried.Add(clip.name);
                foreach (Sprite picture in clip.frames)
                    if (table.TryGetValue(picture.GetInstanceID(), out KatanaPose pose)) table[picture.GetInstanceID()] = new KatanaPose(pose.Hand, 235f + picture.GetInstanceID() % 3 * 4f, 2.5f, pose.Mirrored);
            }
            Assert.That(carried, Has.Member("idle_drawn").And.Member("run_drawn"));

            KatanaInHand hand = Hand;
            SpriteRenderer body = player.spriteRenderer;
            var block = new MaterialPropertyBlock();
            Vector4 Get(string name) { hand.Picture.GetPropertyBlock(block); return block.GetVector(name); }
            Time.captureDeltaTime = 1f / 60f;
            input.PressSword();
            for (float t = 0f; t < 4f && player.animator.Current != "idle_drawn"; t += Time.deltaTime) yield return null;
            yield return new WaitForSeconds(0.5f);

            int seen = 0;
            bool struck = false;
            var lengths = new List<(string clip, float length, float room)>();   // room: until the floor
            watch = () =>
            {
                string clip = player.animator.Current;
                if (hand.Bare) { Vector4 at = Get("_Hand"); lengths.Add((clip, Get("_Blade").z, at.z > 0.05f ? (138f - at.y) / at.z : 999f)); }
                if (!carried.Contains(clip) || player.CurrentMoveId != null) return;
                seen++;
                if (!struck) Assert.AreEqual(0, hand.Trail.Dots, clip + " leaves no light");   // later that of the swing is still fading
                Assert.AreEqual(body.sortingOrder, hand.Picture.sortingOrder, clip);
                Assert.AreEqual(2f, Get("_Swing").w, clip);
                Assert.AreEqual(0f, Get("_Swing").y, clip + ": nothing of him is drawn again");
                Assert.AreEqual(Vector4.zero, Shader.GetGlobalVector("_KatanaLine"), clip + ": it leads no slash");
            };
            yield return new WaitForSeconds(0.4f);
            File.WriteAllBytes(Folder + "shoulder.png", Png(Shoot((Vector2)player.transform.position + Vector2.up * 1.5f)));
            input.Move = Vector2.right;
            yield return new WaitForSeconds(0.6f);
            input.PressJump();
            yield return new WaitForSeconds(0.9f);
            input.Move = Vector2.left;
            yield return new WaitForSeconds(0.3f);
            input.PressMoveTech();
            yield return new WaitForSeconds(0.6f);
            input.Move = Vector2.zero;
            yield return new WaitForSeconds(0.6f);
            Assert.Greater(seen, 100);
            Assert.AreEqual("idle_drawn", player.animator.Current);
            float rest = lengths.Last().length;
            Assert.Greater(rest, 55f, "as long as in a swing");

            int from = lengths.Count;
            struck = true;
            input.PressAttack();
            for (int i = 0; i < 40 && player.CurrentMoveId == null; i++) yield return null;
            int brightest = 0;
            for (int i = 0; i < 30; i++) { brightest = Mathf.Max(brightest, hand.Trail.Dots); yield return null; }
            List<(string clip, float length, float room)> swing = lengths.Skip(from).SkipWhile(l => carried.Contains(l.clip)).ToList();
            Debug.Log("SHOULDER at rest " + rest + ", then " + string.Join(" ", swing.Take(12).Select(l => l.clip + " " + l.length.ToString("0.0"))));
            Assert.That(swing.First().length, Is.EqualTo(Mathf.Min(rest, swing.First().room)).Within(1f), "no jump in length; only the floor may cut it");
            Assert.Greater(brightest, 100, "but the swing itself shines");
        }

        private static byte[] Png(Color32[] pixels)
        {
            var sheet = new Texture2D(W, H, TextureFormat.RGB24, false);
            sheet.SetPixels32(pixels);
            byte[] bytes = sheet.EncodeToPNG();
            Object.Destroy(sheet);
            return bytes;
        }

        private static Vector3 Lab(Color32 c)
        {
            Color l = ((Color)c).linear;
            float F(float t) => t > 0.008856f ? Mathf.Pow(t, 1f / 3f) : 7.787f * t + 16f / 116f;
            float x = F((0.4124f * l.r + 0.3576f * l.g + 0.1805f * l.b) / 0.9505f), y = F(0.2126f * l.r + 0.7152f * l.g + 0.0722f * l.b), z = F((0.0193f * l.r + 0.1192f * l.g + 0.9505f * l.b) / 1.089f);
            return new Vector3(116f * y - 16f, 500f * (x - y), 200f * (y - z));
        }

        /// <summary>The same frame with and without the aura: this many pixels must differ so much that nobody overlooks them.</summary>
        [UnityTest, Timeout(600000)]
        public IEnumerator AnUntouchableBossIsStillClearToSee()
        {
            var lines = new List<string>();
            var weak = new List<string>();
            foreach (string id in BossIds.Standard.Append(BossIds.MainstreamMantis))
                foreach (bool reduced in new[] { false, true })
                {
                    if (!reduced) { yield return Enter(id); Middle(2f); yield return new WaitForSeconds(0.5f); }
                    else calm = new CalmOption();
                    typeof(BossController).GetProperty(nameof(BossController.State)).SetValue(boss, BossState.Dormant);
                    boss.enabled = true;
                    yield return new WaitForSeconds(1f);
                    ShieldFx shield = Object.FindFirstObjectByType<ShieldFx>();
                    Assert.IsTrue(shield.Active, id);
                    Vector2 middle = (Vector2)boss.transform.position + Vector2.up * 2.3f;
                    Color32[] with = null, without = null;
                    watch = () =>
                    {
                        if (with != null) return;
                        with = Shoot(middle);
                        SpriteRenderer[] parts = shield.GetComponentsInChildren<SpriteRenderer>().Where(r => r.enabled).ToArray();
                        foreach (SpriteRenderer r in parts) r.enabled = false;
                        without = Shoot(middle);
                        foreach (SpriteRenderer r in parts) r.enabled = true;
                    };
                    yield return null;
                    yield return null;
                    watch = null;
                    int clear = 0;
                    for (int i = 0; i < with.Length; i++) if ((Lab(with[i]) - Lab(without[i])).magnitude > 15f) clear++;
                    lines.Add(id + (reduced ? " reduced " : " ") + clear);
                    if (clear < 2000) weak.Add(lines.Last());
                    boss.enabled = false;
                    calm?.Dispose();
                    calm = null;
                    yield return new WaitForSeconds(0.2f);
                }
            Debug.Log("AURA pixels " + string.Join(", ", lines));
            Assert.IsEmpty(weak);
        }
    }
}
