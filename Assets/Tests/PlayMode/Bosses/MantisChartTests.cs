using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace FunkyMonkey.Tests.BossPlay
{
    /// <summary>Act 6 with the real Funky, the real boss and real physics, in a room built here.</summary>
    public class MantisChartTests
    {
        private const string Art = "Assets/Art/Environments/main_chart/", Him = "Assets/Art/Characters/mantis/mantis_";
        private readonly List<Object> owned = new List<Object>();
        private MainstreamMantisBoss mantis;
        private MantisChart chart;
        private PlayerController player;
        private ScriptedPlayerInput input;
        private float hurt;
        private int blows;

        private static IEnumerable<string> Techs => new[]
        {
            MoveTechIds.Dodge, MoveTechIds.IronGuard, MoveTechIds.PhaseShift, MoveTechIds.ShoulderRush, MoveTechIds.Parry, MoveTechIds.Scurry, MoveTechIds.ShadowGlide, MoveTechIds.SpotlightStep, MoveTechIds.BassLeap
        };

        [SetUp]
        public void SetUp()
        {
            SharedState.DropTestHandlers();
            UnityEngine.SceneManagement.Scene left = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            if (left.path.StartsWith("Assets/Scenes")) foreach (GameObject root in left.GetRootGameObjects()) Object.DestroyImmediate(root);
            Time.captureDeltaTime = 1f / 60f;
            Solid("Floor", new Vector2(13f, -1.25f), new Vector2(28f, 2.5f));
            Solid("Wall left", new Vector2(-0.5f, 15f), new Vector2(1f, 34f));
            Solid("Wall right", new Vector2(26.5f, 15f), new Vector2(1f, 34f));

            var arena = Make("Arena").AddComponent<BossArena>();
            arena.minX = 0f;
            arena.maxX = 26f;
            GameObject funky = Make("Funky");
            funky.tag = "Player";
            funky.transform.position = new Vector3(2.5f, 0.02f);
            player = PlayerFactory.Configure(funky, null, Anims("Assets/Art/Characters/funky/funky.asset"));
            player.CriticalRoll = player.EchoRoll = () => 1f;
            player.RemixCinematics = false;
            player.Input = input = new ScriptedPlayerInput();
            hurt = 0f;
            blows = 0;
            player.Vitals.Damaged += hit => { hurt += hit.Amount; blows++; };

            var definition = ScriptableObject.CreateInstance<BossDefinition>();
            MainstreamMantisContent.Fill(definition);
            definition.idleSeconds = 30f;
            owned.Add(definition);
            GameObject him = Make("Mantis");
            him.transform.position = new Vector3(20f, 0f);
            mantis = (MainstreamMantisBoss)BossFactory.Configure(him, definition, HisAnims());
            mantis.arena = arena;
            mantis.seed = 11;
            chart = MantisChart.Assemble(Make("Stage").transform, Vector2.zero, Pictures());
            mantis.chart = chart;
        }

        [TearDown]
        public void TearDown()
        {
            Time.captureDeltaTime = 0f;
            Time.timeScale = 1f;
            foreach (Object o in owned) if (o != null) Object.DestroyImmediate(o);
            owned.Clear();
            SharedState.DropTestHandlers();
        }

        // ---------------------------------------------------------------- the room

        private GameObject Make(string name)
        {
            var go = new GameObject(name);
            owned.Add(go);
            return go;
        }

        private void Solid(string name, Vector2 at, Vector2 size)
        {
            GameObject go = Make(name);
            go.layer = BossHits.GroundLayer;
            go.transform.position = at;
            go.AddComponent<BoxCollider2D>().size = size;
        }

        private static SpriteAnimSet Anims(string path)
        {
#if UNITY_EDITOR
            return UnityEditor.AssetDatabase.LoadAssetAtPath<SpriteAnimSet>(path);
#else
            return null;
#endif
        }

        private Sprite[] Strip(string path, int frames, Vector2 pivot)
        {
#if UNITY_EDITOR
            var sheet = UnityEditor.AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            Assert.IsNotNull(sheet, path);
            float width = sheet.width / (float)frames;
            return Enumerable.Range(0, frames).Select(i => { Sprite s = Sprite.Create(sheet, new Rect(i * width, 0f, width, sheet.height), pivot, 32f); owned.Add(s); return s; }).ToArray();
#else
            return new Sprite[0];
#endif
        }

        private MantisChartArt Pictures() => new MantisChartArt
        {
            body = Strip(Art + "bar_body.png", 8, new Vector2(0.5f, 1f)), cap = Strip(Art + "bar_cap.png", 8, new Vector2(0.5f, 0.8f)), capLit = Strip(Art + "bar_cap_lit.png", 8, new Vector2(0.5f, 0.8f)),
            capLitDown = Strip(Art + "bar_cap_lit_down.png", 8, new Vector2(0.5f, 0.8f)),
            plate = Strip(Art + "plate.png", 8, new Vector2(0.5f, 0.5f)), marker = Strip(Art + "marker.png", 8, new Vector2(0.5f, 0.5f))
        };

        private SpriteAnimSet HisAnims()
        {
            var set = ScriptableObject.CreateInstance<SpriteAnimSet>();
            owned.Add(set);
            void Add(string name, int frames, float fps, bool loop) =>
                set.clips.Add(new SpriteClip { name = name, fps = fps, loop = loop, frames = Strip(Him + name + ".png", frames, new Vector2(0.5f, 8f / 176f)) });
            Add("idle", 20, 9f, true);
            Add("phase", 20, 16f, false);
            Add("throne", 20, 10f, true);
            Add("throne_hit", 14, 20f, false);
            Add("throne_fall", 14, 16f, false);
            Add("tumble", 12, 16f, true);
            return set;
        }

        private void Backdrop()
        {
            var cam = Make("Camera");
            cam.tag = "MainCamera";
            var lens = cam.AddComponent<Camera>();
            lens.orthographic = true;
            lens.orthographicSize = 5.625f;
            lens.aspect = 16f / 9f;
            lens.clearFlags = CameraClearFlags.SolidColor;
            lens.backgroundColor = Palette.Ink;
            cam.transform.position = new Vector3(10f, 3.6f, -10f);
            var view = cam.AddComponent<ArenaCamera>();
            view.target = player.transform;
            view.boss = mantis.transform;
            view.arenaBounds = Rect.MinMaxRect(0f, -2f, 26f, 10f);
            view.SetEncounterState(EncounterState.Fighting);
            void Layer(string file, int order) => Picture(file, new Vector2(-1f, -2.5f), Vector2.zero, order);
            Layer("room", -100);
            Layer("rails", -80);
            Layer("near", -40);
            Layer("ground", -5);
            Picture("edge_wall", new Vector2(-0.4f, -2.5f), new Vector2(0.5f, 0f), 20);
            Picture("edge_wall", new Vector2(26.4f, -2.5f), new Vector2(0.5f, 0f), 20).flipX = true;
        }

        private SpriteRenderer Picture(string file, Vector2 at, Vector2 pivot, int order)
        {
            GameObject go = Make(file);
            go.transform.position = at;
            var r = go.AddComponent<SpriteRenderer>();
            r.sprite = Strip(Art + file + ".png", 1, pivot)[0];
            r.sortingOrder = order;
            return r;
        }

        // ---------------------------------------------------------------- steps

        private HitOutcome Fell() => mantis.ReceiveHit(new DamageInfo { AttackId = "test", Team = Team.Player, Amount = 9000f });

        private IEnumerator Until(Func<bool> done, float limit, string what)
        {
            for (float t = 0f; t < limit && !done(); t += Time.fixedDeltaTime) { yield return new WaitForFixedUpdate(); Check(); }
            Assert.IsTrue(done(), "timed out: " + what);
        }

        private IEnumerator ToTheChart()
        {
            yield return new WaitForFixedUpdate();
            mantis.definition.transitionSeconds = 0.1f;
            mantis.StartFight();
            foreach (int act in new[] { 1, 2, 4, 5 })
            {
                yield return Until(() => mantis.Act == act && mantis.State != BossState.PhaseTransition, 8f, "act " + act);
                Fell();
            }
            mantis.definition.transitionSeconds = 1.4f;
            yield return Until(() => chart.IsShown, 5f, "the chart");
            player.Vitals.RefillForEncounter();
            hurt = 0f;
            blows = 0;
        }

        private float Feet => player.bodyCollider.bounds.min.y;

        /// <summary>At every moment: inside the arena, over the floor, in no bar.</summary>
        private void Check()
        {
            Bounds b = player.bodyCollider.bounds;
            Assert.That(b.center.x, Is.InRange(0.3f, 25.7f), "inside the arena");
            Assert.That(b.min.y, Is.InRange(-0.12f, 13f), "over the floor");
            if (!chart.IsShown) return;
            for (int i = 0; i < 8; i++)
            {
                float overlap = Mathf.Min(b.max.x, chart.XOf(i) + 1.5f) - Mathf.Max(b.min.x, chart.XOf(i) - 1.5f);
                if (overlap > 0.3f) Assert.That(b.min.y, Is.GreaterThan(chart.Height(i) - 0.2f), $"not inside bar {i}, state {player.State}, x {b.center.x:0.00}");
            }
        }

        private int Column => MantisChartRules.ColumnAt(player.transform.position.x);
        private bool OnTop => Column == chart.Seat && Mathf.Abs(Feet - MantisChartRules.Top) < 0.3f;

        /// <summary>Runs to number one with nothing but the two normal jumps, as far as "reach" from its middle.</summary>
        private void Climb(float reach)
        {
            input.JumpHeld = true;
            float dx = chart.XOf(chart.Seat) - player.transform.position.x;
            int side = dx > 0f ? 1 : -1, next = Mathf.Clamp(Column + side, 0, 7);
            if (Mathf.Abs(dx) < reach) { input.Move = Vector2.zero; return; }
            input.Move = new Vector2(side, 0f);
            float wall = (chart.XOf(next) - side * 1.5f - player.transform.position.x) * side;
            if (player.IsGrounded && Column != chart.Seat && chart.Height(next) > Feet + 0.05f && wall < 1.3f) input.PressJump();
            else if (!player.IsGrounded && player.GetComponent<Rigidbody2D>().linearVelocity.y < 3f && Mathf.Max(chart.Height(next), chart.Height(Column)) > Feet) input.PressJump();
        }

        /// <summary>Not at every step: a refill also takes back what he has thrown.</summary>
        private void KeepAlive() { if (player.Vitals.Health < 40f) player.Vitals.RefillForEncounter(); }

        private void FaceHim() => player.Face(chart.XOf(chart.Seat) - player.transform.position.x);

        // ---------------------------------------------------------------- tests

        [UnityTest, Timeout(300000)]
        public IEnumerator NumberOneIsReachedWithNormalJumpsWhateverMoveTechHeHas([ValueSource(nameof(Techs))] string tech, [Values(0, 8)] int rivals)
        {
            mantis.Grow(rivals);
            player.EquipMoveTech(tech);
            yield return ToTheChart();
            float slowest = 0f;
            for (int visit = 1; visit <= 3; visit++)
            {
                float climbed = 0f, nextTech = 0.7f;
                yield return Until(() => chart.IsOpen, 4f, "he sits");
                while (chart.Hits < visit)
                {
                    KeepAlive();
                    Climb(1.3f);
                    if (OnTop) { FaceHim(); input.PressAttack(); }
                    else if (climbed > nextTech) { nextTech = climbed + 1.7f; input.PressMoveTech(); }   // the technique is used on the way as well
                    climbed += Time.fixedDeltaTime;
                    Assert.That(climbed, Is.LessThan(9f), $"visit {visit}, at bar {Column} height {Feet:0.0}, he sits on {chart.Seat}, state {player.State}");
                    yield return new WaitForFixedUpdate();
                    Check();
                }
                slowest = Mathf.Max(slowest, climbed);
            }
            Debug.Log($"MantisChart {tech}, {rivals} rivals: slowest climb {slowest:0.0} s, {blows} records met, {hurt:0} damage");
            input.Move = Vector2.zero;
            yield return Until(() => mantis.Act == MainstreamMantisBoss.FinaleAct && !chart.IsShown, 4f, "act 7 on a normal floor");
            yield return Until(() => player.IsGrounded, 1f, "and Funky stands on it");
            Assert.That(Feet, Is.LessThan(0.1f));
        }

        [UnityTest, Timeout(120000)]
        public IEnumerator WhoeverStandsStillIsCarriedAndNeverHarmedByABar([Values(0.5f, 4f, 13f, 25.5f)] float x)
        {
            player.transform.position = new Vector3(x, 0.02f);
            yield return ToTheChart();
            int off = 0, steps = 0;
            float early = 0f;
            yield return Until(() =>
            {
                steps++;
                if (!player.IsGrounded) off++;
                if (steps * Time.fixedDeltaTime < 15f) early = hurt;
                KeepAlive();
                return !chart.IsShown;
            }, 34f, "thirty seconds");
            Assert.AreEqual(MainstreamMantisBoss.FinaleAct, mantis.Act, "it ends by itself");
            Debug.Log($"MantisChart still at {x}: {blows} records, {hurt:0} damage in 30 s, off the ground {off}/{steps}");
            Assert.That(blows, Is.GreaterThan(2), "it is not free");
            Assert.That(early, Is.LessThan(player.Vitals.maxHealth * 0.75f), "but there is time to understand it");
            Assert.That(off / (float)steps, Is.LessThan(0.25f), "he keeps his feet on the ground except when a record hits him");
            Assert.That(Feet, Is.LessThan(0.1f));
        }

        /// <summary>Looks at a picture when everything in it has been placed.</summary>
        [DefaultExecutionOrder(1000)]
        private sealed class LateLook : MonoBehaviour
        {
            public Action look;
            private void LateUpdate() => look?.Invoke();
        }

        /// <summary>Three pictures for every physics step: bars, Funky and he move in each of them and stay together.</summary>
        [UnityTest, Timeout(60000)]
        public IEnumerator PicturesMoveSmoothlyAboveFiftyHertz()
        {
            player.transform.position = new Vector3(14.5f, 0.02f);
            yield return ToTheChart();
            Time.captureDeltaTime = 1f / 150f;
            var late = Make("Late look").AddComponent<LateLook>();
            foreach (bool sitting in new[] { false, true })
            {
                yield return Until(() => chart.IsMoving && chart.IsOpen == sitting && Mathf.Abs(chart.Moves(Column)) == 1, 12f, "bars move");
                int c = Column, frames = 0, funky = 0;
                var tops = new List<float>();
                float gap = 0f, drift = 0f, his = 0f, lastBar = float.NaN, lastFunky = 0f;
                late.look = () =>
                {
                    float top = chart.bars[c].look.position.y, feet = player.spriteRenderer.transform.position.y;
                    float speed = float.IsNaN(lastBar) ? 0f : Mathf.Abs(top - lastBar);
                    if (speed > 0.004f)
                    {
                        frames++;
                        if (Mathf.Abs(feet - lastFunky) > speed * 0.3f && Mathf.Abs(feet - lastFunky) < speed * 2f) funky++;
                    }
                    tops.Add(top);
                    gap = Mathf.Max(gap, Mathf.Abs(feet - top));
                    drift = Mathf.Max(drift, Mathf.Abs(chart.Height(c) - top));
                    if (sitting) his = Mathf.Max(his, Mathf.Abs(mantis.spriteRenderer.transform.position.y - chart.bars[chart.Seat].look.position.y));
                    lastBar = top;
                    lastFunky = feet;
                };
                while (chart.IsMoving) yield return null;
                late.look = null;
                // It starts and ends softly, so only the way between counts: there even the slowest bar moves 0.0037 a picture.
                float start = tops[0], end = tops[tops.Count - 1];
                int bar = Enumerable.Range(1, tops.Count - 1).Count(i => Mathf.Min(Mathf.Abs(tops[i] - start), Mathf.Abs(tops[i] - end)) > 0.05f && Mathf.Abs(tops[i] - tops[i - 1]) < 0.002f);
                Debug.Log($"MantisChart smooth, sitting {sitting}: {frames} moving frames, bar stood in {bar}, funky with it in {funky}, feet to bar {gap:0.000}, picture to solid {drift:0.000}, he to his bar {his:0.000}");
                Assert.That(frames, Is.GreaterThan(20));
                Assert.AreEqual(0, bar, "the bar moves in every picture");
                Assert.That(funky / (float)frames, Is.GreaterThan(0.9f), "Funky as well");
                Assert.That(gap, Is.LessThan(0.08f), "his feet stay on it");
                Assert.That(drift, Is.LessThan(0.2f), "picture and solid part stay together");
                Assert.That(his, Is.LessThan(0.03f), "he sits on his bar");
            }
            Transform look = player.spriteRenderer.transform, hisLook = mantis.spriteRenderer.transform;
            mantis.StopFight();
            yield return Until(() => !chart.IsShown, 1.5f, "it sinks");
            Assert.AreEqual(0f, look.localPosition.y, 0.0001f, "no picture is left out of place");
            Assert.AreEqual(0f, hisLook.localPosition.magnitude, 0.0001f);
        }

        [UnityTest, Timeout(120000)]
        public IEnumerator SwordOffHandAndRemixAllCount()
        {
            yield return ToTheChart();
            var by = new List<string>();
            GameEvents.HitResolved += (hit, outcome, who) => { if (hit.Team == Team.Player && outcome == HitOutcome.Hit) by.Add(hit.AttackId); };
            player.EquipOffHand(OffHands.Kunai);
            player.EquipRemixAttack(RemixAttacks.HellOfASolo);
            for (int visit = 1; visit <= 3; visit++)
            {
                yield return Until(() => chart.IsOpen, 4f, "he sits");
                by.Clear();
                int pressed = 0;
                yield return Until(() =>
                {
                    KeepAlive();
                    if (visit == 3)
                    {
                        input.Move = Vector2.zero;
                        player.FillRemixMeter();
                        if (pressed++ % 10 == 0) input.PressRemix();
                        return chart.Hits == visit;
                    }
                    Climb(1.3f);
                    if (!OnTop) return chart.Hits == visit;
                    FaceHim();
                    if (pressed++ % 15 == 0) { if (visit == 1) input.PressAttack(); else input.PressOffHand(); }
                    return chart.Hits == visit;
                }, 9f, "hit " + visit);
                string what = string.Join(",", by);
                Debug.Log($"MantisChart hit {visit} by {what}");
                Assert.IsTrue(visit == 1 ? by.Contains(MoveIds.QuickDraw) : visit == 2 ? by.Any(id => id.StartsWith("hand.")) : by.Contains(RemixAttacks.HellOfASolo), what);
            }
        }

        [UnityTest, Timeout(60000)]
        public IEnumerator WhenFunkyDiesInTheMiddleEverythingGoesAway()
        {
            yield return ToTheChart();
            yield return Until(() => chart.IsOpen && chart.RecordCount > 0, 8f, "a record");
            player.Vitals.ReceiveHit(new DamageInfo { AttackId = "test", Team = Team.Boss, Amount = 9999f });
            Assert.IsFalse(player.Vitals.IsAlive);
            mantis.StopFight();   // what the EncounterDirector does then
            yield return Until(() => !chart.IsShown, 1.5f, "it sinks");
            Assert.AreEqual(0, mantis.hazards.ActiveCount);
            yield return new WaitForSeconds(0.6f);
            Assert.That(Feet, Is.LessThan(0.1f));
            Assert.That(mantis.Position.y, Is.LessThan(0.1f));
            Assert.IsNull(Physics2D.OverlapBox(new Vector2(13f, 4f), new Vector2(25f, 7f), 0f, 1 << BossHits.GroundLayer));
        }

        [UnityTest, Timeout(120000)]
        public IEnumerator Tour()
        {
            Backdrop();
            mantis.hazards.art.Add(new HazardArt { kind = BossHazardKind.Skull, frames = Strip("Assets/Art/Characters/goat/fx/goat_skull.png", 4, new Vector2(0.5f, 0.5f)) });
            yield return ToTheChart();
            yield return new WaitForSeconds(0.5f);
            yield return JourneyTests.Capture("C6_00_warning");
            yield return new WaitForSeconds(0.8f);
            yield return JourneyTests.Capture("C6_01_rising");
            yield return Until(() => chart.IsOpen, 4f, "he sits");
            yield return new WaitForSeconds(0.3f);
            yield return JourneyTests.Capture("C6_02_open");
            yield return Until(() => chart.RecordCount > 0, 5f, "a record");
            yield return new WaitForSeconds(0.5f);
            yield return JourneyTests.Capture("C6_03_record_warning");
            yield return new WaitForSeconds(0.8f);
            yield return JourneyTests.Capture("C6_04_record_rolls");
            yield return Until(() => !chart.IsMoving && Enumerable.Range(0, 8).Any(i => chart.Moves(i) != 0), 6f, "a surge");
            yield return new WaitForSeconds(0.4f);
            yield return JourneyTests.Capture("C6_05_surge_announced");
            yield return new WaitForSeconds(0.7f);
            yield return JourneyTests.Capture("C6_06_surge");
            for (int visit = 1; visit <= 3; visit++)
            {
                yield return Until(() => chart.IsOpen, 4f, "he sits");
                float t = 0f;
                bool half = false;
                while (chart.Hits < visit)
                {
                    KeepAlive();
                    Climb(1.3f);
                    if (OnTop) { FaceHim(); input.PressAttack(); }
                    t += Time.deltaTime;
                    Assert.That(t, Is.LessThan(10f));
                    if (!half && t > 1f) { half = true; yield return JourneyTests.Capture($"C6_1{visit}_climb"); }
                    yield return null;
                }
                input.Move = Vector2.zero;
                yield return new WaitForSeconds(0.25f);
                yield return JourneyTests.Capture($"C6_2{visit}_hit");
                if (visit == 3) break;
                yield return new WaitForSeconds(1.1f);
                yield return JourneyTests.Capture($"C6_3{visit}_reshuffle");
            }
            yield return new WaitForSeconds(0.8f);
            yield return JourneyTests.Capture("C6_39_tumble");
            yield return Until(() => mantis.Act == MainstreamMantisBoss.FinaleAct, 3f, "act 7");
            yield return new WaitForSeconds(0.4f);
            yield return JourneyTests.Capture("C6_40_sinking");
            yield return new WaitForSeconds(1.2f);
            yield return JourneyTests.Capture("C6_41_floor");
        }
    }
}
