using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using FunkyMonkey.UI;

namespace FunkyMonkey.Tests.Trailer
{
    /// <summary>
    /// The takes for the trailer. Real gameplay with scripted buttons and the pilots of the balance duels, on a throwaway save.
    /// Tools/TrailerForge cuts them. Every take notes on which frame something happened, so a hit can be put on a beat.
    /// </summary>
    [Explicit, Category("Trailer")]
    public class TrailerShots
    {
        private string save;
        private PlayerController player;
        private EncounterDirector director;
        private BossController boss;
        private ScriptedPlayerInput input;
        private FilmRecorder film;

        [SetUp]
        public void SetUp()
        {
            save = Path.Combine(Application.temporaryCachePath, "trailer.json");
            if (File.Exists(save)) File.Delete(save);
            GameProgress.UseStore(new ProgressStore(save, save + ".none"));
            GameProgress.NewGame();
            foreach (string id in BossIds.Standard) GameProgress.RecordVictory(id);
            GameProgress.RememberGathering();
            Random.InitState(7);
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            if (film != null) film.End();
            Time.timeScale = 1f;
            Time.captureDeltaTime = 0f;
            yield return EmptyStage.Clear();
            Time.timeScale = 1f;
            GameProgress.UseStore(null);
            if (File.Exists(save)) File.Delete(save);
        }

        private static IEnumerator Frames(int count) { for (int i = 0; i < count; i++) yield return null; }

        private IEnumerator Hub()
        {
            SceneManager.LoadScene("Hub");
            yield return new WaitForSeconds(1f);
            Take();
        }

        /// <summary>Another katana and other clothes from shot to shot. By boss id: what was won from that boss; null is his own. Before the scene loads.</summary>
        private static void Dress(string katana, string outfit)
        {
            GameProgress.SetKatana(katana == null ? KatanaIds.Funky : Katanas.OfBoss(katana).Id);
            GameProgress.SetOutfit(outfit == null ? OutfitIds.Classic : outfit == OutfitIds.SaturdayNight ? outfit : OutfitIds.All.First(o => OutfitIds.BossOf(o) == outfit));
        }
        private static string Rival(int i) => BossIds.Standard[(i % 8 + 8) % 8];

        private void Take()
        {
            player = Object.FindFirstObjectByType<PlayerController>();
            player.Input = input = new ScriptedPlayerInput();
        }

        private IEnumerator Enter(string id)
        {
            EncounterDirector before = Object.FindFirstObjectByType<EncounterDirector>();
            director = null;
            UiServices.Navigation.RetryBoss(id);
            yield return new WaitForSeconds(1f);
            for (float t = 0f; t < 15f && (director == null || director == before || director.State != EncounterState.Fighting); t += Time.deltaTime)
            {
                director = Object.FindFirstObjectByType<EncounterDirector>();
                yield return null;
            }
            Assert.That(director.State, Is.EqualTo(EncounterState.Fighting));
            Take();
            boss = director.boss;
        }

        private void Stand(float away)
        {
            Vector3 spot = new Vector3((boss.MinX + boss.MaxX) / 2f - away / 2f, boss.FloorY, 0f);
            player.transform.position = spot;
            player.GetComponent<Rigidbody2D>().position = spot;
            boss.MoveTo(new Vector2(spot.x + away, boss.Position.y), boss.arena);
            player.Face(1f);
        }

        /// <summary>The place both are filmed from: Funky stands on the same spot of the picture in every arena.</summary>
        private System.Func<Vector2> Pair(float away, int zoom)
        {
            float half = FilmRecorder.Height / (float)zoom / 2f / PixelMath.PixelsPerUnit;
            var place = new Vector2(player.transform.position.x + away / 2f, boss.FloorY + half - 270f / zoom / PixelMath.PixelsPerUnit);   // room for the combo bar under their feet
            return () => place;
        }

