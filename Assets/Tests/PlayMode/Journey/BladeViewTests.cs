using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using FunkyMonkey.UI;

namespace FunkyMonkey.Tests
{
    /// <summary>
    /// How well one sees the blade while Funky strikes, in numbers and pictures, for each look of BladeView; and that the looks change nothing but the picture.
    /// Pictures and tables land in Logs/shots/blade; Tools/TrailerForge puts them side by side.
    /// </summary>
    [Category("Quiet")]   // hitstop runs on real time, so the comparisons need every frame to keep its pace
    public class BladeViewTests
    {
        private const string Folder = "Logs/shots/blade/";
        private const int W = 192, H = 128;
        private const float Step = 0.02f;
        private static readonly BladeLook[] Looks = { BladeLook.Old, BladeLook.One, BladeLook.Two };
        private string save;
        private PlayerController player;
        private ScriptedPlayerInput input;
        private BossController boss;
        private Eye eye;
        private CalmOption calm;
        private readonly List<System.Action> release = new List<System.Action>();

        /// <summary>Looks at every frame after everything has been put in place.</summary>
        [DefaultExecutionOrder(31000)]
        private sealed class Eye : MonoBehaviour
        {
            public System.Action Look;
            private readonly System.Diagnostics.Stopwatch clock = new System.Diagnostics.Stopwatch();
            private double due;
            private void LateUpdate()
            {
                Look?.Invoke();
                // hitstop runs on real time: a frame has to last as long as it does for a player
                if (!clock.IsRunning) { clock.Start(); return; }
                due += Step;
                if (clock.Elapsed.TotalSeconds > due + 0.05) due = clock.Elapsed.TotalSeconds;
                while (clock.Elapsed.TotalSeconds < due) if (due - clock.Elapsed.TotalSeconds > 0.003) System.Threading.Thread.Sleep(1);
            }
        }

        private sealed class Seen { public float Time, Real; public string Move; public int Swing; public float Share = -1f, Open, Tip; public Color32[] Picture, Bare; public float[] Blade; public bool Out; }
        private sealed class Swing { public string Move; public float Began, Hit = -1f, Reach; public int HitFrame = -1; public readonly List<int> Blows = new List<int>(); public readonly List<float> Reaches = new List<float>(); }
        private sealed class Run { public readonly List<Seen> Frames = new List<Seen>(); public readonly List<Swing> Swings = new List<Swing>(); public readonly List<string> Log = new List<string>(); }

        [SetUp]
        public void SetUp()
        {
            save = Path.Combine(Application.temporaryCachePath, "blade_view.json");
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
            Drop();
            calm?.Dispose();
            calm = null;
            BladeView.Look = BladeView.InGame;
            Time.timeScale = 1f;
            Time.captureDeltaTime = 0f;
            yield return EmptyStage.Clear();
            GameProgress.UseStore(null);
            if (File.Exists(save)) File.Delete(save);
        }

        private void Drop()
        {
            foreach (System.Action a in release) a();
            release.Clear();
            if (eye != null) Object.Destroy(eye.gameObject);
            eye = null;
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
            player.CriticalRoll = player.EchoRoll = player.Flow.Roll = () => 0.99f;   // particles draw from the same dice, so luck stays out of the comparison
            player.RoutineRoll = () => routine;
            Time.captureDeltaTime = 1f / 60f;
        }

        // ---------------------------------------------------------------- pictures

        private Camera small;
        private RenderTexture target;
        private Texture2D page;
        private MaterialPropertyBlock block;

        private Color32[] Render(int layers, bool black)
        {
            Camera cam = Camera.main;
            if (small == null)
            {
                small = new GameObject("Blade Camera").AddComponent<Camera>();
                small.enabled = false;
                target = new RenderTexture(W, H, 24);
                page = new Texture2D(W, H, TextureFormat.RGB24, false);
                block = new MaterialPropertyBlock();
            }
            small.CopyFrom(cam);
            small.enabled = false;
            // like the camera of the game: he never leaves the picture, however high a move takes him
            small.transform.position = new Vector3(PixelMath.Snap(player.transform.position.x) + (player.CurrentMoveId == MoveIds.MicCheckRemix ? 3f : 0.5f), PixelMath.Snap(Mathf.Max(boss.FloorY + 1.7f, player.transform.position.y + 0.9f)), cam.transform.position.z);
            small.orthographicSize = H / 64f;
            small.targetTexture = target;
            if (black) { small.cullingMask = layers; small.clearFlags = CameraClearFlags.SolidColor; small.backgroundColor = Color.black; }
            small.Render();
            RenderTexture.active = target;
            page.ReadPixels(new Rect(0, 0, W, H), 0, 0);
            RenderTexture.active = null;
            small.targetTexture = null;
            return page.GetPixels32();
        }

