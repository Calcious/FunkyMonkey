using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace FunkyMonkey.Tests
{
    /// <summary>
    /// A simple player fights each boss without cheats: walks in, mashes attack, dodges most tells after a human
    /// reaction delay and drinks when hurt. A balance probe, not a pass or fail test. Results: Logs/duel_*.txt.
    /// </summary>
    [Explicit, Category("Balance")]
    public class BotDuel
    {
        [UnityTest, Timeout(280000)] public IEnumerator Careful() => Duel("careful", 0.9f);
        [UnityTest, Timeout(280000)] public IEnumerator Average() => Duel("average", 0.65f);
        [UnityTest, Timeout(280000)] public IEnumerator Remixed() => Duel("remixed", 0.65f, true);
        [UnityTest, Timeout(280000)] public IEnumerator Careless() => Duel("careless", 0.25f);

        [UnityTest, Timeout(280000)] public IEnumerator HawkCareful() => Duel("hawk_careful", 0.9f, scene: "Synth");
        [UnityTest, Timeout(280000)] public IEnumerator HawkAverage() => Duel("hawk_average", 0.65f, scene: "Synth");
        [UnityTest, Timeout(280000)] public IEnumerator HawkRemixed() => Duel("hawk_remixed", 0.65f, true, "Synth");
        [UnityTest, Timeout(280000)] public IEnumerator HawkCareless() => Duel("hawk_careless", 0.25f, scene: "Synth");

        [UnityTest, Timeout(280000)] public IEnumerator CrowCareful() => Duel("crow_careful", 0.9f, scene: "Grunge");
        [UnityTest, Timeout(280000)] public IEnumerator CrowAverage() => Duel("crow_average", 0.65f, scene: "Grunge");
        [UnityTest, Timeout(280000)] public IEnumerator CrowRemixed() => Duel("crow_remixed", 0.65f, true, "Grunge");
        [UnityTest, Timeout(280000)] public IEnumerator CrowCareless() => Duel("crow_careless", 0.25f, scene: "Grunge");

        [UnityTest, Timeout(280000)] public IEnumerator DubCareful() => Duel("dub_careful", 0.9f, scene: "Dub");
        [UnityTest, Timeout(280000)] public IEnumerator DubAverage() => Duel("dub_average", 0.65f, scene: "Dub");
        [UnityTest, Timeout(280000)] public IEnumerator DubRemixed() => Duel("dub_remixed", 0.65f, true, "Dub");
        [UnityTest, Timeout(280000)] public IEnumerator DubCareless() => Duel("dub_careless", 0.25f, scene: "Dub");
        [UnityTest, Timeout(280000)] public IEnumerator RapCareful() => Duel("rap_careful", 0.9f, scene: "Rap");
        [UnityTest, Timeout(280000)] public IEnumerator RapAverage() => Duel("rap_average", 0.65f, scene: "Rap");
        [UnityTest, Timeout(280000)] public IEnumerator RapRemixed() => Duel("rap_remixed", 0.65f, true, "Rap");
        [UnityTest, Timeout(280000)] public IEnumerator RapCareless() => Duel("rap_careless", 0.25f, scene: "Rap");
        [UnityTest, Timeout(280000)] public IEnumerator BambooSet() => Duel("set_bamboo", 0.65f, scene: "Grunge", set: MoveIds.McBamboo);
        [UnityTest, Timeout(280000)] public IEnumerator PunkCareful() => Duel("punk_careful", 0.9f, scene: "Punk");
        [UnityTest, Timeout(280000)] public IEnumerator PunkAverage() => Duel("punk_average", 0.65f, scene: "Punk");
        [UnityTest, Timeout(280000)] public IEnumerator PunkRemixed() => Duel("punk_remixed", 0.65f, true, "Punk");
        [UnityTest, Timeout(280000)] public IEnumerator PunkCareless() => Duel("punk_careless", 0.25f, scene: "Punk");
        [UnityTest, Timeout(280000)] public IEnumerator OwlCareful() => Duel("owl_careful", 0.9f, scene: "Emo");
        [UnityTest, Timeout(280000)] public IEnumerator OwlAverage() => Duel("owl_average", 0.65f, scene: "Emo");
        [UnityTest, Timeout(280000)] public IEnumerator OwlRemixed() => Duel("owl_remixed", 0.65f, true, "Emo");
        [UnityTest, Timeout(280000)] public IEnumerator OwlCareless() => Duel("owl_careless", 0.25f, scene: "Emo");
        [UnityTest, Timeout(280000)] public IEnumerator PopCareful() => Duel("pop_careful", 0.9f, scene: "Pop");
        [UnityTest, Timeout(280000)] public IEnumerator PopAverage() => Duel("pop_average", 0.65f, scene: "Pop");
        [UnityTest, Timeout(280000)] public IEnumerator PopRemixed() => Duel("pop_remixed", 0.65f, true, "Pop");
        [UnityTest, Timeout(280000)] public IEnumerator PopCareless() => Duel("pop_careless", 0.25f, scene: "Pop");
        [UnityTest, Timeout(280000)] public IEnumerator PopSet() => Duel("set_pop", 0.65f, scene: "Grunge", set: MoveIds.Flamingo);
        [UnityTest, Timeout(280000)] public IEnumerator OwlSet() => Duel("set_owl", 0.65f, scene: "Grunge", set: MoveIds.EmoOwl);
        [UnityTest, Timeout(280000)] public IEnumerator RatSet() => Duel("set_rat", 0.65f, scene: "Grunge", set: MoveIds.PunkRat);
        /// <summary>Two full sets against the same boss, to compare them.</summary>
        [UnityTest, Timeout(280000)] public IEnumerator PeacockSet() => Duel("set_peacock", 0.65f, scene: "Grunge", set: MoveIds.BassPeacock);
        [UnityTest, Timeout(280000)] public IEnumerator CrowSet() => Duel("set_crow", 0.65f, scene: "Grunge", set: MoveIds.KurtCrowbain);

        /// <summary>Four and six rivals beaten: every boss has grown. Funky still fights with his first five moves.</summary>
        [UnityTest, Timeout(280000)] public IEnumerator Grown([Values("Metal", "Synth", "Grunge", "Dub", "Rap", "Punk", "Emo", "Pop")] string scene, [Values(4, 6)] int rivals) => Duel($"grown{rivals}_{scene.ToLowerInvariant()}", 0.9f, scene: scene, rivals: rivals);

        /// <summary>The same duel several times with other luck: one duel alone says little.</summary>
        [UnityTest, Timeout(280000)] public IEnumerator Series([Values("Pop", "Emo", "Punk")] string scene, [Values(90, 65, 25)] int skill, [Values(1, 2, 3, 4)] int seed) => Duel($"series_{scene.ToLowerInvariant()}_{skill}_{seed}", skill * 0.01f, scene: scene, seed: seed);

        /// <summary>The whole fight with a Remix Attack whenever the meter is full, and nothing can kill him: what the carried rest does to every boss.</summary>
        [UnityTest, Timeout(420000)] public IEnumerator Shows([Values("Metal", "Synth", "Grunge", "Dub", "Rap", "Punk", "Emo", "Pop")] string scene) => Duel($"shows_{scene.ToLowerInvariant()}", 0.9f, scene: scene, shows: true);

        /// <summary>Act 2: stand where no skull is falling, hop over rollers, sidestep shots, drink when hurt.</summary>
        private static void Survive(PlayerController player, BossController goat, ScriptedPlayerInput input, float skill)
        {
            Vector2 me = player.transform.position;
            float best = me.x, bestCost = float.MaxValue;
            for (float x = goat.MinX; x <= goat.MaxX; x += 0.4f)
            {
                float cost = Mathf.Abs(x - me.x);
                foreach (BossHazard h in goat.hazards.All)
                    if (h != null && h.InUse && h.Spec.Velocity.x == 0f && h.Position.y > 0.3f && Mathf.Abs(h.Position.x - x) < 0.95f) cost += 100f;
                if (cost < bestCost) { bestCost = cost; best = x; }
            }
            input.Move = Mathf.Abs(best - me.x) > 0.2f ? new Vector2(Mathf.Sign(best - me.x), 0f) : Vector2.zero;
            bool threatened = false;
            foreach (BossHazard h in goat.hazards.All)
            {
                if (h == null || !h.InUse || !h.Launched || h.Spec.Velocity.x == 0f) continue;
                Vector2 to = me + new Vector2(0f, 0.75f) - h.Position;
                if (Vector2.Dot(to, h.Spec.Velocity) <= 0f || to.magnitude > 3f) continue;
                threatened = true;
                if (Mathf.Abs(h.Spec.Velocity.y) < 0.1f) { if (to.magnitude < 2.2f && player.IsGrounded) input.PressJump(); }
                else if (to.magnitude < 1.5f && Random.value < skill) input.PressMoveTech();
            }
            if (!threatened && bestCost < 100f && player.Vitals.Health < 60f && player.Vitals.Flasks > 0) { input.Move = Vector2.zero; input.PressHeal(); }
        }

        /// <summary>Acts 4 and 5: hop over what rolls in low, walk out of marked ground.</summary>
        private static void AvoidHazards(PlayerController player, BossController goat, ScriptedPlayerInput input, float skill)
        {
            Vector2 me = player.transform.position;
            foreach (BossHazard h in goat.hazards.All)
            {
                if (h == null || !h.InUse || Mathf.Abs(h.Position.x - me.x) > 3f) continue;
                float dx = h.Position.x - me.x;
                if (Mathf.Abs(h.Spec.Velocity.x) > 0.1f)
                {
                    bool coming = dx * h.Spec.Velocity.x < 0f, low = h.Position.y < goat.FloorY + 1.4f;
                    if (coming && low && Mathf.Abs(dx) < 2.4f && player.IsGrounded && Random.value < skill) input.PressJump();
                }
                else if (Mathf.Abs(dx) < h.Spec.Size.x * 0.5f + 0.5f && me.y < goat.FloorY + 2f)
                    input.Move = new Vector2(dx > 0f ? -1f : 1f, 0f);
            }
        }

        private static IEnumerator Duel(string label, float dodgeChance, bool goatMoves = false, string scene = "Metal", string[] set = null, int rivals = 0, int seed = 7, bool shows = false)
        {
            string save = Path.Combine(Application.temporaryCachePath, "duel.json");
            GameProgress.UseStore(new ProgressStore(save, save + ".none"));
            GameProgress.NewGame();
            if (goatMoves) { GameProgress.RecordVictory(BossIds.MetalGoat); GameProgress.SetLoadout(MoveIds.MetalGoat); }
            if (set != null) { GameProgress.RecordVictory(MoveIds.BossOf(set[0])); GameProgress.SetLoadout(set); }
            foreach (string id in new[] { BossIds.MetalGoat, BossIds.SynthHawk, BossIds.KurtCrowbain, BossIds.BassPeacock, BossIds.McBamboo, BossIds.PunkRat, BossIds.EmoOwl })
                if (id != scene && GameProgress.Rivals(scene) < rivals) GameProgress.RecordVictory(id);
            SceneManager.LoadScene(scene);
            yield return null;
            yield return null;
            var director = Object.FindFirstObjectByType<EncounterDirector>();
            var player = Object.FindFirstObjectByType<PlayerController>();
            var input = new ScriptedPlayerInput();
            player.Input = input;
            Random.InitState(seed);
            Time.captureDeltaTime = 1f / 60f; // steady steps, as fast as the computer allows

            float until = Time.time + 25f;
            input.Move = Vector2.right;
            while (director.State != EncounterState.Intro && Time.time < until) yield return null;
            input.Move = Vector2.zero;
            while (director.State == EncounterState.Intro) { director.SkipDialogue(); yield return null; }

            var hurt = new Dictionary<string, float>();
            int telegraphs = 0, staggers = 0, answers = 0;
            void Dazed(GameObject who) => staggers++;
            void Answered(Vector2 at) => answers++;
            GameEvents.BossStaggered += Dazed;
            GameEvents.WordAnswered += Answered;
            float dodgeAt = -1f, start = Time.time;
            var acts = new List<string>();
            int act = 0;
            var outcomes = new Dictionary<string, int>();
            var used = new Dictionary<string, int>();
            void Tell(GameObject boss, string id, float seconds) { telegraphs++; used[id] = used.TryGetValue(id, out int times) ? times + 1 : 1; dodgeAt = Random.value < dodgeChance ? Time.time + Mathf.Max(0.22f, seconds - 0.05f + Random.Range(-0.08f, 0.08f)) : -1f; }
            void Hit(DamageInfo hit, HitOutcome outcome, GameObject target)
            {
                if (hit.Team != Team.Boss) return;
                string key = hit.AttackId + " " + outcome;
                outcomes[key] = outcomes.TryGetValue(key, out int n) ? n + 1 : 1;
                if (outcome == HitOutcome.Hit || outcome == HitOutcome.Killed) hurt[hit.AttackId] = (hurt.TryGetValue(hit.AttackId, out float d) ? d : 0f) + hit.Amount;
            }
            GameEvents.BossTelegraph += Tell;
            GameEvents.HitResolved += Hit;
            BossController goat = director.boss;
            RemixDiary diary = shows ? new RemixDiary(goat) : null;
            if (shows) { player.EquipRemixAttack(RemixAttacks.FunkyExplosion); player.RemixCinematics = false; }
            float nextPress = 0f;
            HawkPilot hawkPilot = goat is SynthHawkBoss ? new HawkPilot(dodgeChance) : null;
            CrowPilot crowPilot = goat is KurtCrowbainBoss ? new CrowPilot(dodgeChance) : null;
            PeacockPilot peacockPilot = goat is BassPeacockBoss ? new PeacockPilot(dodgeChance) : null;
            BambooPilot bambooPilot = goat is McBambooBoss ? new BambooPilot(dodgeChance) : null;
            RatPilot ratPilot = goat is PunkRatBoss ? new RatPilot(dodgeChance) : null;
            OwlPilot owlPilot = goat is EmoOwlBoss ? new OwlPilot(dodgeChance) : null;
            PopPilot popPilot = goat is ElectroPopFlamingoBoss ? new PopPilot(dodgeChance) : null;
            bool pilot = popPilot != null || owlPilot != null || ratPilot != null || hawkPilot != null || crowPilot != null || peacockPilot != null || bambooPilot != null;
            while ((director.State == EncounterState.Fighting || director.State == EncounterState.PhaseTransition) && Time.time - start < 420f)
            {
                if (shows) player.Vitals.GrantSafety(1f);
                if (goat.Act != act)
                {
                    act = goat.Act;
                    acts.Add($"act {act} at {Time.time - start:0}s with {player.Vitals.Health:0} health and {player.Vitals.Flasks} flasks");
                }
                float gap = goat.transform.position.x - player.transform.position.x;
                bool opening = goat.State == BossState.Recovering || goat.State == BossState.Staggered || goat.State == BossState.Idle;
                bool holdBack = crowPilot != null && goat.State == BossState.Telegraph && goat.CurrentAttackId == KurtCrowbainBoss.Feedback && dodgeChance > 0.5f
                    || goat is McBambooBoss listener && (listener.IsListening || goat.State == BossState.Telegraph && goat.CurrentAttackId == McBambooBoss.FlowState) && dodgeChance > 0.5f
                    || goat is ElectroPopFlamingoBoss star && star.IsPosing && dodgeChance > 0.5f;
                input.Move = Mathf.Abs(gap) > 1.7f ? new Vector2(Mathf.Sign(gap), 0f) : Vector2.zero;
                if (pilot && goat.Act == SynthHawkBoss.GridAct) dodgeAt = -1f;
                if (!pilot && goat.Act == 3) dodgeAt = -1f;
                if (goat.stages != null && goat.stages.Under != null)
                {
                    if (goat.stages.Under.course is ParadeCourse parade) ParadePilot.Step(player, parade, input);
                    else if (goat.stages.Under.course != null) OwlBridgePilot.Step(player, goat.stages.Under.course, input);
                    else if (goat.stages.Under.kind == PassageKind.Run) input.Move = new Vector2(goat.stages.Under.direction, 0f);
                    yield return null;
                    continue;
                }
                if (shows && player.RemixMeter >= 1f && goat.CanBeRemixed) { input.PressRemix(); yield return null; continue; }
                if (dodgeAt > 0f && Time.time >= dodgeAt) { dodgeAt = -1f; input.Move = new Vector2(Mathf.Sign(gap), 0f); input.PressMoveTech(); }
                else if (player.Vitals.Health < 50f && player.Vitals.Flasks > 0 && opening) { input.Move = Vector2.zero; input.PressHeal(); }
                else if (!goat.IsInvulnerable && !holdBack && player.OffHandCharges > 0 && Mathf.Abs(gap) > 2.2f && Mathf.Abs(gap) < 8f) { player.Face(gap); input.PressOffHand(); }
                else if (!(pilot && goat.IsInvulnerable) && !holdBack && Mathf.Abs(gap) < 2.2f && Time.time >= nextPress) { input.PressAttack(); nextPress = Time.time + 0.14f; }
                if (pilot)
                {
                    if (owlPilot != null || popPilot != null) dodgeAt = -1f;   // he goes by the glint, not by the start of a swing
                    bool busy = popPilot != null ? popPilot.Step(player, (ElectroPopFlamingoBoss)goat, input) : owlPilot != null ? owlPilot.Step(player, (EmoOwlBoss)goat, input) : ratPilot != null ? ratPilot.Step(player, (PunkRatBoss)goat, input) : hawkPilot != null ? hawkPilot.Step(player, goat, input) : crowPilot != null ? crowPilot.Step(player, goat, input) : peacockPilot != null ? peacockPilot.Step(player, goat, input) : bambooPilot.Step(player, (McBambooBoss)goat, input);
                    if (!busy && goat.Act == SynthHawkBoss.GridAct && player.Vitals.Health < 60f && player.Vitals.Flasks > 0 && !goat.hazards.All.Any(h => h != null && h.InUse)) { input.Move = Vector2.zero; input.PressHeal(); }
                    yield return null;
                    continue;
                }
                if (goat.Act == 2) Survive(player, goat, input, dodgeChance);
                if (goat.Act == 3 && goat.State != BossState.PhaseTransition) ChaseRunner.Step(player, (MetalGoatBoss)goat, input);
                if (goat.Act > 3) { input.JumpHeld = true; AvoidHazards(player, goat, input, dodgeChance); }
                yield return null;
            }
            Time.captureDeltaTime = 0f;
            Time.timeScale = 1f;   // the last blow still holds the picture
            GameEvents.BossTelegraph -= Tell;
            GameEvents.HitResolved -= Hit;
            GameEvents.BossStaggered -= Dazed;
            ratPilot?.Dispose();
            owlPilot?.Dispose();
            popPilot?.Dispose();
            diary?.Dispose();
            GameEvents.WordAnswered -= Answered;

            string report = $"{label}: {director.State} after {Time.time - start:0}s, boss {goat.Health:0}, Funky {player.Vitals.Health:0}, flasks left {player.Vitals.Flasks}, tells {telegraphs}, staggers {staggers}, words answered {answers}\n"
                + "  " + string.Join("; ", acts) + "\n"
                + "  damage taken: " + string.Join(", ", hurt.OrderByDescending(p => p.Value).Select(p => $"{p.Key} {p.Value:0}")) + "\n"
                + "  contacts: " + string.Join(", ", outcomes.OrderBy(p => p.Key).Select(p => $"{p.Key} x{p.Value}")) + "\n"
                + "  attacks used: " + string.Join(", ", used.OrderByDescending(p => p.Value).Select(p => $"{p.Key} x{p.Value}")) + (diary != null ? "\n  " + diary : "");
            Directory.CreateDirectory("Logs");
            File.WriteAllText($"Logs/duel_{label}.txt", report);
            GameProgress.UseStore(null);
            if (File.Exists(save)) File.Delete(save);
        }
    }
}