        /// <summary>Films a combo from first press to last hit. Banana Boogie may throw him back to the Opener; then it is filmed again, for one straight run.</summary>
        private IEnumerator Combo(string name, string[] moves, float away = 2.4f, int zoom = 5)
        {
            boss.enabled = false;
            Assert.That(player.SetLoadout(new ComboLoadout { moveIds = (string[])moves.Clone() }, out _));
            var started = new List<string>();
            void OnStarted(GameObject who, string id, ComboSlot slot) { if (who == player.gameObject) started.Add(MoveIds.Shown(id)); }
            GameEvents.PlayerAttackStarted += OnStarted;
            for (int attempt = 0; attempt < 12; attempt++)
            {
                Stand(away);
                yield return new WaitForSeconds(1.2f);
                started.Clear();
                film = FilmRecorder.Begin(name, false, zoom, Pair(away, zoom));
                yield return Frames(20);
                bool Straight() { for (int i = 0; i < started.Count && i < 5; i++) if (started[i] != moves[i]) return false; return true; }
                for (int i = 0; i < 500 && started.Count < 5 && Straight(); i++) { if (i % 3 == 0) input.PressAttack(); yield return null; }
                bool good = started.Count == 5 && Straight();
                yield return Frames(good ? 100 : 40);
                film.End();
                film = null;
                yield return null;
                if (good) break;
                Assert.That(attempt, Is.LessThan(11), name + ": " + string.Join(" ", started));
            }
            GameEvents.PlayerAttackStarted -= OnStarted;
        }

        /// <summary>His own five moves, against each rival, from the same camera: they can be cut into one combo.</summary>
        [UnityTest, Timeout(900000)]
        public IEnumerator A_OneComboEightStages()
        {
            yield return Hub();
            for (int i = 0; i < 8; i++)
            {
                Dress(Rival(i + 1), i == 7 ? OutfitIds.SaturdayNight : Rival(i + 1));
                yield return Enter(Rival(i));
                yield return Combo("own_" + Rival(i), MoveIds.Starting);
            }
        }

        /// <summary>Each learned set on somebody else's stage.</summary>
        [UnityTest, Timeout(900000)]
        public IEnumerator B_EveryRemixedSet()
        {
            yield return Hub();
            for (int i = 0; i < BossIds.Standard.Length; i++)
            {
                Dress(Rival(i), Rival(i));
                yield return Enter(Rival(i + 3));
                yield return Combo("set_" + BossIds.Standard[i], MoveIds.SetOf(BossIds.Standard[i]));
            }
        }

        public static readonly string[] MixOne = { MoveIds.LaserDrawRemix, MoveIds.Rake, MoveIds.BananaBoogie, MoveIds.FunkyCyclone, MoveIds.Execution };
        public static readonly string[] MixTwo = { MoveIds.LaserDrawRemix, MoveIds.IronCleaveRemix, MoveIds.BananaBoogie, MoveIds.StarSpinRemix, MoveIds.Execution };
        public static readonly string[] MixThree = { MoveIds.LaserDrawRemix, MoveIds.IronCleaveRemix, MoveIds.GlitterBurstRemix, MoveIds.StarSpinRemix, MoveIds.EarthshakerRemix };

        /// <summary>The combo he builds on the loadout screen, after each change and finished.</summary>
        [UnityTest, Timeout(900000)]
        public IEnumerator C_TheCustomCombo()
        {
            yield return Hub();
            Dress(BossIds.SynthHawk, null); yield return Enter(BossIds.McBamboo); yield return Combo("mix_1", MixOne);
            Dress(BossIds.MetalGoat, OutfitIds.SaturdayNight); yield return Enter(BossIds.PunkRat); yield return Combo("mix_2", MixTwo);
            Dress(BossIds.ElectroPopFlamingo, BossIds.ElectroPopFlamingo); yield return Enter(BossIds.KurtCrowbain); yield return Combo("mix_3", MixThree);
            Dress(BossIds.McBamboo, BossIds.McBamboo); yield return Enter(BossIds.EmoOwl); yield return Combo("mix_final", MixThree);
        }

