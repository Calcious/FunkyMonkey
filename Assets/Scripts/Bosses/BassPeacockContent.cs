using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>Starting data for Bass Peacock. All numbers are provisional.</summary>
    public static class BassPeacockContent
    {
        public static void Fill(BossDefinition d)
        {
            d.id = BossIds.BassPeacock;
            d.displayName = "Bass Peacock";
            d.titleLine = "The Headliner";
            d.sceneName = "Dub";
            d.moveTechRewardId = MoveTechIds.BassLeap;
            d.outerMusicId = "music.dub.lounge";
            d.duelMusicId = "music.dub.duel";

            // Act 1: 340, act 3: 380, act 4: 380, act 5: 700. Act 2 ends by script.
            d.maxHealth = 1800f;
            d.targetSeconds = 280f;
            d.actThresholds = new List<float> { 0.81f, 0f, 0.6f, 0.39f };
            d.actTuning = new List<BossActTuning>
            {
                new BossActTuning(),
                new BossActTuning(),
                new BossActTuning { idleScale = 0.85f, moveScale = 1.1f, comboChance = 0.2f },
                new BossActTuning { telegraphScale = 0.95f, recoveryScale = 0.95f, idleScale = 0.75f, moveScale = 1.2f, comboChance = 0.35f },
                new BossActTuning { telegraphScale = 0.88f, recoveryScale = 0.9f, idleScale = 0.6f, moveScale = 1.4f, comboChance = 0.45f }
            };
            d.transitionSeconds = 1.4f;
            d.staggerMax = 110f;
            d.staggerSeconds = 2.5f;
            d.staggerDecayPerSecond = 3.75f;
            d.staggerInterruptsAttacks = false;
            d.bodySize = new Vector2(1.4f, 2.6f);
            d.moveSpeed = 2.8f;
            d.stopDistance = 2f;
            d.idleSeconds = 0.7f;
            d.maxApproachSeconds = 2f;
            d.minTelegraphSeconds = 0.5f;
            d.minRecoverySeconds = 0.5f;
            d.maxComboLength = 2;
            d.contact = new BossContactRules();

            d.attacks = new List<BossAttackDefinition>
            {
                new BossAttackDefinition
                {
                    id = BassPeacockBoss.FanCut, telegraph = 0.7f, active = 0.75f, recovery = 0.9f, cooldown = 1.5f,
                    damage = 14f, knockback = 6f, hitstop = 0.07f, minRange = 0f, maxRange = 5.5f, weight = 1.6f, moveSpeed = 4.5f,
                    acts = new List<int> { 1, 3, 4, 5 }, followUps = new List<string> { BassPeacockBoss.PlumeVolley, BassPeacockBoss.PeacockDrop },
                    windows = new List<BossHitWindow> { Window(0.09f, 0.22f, 1.5f, 1.2f, 3f, 2f), Window(0.45f, 0.6f, 1.6f, 1.2f, 3.8f, 2.3f) }
                },
                new BossAttackDefinition
                {
                    id = BassPeacockBoss.PlumeVolley, telegraph = 0.7f, active = 0.8f, recovery = 0.9f, cooldown = 6f,
                    damage = 7f, knockback = 4f, hitstop = 0.04f, minRange = 3f, maxRange = 30f, weight = 1.1f, acts = new List<int> { 1, 4, 5 },
                    followUps = new List<string> { BassPeacockBoss.PeacockDrop }
                },
                new BossAttackDefinition
                {
                    id = BassPeacockBoss.PeacockDrop, telegraph = 0.7f, active = 1.2f, recovery = 1f, cooldown = 6f,
                    damage = 18f, knockback = 8f, hitstop = 0.1f, heavy = true, minRange = 0f, maxRange = 30f, weight = 1.1f, acts = new List<int> { 1, 4, 5 },
                    windows = new List<BossHitWindow> { Window(0.79f, 0.92f, 0f, 0.8f, 3.4f, 1.6f) }
                },
                new BossAttackDefinition
                {
                    id = BassPeacockBoss.BassLine, telegraph = 0.8f, active = 1.4f, recovery = 0.9f, cooldown = 7f,
                    damage = 9f, knockback = 5f, hitstop = 0.05f, minRange = 0f, maxRange = 30f, weight = 1.1f, acts = new List<int> { 1, 4, 5 },
                    followUps = new List<string> { BassPeacockBoss.PlumeVolley }
                },
                new BossAttackDefinition
                {
                    id = BassPeacockBoss.FreezeFrame, telegraph = 0.6f, active = 1.9f, recovery = 1.1f, cooldown = 8f,
                    damage = 18f, knockback = 8f, hitstop = 0.1f, heavy = true, minRange = 2f, maxRange = 30f, weight = 1f, acts = new List<int> { 1, 3, 4, 5 },
                    windows = new List<BossHitWindow> { Window(1.235f, 1.52f, 0f, 1.1f, 2.6f, 2f) }
                },
                new BossAttackDefinition
                {
                    // Act 2 is all of it. In act 5 it is one pattern, and he poses for it.
                    id = BassPeacockBoss.WubDisplay, telegraph = 1.2f, active = 16f, recovery = 1f, cooldown = 18f,
                    damage = 9f, knockback = 5f, hitstop = 0.05f, minRange = 0f, maxRange = 30f, weight = 0.7f, acts = new List<int> { 2, 5 }
                },
                new BossAttackDefinition
                {
                    id = BassPeacockBoss.MirrorMatch, telegraph = 1f, active = 1f, recovery = 1f, cooldown = 6f,
                    damage = 15f, knockback = 6f, hitstop = 0.08f, minRange = 0f, maxRange = 30f, weight = 1.5f, moveSpeed = 0f, acts = new List<int> { 3 },
                    windows = new List<BossHitWindow> { Window(0.25f, 0.4f, 1.6f, 1.1f, 3.6f, 2f) }
                },
                new BossAttackDefinition
                {
                    id = BassPeacockBoss.GlassRain, telegraph = 0.8f, active = 1.6f, recovery = 0.9f, cooldown = 8f,
                    damage = 11f, knockback = 5f, hitstop = 0.06f, minRange = 0f, maxRange = 30f, weight = 1f, acts = new List<int> { 3 }
                },
                new BossAttackDefinition
                {
                    id = BassPeacockBoss.Resonance, telegraph = 0.8f, active = 1.6f, recovery = 0.9f, cooldown = 9f,
                    damage = 13f, knockback = 7f, hitstop = 0.07f, minRange = 0f, maxRange = 30f, weight = 1f, acts = new List<int> { 4, 5 }
                },
                new BossAttackDefinition
                {
                    id = BassPeacockBoss.TheDrop, telegraph = 1.3f, active = 2.8f, recovery = 1.8f, cooldown = 14f,
                    damage = 14f, knockback = 6f, hitstop = 0.1f, heavy = true, minRange = 0f, maxRange = 30f, weight = 0.9f, acts = new List<int> { 5 }
                }
            };

            const string bird = "Bass Peacock", funky = "Funky";
            d.introLines = new List<BossDialogueLine>
            {
                new BossDialogueLine(bird, "Shh. Not yet. The lighting is about to love me."),
                new BossDialogueLine(funky, "Take your time. I brought my own shine."),
                new BossDialogueLine(bird, "Forty thousand people come here to look at me. You may also look."),
                new BossDialogueLine(funky, "I came to dance, baby. Looking is for mirrors."),
                new BossDialogueLine(bird, "Adorable. Wait for the drop.")
            };
            d.defeatLines = new List<BossDialogueLine>
            {
                new BossDialogueLine(bird, "My feathers. Do you know how long these take to charge?"),
                new BossDialogueLine(funky, "You had the crowd, the lights, the bass. You just forgot to listen."),
                new BossDialogueLine(bird, "...Fine. One encore. You choose the song.")
            };
            d.playerLostLines = new List<BossDialogueLine> { new BossDialogueLine(bird, "Thank you, thank you. Somebody sweep him up before the next set.") };
        }

        /// <summary>What he has practiced since his rivals fell. Changes his own copy only.</summary>
        public static void Learn(BossDefinition d, int level)
        {
            if (level >= BossGrowth.Twist)
            {
                // The way back is timed like the way there, only shorter.
                BossAttackDefinition freeze = d.FindAttack(BassPeacockBoss.FreezeFrame);
                const float back = BassPeacockBoss.BackAt, length = BassPeacockBoss.BackSeconds;
                freeze.windows.Add(Window(back + length * 0.65f, back + length * 0.8f, 0f, 1.1f, 2.6f, 2f));
                freeze.active = back + length;
            }
            if (level < BossGrowth.Ability) return;
            d.attacks.Add(new BossAttackDefinition
            {
                id = BassPeacockBoss.PlumeHalo, telegraph = 0.8f, active = 2.6f, recovery = 1f, cooldown = 10f,
                damage = 7f, knockback = 4f, hitstop = 0.04f, minRange = 0f, maxRange = 30f, weight = 1.3f, acts = new List<int> { 1, 4, 5 }
            });
            d.FindAttack(BassPeacockBoss.FanCut).followUps.Add(BassPeacockBoss.PlumeHalo);
        }

        private static BossHitWindow Window(float start, float end, float x, float y, float width, float height) =>
            new BossHitWindow { start = start, end = end, offset = new Vector2(x, y), size = new Vector2(width, height) };
    }
}
