using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using FunkyMonkey.UI;

namespace FunkyMonkey.Tests
{
    /// <summary>
    /// Photographs the light behind the swings with all ten katanas, and the aura of every boss who cannot be hurt. Pictures land in Logs/shots/light,
    /// once in the size of the game's own pixels and once twice as large.
    /// </summary>
    [Explicit]
    public class LightFilm
    {
        private const string Folder = "Logs/shots/light/";
        private const float Step = 0.02f;
        private static readonly string[] Nine = BossIds.Standard.Append(BossIds.MainstreamMantis).ToArray();
        private string save;
        private PlayerController player;
        private ScriptedPlayerInput input;
        private BossController boss;
        private CalmOption calm;
        private Camera small;
        private RenderTexture target;
        private Texture2D page;
        private Eye eye;

        /// <summary>Looks at every frame after everything has been put in place.</summary>
        [DefaultExecutionOrder(31000)]
        private sealed class Eye : MonoBehaviour
        {
            public System.Action Look;
            private void LateUpdate() => Look?.Invoke();
        }

        [SetUp]
        public void SetUp()
        {
            save = Path.Combine(Application.temporaryCachePath, "light_film.json");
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
            if (eye != null) Object.Destroy(eye.gameObject);
            Forget();
            Time.timeScale = 1f;
            Time.captureDeltaTime = 0f;
            yield return EmptyStage.Clear();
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
        }

        private void Forget()
        {
            if (small != null) Object.Destroy(small.gameObject);
            if (target != null) Object.Destroy(target);
            if (page != null) Object.Destroy(page);
            small = null; target = null; page = null;
        }

        private Color32[] Shoot(Vector2 middle, int width, int height)
        {
            if (small == null || page.width != width || page.height != height) Forget();   // a new scene has taken the camera along
            if (page == null)
            {
                small = new GameObject("Light Camera").AddComponent<Camera>();
                target = new RenderTexture(width, height, 24);
                page = new Texture2D(width, height, TextureFormat.RGB24, false);
            }
            small.CopyFrom(Camera.main);
            small.enabled = false;
            small.transform.position = new Vector3(PixelMath.Snap(middle.x), PixelMath.Snap(middle.y), Camera.main.transform.position.z);
            small.orthographicSize = height / 64f;
            small.targetTexture = target;
            small.Render();
            RenderTexture.active = target;
            page.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            RenderTexture.active = null;
            small.targetTexture = null;
            return page.GetPixels32();
        }

        private static void Save(List<Color32[]> pictures, int w, int h, int columns, string name)
        {
            foreach (int scale in new[] { 1, 2 })
            {
                int rows = (pictures.Count + columns - 1) / columns;
                var sheet = new Texture2D(w * columns * scale, h * rows * scale, TextureFormat.RGB24, false);
                var pixels = new Color32[sheet.width * sheet.height];
                for (int n = 0; n < pictures.Count; n++)
                {
                    int left = n % columns * w * scale, low = (rows - 1 - n / columns) * h * scale;
                    for (int y = 0; y < h * scale; y++) for (int x = 0; x < w * scale; x++) pixels[(low + y) * sheet.width + left + x] = pictures[n][y / scale * w + x / scale];
                }
                sheet.SetPixels32(pixels);
                File.WriteAllBytes(Folder + name + "_" + scale + "x.png", sheet.EncodeToPNG());
                Object.Destroy(sheet);
            }
        }

        /// <summary>Rows: the katanas. Columns: four moments, 0.04 s apart, of Quick Draw, Rake, Banana Boogie and Funky Cyclone, from the first blow on.</summary>
        [UnityTest, Timeout(900000)]
        public IEnumerator Swings([Values(BossIds.EmoOwl, BossIds.BassPeacock, BossIds.MainstreamMantis)] string arena, [Values(false, true)] bool reduced)
        {
            if (reduced && arena != BossIds.EmoOwl) yield break;
            yield return Film(arena, Katanas.All, reduced, "swings_");
        }

        /// <summary>Four katanas are enough to judge a change.</summary>
        [UnityTest, Timeout(600000)]
        public IEnumerator Trial([Values(BossIds.EmoOwl, BossIds.BassPeacock, BossIds.MainstreamMantis)] string arena)
        {
            yield return Film(arena, new[] { KatanaIds.Funky, KatanaIds.Punk, KatanaIds.Hawk, KatanaIds.Rap }.Select(Katanas.Find), false, "trial_");
        }