        private static UiControl Control(string name) => Object.FindObjectsByType<UiControl>(FindObjectsSortMode.None).Single(c => c.name == name);

        /// <summary>What a player does: go to the slot, open the list, move down to the wanted entry, take it.</summary>
        private IEnumerator Swap(int slot, string id)
        {
            Control("Slot " + slot).Select();
            yield return Frames(8);
            var list = new LoadoutList(UiServices.Loadout);
            list.Fill(slot);
            int wanted = -1;
            for (int i = 0; i < list.Count; i++) if (list[i].Move != null && list[i].Move.Id == id) wanted = i;
            Assert.That(wanted, Is.Not.Negative, id);
            int steps = wanted - Mathf.Max(0, list.EquippedIndex);
            film.Note("open " + slot);
            Control("Slot " + slot).OnSubmit(null);
            yield return Frames(5);
            for (int i = 0; i < Mathf.Abs(steps); i++)
            {
                ExecuteEvents.Execute(EventSystem.current.currentSelectedGameObject, new AxisEventData(EventSystem.current) { moveDir = steps > 0 ? MoveDirection.Down : MoveDirection.Up }, ExecuteEvents.moveHandler);
                yield return Frames(3);
            }
            yield return Frames(6);
            film.Note("chosen " + id);
            EventSystem.current.currentSelectedGameObject.GetComponent<UiControl>().OnSubmit(null);
            yield return Frames(30);
        }

        /// <summary>The screens where a player builds: moves, Move Tech, off-hand, relics, outfits.</summary>
        [UnityTest, Timeout(900000)]
        public IEnumerator D_TheWorkshop()
        {
            GameProgress.SetLoadout(MoveIds.Starting);
            GameProgress.RecordDuel(BossIds.SynthHawk, new DuelStats { seconds = 200f, hitsTaken = 1, flasksUsed = 40, flasksRegained = 40, perfectDodges = 300, closers = 300, staggers = 100, airHits = 300, staggeredHits = 300, remixes = 20, timesStaggered = 20, damageDealt = 50000f, act = 5 }, true, 270f);
            yield return Hub();
            var loadout = Object.FindFirstObjectByType<LoadoutScreen>(FindObjectsInactive.Include);
            loadout.Open();
            yield return new WaitForSeconds(0.6f);
            film = FilmRecorder.Begin("ui_loadout");
            yield return Frames(20);
            yield return Swap(0, MixThree[0]);
            yield return Swap(1, MixThree[1]);
            yield return Swap(3, MixThree[3]);
            yield return Swap(2, MixThree[2]);
            yield return Swap(4, MixThree[4]);
            yield return Swap(LoadoutList.TechSlot, MoveTechIds.PhaseShift);
            yield return Swap(LoadoutList.OffHandSlot, OffHands.CherryBomb);
            yield return Swap(LoadoutList.RemixSlot, RemixAttacks.HellOfASolo);
            film.Note("shuffle");
            Control("Button Shuffle").Select();
            Control("Button Shuffle").OnSubmit(null);
            yield return Frames(110);
            film.End();
            loadout.Close();
            yield return new WaitForSeconds(0.4f);

            var host = new GameObject("Relics");
            var relics = host.AddComponent<RelicScreen>();
            relics.Open();
            yield return new WaitForSeconds(0.6f);
            film = FilmRecorder.Begin("ui_relics");
            yield return Frames(15);
            int worn = 0;
            for (int i = 0; i < Relics.All.Length; i++)
            {
                RelicView view = UiServices.Relics.Relics[i];
                film.Note("relic " + view.Relic.Id + (view.Unlocked ? "" : " locked"));
                if (view.Unlocked && worn < 3) { EventSystem.current.currentSelectedGameObject.GetComponent<UiControl>().OnSubmit(null); worn++; film.Note("worn " + view.Relic.Id); }
                yield return Frames(14);
                ExecuteEvents.Execute(EventSystem.current.currentSelectedGameObject, new AxisEventData(EventSystem.current) { moveDir = MoveDirection.Down }, ExecuteEvents.moveHandler);
                yield return Frames(4);
            }
            film.End();
            relics.Close();
            Object.Destroy(host);
            yield return new WaitForSeconds(0.4f);

            var room = new GameObject("Closet");
            var closet = room.AddComponent<ClosetScreen>();
            closet.Open();
            yield return new WaitForSeconds(0.6f);
            film = FilmRecorder.Begin("ui_closet");
            for (int i = 0; i < OutfitIds.All.Length; i++) { film.Note("outfit " + i); yield return Frames(14); closet.Browse(1); }
            yield return Frames(30);
            film.End();
            closet.Close();
            Object.Destroy(room);
        }

