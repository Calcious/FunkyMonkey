using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>Starting data for Emo Owl. All numbers are provisional.</summary>
    public static class EmoOwlContent
    {
        public static void Fill(BossDefinition d)
        {
            d.id = BossIds.EmoOwl;
            d.displayName = "Emo Owl";
            d.titleLine = "The Melancholy Messenger";
            d.sceneName = "Emo";
            d.moveTechRewardId = MoveTechIds.ShadowGlide;
            d.outerMusicId = "music.owl.lounge";
            d.duelMusicId = "music.owl.duel";

            // Act 1: 400, act 3: 505 less what he lost in the belfry, act 4: 495, act 5: 700. Act 2 ends by script.
            d.maxHealth = 2350f;
            d.targetSeconds = 280f;
            d.actThresholds = new List<float> { 0.81f, 0f, 0.57f, 0.334f };
            d.actTuning = new List<BossActTuning>
            {
                new BossActTuning { comboChance = 0.7f },
                new BossActTuning(),
                new BossActTuning { telegraphScale = 0.95f, idleScale = 0.85f, moveScale = 1.1f, comboChance = 0.85f },
                new BossActTuning { telegraphScale = 0.92f, recoveryScale = 0.95f, idleScale = 0.75f, moveScale = 1.15f, comboChance = 0.9f },
                new BossActTuning { telegraphScale = 0.88f, recoveryScale = 0.92f, idleScale = 0.65f, moveScale = 1.25f, comboChance = 0.9f }
            };
            d.transitionSeconds = 1.3f;
            d.staggerMax = 125f;
            d.staggerSeconds = 2.6f;
            d.staggerDecayPerSecond = 3.75f;
            d.staggerInterruptsAttacks = false;
            d.bodySize = new Vector2(1.2f, 2.3f);
            d.moveSpeed = 4.2f;
            d.stopDistance = 2.2f;
            d.idleSeconds = 0.3f;
            d.maxApproachSeconds = 1.4f;
            d.minTelegraphSeconds = 0.38f;
            d.minRecoverySeconds = 0.6f;
            d.maxComboLength = 4;
            d.breathPerAttack = 0.35f;
            d.contact = new BossContactRules();

            d.attacks = new List<BossAttackDefinition>
            {
                new BossAttackDefinition
                {
                    id = EmoOwlBoss.SilentWing, telegraph = 0.45f, active = 0.5f, recovery = 1f, cooldown = 3f,
                    damage = 15f, knockback = 5f, hitstop = 0.07f, minRange = 0f, maxRange = 8f, weight = 2f, moveSpeed = 26f,
                    acts = new List<int> { 1, 3, 4, 5 }, followUps = new List<string> { EmoOwlBoss.FallingFeather, EmoOwlBoss.MoonlitLament, EmoOwlBoss.FinalGoodbye },
                    windows = new List<BossHitWindow> { Window(0.1f, 0.34f, 0.6f, 0.75f, 2.8f, 1.1f) }
                },
                new BossAttackDefinition
                {
                    id = EmoOwlBoss.FallingFeather, telegraph = 0.5f, active = 1.2f, recovery = 1.1f, cooldown = 5f,
                    damage = 18f, knockback = 7f, hitstop = 0.1f, heavy = true, minRange = 0f, maxRange = 30f, weight = 1.3f,
                    acts = new List<int> { 1, 3, 4, 5 }, followUps = new List<string> { EmoOwlBoss.SilentWing, EmoOwlBoss.Moths },
                    windows = new List<BossHitWindow> { Window(0.9f, 1.02f, 0f, 0.8f, 2.8f, 1.7f) }
                },
                new BossAttackDefinition
                {
                    id = EmoOwlBoss.MoonlitLament, telegraph = 0.6f, active = 1.1f, recovery = 1.1f, cooldown = 6f,
                    damage = 12f, knockback = 6f, hitstop = 0.06f, minRange = 0f, maxRange = 5f, weight = 1.4f,
                    acts = new List<int> { 1, 3, 4, 5 }, followUps = new List<string> { EmoOwlBoss.SilentWing, EmoOwlBoss.QuillRain },
                    windows = new List<BossHitWindow> { Window(0.16f, 0.26f, 0f, 0.5f, 4f, 0.9f), Window(0.44f, 0.54f, 0f, 0.5f, 7f, 0.9f), Window(0.72f, 0.82f, 0f, 0.5f, 10f, 0.9f) }
                },
                new BossAttackDefinition
                {
                    id = EmoOwlBoss.MidnightWaltz, telegraph = 0.6f, active = 3f, recovery = 1.4f, cooldown = 9f,
                    damage = 13f, knockback = 5f, hitstop = 0.06f, minRange = 0f, maxRange = 30f, weight = 1.3f,
                    acts = new List<int> { 3, 4, 5 }, followUps = new List<string> { EmoOwlBoss.MoonlitLament, EmoOwlBoss.FinalGoodbye },
                    windows = new List<BossHitWindow> { Window(0.36f, 0.6f, 0f, 0.8f, 2.1f, 1.3f), Window(1.05f, 1.29f, 0f, 0.8f, 2.1f, 1.3f), Window(1.74f, 1.98f, 0f, 0.8f, 2.1f, 1.3f), Window(2.55f, 2.79f, 0f, 0.8f, 2.1f, 1.3f) }
                },
                new BossAttackDefinition
                {
                    id = EmoOwlBoss.QuillRain, telegraph = 0.6f, active = 2.4f, recovery = 0.9f, cooldown = 10f,
                    damage = 8f, knockback = 3f, hitstop = 0.04f, minRange = 2.5f, maxRange = 30f, weight = 1.1f,
                    acts = new List<int> { 1, 4, 5 }, followUps = new List<string> { EmoOwlBoss.SilentWing, EmoOwlBoss.FallingFeather }
                },
                new BossAttackDefinition
                {
                    id = EmoOwlBoss.Moths, telegraph = 0.6f, active = 1f, recovery = 0.8f, cooldown = 13f,
                    damage = 7f, knockback = 2f, hitstop = 0.03f, minRange = 2f, maxRange = 30f, weight = 1f,
                    acts = new List<int> { 3, 4, 5 }, followUps = new List<string> { EmoOwlBoss.SilentWing, EmoOwlBoss.MidnightWaltz }
                },
                new BossAttackDefinition
                {
                    // Act 2 is all of it.
                    id = EmoOwlBoss.SilentHunt, telegraph = 0.8f, active = 26f, recovery = 1f, cooldown = 0f,
                    damage = 14f, knockback = 6f, hitstop = 0.07f, minRange = 0f, maxRange = 30f, weight = 0f, acts = new List<int> { 2 }
                },
                new BossAttackDefinition
                {
                    id = EmoOwlBoss.CandlesOut, telegraph = 0.9f, active = 3.5f, recovery = 1.4f, cooldown = 14f,
                    damage = 18f, knockback = 3f, hitstop = 0.08f, minRange = 0f, maxRange = 30f, weight = 1.5f, acts = new List<int> { 3 }
                },
                new BossAttackDefinition
                {
                    id = EmoOwlBoss.FinalGoodbye, telegraph = 0.6f, active = 1.9f, recovery = 1.2f, cooldown = 8f,
                    damage = 13f, knockback = 3f, hitstop = 0.08f, minRange = 0f, maxRange = 9f, weight = 1.4f,
                    acts = new List<int> { 4, 5 }, followUps = new List<string> { EmoOwlBoss.QuillRain, EmoOwlBoss.SilentWing },
                    windows = new List<BossHitWindow> { Window(0.14f, 0.34f, 0.2f, 1.2f, 3f, 2.2f) }
                },
                new BossAttackDefinition
                {
                    id = EmoOwlBoss.BleedingMoon, telegraph = 1f, active = 2f, recovery = 1.5f, cooldown = 14f,
                    damage = 20f, knockback = 7f, hitstop = 0.14f, minRange = 0f, maxRange = 30f, weight = 1.1f, acts = new List<int> { 4, 5 }
                },
                new BossAttackDefinition
                {
                    id = EmoOwlBoss.LastSong, telegraph = 1.2f, active = 4.4f, recovery = 2.5f, cooldown = 16f,
                    damage = 13f, knockback = 6f, hitstop = 0.08f, minRange = 0f, maxRange = 30f, weight = 1f, acts = new List<int> { 5 },
                    windows = new List<BossHitWindow>
                    {
                        Window(0.35f, 0.59f, 0f, 0.8f, 2.1f, 1.3f), Window(0.9f, 1.14f, 0f, 0.8f, 2.1f, 1.3f), Window(1.45f, 1.69f, 0f, 0.8f, 2.1f, 1.3f),
                        Window(3.8f, 3.97f, 0f, 1.1f, 7f, 2.2f, 2f)
                    }
                }
            };

            const string owl = "Emo Owl", funky = "Funky";
            d.introLines = new List<BossDialogueLine>
            {
                new BossDialogueLine(owl, "You came. They always come. They never stay."),
                new BossDialogueLine(funky, "I walked through the door ten seconds ago."),
                new BossDialogueLine(owl, "Ten seconds. Ten years. The rain counts neither."),
                new BossDialogueLine(funky, "Is that from the little book?"),
                new BossDialogueLine(owl, "It is ALL from the little book.")
            };
            d.defeatLines = new List<BossDialogueLine>
            {
                new BossDialogueLine(owl, "Even in victory, no one truly wins."),
                new BossDialogueLine(funky, "Feels a bit like winning from here."),
                new BossDialogueLine(owl, "...That is a good line. May I write it down?"),
                new BossDialogueLine(funky, "Only if you finish it with a happy chord.")
            };
            d.playerLostLines = new List<BossDialogueLine> { new BossDialogueLine(owl, "I will write you a verse. A short one.") };
        }

        /// <summary>What he has practiced since his rivals fell. Changes his own copy only. The returning quills live in the boss.</summary>
        public static void Learn(BossDefinition d, int level)
        {
            if (level < BossGrowth.Ability) return;
            d.attacks.Add(new BossAttackDefinition
            {
                id = EmoOwlBoss.NightTerror, telegraph = 0.7f, active = 3.7f, recovery = 1.3f, cooldown = 13f,
                damage = 14f, knockback = 6f, hitstop = 0.08f, minRange = 0f, maxRange = 30f, weight = 1.2f, acts = new List<int> { 1, 4, 5 },
                followUps = new List<string> { EmoOwlBoss.SilentWing },
                windows = new List<BossHitWindow> { Window(0.95f, 1.35f, 0f, 0.8f, 2.1f, 1.2f), Window(2f, 2.4f, 0f, 0.8f, 2.1f, 1.2f), Window(3.05f, 3.45f, 0f, 0.8f, 2.1f, 1.2f) }
            });
            d.FindAttack(EmoOwlBoss.MoonlitLament).followUps.Add(EmoOwlBoss.NightTerror);
        }

        private static BossHitWindow Window(float start, float end, float x, float y, float width, float height, float share = 1f) =>
            new BossHitWindow { start = start, end = end, offset = new Vector2(x, y), size = new Vector2(width, height), damageScale = share };
    }
}
