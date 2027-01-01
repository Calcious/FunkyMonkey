using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace FunkyMonkey.Tests
{
    /// <summary>The simple player against the final boss, with a mixed build of the late game. A balance probe like BotDuel. Results: Logs/duel_mantis_*.txt.</summary>
    [Explicit, Category("Balance")]
    public class MantisDuel
    {
        [UnityTest, Timeout(600000)]
        public IEnumerator Series([Values(90, 65, 25)] int skill, [Values(1, 2, 3, 4)] int seed) => Duel(skill, seed, $"mantis_{skill}_{seed}", false);

        /// <summary>The easier rematches. Series is the first meeting, after all eight.</summary>
        [UnityTest, Timeout(600000)]
        public IEnumerator Rematch([Values(0, 1, 2)] int heat, [Values(1, 2, 3, 4)] int seed) => Duel(65, seed, $"mantis_heat{heat}_{seed}", false, heat);

        /// <summary>The whole fight, and nothing can kill him: what the carried rest of the Remix Attacks does to it.</summary>
        [UnityTest, Timeout(600000)] public IEnumerator Shows() => Duel(90, 1, "shows_mantis", true);

        private static IEnumerator Duel(int skill, int seed, string label, bool safe, int heat = -1)
        {
            string save = Path.Combine(Application.temporaryCachePath, "mantis_duel.json");
            GameProgress.UseStore(new ProgressStore(save, save + ".none"));
            GameProgress.NewGame();
            foreach (string id in BossIds.Standard) GameProgress.RecordVictory(id);
            GameProgress.SetLoadout(new[] { MoveIds.PunkRat[0], MoveIds.SynthHawk[1], MoveIds.BassPeacock[2], MoveIds.EmoOwl[3], MoveIds.MetalGoat[4] });
            GameProgress.SetOffHand(OffHands.Kunai);
            if (heat >= 0) RematchHeat.Choose(BossIds.MainstreamMantis, heat); else RematchHeat.Forget();
            MainstreamMantisTests.Load();
            yield return null;
            yield return null;
            var director = Object.FindFirstObjectByType<EncounterDirector>();
            var player = Object.FindFirstObjectByType<PlayerController>();
            var input = new ScriptedPlayerInput();
            player.Input = input;
            player.RemixCinematics = false;
            Random.InitState(seed);
            Time.captureDeltaTime = 1f / 60f;

            float until = Time.time + 25f;
            input.Move = Vector2.right;
            while (director.State != EncounterState.Intro && Time.time < until) yield return null;
            input.Move = Vector2.zero;
            while (director.State == EncounterState.Intro) { director.SkipDialogue(); yield return null; }

            var mantis = (MainstreamMantisBoss)director.boss;
            var hurt = new Dictionary<string, float>();
            var used = new Dictionary<string, int>();
            var hurtByAct = new float[8];
            var acts = new List<string>();
            int act = 0, staggers = 0;
            float start = Time.time, nextPress = 0f;
            void Dazed(GameObject who) => staggers++;
            void Tell(GameObject who, string id, float seconds) => used[id] = used.TryGetValue(id, out int n) ? n + 1 : 1;
            void Hit(DamageInfo hit, HitOutcome outcome, GameObject target)
            {
                if (hit.Team != Team.Boss || outcome != HitOutcome.Hit && outcome != HitOutcome.Killed) return;
                hurt[hit.AttackId] = (hurt.TryGetValue(hit.AttackId, out float d) ? d : 0f) + hit.Amount;
                hurtByAct[act] += hit.Amount;
                PlantCourse way = PlantPilot.On(mantis);
                if (way != null) acts.Add($"{hit.AttackId} at {way.Along(player.transform.position.x):0.0}");
            }
            GameEvents.BossStaggered += Dazed;
            GameEvents.BossTelegraph += Tell;
            GameEvents.HitResolved += Hit;
            var diary = new RemixDiary(mantis);
            var pilot = new MantisPilot(skill * 0.01f);
            while ((director.State == EncounterState.Fighting || director.State == EncounterState.PhaseTransition) && Time.time - start < 540f)
            {
                if (safe) player.Vitals.GrantSafety(1f);
                yield return null;
                if (mantis.Act != act)
                {
                    act = mantis.Act;
                    acts.Add($"act {act} at {Time.time - start:0}s with {player.Vitals.Health:0} health and {player.Vitals.Flasks} flasks");
                }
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
                bool opening = mantis.State == BossState.Recovering || mantis.State == BossState.Staggered || mantis.State == BossState.Idle, back = pilot.HoldsBack(mantis);
                input.Move = Mathf.Abs(gap) > 1.7f ? new Vector2(Mathf.Sign(gap), 0f) : Vector2.zero;
                if (pilot.Step(player, mantis, input)) continue;
                if (player.Vitals.Health < 50f && player.Vitals.Flasks > 0 && (opening || Mathf.Abs(gap) > 7f)) { input.Move = Vector2.zero; input.PressHeal(); }
                else if (mantis.IsInvulnerable || back) continue;
                else if (player.RemixMeter >= 1f && Mathf.Abs(gap) < 3f && opening) { player.Face(gap); input.PressRemix(); }
                else if (player.OffHandCharges > 0 && Mathf.Abs(gap) > 2.2f && Mathf.Abs(gap) < 8f) { player.Face(gap); input.PressOffHand(); }
                else if (Mathf.Abs(gap) < 2.2f && Time.time >= nextPress) { input.PressAttack(); nextPress = Time.time + 0.14f; }
            }
            Time.captureDeltaTime = 0f;
            Time.timeScale = 1f;   // the last blow still holds the picture
            GameEvents.BossStaggered -= Dazed;
            GameEvents.BossTelegraph -= Tell;
            GameEvents.HitResolved -= Hit;
            pilot.Dispose();
            diary.Dispose();

            string report = $"{label}: growth {mantis.GrowthLevel}, {director.State} after {Time.time - start:0}s, boss {mantis.Health:0} in act {mantis.Act}, Funky {player.Vitals.Health:0}, flasks left {player.Vitals.Flasks}, staggers {staggers}\n"
                + "  " + string.Join("; ", acts) + "\n"
                + "  damage by act: " + string.Join(", ", Enumerable.Range(1, 7).Select(i => $"{i}: {hurtByAct[i]:0}")) + "\n"
                + "  damage taken: " + string.Join(", ", hurt.OrderByDescending(p => p.Value).Select(p => $"{p.Key} {p.Value:0}")) + "\n"
                + "  attacks used: " + string.Join(", ", used.OrderByDescending(p => p.Value).Select(p => $"{p.Key} x{p.Value}")) + "\n  " + diary;
            Directory.CreateDirectory("Logs");
            File.WriteAllText($"Logs/duel_{label}.txt", report);
            RematchHeat.Forget();
            GameProgress.UseStore(null);
            if (File.Exists(save)) File.Delete(save);
        }
    }
}