        /// <summary>Everything he can throw, and every way to get out of the way.</summary>
        [UnityTest, Timeout(900000)]
        public IEnumerator E_TheArsenal()
        {
            yield return Hub();
            for (int i = 0; i < 8; i++)
            {
                Dress(Rival(i + 2), i % 3 == 1 ? OutfitIds.SaturdayNight : Rival(i + 6));
                yield return Enter(Rival(i + 5));
                boss.enabled = false;
                player.EquipOffHand(OffHands.All[i + 1].Id);
                Stand(5f);
                yield return new WaitForSeconds(0.8f);
                film = FilmRecorder.Begin("throw_" + OffHands.All[i + 1].Art, false, 4, Pair(5f, 4));
                yield return Frames(12);
                input.PressOffHand();
                yield return Frames(130);
                film.End();
                yield return null;
            }
            string[] techs = { MoveTechIds.Dodge, MoveTechIds.PhaseShift, MoveTechIds.ShoulderRush, MoveTechIds.BassLeap, MoveTechIds.Parry, MoveTechIds.Scurry, MoveTechIds.ShadowGlide, MoveTechIds.SpotlightStep, MoveTechIds.IronGuard };
            for (int i = 0; i < techs.Length; i++)
            {
                Dress(Rival(i + 4), Rival(i + 3));
                yield return Enter(Rival(i + 2));
                boss.enabled = false;
                player.EquipMoveTech(techs[i]);
                Stand(4f);
                yield return new WaitForSeconds(0.8f);
                film = FilmRecorder.Begin("tech_" + techs[i].Substring(5), false, 4, Pair(4f, 4));
                yield return Frames(12);
                input.Move = Vector2.right;
                yield return Frames(2);
                input.PressMoveTech();
                yield return Frames(10);
                input.Move = Vector2.zero;
                yield return Frames(12);
                input.PressAttack();
                yield return Frames(50);
                film.End();
                yield return null;
            }
        }

        /// <summary>Funky by himself: the opening and the single press.</summary>
        [UnityTest, Timeout(900000)]
        public IEnumerator F_FunkyAlone()
        {
            yield return Hub();
            Vector2 from = player.transform.position;
            film = FilmRecorder.Begin("alone_wide", false);
            input.Move = Vector2.zero;
            yield return Frames(120);
            input.Move = Vector2.right;
            yield return Frames(150);
            input.Move = Vector2.zero;
            yield return Frames(90);
            film.End();
            yield return null;
            from = player.transform.position;
            film = FilmRecorder.Begin("alone_close", false, 6, () => from + new Vector2(0f, 1.4f));
            yield return Frames(300);
            input.PressAttack();
            yield return Frames(130);
            film.End();
        }

        private readonly Dictionary<string, object> pilots = new Dictionary<string, object>();

