using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>Starting data for Metal Goat. All numbers are provisional.</summary>
    public static class MetalGoatContent
    {
        // Second playtest: axe hits (cleave, hammer, tempest, apocalypse) went up by 25%. Everything the stage throws
        // (skulls, waves, spikes, fire, rocks, chase traps) was halved. His body (horns, dive, stampede) is unchanged.
        public static void Fill(BossDefinition d)
        {
            d.id = BossIds.MetalGoat;
            d.displayName = "Metal Goat";
            d.titleLine = "The Unstoppable Encore";
            d.sceneName = "Metal";
            d.moveTechRewardId = MoveTechIds.IronGuard;
            d.outerMusicId = "music.metal.lounge";
            d.duelMusicId = "music.metal.duel";

            // Act 1: 360, act 4: 612, act 5: 828, the most of all. Acts 2 and 3 end by script.
            d.maxHealth = 1800f;
            d.targetSeconds = 300f;
            d.actThresholds = new List<float> { 0.8f, 0f, 0f, 0.46f };
            d.actTuning = new List<BossActTuning>
            {
                new BossActTuning(),
                new BossActTuning(),
                new BossActTuning(),
                new BossActTuning { telegraphScale = 0.95f, recoveryScale = 0.95f, idleScale = 0.75f, moveScale = 1.15f, comboChance = 0.3f },
                new BossActTuning { telegraphScale = 0.82f, recoveryScale = 0.85f, idleScale = 0.6f, moveScale = 1.3f, comboChance = 0.45f }
            };
            d.transitionSeconds = 1.4f;
            d.staggerMax = 120f;
            d.staggerSeconds = 2.2f;
            d.staggerDecayPerSecond = 3.75f;
            d.staggerInterruptsAttacks = false;
            d.bodySize = new Vector2(1.6f, 2.6f);
            d.moveSpeed = 2.4f;
            d.stopDistance = 1.6f;
            d.idleSeconds = 0.6f;
            d.maxApproachSeconds = 2.5f;
            d.minTelegraphSeconds = 0.45f;
            d.minRecoverySeconds = 0.45f;
            d.maxComboLength = 2;
            d.contact = new BossContactRules();

            var tempest = new BossAttackDefinition
            {
                id = MetalGoatBoss.SteelTempest, telegraph = 0.8f, active = 1.6f, recovery = 1.1f, cooldown = 6f,
                damage = 10f, knockback = 5f, hitstop = 0.05f, minRange = 0f, maxRange = 7f, weight = 1f,
                acts = new List<int> { 4, 5 }, followUps = new List<string> { MetalGoatBoss.IronCleave }, moveSpeed = 4.5f
            };
            for (int i = 0; i < 4; i++)
                tempest.windows.Add(Window(i * 0.4f, i * 0.4f + 0.25f, 0f, 1.1f, 4.2f, 2f));

            d.attacks = new List<BossAttackDefinition>
            {
                new BossAttackDefinition
                {
                    id = MetalGoatBoss.HornRush, telegraph = 0.9f, active = 1.8f, recovery = 1f, cooldown = 5f,
                    damage = 22f, knockback = 11f, hitstop = 0.1f, heavy = true, minRange = 4f, maxRange = 30f, weight = 1.2f,
                    acts = new List<int> { 1, 4, 5 }, moveSpeed = 13f,
                    windows = new List<BossHitWindow> { Window(0f, 1.8f, 0.7f, 0.85f, 1.8f, 1.6f) }
                },
                new BossAttackDefinition
                {
                    id = MetalGoatBoss.IronCleave, telegraph = 0.65f, active = 0.25f, recovery = 0.8f, cooldown = 0.5f,
                    damage = 20f, knockback = 7f, hitstop = 0.07f, minRange = 0f, maxRange = 3.4f, weight = 1.4f,
                    acts = new List<int> { 1, 4, 5 },
                    followUps = new List<string> { MetalGoatBoss.ForgeHammer, MetalGoatBoss.SteelTempest, MetalGoatBoss.PowerChord },
                    windows = new List<BossHitWindow> { Window(0f, 0.18f, 1.9f, 1.1f, 3.2f, 2.2f) }
                },
                new BossAttackDefinition
                {
                    id = MetalGoatBoss.ForgeHammer, telegraph = 0.95f, active = 0.4f, recovery = 1f, cooldown = 3f,
                    damage = 30f, knockback = 9f, hitstop = 0.12f, heavy = true, minRange = 0f, maxRange = 6f, weight = 1f,
                    acts = new List<int> { 1, 5 }, followUps = new List<string> { MetalGoatBoss.IronCleave },
                    windows = new List<BossHitWindow> { Window(0f, 0.15f, 1.8f, 1.95f, 2.2f, 3.9f) }   // matches the drawn overhead arc, so it also reaches the low platforms
                },
                tempest,
                new BossAttackDefinition
                {
                    id = MetalGoatBoss.Apocalypse, telegraph = 1.4f, active = 1.1f, recovery = 1.9f, cooldown = 12f,
                    damage = 40f, knockback = 13f, hitstop = 0.15f, heavy = true, minRange = 2f, maxRange = 30f, weight = 0.9f,
                    acts = new List<int> { 5 },
                    windows = new List<BossHitWindow> { Window(0.85f, 1f, 0f, 0.8f, 4.6f, 1.6f) }
                },
                new BossAttackDefinition
                {
                    id = MetalGoatBoss.InfernalSolo, telegraph = 1f, active = 18f, recovery = 0f, cooldown = 0f,
                    damage = 6f, knockback = 5f, hitstop = 0.05f, weight = 0f, acts = new List<int> { 2 }
                },
                new BossAttackDefinition
                {
                    id = MetalGoatBoss.Stampede, telegraph = 1.2f, active = 120f, recovery = 0f, cooldown = 0f,
                    damage = 4f, knockback = 9f, hitstop = 0.08f, weight = 0f, acts = new List<int> { 3 }
                },
                new BossAttackDefinition
                {
                    id = MetalGoatBoss.SpikeRiff, telegraph = 0.8f, active = 0.9f, recovery = 0.9f, cooldown = 4f,
                    damage = 7f, knockback = 6f, hitstop = 0.05f, minRange = 1.5f, maxRange = 30f, weight = 1.2f, acts = new List<int> { 4, 5 }
                },
                new BossAttackDefinition
                {
                    id = MetalGoatBoss.PowerChord, telegraph = 0.8f, active = 1.2f, recovery = 0.9f, cooldown = 5f,
                    damage = 6f, knockback = 7f, hitstop = 0.05f, minRange = 0f, maxRange = 30f, weight = 1.1f, acts = new List<int> { 4, 5 }
                },
                new BossAttackDefinition
                {
                    id = MetalGoatBoss.StageDive, telegraph = 0.7f, active = 2.2f, recovery = 1.2f, cooldown = 8f,
                    damage = 24f, knockback = 10f, hitstop = 0.12f, heavy = true, minRange = 0f, maxRange = 30f, weight = 1f, acts = new List<int> { 4, 5 },
                    windows = new List<BossHitWindow> { Window(1.6f, 1.75f, 0f, 0.8f, 3.6f, 1.6f) }
                },
                new BossAttackDefinition
                {
                    id = MetalGoatBoss.SkullRiff, telegraph = 0.7f, active = 1f, recovery = 0.8f, cooldown = 5f,
                    damage = 6f, knockback = 5f, hitstop = 0.05f, minRange = 3f, maxRange = 30f, weight = 0.9f, acts = new List<int> { 5 }
                },
                new BossAttackDefinition
                {
                    id = MetalGoatBoss.Hellgate, telegraph = 1f, active = 1.2f, recovery = 1.3f, cooldown = 10f,
                    damage = 9f, knockback = 6f, hitstop = 0.06f, minRange = 0f, maxRange = 30f, weight = 1f, acts = new List<int> { 5 }
                },
                new BossAttackDefinition
                {
                    id = MetalGoatBoss.Brimstone, telegraph = 1f, active = 1.4f, recovery = 1.1f, cooldown = 10f,
                    damage = 8f, knockback = 6f, hitstop = 0.07f, minRange = 0f, maxRange = 30f, weight = 1f, acts = new List<int> { 5 }
                }
            };

            const string goat = "Metal Goat", funky = "Funky";
            d.introLines = new List<BossDialogueLine>
            {
                new BossDialogueLine(goat, "HELLOOO, HELL STAGE! WHO'S READY TO GET FLATTENED?!"),
                new BossDialogueLine(funky, "Great energy. You do know it's just the two of us?"),
                new BossDialogueLine(goat, "TONIGHT ONLY! THE MONKEY WHO THINKS HE'S SMOOTH!"),
                new BossDialogueLine(funky, "Thinks? Baby, butter takes lessons from me."),
                new BossDialogueLine(goat, "THIS FIRST SONG IS CALLED... YOUR LAST SONG!")
            };
            d.defeatLines = new List<BossDialogueLine>
            {
                new BossDialogueLine(goat, "THANK YOU... YOU'VE BEEN... A TERRIBLE AUDIENCE..."),
                new BossDialogueLine(funky, "Big sound, big heart. We'll work on the footwork."),
                new BossDialogueLine(goat, "NO ENCORES! ...OKAY, MAYBE ONE ENCORE!")
            };
            d.playerLostLines = new List<BossDialogueLine>
            {
                new BossDialogueLine(goat, "GOOD NIGHT, EVERYBODY! DRIVE HOME SAFE!")
            };
        }

        /// <summary>What he has practiced since the others fell. Only for his own copy of the definition.</summary>
        public static void Grow(BossDefinition d, int level)
        {
            if (level < BossGrowth.Ability) return;
            GrownAttacks.Learn(d, new BossAttackDefinition
            {
                id = MetalGoatBoss.WallOfDeath, telegraph = 1.15f, active = 1.6f, recovery = 1.2f, cooldown = 12f,
                damage = 9f, knockback = 6f, hitstop = 0.06f, minRange = 0f, maxRange = 30f, weight = 1.6f, acts = new List<int> { 1, 4, 5 }
            }, MetalGoatBoss.IronCleave);
        }

        private static BossHitWindow Window(float start, float end, float x, float y, float width, float height) =>
            new BossHitWindow { start = start, end = end, offset = new Vector2(x, y), size = new Vector2(width, height) };
    }
}