        private IEnumerator Film(string arena, IEnumerable<Katana> katanas, bool reduced, string name)
        {
            const int w = 128, h = 112, moments = 4, moves = 4;
            if (reduced) calm = new CalmOption();
            yield return Enter(arena);
            var sheet = new List<Color32[]>();
            foreach (Katana katana in katanas)
            {
                var spot = new Vector3((boss.MinX + boss.MaxX) / 2f - 1.2f, boss.FloorY, 0f);
                player.transform.position = spot;
                player.GetComponent<Rigidbody2D>().position = spot;
                boss.MoveTo(new Vector2(spot.x + 30f, boss.Position.y), boss.arena);
                player.Face(1f);
                GameServices.WearKatana(katana.Id);
                Assert.That(player.SetLoadout(new ComboLoadout { moveIds = new[] { MoveIds.QuickDraw, MoveIds.Rake, MoveIds.BananaBoogie, MoveIds.FunkyCyclone, MoveIds.Execution } }, out string error), error);
                yield return new WaitForSeconds(1.2f);
                Time.captureDeltaTime = Step;
                int swing = 0, since = -1;
                void OnStarted(GameObject who, string id, ComboSlot slot) { if (who == player.gameObject) { swing++; since = -1; } }
                void OnActive(GameObject who, string id, Vector2 at, float facing) { if (who == player.gameObject && since < 0) since = 0; }
                GameEvents.PlayerAttackStarted += OnStarted;
                GameEvents.AttackActive += OnActive;
                eye = new GameObject("Light Eye").AddComponent<Eye>();
                int first = sheet.Count;
                eye.Look = () =>
                {
                    if (since < 0 || swing < 1 || swing > moves) return;
                    if (since % 2 == 0 && since / 2 < moments && sheet.Count < first + swing * moments)
                        sheet.Add(Shoot((Vector2)player.transform.position + new Vector2(0.3f, 1.35f), w, h));
                    since++;
                };
                for (int i = 0; i < 400 && (swing < 5); i++) { if (i % 3 == 0) input.PressAttack(); yield return null; }
                Object.Destroy(eye.gameObject);
                GameEvents.PlayerAttackStarted -= OnStarted;
                GameEvents.AttackActive -= OnActive;
                while (sheet.Count < first + moments * moves) sheet.Add(new Color32[w * h]);
                Time.captureDeltaTime = 0f;
                yield return new WaitForSeconds(1f);
            }
            Save(sheet, w, h, moments * moves, name + arena + (reduced ? "_reduced" : ""));
        }

        private void Put(BossState state)
        {
            typeof(BossController).GetProperty(nameof(BossController.State)).SetValue(boss, state);
            typeof(BossController).GetProperty(nameof(BossController.StateTime)).SetValue(boss, 0f);
            typeof(BossController).GetProperty(nameof(BossController.StateDuration)).SetValue(boss, 60f);
        }

        /// <summary>
        /// For every boss: open; untouchable with his dome, twice; untouchable in the change of an act, where some bosses show no dome; and with reduced flashing.
        /// The state is set from outside, so that all nine stand still.
        /// </summary>
        [UnityTest, Timeout(900000)]
        public IEnumerator Auras([Values(0, 1, 2)] int part)
        {
            const int w = 240, h = 176;
            var sheet = new List<Color32[]>();
            foreach (string id in Nine.Skip(part * 3).Take(3))
            {
                yield return Enter(id);
                var spot = new Vector3((boss.MinX + boss.MaxX) / 2f - 2.5f, boss.FloorY, 0f);
                player.transform.position = spot;
                player.GetComponent<Rigidbody2D>().position = spot;
                boss.MoveTo(new Vector2(spot.x + 3.5f, boss.Position.y), boss.arena);
                Vector2 middle = new Vector2(spot.x + 2.6f, boss.FloorY + 2.35f);
                yield return new WaitForSeconds(0.6f);
                sheet.Add(Shoot(middle, w, h));
                Put(BossState.Dormant);
                boss.enabled = true;
                yield return new WaitForSeconds(0.9f);
                sheet.Add(Shoot(middle, w, h));
                yield return new WaitForSeconds(0.6f);
                sheet.Add(Shoot(middle, w, h));
                boss.enabled = false;
                yield return new WaitForSeconds(1.2f);
                Put(BossState.PhaseTransition);
                boss.enabled = true;
                yield return new WaitForSeconds(0.5f);
                sheet.Add(Shoot(middle, w, h));
                boss.enabled = false;
                yield return new WaitForSeconds(1.2f);
                Put(BossState.Dormant);
                calm = new CalmOption();
                boss.enabled = true;
                yield return new WaitForSeconds(0.9f);
                sheet.Add(Shoot(middle, w, h));
                boss.enabled = false;
                calm.Dispose();
                calm = null;
                yield return new WaitForSeconds(0.3f);
            }
            Save(sheet, w, h, 5, "auras_" + part);
        }
    }
}