        /// <summary>Share of the steel of the blade that nothing covers and that stands out from what is around it.</summary>
        private void Judge(Seen seen, KatanaInHand hand)
        {
            if (!hand.Shown || !hand.Bare) return;
            MeshRenderer picture = hand.Picture;
            int order = picture.sortingOrder, layer = picture.gameObject.layer;
            picture.GetPropertyBlock(block);
            Vector4 swing = block.GetVector("_Swing");
            block.SetVector("_Swing", new Vector4(swing.x, swing.y, swing.z, 1f));
            picture.SetPropertyBlock(block);
            picture.sortingOrder = 30000;
            Color32[] free = Render(0, false);
            block.SetFloat("_Mask", 1f);
            picture.SetPropertyBlock(block);
            picture.gameObject.layer = 31;
            Color32[] mask = Render(1 << 31, true);
            block.SetFloat("_Mask", 0f);
            block.SetVector("_Swing", swing);
            picture.SetPropertyBlock(block);
            picture.gameObject.layer = layer;
            picture.sortingOrder = order;

            seen.Blade = new float[Bins * Bins + 3];
            for (int i = 0; i < mask.Length; i++)
            {
                if (mask[i].g <= 128) continue;
                Color32 a = seen.Picture[i], b = free[i];
                if (Mathf.Abs(a.r - b.r) + Mathf.Abs(a.g - b.g) + Mathf.Abs(a.b - b.b) <= 24) Sort(seen.Blade, a);
            }
            var steel = new bool[W * H];
            var near = new bool[W * H];
            int all = 0, open = 0, clear = 0;
            for (int i = 0; i < steel.Length; i++) if (mask[i].r > 128) { steel[i] = true; all++; }
            if (all < 12) return;
            for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) if (steel[y * W + x])
                for (int b = -2; b <= 2; b++) for (int a = -2; a <= 2; a++) if (x + a >= 0 && x + a < W && y + b >= 0 && y + b < H) near[(y + b) * W + x + a] = true;
            for (int y = 0; y < H; y++) for (int x = 0; x < W; x++)
            {
                int i = y * W + x;
                if (!steel[i]) continue;
                Color32 is_ = seen.Picture[i], should = free[i];
                if (Mathf.Abs(is_.r - should.r) + Mathf.Abs(is_.g - should.g) + Mathf.Abs(is_.b - should.b) > 24) continue;
                open++;
                Vector3 around = Vector3.zero;
                int count = 0;
                for (int b = -6; b <= 6; b++) for (int a = -6; a <= 6; a++)
                {
                    int u = x + a, v = y + b;
                    if (u < 0 || v < 0 || u >= W || v >= H || near[v * W + u]) continue;
                    around += Lab(seen.Picture[v * W + u]);
                    count++;
                }
                if (count > 0 && (Lab(is_) - around / count).magnitude >= 25f) clear++;
            }
            seen.Open = open / (float)all;
            seen.Share = clear / (float)all;
        }

        private static Vector3 Lab(Color32 c)
        {
            Color l = ((Color)c).linear;
            float F(float t) => t > 0.008856f ? Mathf.Pow(t, 1f / 3f) : 7.787f * t + 16f / 116f;
            float x = F((0.4124f * l.r + 0.3576f * l.g + 0.1805f * l.b) / 0.9505f), y = F(0.2126f * l.r + 0.7152f * l.g + 0.0722f * l.b), z = F((0.0193f * l.r + 0.1192f * l.g + 0.9505f * l.b) / 1.089f);
            return new Vector3(116f * y - 16f, 500f * (x - y), 200f * (y - z));
        }

