using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace FunkyMonkey.Tests
{
    /// <summary>
    /// The pounce and the fine print with their real tells in the real scene. Every answer has to stay clean: running, jumping, and each Move Tech. The techs are
    /// asked for a quarter of a second after the mark and out of the middle of a combo, which is how a player gets caught.
    /// </summary>
    public class MantisPounceTests
    {
        private const float Reaction = 0.25f;
        private string save;

        [SetUp]
        public void SetUp()
        {
            save = Path.Combine(Application.temporaryCachePath, "mantis_pounce.json");
            if (File.Exists(save)) File.Delete(save);
            GameProgress.UseStore(new ProgressStore(save, save + ".none"));
            GameProgress.NewGame();
        }

        [TearDown]
        public void TearDown()
        {
            Time.captureDeltaTime = 0f;
            GameProgress.UseStore(null);
            if (File.Exists(save)) File.Delete(save);
        }

        private PlayerController player;
        private ScriptedPlayerInput input;
        private MainstreamMantisBoss mantis;

        /// <summary>The duel with this one attack.</summary>
        private IEnumerator Begin(string attack)
        {
            MainstreamMantisTests.Load();
            yield return null;
            yield return null;
            Time.captureDeltaTime = 1f / 60f;
            var director = Object.FindFirstObjectByType<EncounterDirector>();
            player = Object.FindFirstObjectByType<PlayerController>();
            input = new ScriptedPlayerInput { Move = Vector2.right };
            player.Input = input;
            for (float t = 0f; t < 25f && director.State != EncounterState.Intro; t += Time.deltaTime) yield return null;
            input.Move = Vector2.zero;
            for (float t = 0f; t < 10f && director.State == EncounterState.Intro; t += Time.deltaTime) { director.SkipDialogue(); yield return null; }

            mantis = (MainstreamMantisBoss)director.boss;
            mantis.definition = Object.Instantiate(mantis.definition);
            mantis.definition.attacks.RemoveAll(a => a.id != attack);
            BossAttackDefinition only = mantis.definition.attacks.Single();
            only.minRange = 0f; only.maxRange = 99f; only.cooldown = 0f; only.followUps.Clear();
        }

        [UnityTest, Timeout(120000)]
        public IEnumerator EveryAnswerIsClean([Values("run", "jump", MoveTechIds.Dodge, MoveTechIds.IronGuard, MoveTechIds.PhaseShift, MoveTechIds.ShoulderRush, MoveTechIds.Parry,
            MoveTechIds.Scurry, MoveTechIds.ShadowGlide, MoveTechIds.SpotlightStep, MoveTechIds.BassLeap)] string answer)
        {
            yield return Begin(MainstreamMantisBoss.Pounce);
            bool tech = answer.StartsWith("tech.");
            if (tech) player.EquipMoveTech(answer);

            float marked = -1f, lands = 0f;
            int pounces = 0;
            var struck = new List<string>();
            float used = -99f;
            void Used(GameObject who, string id) => used = Time.time;
            void Mark(GameObject who, string id, float seconds) { if (id == MainstreamMantisBoss.PounceLanding) { marked = Time.time; lands = Time.time + seconds; pounces++; } }
            void Hit(DamageInfo hit, HitOutcome outcome, GameObject target)
            {
                if (hit.Team == Team.Boss && (outcome == HitOutcome.Hit || outcome == HitOutcome.Killed)) struck.Add($"{hit.AttackId} {hit.Amount:0} at {Time.time - lands:0.00}, {player.State}, tech used at {used - lands:0.00}");
            }
            GameEvents.BossTelegraph += Mark;
            GameEvents.MoveTechUsed += Used;
            GameEvents.HitResolved += Hit;

            // What stays where it is meets the first blow and jumps over the second; what travels is simply gone.
            bool stays = answer is MoveTechIds.IronGuard or MoveTechIds.Parry or MoveTechIds.SpotlightStep;
            int done = 0, hopped = 0;
            for (float t = 0f; t < 40f && !(pounces >= 3 && Time.time > lands + 0.7f); t += Time.deltaTime)
            {
                yield return null;
                if (marked < 0f || Time.time > lands + 0.6f)
                {
                    player.Vitals.RefillForEncounter();   // not during the blow: it also forgets a guard
                    input.Move = Vector2.zero;
                    if (tech && mantis.State != BossState.PhaseTransition) input.PressAttack();   // greedy to the last moment
                    continue;
                }
                // Away from the nearer wall, so that there is room.
                float away = player.transform.position.x < (mantis.MinX + mantis.MaxX) * 0.5f ? 1f : -1f;
                if (input.Move.x == 0f || Time.time - marked < Time.deltaTime) input.Move = new Vector2(away, 0f);
                if (answer == "run") continue;
                if (answer == "jump")
                {
                    if (done < pounces && Time.time >= lands - 0.3f) { done = pounces; input.PressJump(); }
                    continue;
                }
                float when = answer == MoveTechIds.SpotlightStep ? lands - 0.22f : stays ? lands - 0.08f : answer == MoveTechIds.BassLeap ? lands - 0.12f : marked + Reaction;
                if (Time.time < when) { if (stays) input.Move = Vector2.zero; continue; }
                if (done < pounces) { done = pounces; input.PressMoveTech(); }
                else if (stays && hopped < pounces && Time.time >= lands + (answer == MoveTechIds.SpotlightStep ? 0.24f : 0.2f)) { hopped = pounces; input.PressJump(); }
            }
            GameEvents.BossTelegraph -= Mark;
            GameEvents.MoveTechUsed -= Used;
            GameEvents.HitResolved -= Hit;
            Assert.GreaterOrEqual(pounces, 3, "he pounced");
            Assert.IsEmpty(struck, answer + ": " + string.Join("; ", struck));
        }

        /// <summary>Out of the middle of a combo, too: a step aside when the first line hangs, or a dodge on the glint wherever he stands.</summary>
        [UnityTest, Timeout(120000)]
        public IEnumerator TheFinePrintHasTwoAnswers([Values("step", MoveTechIds.Dodge, "late dodge", "late dodge, no grace")] string answer)
        {
            yield return Begin(MainstreamMantisBoss.FinePrint);
            // Pressed just before the lines close: the button needs a frame and a physics step to reach his body.
            float early = answer.StartsWith("late") ? 0.025f : 0.06f;
            if (answer.EndsWith("no grace")) mantis.printGrace = 0f;
            float first = -1f, strikes = -1f, struckAt = 0f, pressed = 0f, used = 0f, from = 0f, way = 1f;
            string during = "";
            int prints = 0;
            var struck = new List<string>();
            void Glint(GameObject who, Vector2 at, float seconds) => struckAt = strikes = Time.time + seconds;
            void Used(GameObject who, string id) => used = Time.time;
            void Hit(DamageInfo hit, HitOutcome outcome, GameObject target)
            {
                if (hit.Team == Team.Boss && (outcome == HitOutcome.Hit || outcome == HitOutcome.Killed)) struck.Add($"{hit.AttackId} at {Time.time - struckAt:0.000}, pressed {pressed - struckAt:0.000} during {during}, began {used - struckAt:0.000}, volley {prints}");
            }
            GameEvents.BossGlint += Glint;
            GameEvents.MoveTechUsed += Used;
            GameEvents.HitResolved += Hit;
            for (float t = 0f; t < 90f && prints < 10; t += Time.deltaTime)
            {
                yield return null;
                input.Move = Vector2.zero;
                bool hangs = mantis.hazards.All.Any(h => h != null && h.InUse && h.Spec.Kind == BossHazardKind.Print);
                float x = player.transform.position.x;
                if (!hangs)
                {
                    if (first > 0f) { prints++; first = strikes = -1f; }
                    player.Vitals.RefillForEncounter();
                    if (answer != "step") input.PressAttack();
                    continue;
                }
                if (first < 0f) { first = Time.time; from = x; way = x < (mantis.MinX + mantis.MaxX) * 0.5f ? 1f : -1f; }
                if (answer == "step") { if (Time.time >= first + Reaction && Mathf.Abs(x - from) < 1.55f) input.Move = new Vector2(way, 0f); }
                else if (strikes > 0f && Time.time >= strikes - early) { strikes = -1f; pressed = Time.time; during = player.State.ToString(); input.PressMoveTech(); }
            }
            GameEvents.BossGlint -= Glint;
            GameEvents.MoveTechUsed -= Used;
            GameEvents.HitResolved -= Hit;
            Assert.AreEqual(10, prints, "he printed");
            Debug.Log($"Fine print, {answer}: {struck.Count} of {prints} hit him. " + string.Join("; ", struck));
            if (mantis.printGrace > 0f) Assert.IsEmpty(struck, answer + ": " + string.Join("; ", struck));
            else Assert.IsNotEmpty(struck, "this is what the grace is for");
        }
    }
}
