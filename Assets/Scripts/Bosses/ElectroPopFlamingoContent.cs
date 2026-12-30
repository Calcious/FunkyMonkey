using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>Starting data for Electro Pop Flamingo. All numbers are provisional.</summary>
    public static class ElectroPopFlamingoContent
    {
        public static void Fill(BossDefinition d)
        {
            d.id = BossIds.ElectroPopFlamingo;
            d.displayName = "Electro Pop Flamingo";
            d.titleLine = "The Dance Floor Diva";
            d.sceneName = "Pop";
            d.moveTechRewardId = MoveTechIds.SpotlightStep;
            d.outerMusicId = "music.pop.lounge";
            d.duelMusicId = "music.pop.duel";

            // Act 1: 495, act 3: 630, act 4: 660, act 5: 965. Act 2 ends by script and costs her nothing.
            d.maxHealth = 2750f;
            d.targetSeconds = 285f;
            d.actThresholds = new List<float> { 0.82f, 0f, 0.59f, 0.35f };
            d.actTuning = new List<BossActTuning>
            {
                new BossActTuning { comboChance = 0.85f },
                new BossActTuning(),
                new BossActTuning { telegraphScale = 0.95f, idleScale = 0.6f, moveScale = 1.1f, comboChance = 0.85f },
                new BossActTuning { telegraphScale = 0.92f, recoveryScale = 0.95f, idleScale = 0.5f, moveScale = 1.15f, comboChance = 0.9f },
                new BossActTuning { telegraphScale = 0.88f, recoveryScale = 0.92f, idleScale = 0.4f, moveScale = 1.25f, comboChance = 0.9f }
            };
            d.transitionSeconds = 1.3f;
            d.staggerMax = 150f;
            d.staggerSeconds = 2.6f;
            d.staggerDecayPerSecond = 3.75f;
            d.staggerInterruptsAttacks = false;
            d.bodySize = new Vector2(1.1f, 2.4f);
            d.moveSpeed = 4.6f;
            d.stopDistance = 2.1f;
            d.idleSeconds = 0.3f;
            d.maxApproachSeconds = 1.4f;
            d.minTelegraphSeconds = 0.38f;
            d.minRecoverySeconds = 0.6f;
            d.maxComboLength = 4;
            d.breathPerAttack = 0.25f;
            // Three moves in one opening are his. The fourth she answers from behind.
            d.patience = 3;
            d.answerId = ElectroPopFlamingoBoss.SpotlightStep;
            d.contact = new BossContactRules();

            d.attacks = new List<BossAttackDefinition>
            {
                new BossAttackDefinition
                {
                    id = ElectroPopFlamingoBoss.SpotlightStep, telegraph = 0.45f, active = 2.1f, recovery = 1f, cooldown = 3f,
                    damage = 16f, knockback = 6f, hitstop = 0.07f, minRange = 0f, maxRange = 12f, weight = 2f,
                    acts = new List<int> { 1, 3, 4, 5 }, followUps = new List<string> { ElectroPopFlamingoBoss.FlashDance, ElectroPopFlamingoBoss.GlitterBurst },
                    windows = new List<BossHitWindow> { Window(ElectroPopFlamingoBoss.StepLock, 0.42f, 1.3f, 1f, 2.8f, 1f) }
                },
                new BossAttackDefinition
                {
                    // Low, high, low. The high one passes over somebody who stands.
                    id = ElectroPopFlamingoBoss.FlashDance, telegraph = 0.45f, active = 1.5f, recovery = 1f, cooldown = 4f,
                    damage = 14f, knockback = 4f, hitstop = 0.05f, minRange = 0f, maxRange = 5.5f, weight = 1.8f, moveSpeed = 8f,
                    acts = new List<int> { 1, 3, 4, 5 }, followUps = new List<string> { ElectroPopFlamingoBoss.SpotlightStep, ElectroPopFlamingoBoss.GlitterBurst, ElectroPopFlamingoBoss.PrismFan },
                    windows = new List<BossHitWindow> { Window(0.1f, 0.2f, 1.7f, 0.5f, 3.4f, 0.9f), Window(0.42f, 0.52f, 1.7f, 2.6f, 3.4f, 1.5f), Window(1.1f, 1.22f, 1.7f, 0.5f, 3.4f, 0.9f, 1.25f) }
                },
                new BossAttackDefinition
                {
                    id = ElectroPopFlamingoBoss.GlitterBurst, telegraph = 0.55f, active = 1.4f, recovery = 1.1f, cooldown = 7f,
                    damage = 14f, knockback = 6f, hitstop = 0.06f, minRange = 0f, maxRange = 9f, weight = 1.3f,
                    acts = new List<int> { 1, 3, 4, 5 }, followUps = new List<string> { ElectroPopFlamingoBoss.SpotlightStep },
                    windows = new List<BossHitWindow> { Window(0.17f, 0.32f, 0f, 0.9f, 3.6f, 1.7f) }
                },
                new BossAttackDefinition
                {
                    id = ElectroPopFlamingoBoss.PrismFan, telegraph = 0.6f, active = 1.5f, recovery = 1f, cooldown = 7f,
                    damage = 13f, knockback = 4f, hitstop = 0.05f, minRange = 2.5f, maxRange = 30f, weight = 1.6f,
                    acts = new List<int> { 1, 4, 5 }, followUps = new List<string> { ElectroPopFlamingoBoss.SpotlightStep, ElectroPopFlamingoBoss.StarSpin }
                },
                new BossAttackDefinition
                {
                    // Ends when she has been at both edges; the longest way takes 3.3 seconds.
                    id = ElectroPopFlamingoBoss.StarSpin, telegraph = 0.6f, active = 3.6f, recovery = 1.3f, cooldown = 9f,
                    damage = 14f, knockback = 6f, hitstop = 0.06f, minRange = 0f, maxRange = 30f, weight = 1.3f,
                    acts = new List<int> { 3, 4, 5 }, followUps = new List<string> { ElectroPopFlamingoBoss.FlashDance, ElectroPopFlamingoBoss.GlitterBurst }
                },
                new BossAttackDefinition
                {
                    // Act 2 is all of it.
                    id = ElectroPopFlamingoBoss.FollowSpot, telegraph = 0.8f, active = 28f, recovery = 1f, cooldown = 0f,
                    damage = 13f, knockback = 3f, hitstop = 0.06f, minRange = 0f, maxRange = 30f, weight = 0f, acts = new List<int> { 2 }
                },
                new BossAttackDefinition
                {
                    id = ElectroPopFlamingoBoss.Copycat, telegraph = 0.7f, active = 3.5f, recovery = 1.4f, cooldown = 11f,
                    damage = 14f, knockback = 4f, hitstop = 0.06f, minRange = 0f, maxRange = 30f, weight = 1.8f, acts = new List<int> { 3, 5 }
                },
                new BossAttackDefinition
                {
                    id = ElectroPopFlamingoBoss.Searchlights, telegraph = 0.7f, active = 3.6f, recovery = 1.2f, cooldown = 11f,
                    damage = 13f, knockback = 4f, hitstop = 0.06f, minRange = 0f, maxRange = 30f, weight = 1.5f, acts = new List<int> { 4, 5 }
                },
                new BossAttackDefinition
                {
                    id = ElectroPopFlamingoBoss.StarlightCascade, telegraph = 1f, active = 2.6f, recovery = 1.5f, cooldown = 12f,
                    damage = 12f, knockback = 4f, hitstop = 0.1f, minRange = 0f, maxRange = 30f, weight = 1.4f, acts = new List<int> { 4, 5 }
                },
                new BossAttackDefinition
                {
                    id = ElectroPopFlamingoBoss.SupernovaFinale, telegraph = 1.2f, active = 4.2f, recovery = 2.6f, cooldown = 14f,
                    damage = 16f, knockback = 6f, hitstop = 0.08f, minRange = 0f, maxRange = 30f, weight = 1.4f, moveSpeed = 15f, acts = new List<int> { 5 },
                    windows = new List<BossHitWindow>
                    {
                        Window(0.25f, 0.35f, 1.2f, 0.5f, 3f, 0.9f), Window(0.59f, 0.69f, 1.2f, 2.6f, 3f, 1.5f), Window(1.09f, 1.21f, 1.2f, 0.5f, 3f, 0.9f),
                        Window(3.32f, 3.5f, 0f, 1.2f, 7f, 2.6f, 2f)
                    }
                }
            };

            const string pop = "Electro Pop Flamingo", funky = "Funky";
            d.introLines = new List<BossDialogueLine>
            {
                new BossDialogueLine(pop, "Stop. Turn around. Who dressed you, darling, and are they sorry?"),
                new BossDialogueLine(funky, "Dressed myself. Took four minutes."),
                new BossDialogueLine(pop, "It shows. I have had this spotlight tailored."),
                new BossDialogueLine(funky, "Looks a little tight around the ego."),
                new BossDialogueLine(pop, "Ha! Keep that face. Cameras? Lights? Now lose beautifully!")
            };
            d.defeatLines = new List<BossDialogueLine>
            {
                new BossDialogueLine(pop, "Was that the finale? Tell me I fell on my good side."),
                new BossDialogueLine(funky, "You fell on most of them."),
                new BossDialogueLine(pop, "Then it was theater. Take the spotlight. It only flatters winners."),
                new BossDialogueLine(funky, "Does it come with a dimmer?")
            };
            d.playerLostLines = new List<BossDialogueLine> { new BossDialogueLine(pop, "Lovely fall, darling. Next time, point your toes.") };
        }

        /// <summary>What she has rehearsed since her rivals fell. Changes her own copy only. The stars that fly home live in the boss.</summary>
        public static void Learn(BossDefinition d, int level)
        {
            if (level < BossGrowth.Ability) return;
            GrownAttacks.Learn(d, new BossAttackDefinition
            {
                id = ElectroPopFlamingoBoss.Paparazzi, telegraph = 0.8f, active = 3.2f, recovery = 1.2f, cooldown = 13f,
                damage = 10f, knockback = 2f, hitstop = 0.05f, minRange = 0f, maxRange = 30f, weight = 1.2f, acts = new List<int> { 1, 3, 4, 5 },
                followUps = new List<string> { ElectroPopFlamingoBoss.SpotlightStep }
            }, ElectroPopFlamingoBoss.FlashDance);
        }

        private static BossHitWindow Window(float start, float end, float x, float y, float width, float height, float share = 1f) =>
            new BossHitWindow { start = start, end = end, offset = new Vector2(x, y), size = new Vector2(width, height), damageScale = share };
    }
}