        /// <summary>The same decisions as the balance duels, short: close in, strike, keep out of the way.</summary>
        private void Fight(ref float nextPress)
        {
            float gap = boss.transform.position.x - player.transform.position.x;
            if (player.Vitals.Health < 70f) player.Vitals.RefillForEncounter();
            if (boss.stages != null && boss.stages.Under != null)
            {
                Passage under = boss.stages.Under;
                if (under.course is ParadeCourse parade) ParadePilot.Step(player, parade, input);
                else if (under.course is BridgeCourse bridge) OwlBridgePilot.Step(player, bridge, input);
                else if (under.kind == PassageKind.Run) input.Move = new Vector2(under.direction, 0f);
                return;
            }
            input.Move = Mathf.Abs(gap) > 1.7f ? new Vector2(Mathf.Sign(gap), 0f) : Vector2.zero;
            if (!boss.IsInvulnerable && Mathf.Abs(gap) < 2.4f && Time.time >= nextPress) { input.PressAttack(); nextPress = Time.time + 0.14f; }
            switch (boss)
            {
                case SynthHawkBoss b: Pilot(() => new HawkPilot(1f)).Step(player, b, input); break;
                case KurtCrowbainBoss b: Pilot(() => new CrowPilot(1f)).Step(player, b, input); break;
                case BassPeacockBoss b: Pilot(() => new PeacockPilot(1f)).Step(player, b, input); break;
                case McBambooBoss b: Pilot(() => new BambooPilot(1f)).Step(player, b, input); break;
                case PunkRatBoss b: Pilot(() => new RatPilot(1f)).Step(player, b, input); break;
                case EmoOwlBoss b: Pilot(() => new OwlPilot(1f)).Step(player, b, input); break;
                case ElectroPopFlamingoBoss b: Pilot(() => new PopPilot(1f)).Step(player, b, input); break;
                case MetalGoatBoss b: if (b.Act == MetalGoatBoss.ChaseAct && b.State != BossState.PhaseTransition) ChaseRunner.Step(player, b, input); break;
            }
        }

        private T Pilot<T>(System.Func<T> make) where T : class
        {
            string key = typeof(T).Name;
            if (!pilots.TryGetValue(key, out object p)) pilots[key] = p = make();
            return (T)p;
        }

        /// <summary>One whole duel in pieces: a few seconds of every act and every way from one place to the next.</summary>
        [UnityTest, Timeout(1500000)]
        public IEnumerator G_Duels([Values("Metal", "Pop", "Dub", "Rap", "Grunge", "Synth", "Emo", "Punk")] string id)
        {
            string[] combo = MoveIds.SetOf(BossIds.Standard[(System.Array.IndexOf(BossIds.Standard, id) + 2) % 8]);
            GameProgress.SetLoadout(combo);
            string style = Rival(System.Array.IndexOf(BossIds.Standard, id) + 2);
            Dress(style, style);
            GameProgress.SetMoveTech(MoveTechIds.Dodge);
            yield return Hub();
            yield return Enter(id);
            float next = 0f;
            while (boss.IsAlive)
            {
                int act = boss.Act;
                if (director.State != EncounterState.Fighting && director.State != EncounterState.PhaseTransition) break;
                film = FilmRecorder.Begin("duel_" + id + "_" + act, false);
                for (int i = 0; i < 540 && boss.Act == act && boss.IsAlive; i++) { Fight(ref next); yield return null; }
                film.Note("leaving");
                // On to the next act. Some acts end by themselves, some only when he can be hurt.
                for (int i = 0; i < 7000 && boss.Act == act && act < 5; i++)
                {
                    if (i == 60) { film.End(); film = null; Time.captureDeltaTime = 1f / 60f; }   // steady steps, as fast as the computer allows
                    if (i % 20 == 0 && !boss.IsInvulnerable) boss.ReceiveHit(new DamageInfo { Amount = 5000f, Source = player.gameObject, Team = Team.Player, AttackId = "test" });
                    Fight(ref next);
                    yield return null;
                }
                if (film != null) film.End();
                film = null;
                yield return null;
                if (act == 5 || boss.Act == act) break;
                if (act < 5 && boss.stages != null)
                {
                    film = FilmRecorder.Begin("way_" + id + "_" + boss.Act, false);
                    for (int i = 0; i < 700 && (i < 40 || boss.stages.Busy || boss.State == BossState.PhaseTransition); i++) { Fight(ref next); yield return null; }
                    film.End();
                    film = null;
                    yield return null;
                }
            }
        }