        private static void Save(Color32[] pixels, string name)
        {
            var sheet = new Texture2D(W, H, TextureFormat.RGB24, false);
            sheet.SetPixels32(pixels);
            File.WriteAllBytes(Folder + name + ".png", sheet.EncodeToPNG());
            Object.Destroy(sheet);
        }

        // ---------------------------------------------------------------- one combo

        private static string N(float v) => v.ToString("0.000", CultureInfo.InvariantCulture);

        /// <summary>The same buttons at the same moments of the game's own time. Nothing of the look can get into the log except by changing the rules.</summary>
        private IEnumerator Play(BladeLook look, string bossId, string katana, string[] moves, int presses, bool judge, Run run)
        {
            BladeView.Look = look;
            GameProgress.SetKatana(katana);
            yield return Enter(bossId);
            Assert.That(player.SetLoadout(new ComboLoadout { moveIds = (string[])moves.Clone() }, out string error), error);
            Vector3 spot = Place();
            yield return new WaitForSeconds(1.5f);
            // physics steps every 0.02 s, a frame lasts 1/60 s: begin in the middle between two of them
            Time.captureDeltaTime = 0.03f - (Time.time - Time.fixedTime);
            yield return null;
            Time.captureDeltaTime = Time.fixedDeltaTime;   // from here one step for every frame
            yield return null;
            Random.InitState(7);

            float zero = Time.fixedTime, real = 0f;
            int started = 0;
            Rigidbody2D rigid = player.GetComponent<Rigidbody2D>();   // the picture slides between two steps, the body does not
            KatanaInHand hand = player.spriteRenderer.GetComponent<KatanaInHand>();
            void Write(string what) => run.Log.Add(N(Time.fixedTime - zero) + " " + what + " at " + N(rigid.position.x - spot.x) + " " + N(rigid.position.y - spot.y));
            void OnStarted(GameObject who, string id, ComboSlot slot) { if (who != player.gameObject) return; started++; run.Swings.Add(new Swing { Move = id, Began = Time.fixedTime - zero }); Write("start " + id + " " + slot); }
            void OnActive(GameObject who, string id, Vector2 at, float facing)
            {
                if (who != player.gameObject || run.Swings.Count == 0) return;
                Write("strike " + id + " " + N(at.x - spot.x) + " " + N(at.y - spot.y));
                Swing s = run.Swings[run.Swings.Count - 1];
                MoveDefinition m = player.library.Find(id);
                if (m != null) { HitWindow w = m.hits[Mathf.Min(s.Blows.Count, m.hits.Count - 1)]; s.Reaches.Add((w.offset.x + w.size.x / 2f) * 32f); }
                s.Blows.Add(run.Frames.Count);
                if (s.Hit < 0f) { s.Hit = Time.fixedTime - zero; s.HitFrame = run.Frames.Count; if (m != null) s.Reach = m.hits[0].offset.x + m.hits[0].size.x / 2f; }
            }
            void OnHit(DamageInfo hit, HitOutcome outcome, GameObject who) { if (hit.Team == Team.Player) Write("hit " + hit.AttackId + " " + outcome + " damage " + N(hit.Amount) + " hitstop " + N(hit.Hitstop) + " boss " + N(boss.transform.position.x - spot.x)); }
            GameEvents.PlayerAttackStarted += OnStarted; release.Add(() => GameEvents.PlayerAttackStarted -= OnStarted);
            GameEvents.AttackActive += OnActive; release.Add(() => GameEvents.AttackActive -= OnActive);
            GameEvents.HitResolved += OnHit; release.Add(() => GameEvents.HitResolved -= OnHit);
            eye = new GameObject("Blade Eye").AddComponent<Eye>();
            string last = "";
            eye.Look = () =>
            {
                var seen = new Seen { Time = Time.fixedTime - zero, Real = real += Step, Swing = run.Swings.Count - 1, Move = player.CurrentMoveId };
                seen.Tip = hand.Bare ? hand.Point.x - player.transform.position.x : 0f;
                seen.Out = hand.Bare;
                if (judge) { seen.Picture = Render(0, false); Judge(seen, hand); if (undressed) seen.Bare = Undress(); if (painted != null && run.Swings.Count == 2) Paint(seen); }
                run.Frames.Add(seen);
                string place = N(rigid.position.x - spot.x) + " " + N(rigid.position.y - spot.y) + " " + player.State;
                if (Time.deltaTime > 0f && place != last) run.Log.Add(N(Time.fixedTime - zero) + " place " + place);
                last = place;
            };
            float after = 0f, nextPress = 0f;
            for (int i = 0; i < 700 && after < 0.6f; i++)
            {
                float t = Time.fixedTime - zero;
                if (started < presses && t >= nextPress) { input.PressAttack(); nextPress = t + 0.049f; }
                if (started >= presses && player.CurrentMoveId == null) after += Time.deltaTime;
                yield return null;
            }
            Drop();
            Time.captureDeltaTime = 0f;
            run.Log.Add(N(0f) + " end at " + N(rigid.position.x - spot.x));
        }

