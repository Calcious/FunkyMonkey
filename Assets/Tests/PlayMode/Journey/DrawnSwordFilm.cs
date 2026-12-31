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
    /// <summary>Photographs the drawn sword in the running game, one picture every 0.04 s, as strips in Logs/shots/sword. The log beside a strip says what every picture shows.</summary>
    [Explicit]
    public class DrawnSwordFilm
    {
        private const string Folder = "Logs/shots/sword/";
        private const int H = 136, Columns = 6, Scale = 2;
        private int W = 128;   // the effects of a flourish need all of his frame
        private string save;
        private System.Func<bool> usual;
        private PlayerController player;
        private ScriptedPlayerInput input;
        private KatanaInHand hand;
        /// <summary>Looks at every frame after everything has been put in place.</summary>
        [DefaultExecutionOrder(31000)]
        private sealed class Eye : MonoBehaviour
        {
            public System.Action Look;
            private void LateUpdate() => Look?.Invoke();
        }

        private Camera eye;
        private int frame;
        private RenderTexture target;
        private Texture2D page;
        private readonly List<Color32[]> pictures = new List<Color32[]>();
        private readonly List<string> log = new List<string>();

        [SetUp]
        public void SetUp()
        {
            usual = ShrineGathering.CanEnter;
            ShrineGathering.CanEnter = () => true;
            save = Path.Combine(Application.temporaryCachePath, "sword_film.json");
            if (File.Exists(save)) File.Delete(save);
            GameProgress.UseStore(new ProgressStore(save, save + ".none"));
            GameProgress.NewGame();
            foreach (string id in BossIds.Standard) GameProgress.RecordVictory(id);
            GameProgress.RememberGathering();
            W = 128;
            Directory.CreateDirectory(Folder);
        }

        [TearDown]
        public void TearDown()
        {
            Time.captureDeltaTime = 0f;
            Time.timeScale = 1f;
            if (eye != null) Object.DestroyImmediate(eye.gameObject);
            if (target != null) Object.DestroyImmediate(target);
            if (page != null) Object.DestroyImmediate(page);
            ShrineGathering.CanEnter = usual;
            GameProgress.UseStore(null);
            if (File.Exists(save)) File.Delete(save);
        }

        private IEnumerator Shrine(string katana, string outfit = null)
        {
            Assert.IsTrue(GameProgress.SetKatana(katana), katana);
            if (outfit != null) { GameProgress.SetOutfit(outfit); Assert.IsTrue(GameProgress.OwnsOutfit(outfit), outfit); }
            Time.captureDeltaTime = 0f;
            SceneManager.LoadScene("Hub");
            yield return null;
            yield return null;
            yield return Meet();
        }

        private IEnumerator Meet()
        {
            player = Object.FindFirstObjectByType<PlayerController>();
            player.Input = input = new ScriptedPlayerInput();
            hand = player.GetComponentInChildren<KatanaInHand>();
            Camera.main.aspect = 16f / 9f;
            yield return new WaitForSeconds(1f);
            Time.captureDeltaTime = Time.fixedDeltaTime;
            yield return null;
        }

        private void Shoot()
        {
            if (frame++ % 2 != 0) return;
            if (eye == null)
            {
                eye = new GameObject("Sword Camera").AddComponent<Camera>();
                target = new RenderTexture(W, H, 24);
                page = new Texture2D(W, H, TextureFormat.RGB24, false);
            }
            Camera cam = Camera.main;
            eye.CopyFrom(cam);
            eye.enabled = false;
            eye.transform.position = new Vector3(PixelMath.Snap(player.transform.position.x + 0.2f * player.Facing), PixelMath.Snap(player.transform.position.y + 1.7f), cam.transform.position.z);
            eye.orthographicSize = H / 64f;
            eye.targetTexture = target;
            eye.Render();
            RenderTexture.active = target;
            page.ReadPixels(new Rect(0, 0, W, H), 0, 0);
            RenderTexture.active = null;
            pictures.Add(page.GetPixels32());
            Vector2 tip = (hand.Point - (Vector2)player.transform.position) * 32f;
            log.Add($"{pictures.Count,3} {player.State,-9} {player.animator.Current,-20} {player.spriteRenderer.sprite.name,-28} out {player.SwordOut,-5} shown {hand.Shown,-5} bare {hand.Bare,-5} tip {tip.x,4:0} {tip.y,4:0}");
        }

        private Eye Open()
        {
            var looks = new GameObject("Eye").AddComponent<Eye>();
            looks.Look = Shoot;
            return looks;
        }

        private IEnumerator Roll(float seconds)
        {
            Eye looks = Open();
            for (int i = 0; i < Mathf.RoundToInt(seconds / Time.fixedDeltaTime); i++) yield return null;
            Object.DestroyImmediate(looks.gameObject);
        }

        private void Develop(string name)
        {
            int rows = (pictures.Count + Columns - 1) / Columns;
            var sheet = new Texture2D(Columns * W * Scale, rows * H * Scale, TextureFormat.RGB24, false);
            var pixels = new Color32[sheet.width * sheet.height];
            for (int n = 0; n < pictures.Count; n++)
                for (int y = 0; y < H * Scale; y++)
                    for (int x = 0; x < W * Scale; x++)
                        pixels[((rows - 1 - n / Columns) * H * Scale + y) * sheet.width + n % Columns * W * Scale + x] = x == 0 || y == 0 ? new Color32(255, 255, 255, 255) : pictures[n][y / Scale * W + x / Scale];
            sheet.SetPixels32(pixels);
            File.WriteAllBytes(Folder + name + ".png", sheet.EncodeToPNG());
            File.WriteAllLines(Folder + name + ".log", log);
            Object.DestroyImmediate(sheet);
            pictures.Clear();
            log.Clear();
        }

        [UnityTest, Timeout(300000)]
        public IEnumerator Flourishes([Values(KatanaIds.Funky, KatanaIds.Goat, KatanaIds.Hawk, KatanaIds.Crow, KatanaIds.Dub, KatanaIds.Rap, KatanaIds.Punk, KatanaIds.Owl, KatanaIds.Pop, KatanaIds.Mantis)] string katana)
        {
            if (katana == KatanaIds.Mantis) GameProgress.RecordVictory(BossIds.MainstreamMantis);
            W = 192;
            yield return Shrine(katana);
            input.PressSword();
            yield return Roll(1.7f);
            Develop("flourish_" + Katanas.Find(katana).Art);
            input.PressSword();
            yield return Roll(0.7f);
            Develop("sheathe_" + Katanas.Find(katana).Art);
        }

        [UnityTest, Timeout(300000)]
        public IEnumerator Carrying()
        {
            yield return Shrine(KatanaIds.Funky);
            input.PressSword();
            yield return new WaitForSeconds(2f);
            yield return Roll(0.6f);
            input.Move = Vector2.right;
            yield return Roll(0.6f);
            input.Move = Vector2.zero;
            yield return Roll(0.2f);
            input.PressJump();
            yield return Roll(0.3f);
            input.PressJump();
            yield return Roll(1.1f);
            Develop("carry_idle_run_jump_land");
            input.PressMoveTech();
            yield return Roll(0.7f);
            input.PressOffHand();
            yield return Roll(0.5f);
            player.Vitals.ReceiveHit(new DamageInfo { AttackId = "film", Team = Team.Boss, Amount = 5f, Direction = Vector2.left, Knockback = 3f });
            yield return Roll(0.6f);
            Develop("carry_dodge_throw_hurt");
        }

        /// <summary>Six pictures in every outfit: twice standing, twice running, twice in the air. The blade has to lie behind head and hat.</summary>
        [UnityTest, Timeout(600000)]
        public IEnumerator Outfits()
        {
            GameProgress.RecordVictory(BossIds.MainstreamMantis);
            foreach (string outfit in OutfitIds.All)
            {
                yield return Shrine(KatanaIds.Funky, outfit);
                input.PressSword();
                yield return new WaitForSeconds(2f);
                yield return Two();
                input.Move = Vector2.right;
                yield return new WaitForSeconds(0.3f);
                yield return Two();
                input.PressJump();
                yield return new WaitForSeconds(0.45f);
                yield return Two();
                input.Move = Vector2.zero;
            }
            Develop("carry_all_outfits");
        }

        private IEnumerator Two()
        {
            Eye looks = Open();
            int to = pictures.Count + 2;
            looks.Look = () => { if (pictures.Count < to) Shoot(); };
            while (pictures.Count < to - 1) yield return null;
            looks.Look = null;
            yield return new WaitForSeconds(0.2f);
            looks.Look = () => { if (pictures.Count < to) Shoot(); };
            while (pictures.Count < to) yield return null;
            Object.DestroyImmediate(looks.gameObject);
        }

        [UnityTest, Timeout(300000)]
        public IEnumerator Swings()
        {
            yield return Shrine(KatanaIds.Funky);
            input.PressAttack();
            yield return Roll(0.8f);
            Develop("swing_from_the_sheath");
            yield return new WaitForSeconds(1.5f);
            input.PressAttack();
            yield return Roll(0.8f);
            Develop("swing_from_the_hand");
            yield return new WaitForSeconds(1.5f);
            Eye looks = Open();
            for (int i = 0; i < 400 && player.CurrentMoveId != MoveIds.Execution; i++) { input.PressAttack(); yield return null; }
            Object.DestroyImmediate(looks.gameObject);
            Develop("combo");
            Assert.AreEqual(MoveIds.Execution, player.CurrentMoveId);
            yield return Roll(1.4f);
            Develop("execution");
        }

        [UnityTest, Timeout(300000)]
        public IEnumerator Victory([Values] bool bladeOut)
        {
            GameProgress.SetKatana(KatanaIds.Funky);
            UiServices.Navigation.RetryBoss(BossIds.EmoOwl);
            EncounterDirector director = null;
            for (float end = Time.realtimeSinceStartup + 40f; Time.realtimeSinceStartup < end && (director == null || director.State != EncounterState.Fighting); director = Object.FindFirstObjectByType<EncounterDirector>()) yield return null;
            director.boss.enabled = false;
            yield return Meet();
            if (bladeOut) input.PressSword();
            yield return new WaitForSeconds(2f);
            Assert.AreEqual(bladeOut, player.SwordOut);
            director.boss.enabled = true;
            player.Vitals.LeastHealth = 1f;
            while (director.State != EncounterState.Victory)
            {
                director.boss.ReceiveHit(new DamageInfo { Amount = 100000f, Source = player.gameObject, Team = Team.Player, AttackId = "film" });
                yield return null;
            }
            yield return Roll(2.4f);
            Develop(bladeOut ? "victory_blade_out" : "victory_blade_in");
        }
    }
}