        /// <summary>The finishing screen with the highest grade, over the arena as after a duel.</summary>
        [UnityTest, Timeout(900000)]
        public IEnumerator K_SRank()
        {
            Dress(BossIds.BassPeacock, OutfitIds.SaturdayNight);
            yield return Hub();
            yield return Enter(BossIds.SynthHawk);
            boss.enabled = false;
            Stand(4f);
            yield return Frames(30);
            var stats = new DuelStats { seconds = 163f, hitsTaken = 1, perfectDodges = 24, flasksUsed = 1, flasksRegained = 1, closers = 21, act = 5 };
            var result = new DuelResult { Run = new DuelRun { stats = stats, grade = DuelGrade.S, score = 97 }, NewBest = true };
            film = FilmRecorder.Begin("srank");
            var heard = UiSignals.FinishCued;
            UiSignals.FinishCued = (cue, grade, index) => { film?.Note("finish " + cue + " " + index); heard?.Invoke(cue, grade, index); };
            yield return Frames(10);
            var screen = new GameObject("Finish").AddComponent<VictoryScreen>();
            screen.Show(BossIds.SynthHawk, false, result, () => { });
            for (int i = 0; i < 900 && !screen.CanChoose; i++) yield return null;
            yield return Frames(120);
            film.End();
            film = null;
            UiSignals.FinishCued = heard;
            Object.Destroy(screen.gameObject);
        }

        /// <summary>One heavy attack of each rival, close, for the opening.</summary>
        [UnityTest, Timeout(900000)]
        public IEnumerator J_RivalsClose()
        {
            yield return Hub();
            foreach (var (id, attack) in new[] { ("Metal", "forge_hammer"), ("Synth", "neon_cross"), ("Dub", "peacock_drop"), ("Rap", "bar_breaker"), ("Grunge", "broken_chord"), ("Emo", "falling_feather"), ("Punk", "dumpster_dive"), ("Pop", "glitter_burst") })
            {
                Dress(Rival(System.Array.IndexOf(BossIds.Standard, id) + 5), Rival(System.Array.IndexOf(BossIds.Standard, id) + 5));
                yield return Enter(id);
                boss.definition = Object.Instantiate(boss.definition);
                boss.definition.attacks = boss.definition.attacks.Where(a => a.id == attack).Select(a => { a = JsonUtility.FromJson<BossAttackDefinition>(JsonUtility.ToJson(a)); a.minRange = 0f; a.maxRange = 99f; a.cooldown = 0f; return a; }).ToList();
                Stand(4.5f);
                for (float t = 0f; t < 9f && !(boss.State == BossState.Telegraph && boss.CurrentAttackId == attack); t += Time.deltaTime) { player.Vitals.RefillForEncounter(); yield return null; }
                if (boss.CurrentAttackId != attack) { Debug.Log("FILM " + id + " did not use " + attack); continue; }
                var place = new Vector2(boss.Position.x - 1f, boss.FloorY + 2.2f);
                film = FilmRecorder.Begin("close_" + id, false, 5, () => place);
                for (int i = 0; i < 150; i++) { player.Vitals.RefillForEncounter(); yield return null; }
                film.End();
                film = null;
                yield return null;
            }
        }

