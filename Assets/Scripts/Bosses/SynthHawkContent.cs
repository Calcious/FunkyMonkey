using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>Starting data for Synth Hawk. All numbers are provisional.</summary>
    public static class SynthHawkContent
    {
        public static void Fill(BossDefinition d)
        {
            d.id = BossIds.SynthHawk;
            d.displayName = "Synth Hawk";
            d.titleLine = "The Last Transmission";
            d.sceneName = "Synth";
            d.moveTechRewardId = MoveTechIds.PhaseShift;
            d.outerMusicId = "music.synth.lounge";
            d.duelMusicId = "music.synth.duel";

            // Act 1: 390, act 3: 371, act 4: 449, act 5: 741, the most of all. Act 2 ends by script.
            d.maxHealth = 1800f;
            d.targetSeconds = 270f;
            d.actThresholds = new List<float> { 0.8f, 0f, 0.61f, 0.38f };
            d.actTuning = new List<BossActTuning>
            {
                new BossActTuning { comboChance = 0.5f, chain = 2 },
                new BossActTuning(),
                new BossActTuning { telegraphScale = 0.95f, idleScale = 0.85f, moveScale = 1.15f, comboChance = 0.65f, chain = 3 },
                new BossActTuning { telegraphScale = 0.9f, recoveryScale = 0.95f, idleScale = 0.7f, moveScale = 1.25f, comboChance = 0.75f, chain = 3 },
                new BossActTuning { telegraphScale = 0.84f, recoveryScale = 0.9f, idleScale = 0.5f, moveScale = 1.4f, comboChance = 0.8f, chain = 4 }
            };
            d.transitionSeconds = 1.3f;
            d.staggerMax = 100f;
            d.staggerSeconds = 2.4f;
            d.staggerDecayPerSecond = 3.75f;
            d.staggerInterruptsAttacks = false;
            d.bodySize = new Vector2(1.3f, 2.4f);
            d.moveSpeed = 4f;
            d.stopDistance = 2f;
            d.idleSeconds = 0.42f;
            d.maxApproachSeconds = 1.8f;
            d.minTelegraphSeconds = 0.45f;
            d.minRecoverySeconds = 0.5f;
            d.maxComboLength = 3;
            d.breathPerAttack = 0.2f;
            d.patience = 3;
            d.answerId = SynthHawkBoss.NeonCross;
            d.contact = new BossContactRules();

            var array = new BossAttackDefinition
            {
                id = SynthHawkBoss.AfterimageArray, telegraph = 0.9f, active = 1.35f, recovery = 1.1f, cooldown = 7f,
                damage = 12f, knockback = 6f, hitstop = 0.06f, minRange = 0f, maxRange = 14f, weight = 1f, acts = new List<int> { 1, 4, 5 }
            };
            for (int i = 0; i < 3; i++) array.windows.Add(Window(0.08f + i * 0.45f, 0.24f + i * 0.45f, 0f, 0.9f, 1.8f, 1.3f));

            var spiral = new BossAttackDefinition
            {
                id = SynthHawkBoss.PrismSpiral, telegraph = 0.7f, active = 1.2f, recovery = 1f, cooldown = 6f,
                damage = 11f, knockback = 7f, hitstop = 0.05f, minRange = 0f, maxRange = 5f, weight = 1.1f, acts = new List<int> { 4, 5 }
            };
            for (int i = 0; i < 3; i++) spiral.windows.Add(Window(i * 0.3f, i * 0.3f + 0.2f, 0f, 1.2f, 2.8f, 2.4f));

            d.attacks = new List<BossAttackDefinition>
            {
                new BossAttackDefinition
                {
                    id = SynthHawkBoss.LaserDraw, telegraph = 0.7f, active = 0.35f, recovery = 0.85f, cooldown = 2.5f,
                    damage = 18f, knockback = 7f, hitstop = 0.08f, minRange = 2.5f, maxRange = 30f, weight = 1.3f,
                    acts = new List<int> { 1, 3, 4, 5 }, followUps = new List<string> { SynthHawkBoss.NeonCross, SynthHawkBoss.NeonDivebomb, SynthHawkBoss.AfterimageArray }, moveSpeed = 32f,
                    windows = new List<BossHitWindow> { Window(0f, 0.28f, 0f, 0.9f, 1.8f, 1.2f) }
                },
                new BossAttackDefinition
                {
                    id = SynthHawkBoss.NeonCross, telegraph = 0.65f, active = 0.5f, recovery = 0.8f, cooldown = 1f,
                    damage = 12f, knockback = 5f, hitstop = 0.06f, minRange = 0f, maxRange = 4f, weight = 1.5f,
                    acts = new List<int> { 1, 3, 4, 5 }, followUps = new List<string> { SynthHawkBoss.LaserDraw, SynthHawkBoss.PrismSpiral, SynthHawkBoss.NeonDivebomb },
                    windows = new List<BossHitWindow> { Window(0f, 0.1f, 1.6f, 1.1f, 2.8f, 2f), Window(0.11f, 0.22f, 1.6f, 1.1f, 2.8f, 2f) }
                },
                array,
                spiral,
                new BossAttackDefinition
                {
                    id = SynthHawkBoss.NeonDivebomb, telegraph = 0.6f, active = 1.5f, recovery = 1.2f, cooldown = 6f,
                    damage = 20f, knockback = 9f, hitstop = 0.12f, heavy = true, minRange = 0f, maxRange = 30f, weight = 1.1f,
                    acts = new List<int> { 1, 3, 4, 5 },
                    windows = new List<BossHitWindow> { Window(1.2f, 1.32f, 0f, 0.8f, 3.4f, 1.6f) }
                },
                new BossAttackDefinition
                {
                    id = SynthHawkBoss.NeonGrid, telegraph = 1f, active = 16f, recovery = 0f, cooldown = 0f,
                    damage = 8f, knockback = 5f, hitstop = 0.05f, weight = 0f, acts = new List<int> { 2 }
                },
                new BossAttackDefinition
                {
                    id = SynthHawkBoss.SkylineStrafe, telegraph = 0.6f, active = 3f, recovery = 1.3f, cooldown = 9f,
                    damage = 14f, knockback = 7f, hitstop = 0.07f, minRange = 0f, maxRange = 30f, weight = 1f, acts = new List<int> { 3, 5 }
                },
                new BossAttackDefinition
                {
                    id = SynthHawkBoss.Arpeggio, telegraph = 0.6f, active = 4f, recovery = 1f, cooldown = 7f,
                    damage = 7f, knockback = 5f, hitstop = 0.05f, minRange = 0f, maxRange = 30f, weight = 0.9f, acts = new List<int> { 3, 4, 5 }
                },
                new BossAttackDefinition
                {
                    id = SynthHawkBoss.ThunderChord, telegraph = 0.9f, active = 1.4f, recovery = 1.1f, cooldown = 9f,
                    damage = 10f, knockback = 6f, hitstop = 0.06f, minRange = 0f, maxRange = 30f, weight = 1f, acts = new List<int> { 5 }
                },
                new BossAttackDefinition
                {
                    id = SynthHawkBoss.FinalTransmission, telegraph = 1.3f, active = 1.5f, recovery = 1.7f, cooldown = 13f,
                    damage = 26f, knockback = 9f, hitstop = 0.14f, heavy = true, minRange = 0f, maxRange = 30f, weight = 0.9f, acts = new List<int> { 5 },
                    windows = new List<BossHitWindow> { Window(0.15f, 1.1f, 1.9f, 1.15f, 2f, 1.5f) }   // the mouth of the beam; the rest is a hazard
                }
            };

            d.FindAttack(SynthHawkBoss.NeonDivebomb).followUps = new List<string> { SynthHawkBoss.LaserDraw, SynthHawkBoss.NeonCross };
            d.FindAttack(SynthHawkBoss.AfterimageArray).followUps = new List<string> { SynthHawkBoss.NeonCross, SynthHawkBoss.PrismSpiral };
            d.FindAttack(SynthHawkBoss.PrismSpiral).followUps = new List<string> { SynthHawkBoss.LaserDraw };
            foreach (BossAttackDefinition a in d.attacks) a.damage = Mathf.Round(a.damage * 1.15f);

            const string hawk = "Synth Hawk", funky = "Funky";
            d.introLines = new List<BossDialogueLine>
            {
                new BossDialogueLine(hawk, "..."),
                new BossDialogueLine(funky, "Strong opener. Love the rain. Do you rent it by the hour?"),
                new BossDialogueLine(hawk, "The city never sleeps. Neither do I."),
                new BossDialogueLine(funky, "I nap twice a day. It does wonders for the coat."),
                new BossDialogueLine(hawk, "...End transmission.")
            };
            d.defeatLines = new List<BossDialogueLine>
            {
                new BossDialogueLine(hawk, "The signal... fades."),
                new BossDialogueLine(funky, "Nah. You just needed a bass line."),
                new BossDialogueLine(hawk, "...That was almost warm.")
            };
            d.playerLostLines = new List<BossDialogueLine> { new BossDialogueLine(hawk, "Static. Like all the others.") };
        }

        /// <summary>What he has practiced since the others fell. Only for his own copy of the definition.</summary>
        public static void Grow(BossDefinition d, int level)
        {
            // Long enough to wait and come back along the line. It ends as soon as he is back.
            if (level >= BossGrowth.Twist) d.FindAttack(SynthHawkBoss.LaserDraw).active = 1.2f;
            if (level < BossGrowth.Ability) return;
            GrownAttacks.Learn(d, new BossAttackDefinition
            {
                id = SynthHawkBoss.Hologram, telegraph = 0.75f, active = 1.5f, recovery = 1.6f, cooldown = 10f,
                damage = 11f, knockback = 6f, hitstop = 0.06f, minRange = 0f, maxRange = 14f, weight = 1.5f, acts = new List<int> { 1, 4, 5 }
            }, SynthHawkBoss.NeonCross);
        }

        private static BossHitWindow Window(float start, float end, float x, float y, float width, float height) =>
            new BossHitWindow { start = start, end = end, offset = new Vector2(x, y), size = new Vector2(width, height) };
    }
}