        /// <summary>What one looks at in a swing: the blow, a moment later, and the pose at the end.</summary>
        private static readonly (string name, float after)[] Moments = { ("hit", 0f), ("after", 0.05f), ("end", 0.09f) };

        private static void Tell(Run run, string name, List<string> table)
        {
            for (int s = 0; s < run.Swings.Count; s++)
            {
                Swing swing = run.Swings[s];
                if (swing.HitFrame < 0) continue;
                List<Seen> own = run.Frames.Where(f => f.Swing == s).ToList();
                float until = s + 1 < run.Swings.Count ? run.Swings[s + 1].Began : swing.Hit + 0.5f;
                List<Seen> strike = own.Where(f => f.Time >= swing.Hit - 0.0001f && f.Time <= swing.Hit + 0.05f).ToList();
                float hit = strike.Count == 0 ? 0f : strike.Average(f => Mathf.Max(0f, f.Share)), open = strike.Count == 0 ? 0f : strike.Average(f => f.Open);
                int clear = own.Count(f => f.Share >= 0.5f && f.Time < until), seen = own.Count(f => f.Time < until);
                float tip = strike.Count == 0 ? 0f : strike.Max(f => f.Tip);
                table.Add(string.Join(";", name, s, swing.Move, N(hit), N(open), Mathf.RoundToInt(clear * 1000f * Step), Mathf.RoundToInt(seen * 1000f * Step), Mathf.RoundToInt(tip * 32f), Mathf.RoundToInt(swing.Reach * 32f)));
                foreach ((string moment, float later) in Moments)
                {
                    Seen best = own.Where(f => f.Picture != null).OrderBy(f => Mathf.Abs(f.Time - swing.Hit - later)).FirstOrDefault();
                    if (best != null) Save(best.Picture, name + "_" + s + "_" + moment);
                }
            }
        }

        private static readonly string[] Own = { MoveIds.QuickDraw, MoveIds.Rake, MoveIds.BananaBoogie, MoveIds.FunkyCyclone, MoveIds.Execution };
        /// <summary>Hawk, hawk, rat, flamingo, and Funky's own finish: the same colours as one of the katanas, and colours that clash.</summary>
        private static readonly string[] Mixed = { MoveIds.LaserDrawRemix, MoveIds.NeonCrossRemix, MoveIds.DumpsterDiveRemix, MoveIds.StarSpinRemix, MoveIds.Execution };
        private static readonly string[] Three = { KatanaIds.Funky, KatanaIds.Hawk, KatanaIds.Punk };

        private IEnumerator Compare(string arena, string katana, string[] moves, string tag, List<string> table)
        {
            var runs = new List<Run>();
            foreach (BladeLook look in Looks)
            {
                var run = new Run();
                yield return Play(look, arena, katana, moves, 5, true, run);
                string name = tag + "_" + Katanas.Find(katana).Art + "_" + (int)look;
                File.WriteAllLines(Folder + name + ".log", run.Log);
                Tell(run, name, table);
                foreach (Seen f in run.Frames) f.Picture = null;
                runs.Add(run);
            }
            Assert.That(runs[0].Log.Count(l => l.Contains(" hit ")), Is.GreaterThan(3), "the combo meets the boss");
            foreach (Run run in runs.Skip(1)) CollectionAssert.AreEqual(runs[0].Log, run.Log, tag + " " + katana + ": a look must not change the fight");
        }