        /// <summary>Only a hint of the one behind it all: his lobby and his silhouette, never the later acts.</summary>
        [UnityTest, Timeout(900000)]
        public IEnumerator H_Mantis()
        {
            MainstreamMantisTests.Load();
            yield return null;
            yield return null;
            director = Object.FindFirstObjectByType<EncounterDirector>();
            Take();
            boss = director.boss;
            input.Move = Vector2.right;
            for (float t = 0f; t < 14f && director.State != EncounterState.Intro; t += Time.deltaTime) yield return null;
            input.Move = Vector2.zero;
            film = FilmRecorder.Begin("mantis_tease", false, 5, () => (Vector2)boss.transform.position + new Vector2(-0.5f, 1.6f));
            yield return Frames(240);
            film.End();
        }

        /// <summary>The Remix Attacks from the press to the end: pictures, performance, finisher. 0 to 7 from the rivals, 9 is his own.</summary>
        [UnityTest, Timeout(1500000)]
        public IEnumerator I_RemixAttacks([Values(0, 1, 2, 3, 4, 5, 6, 7, 9)] int which)
        {
            RemixAttack attack = RemixAttacks.All[which];
            GameProgress.SetRemixAttack(attack.Id);
            Dress(attack.Boss, attack.Boss);
            yield return Hub();
            yield return Enter(attack.IsOwn ? BossIds.BassPeacock : Rival(System.Array.IndexOf(BossIds.Standard, attack.Boss) + 4));
            boss.definition = Object.Instantiate(boss.definition);
            boss.definition.attacks.Clear();
            Stand(4f);
            yield return new WaitForSeconds(0.6f);
            for (float t = 0f; t < 6f && !boss.CanBeRemixed; t += Time.deltaTime) yield return null;
            player.FillRemixMeter();
            yield return new WaitForSeconds(2.2f);   // the shout of the full meter is over
            film = FilmRecorder.Begin("remix_" + attack.Art);
            film.bars = false;
            yield return Frames(30);
            bool ended = false;
            void OnEnd(GameObject who, string id) => ended = true;
            GameEvents.RemixAttackEnded += OnEnd;
            input.PressRemix();
            for (int i = 0; i < 1500 && !ended; i++) yield return null;
            yield return Frames(90);
            GameEvents.RemixAttackEnded -= OnEnd;
            film.End();
        }

        /// <summary>The big record in the Shrine: one katana further on every beat (28 frames), and then he takes his own.</summary>
        [UnityTest, Timeout(900000)]
        public IEnumerator L_TheKatanaWheel()
        {
            Dress(BossIds.BassPeacock, null);
            yield return Hub();
            var rack = Object.FindFirstObjectByType<KatanaRack>();
            var ui = Object.FindFirstObjectByType<ShrineUi>();
            player.transform.position = new Vector3(rack.transform.position.x - 2.6f, 0.05f);
            yield return new WaitForSeconds(4f);   // the new katanas have arrived
            ui.OpenKatanas();
            yield return new WaitForSecondsRealtime(1.6f);
            rack.Clock = () => 1f / 60f;
            void Turned(int way) => film?.Note("turn");
            void Stood(Katana k) => film?.Note("stands " + k.Art);
            void Took(Katana k) => film?.Note("taken " + k.Art);
            KatanaRack.Turning += Turned; KatanaRack.Settled += Stood; KatanaRack.Taken += Took;
            film = FilmRecorder.Begin("ui_wheel");
            yield return Frames(30);
            for (int i = 0; i < 4; i++) { ui.Katanas.Browse(-1); yield return Frames(28); }
            Assert.That(ui.Katanas.Shown.Id, Is.EqualTo(KatanaIds.Funky));
            ui.Katanas.Equip();
            yield return Frames(80);
            film.End();
            film = null;
            KatanaRack.Turning -= Turned; KatanaRack.Settled -= Stood; KatanaRack.Taken -= Took;
            ui.Katanas.Close();
            yield return null;
        }
    }
}