        [UnityTest, Timeout(900000)]
        public IEnumerator HisOwnMoves([Values(0, 1, 2)] int katana)
        {
            var table = new List<string>();
            yield return Compare(BossIds.EmoOwl, Three[katana], Own, "own", table);
            File.WriteAllLines(Folder + "table_own_" + katana + ".txt", table);
        }

        [UnityTest, Timeout(900000)]
        public IEnumerator SameAndClashingColours([Values(0, 1, 2)] int katana)
        {
            var table = new List<string>();
            yield return Compare(BossIds.ElectroPopFlamingo, Three[katana], Mixed, "mixed", table);
            File.WriteAllLines(Folder + "table_mixed_" + katana + ".txt", table);
        }

        /// <summary>One move of every master, all in the second place of the combo.</summary>
        private static readonly string[] Masters = { MoveIds.Rake, MoveIds.IronCleaveRemix, MoveIds.NeonCrossRemix, MoveIds.FeedbackRemix, MoveIds.SubwooferSwingRemix, MoveIds.FlowStateRemix, MoveIds.GnawRemix, MoveIds.FallingFeatherRemix, MoveIds.FlashDanceRemix, MoveIds.FinePrintRemix };

        /// <summary>The slash still tells the move: by the colours of its effects alone every move is found again among the ten of 0.15.</summary>
        [UnityTest, Timeout(900000)]
        public IEnumerator EverySlashStillNamesItsMaster()
        {
            var table = new List<string>();
            var colours = new Dictionary<BladeLook, List<float[]>>();
            foreach (BladeLook look in Looks)
            {
                colours[look] = new List<float[]>();
                for (int m = 0; m < Masters.Length; m++)
                {
                    var run = new Run();
                    var moves = (string[])Own.Clone();
                    moves[1] = Masters[m];
                    painted = new float[Bins * Bins + 3];
                    yield return Play(look, BossIds.EmoOwl, KatanaIds.Hawk, moves, 2, true, run);
                    colours[look].Add(painted);
                    painted = null;
                    Tell(run, "masters_" + m + "_" + (int)look, table);
                }
            }
            File.WriteAllLines(Folder + "table_masters.txt", table);
            var lines = new List<string>();
            var lost = new List<string>();
            foreach (BladeLook look in Looks.Skip(1))
                for (int m = 0; m < Masters.Length; m++)
                {
                    float[] far = Enumerable.Range(0, Masters.Length).Select(o => Apart(colours[look][m], colours[BladeLook.Old][o])).ToArray();
                    int nearest = System.Array.IndexOf(far, far.Min());
                    lines.Add($"{look} {Masters[m]}: to itself {N(far[m])}, nearest other {N(far.Where((f, i) => i != m).Min())}, found {Masters[nearest]}");
                    if (nearest != m) lost.Add(look + " " + Masters[m] + " looks like " + Masters[nearest]);
                }
            File.WriteAllLines(Folder + "masters.txt", lines);
            Assert.IsEmpty(lost);
        }

        private const int Bins = 9;
        private float[] painted;

        /// <summary>Adds the colours of all effects of the move in this frame: what changes in the picture when they are away.</summary>
        private void Paint(Seen seen)
        {
            var away = new List<SpriteRenderer>();
            foreach (SpriteFx fx in Object.FindObjectsByType<SpriteFx>(FindObjectsSortMode.None))
                foreach (SpriteRenderer r in fx.GetComponentsInChildren<SpriteRenderer>())
                    if (r.enabled && (r.sortingOrder == FxOrder.Slash || r.sortingOrder == FxOrder.UnderFunky)) { r.enabled = false; away.Add(r); }
            if (away.Count == 0) return;
            Color32[] without = Render(0, false);
            foreach (SpriteRenderer r in away) r.enabled = true;
            for (int i = 0; i < without.Length; i++)
            {
                Color32 a = seen.Picture[i], b = without[i];
                if (Mathf.Abs(a.r - b.r) + Mathf.Abs(a.g - b.g) + Mathf.Abs(a.b - b.b) < 40) continue;
                Sort(painted, a);
            }
        }

        private static void Sort(float[] bins, Color32 colour)
        {
            Vector3 lab = Lab(colour);
            if (new Vector2(lab.y, lab.z).magnitude < 14f) { bins[Bins * Bins + (lab.x > 70f ? 2 : lab.x > 35f ? 1 : 0)]++; return; }
            int u = Mathf.Clamp(Mathf.FloorToInt((lab.y + 100f) / 200f * Bins), 0, Bins - 1), v = Mathf.Clamp(Mathf.FloorToInt((lab.z + 100f) / 200f * Bins), 0, Bins - 1);
            bins[v * Bins + u]++;
        }

        /// <summary>0: the same mix of colours, 1: none in common.</summary>
        private static float Apart(float[] a, float[] b)
        {
            float x = Mathf.Max(1f, a.Sum()), y = Mathf.Max(1f, b.Sum()), sum = 0f;
            for (int i = 0; i < a.Length; i++) sum += Mathf.Abs(a[i] / x - b[i] / y);
            return sum / 2f;
        }

        // ---------------------------------------------------------------- all moves, all katanas, all outfits

        private static readonly string[] AllKatanas = Katanas.All.Select(k => k.Id).ToArray();
        private float routine;
        private bool undressed;

        /// <summary>The same picture without any effect: does his hand hold the sword?</summary>
        private Color32[] Undress()
        {
            var away = new List<Renderer>();
            foreach (Renderer r in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None))
                if (r.enabled && (r is ParticleSystemRenderer || r.sortingOrder >= FxOrder.UnderFunky && r.GetComponentInParent<SpriteFx>() != null)) { r.enabled = false; away.Add(r); }
            Color32[] picture = Render(0, false);
            foreach (Renderer r in away) r.enabled = true;
            return picture;
        }

        private static readonly Dictionary<string, float[]> own = new Dictionary<string, float[]>();

        /// <summary>Colours of the blade in the two pictures of a katana, half and half: the large one on the wheel and the small one in his hand.</summary>
        private static float[] OfPictures(string art)
        {
            if (own.TryGetValue(art, out float[] known)) return known;
            var both = new float[Bins * Bins + 3];
            foreach ((string file, float from) in new[] { ("big_" + art, 0.34f), ("Resources/Katanas/sword_" + art, 0.33f) })
            {
                var picture = new Texture2D(2, 2);
                picture.LoadImage(File.ReadAllBytes("Assets/Art/Katanas/" + file + ".png"));
                var bins = new float[Bins * Bins + 3];
                Color32[] pixels = picture.GetPixels32();
                for (int i = 0; i < pixels.Length; i++) if (pixels[i].a > 200 && i % picture.width > picture.width * from) Sort(bins, pixels[i]);
                float all = bins.Sum();
                for (int i = 0; i < bins.Length; i++) both[i] += bins[i] / all * 1000f;
                Object.Destroy(picture);
            }
            return own[art] = both;
        }

        private static string Colours(float[] seen, out string nearest)
        {
            string[] arts = AllKatanas.Select(k => Katanas.Find(k).Art).ToArray();
            float[] far = arts.Select(a => Apart(seen, OfPictures(a))).ToArray();
            nearest = arts[System.Array.IndexOf(far, far.Min())];
            return string.Join(" ", arts.Select((a, i) => a + " " + N(far[i])));
        }

        private static float[] Together(IEnumerable<Seen> frames)
        {
            var sum = new float[Bins * Bins + 3];
            foreach (Seen f in frames) if (f.Blade != null) for (int i = 0; i < sum.Length; i++) sum[i] += f.Blade[i];
            return sum;
        }

        [UnityTest, Timeout(900000)]
        public IEnumerator EveryKatanaIsItself()
        {
            var lines = new List<string>();
            var lost = new List<string>();
            foreach (string id in AllKatanas)
            {
                string art = Katanas.Find(id).Art;
                var run = new Run();
                yield return Play(BladeLook.Two, BossIds.EmoOwl, id, Own, 5, true, run);
                Tell(run, "ten_" + art, new List<string>());
                string all = Colours(Together(run.Frames), out string nearest);
                lines.Add(art + " looks like " + nearest + ": " + all);
                if (nearest != art) lost.Add(art + " looks like " + nearest);
            }
            File.WriteAllLines(Folder + "katanas.txt", lines);
            Assert.IsEmpty(lost);
        }

        // The pass mark, a little under the weakest move of 0.16 (Moonlit Lament with the black Last Quill in the violet arena). At the first and at every other blow this share of the blade is uncovered and stands out, and the blade is clear for this share of the swing.
        private const float First = 0.6f, Blow = 0.4f, Clear = 0.45f;
        /// <summary>So many pixels the point may lie past the hit area of a blow, if it did not lie further in 0.15 already.</summary>
        private const float Beyond = 18f;
        /// <summary>The effect of Mic Check, which 0.15 drew with its own sword, ends here (0.8 units in front of him and 192 pixels).</summary>
        private const float MicPoint = 0.8f * 32f + 192f;
        /// <summary>By design no sword is out at (some of) their blows: he throws a cracker, or the cut opens when the sword is home again.</summary>
        private static readonly string[] Bladeless = { MoveIds.AnarchyRemix, MoveIds.SilentWingRemix, MoveIds.FinalGoodbyeRemix };

        /// <summary>Eleven sets of five moves and the two other routines of Freestyle, each set with another katana and another outfit, against 0.15.</summary>
        [UnityTest, Timeout(900000)]
        public IEnumerator EveryMoveShowsTheBlade([NUnit.Framework.Range(0, 12)] int set)
        {
            int five = set < 11 ? set : 5;
            routine = set < 11 ? 0f : set == 11 ? 0.5f : 0.99f;
            string[] moves = MoveIds.All.Skip(five * 5).Take(5).ToArray();
            string katana = AllKatanas[set % AllKatanas.Length];
            GameProgress.SetOutfit(OutfitIds.All[set % OutfitIds.All.Length]);
            Assert.That(GameProgress.Outfit, Is.EqualTo(OutfitIds.All[set % OutfitIds.All.Length]));
            undressed = true;
            var table = new List<string>();
            var runs = new List<Run>();
            foreach (BladeLook look in new[] { BladeLook.Old, BladeLook.Two })
            {
                var run = new Run();
                yield return Play(look, BossIds.EmoOwl, katana, moves, 5, true, run);
                string name = "all_" + set.ToString("00") + "_" + (int)look;
                File.WriteAllLines(Folder + name + ".log", run.Log);
                Tell(run, name, table);
                runs.Add(run);
            }
            var weak = new List<string>();
            string mine = Katanas.Find(katana).Art;
            Run now = runs[1];
            for (int s = 0; s < now.Swings.Count; s++)
            {
                Swing swing = now.Swings[s];
                string row = "blows", points = "points";
                foreach (int at in swing.Blows)
                {
                    List<Seen> strike = now.Frames.Skip(at).Take(3).ToList();
                    bool drawn = strike.Any(f => f.Out);
                    float share = strike.Average(f => Mathf.Max(0f, f.Share));
                    row += drawn ? " " + N(share) : " no sword";
                    int b = swing.Blows.IndexOf(at);
                    float past = strike.Max(f => f.Tip) * 32f - swing.Reaches[b];
                    float before = (swing.Move == MoveIds.MicCheckRemix ? MicPoint : runs[0].Frames.Skip(runs[0].Swings[s].Blows[b]).Take(3).Max(f => f.Tip) * 32f) - swing.Reaches[b];
                    points += " " + past.ToString("0") + "/" + before.ToString("0");
                    if (past > Mathf.Max(Beyond, before) + 1f) weak.Add(swing.Move + ": the point lies " + past.ToString("0") + " pixels past the hit, in 0.15 " + before.ToString("0"));
                    if (drawn ? share < (at == swing.HitFrame ? First : Blow) : !Bladeless.Contains(swing.Move)) weak.Add(swing.Move + ": blow at " + N(now.Frames[at].Time) + " shows " + N(share));
                }
                Colours(Together(now.Frames.Where(f => f.Swing == s)), out string nearest);
                float until = s + 1 < now.Swings.Count ? now.Swings[s + 1].Began : swing.Hit + 0.5f;
                List<Seen> during = now.Frames.Where(f => f.Swing == s && f.Time < until).ToList();
                float clear = during.Count(f => f.Share >= 0.5f) / (float)Mathf.Max(1, during.Count);
                if (clear < Clear && swing.Move != MoveIds.AnarchyRemix) weak.Add(swing.Move + ": clear for " + N(clear) + " of its time");
                if (nearest != mine && swing.Move != MoveIds.AnarchyRemix) weak.Add(swing.Move + ": the colours of " + mine + " look like " + nearest);
                table.Add("all_" + set.ToString("00") + "_2;" + s + ";" + swing.Move + ";" + row + ";" + Katanas.Find(katana).Art + " looks like " + nearest + ";" + points);
                if (swing.HitFrame >= 0 && now.Frames[swing.HitFrame].Bare != null) Save(now.Frames[swing.HitFrame].Bare, "all_" + set.ToString("00") + "_2_" + s + "_bare");
            }
            File.WriteAllLines(Folder + "table_all_" + set.ToString("00") + ".txt", table);
            undressed = false;
            CollectionAssert.AreEqual(runs[0].Log, now.Log, "the look must not change the fight");
            Assert.IsEmpty(weak);
            Assert.That(now.Swings.Count, Is.GreaterThanOrEqualTo(5));
        }

        [UnityTest, Timeout(300000)]
        public IEnumerator ReducedFlashingIsCalmer()
        {
            calm = new CalmOption();
            var table = new List<string>();
            var run = new Run();
            yield return Play(BladeLook.Two, BossIds.EmoOwl, KatanaIds.Hawk, Own, 5, true, run);
            Tell(run, "calm_hawk_2", table);
            File.WriteAllLines(Folder + "table_calm.txt", table);
        }

        /// <summary>For the owner's film. Not part of the usual runs.</summary>
        [UnityTest, Explicit, Category("Trailer"), Timeout(900000)]
        public IEnumerator Film([Values(0, 2, 3)] int look)
        {
            BladeView.Look = Looks[Mathf.Min(look, 2)];   // 3: the look of the game with reduced flashing
            if (look == 3) calm = new CalmOption();
            foreach (string[] moves in new[] { Own, Mixed })
            {
                GameProgress.SetKatana(moves == Own ? KatanaIds.Hawk : KatanaIds.Punk);
                yield return Enter(BossIds.EmoOwl);
                Time.captureDeltaTime = 0f;
                Assert.That(player.SetLoadout(new ComboLoadout { moveIds = (string[])moves.Clone() }, out string error), error);
                Place();
                yield return new WaitForSeconds(1.5f);
                float half = Trailer.FilmRecorder.Height / 6f / 2f / PixelMath.PixelsPerUnit;
                var middle = new Vector2(player.transform.position.x + 1.3f, boss.FloorY + half - 0.7f);
                int started = 0;
                void OnStarted(GameObject who, string id, ComboSlot slot) { if (who == player.gameObject) started++; }
                GameEvents.PlayerAttackStarted += OnStarted;
                release.Add(() => GameEvents.PlayerAttackStarted -= OnStarted);
                Trailer.FilmRecorder film = Trailer.FilmRecorder.Begin("blade_" + (moves == Own ? "own_" : "mixed_") + look, false, 6, () => middle);
                for (int i = 0; i < 20; i++) yield return null;
                for (int i = 0; i < 600 && started < 5; i++) { if (i % 3 == 0) input.PressAttack(); yield return null; }
                for (int i = 0; i < 100; i++) yield return null;
                film.End();
                Drop();
                yield return null;
            }
        }

        private Vector3 Place()
        {
            var spot = new Vector3((boss.MinX + boss.MaxX) / 2f - 1.2f, boss.FloorY, 0f);
            player.transform.position = spot;
            player.GetComponent<Rigidbody2D>().position = spot;
            boss.MoveTo(new Vector2(spot.x + 2.3f, boss.Position.y), boss.arena);
            player.Face(1f);
            return spot;
        }
    }
}
