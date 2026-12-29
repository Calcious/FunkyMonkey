using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>Starting data for Punk Rat. All numbers are provisional.</summary>
    public static class PunkRatContent
    {
        public static void Fill(BossDefinition d)
        {
            d.id = BossIds.PunkRat;
            d.displayName = "Punk Rat";
            d.titleLine = "The Alley Assailant";
            d.sceneName = "Punk";
            d.moveTechRewardId = MoveTechIds.Scurry;
            d.outerMusicId = "music.punk.lounge";
            d.duelMusicId = "music.punk.duel";

            // Act 1: 400, act 3: 445, act 4: 490, act 5: 665. Act 2 ends by script.
            d.maxHealth = 2000f;
            d.targetSeconds = 270f;
            d.actThresholds = new List<float> { 0.8f, 0f, 0.578f, 0.333f };
            d.actTuning = new List<BossActTuning>
            {
                new BossActTuning { comboChance = 0.85f },
                new BossActTuning(),
                new BossActTuning { telegraphScale = 0.95f, idleScale = 0.85f, moveScale = 1.1f, comboChance = 0.88f },
                new BossActTuning { telegraphScale = 0.92f, recoveryScale = 0.95f, idleScale = 0.75f, moveScale = 1.15f, comboChance = 0.92f },
                new BossActTuning { telegraphScale = 0.88f, recoveryScale = 0.9f, idleScale = 0.6f, moveScale = 1.25f, comboChance = 0.9f }
            };
            d.transitionSeconds = 1.3f;
            d.staggerMax = 115f;
            d.staggerSeconds = 2.4f;
            d.staggerDecayPerSecond = 3.75f;
            d.staggerInterruptsAttacks = false;
            d.bodySize = new Vector2(1.3f, 1.8f);
            d.moveSpeed = 5f;
            d.stopDistance = 1.8f;
            d.idleSeconds = 0.3f;
            d.maxApproachSeconds = 1.4f;
            d.minTelegraphSeconds = 0.4f;
            d.minRecoverySeconds = 0.5f;
            d.maxComboLength = 5;
            d.contact = new BossContactRules();

            d.attacks = new List<BossAttackDefinition>
            {
                new BossAttackDefinition
                {
                    id = PunkRatBoss.CheapShot, telegraph = 0.55f, active = 0.5f, recovery = 0.9f, cooldown = 3f,
                    damage = 13f, knockback = 4f, hitstop = 0.06f, minRange = 0f, maxRange = 7f, weight = 2f, moveSpeed = 24f,
                    acts = new List<int> { 1, 3, 4, 5 }, followUps = new List<string> { PunkRatBoss.Gnaw, PunkRatBoss.DumpsterDive, PunkRatBoss.StreetRiot },
                    windows = new List<BossHitWindow> { Window(0.1f, 0.2f, 1.1f, 0.75f, 2.6f, 1f) }
                },
                new BossAttackDefinition
                {
                    id = PunkRatBoss.Gnaw, telegraph = 0.45f, active = 0.9f, recovery = 0.9f, cooldown = 2f,
                    damage = 12f, knockback = 3f, hitstop = 0.04f, minRange = 0f, maxRange = 9f, weight = 1.4f, moveSpeed = 10f,
                    acts = new List<int> { 1, 3, 4, 5 }, followUps = new List<string> { PunkRatBoss.CheapShot, PunkRatBoss.LidToss, PunkRatBoss.CherryBomb },
                    windows = new List<BossHitWindow> { Window(0.09f, 0.3f, 0.5f, 0.6f, 2f, 1.2f), Window(0.33f, 0.55f, 0.5f, 0.6f, 2f, 1.2f), Window(0.58f, 0.78f, 0.5f, 0.6f, 2f, 1.2f) }
                },
                new BossAttackDefinition
                {
                    id = PunkRatBoss.LidToss, telegraph = 0.55f, active = 0.7f, recovery = 0.8f, cooldown = 7f,
                    damage = 12f, knockback = 5f, hitstop = 0.06f, minRange = 2.5f, maxRange = 30f, weight = 1.1f,
                    acts = new List<int> { 1, 3, 4, 5 }, followUps = new List<string> { PunkRatBoss.Gnaw, PunkRatBoss.CheapShot, PunkRatBoss.DumpsterDive }
                },
                new BossAttackDefinition
                {
                    id = PunkRatBoss.CherryBomb, telegraph = 0.5f, active = 0.7f, recovery = 0.8f, cooldown = 6f,
                    damage = 12f, knockback = 5f, hitstop = 0.06f, minRange = 2f, maxRange = 30f, weight = 1f,
                    acts = new List<int> { 1, 4, 5 }, followUps = new List<string> { PunkRatBoss.CheapShot, PunkRatBoss.Gnaw, PunkRatBoss.StreetRiot }
                },
                new BossAttackDefinition
                {
                    id = PunkRatBoss.DumpsterDive, telegraph = 0.7f, active = 1.1f, recovery = 1.1f, cooldown = 5f,
                    damage = 18f, knockback = 8f, hitstop = 0.1f, heavy = true, minRange = 0f, maxRange = 30f, weight = 1.1f,
                    acts = new List<int> { 1, 4, 5 }, followUps = new List<string> { PunkRatBoss.CheapShot, PunkRatBoss.LidToss },
                    windows = new List<BossHitWindow> { Window(0.79f, 0.92f, 0f, 0.7f, 3.2f, 1.5f) }
                },
                new BossAttackDefinition
                {
                    id = PunkRatBoss.StreetRiot, telegraph = 0.65f, active = 1.9f, recovery = 1.2f, cooldown = 8f,
                    damage = 12f, knockback = 5f, hitstop = 0.06f, minRange = 0f, maxRange = 30f, weight = 1.2f,
                    acts = new List<int> { 3, 4, 5 }, followUps = new List<string> { PunkRatBoss.Gnaw, PunkRatBoss.CherryBomb },
                    windows = new List<BossHitWindow> { Window(0.19f, 0.38f, 0f, 0.7f, 2f, 1.3f), Window(0.625f, 0.815f, 0f, 0.7f, 2f, 1.3f), Window(1.06f, 1.25f, 0f, 0.7f, 2f, 1.3f), Window(1.56f, 1.7f, 1f, 0.9f, 2.4f, 1.6f, 1.4f) }
                },
                new BossAttackDefinition
                {
                    // Act 2 is all of it.
                    id = PunkRatBoss.HideAndSeek, telegraph = 0.8f, active = 22f, recovery = 1f, cooldown = 0f,
                    damage = 14f, knockback = 6f, hitstop = 0.07f, minRange = 0f, maxRange = 30f, weight = 0f, acts = new List<int> { 2 }
                },
                new BossAttackDefinition
                {
                    id = PunkRatBoss.PipeRun, telegraph = 0.7f, active = 4.15f, recovery = 1.4f, cooldown = 9f,
                    damage = 15f, knockback = 8f, hitstop = 0.08f, minRange = 0f, maxRange = 30f, weight = 1.6f, acts = new List<int> { 3 },
                    windows = new List<BossHitWindow> { Window(1.08f, 1.54f, 0f, 0.7f, 2.2f, 1.2f), Window(2.22f, 2.68f, 0f, 0.7f, 2.2f, 1.2f), Window(3.36f, 3.82f, 0f, 0.7f, 2.2f, 1.2f) }
                },
                new BossAttackDefinition
                {
                    id = PunkRatBoss.BottleStorm, telegraph = 0.7f, active = 2.4f, recovery = 0.7f, cooldown = 11f,
                    damage = 8f, knockback = 4f, hitstop = 0.04f, minRange = 2f, maxRange = 30f, weight = 1f,
                    acts = new List<int> { 4, 5 }, followUps = new List<string> { PunkRatBoss.CheapShot, PunkRatBoss.LidToss }
                },
                new BossAttackDefinition
                {
                    id = PunkRatBoss.AnarchyCrash, telegraph = 1f, active = 1.6f, recovery = 1.5f, cooldown = 14f,
                    damage = 22f, knockback = 10f, hitstop = 0.14f, minRange = 0f, maxRange = 30f, weight = 1f, acts = new List<int> { 4, 5 }
                },
                new BossAttackDefinition
                {
                    id = PunkRatBoss.Billboard, telegraph = 1f, active = 1.6f, recovery = 0.9f, cooldown = 14f,
                    damage = 22f, knockback = 8f, hitstop = 0.12f, minRange = 0f, maxRange = 30f, weight = 0.9f, acts = new List<int> { 5 }
                },
                new BossAttackDefinition
                {
                    id = PunkRatBoss.Anarchy, telegraph = 1.2f, active = 3.4f, recovery = 2.3f, cooldown = 15f,
                    damage = 13f, knockback = 5f, hitstop = 0.07f, minRange = 0f, maxRange = 30f, weight = 0.9f, moveSpeed = 15f, acts = new List<int> { 5 },
                    windows = new List<BossHitWindow>
                    {
                        Window(0.2f, 0.32f, 1f, 0.8f, 2.8f, 1.5f), Window(0.54f, 0.66f, 1f, 0.8f, 2.8f, 1.5f), Window(0.88f, 1f, 1f, 0.8f, 2.8f, 1.5f), Window(1.22f, 1.34f, 1f, 0.8f, 2.8f, 1.5f),
                        Window(2.21f, 2.38f, 0f, 1.1f, 7f, 2.4f, 2f)
                    }
                }
            };

            const string rat = "Punk Rat", funky = "Funky";
            d.introLines = new List<BossDialogueLine>
            {
                new BossDialogueLine(rat, "Oi. Nice hat. Mine now."),
                new BossDialogueLine(funky, "Aren't we supposed to bow first?"),
                new BossDialogueLine(rat, "Bow? HAH! Rules are for rodents in cages. No kings. No cops. Just me."),
                new BossDialogueLine(funky, "And honor?"),
                new BossDialogueLine(rat, "Pawned it. Got a sandwich. One, two, three, FOUR!")
            };
            d.defeatLines = new List<BossDialogueLine>
            {
                new BossDialogueLine(rat, "Ow. OW. That was... that was dirty. Where'd you learn that?"),
                new BossDialogueLine(funky, "Been watching you for five minutes, little brother."),
                new BossDialogueLine(rat, "Hah! Die clean if you want. I'll die loud. Here, take the knife. I nicked it anyway.")
            };
            d.playerLostLines = new List<BossDialogueLine> { new BossDialogueLine(rat, "Cheers for the flask, mate. Come back when you've got more pockets.") };
        }

        /// <summary>What he has practiced since his rivals fell. Changes his own copy only. The rolling crackers live in the boss.</summary>
        public static void Learn(BossDefinition d, int level)
        {
            if (level < BossGrowth.Ability) return;
            d.attacks.Add(new BossAttackDefinition
            {
                id = PunkRatBoss.SmokeOut, telegraph = 0.6f, active = 1.95f, recovery = 1.2f, cooldown = 10f,
                damage = 17f, knockback = 7f, hitstop = 0.1f, heavy = true, minRange = 0f, maxRange = 30f, weight = 1.3f, acts = new List<int> { 1, 4, 5 },
                followUps = new List<string> { PunkRatBoss.CheapShot, PunkRatBoss.LidToss },
                windows = new List<BossHitWindow> { Window(PunkRatBoss.SmokeSlam, PunkRatBoss.SmokeSlam + 0.13f, 0f, 0.7f, 3f, 1.5f) }
            });
            d.FindAttack(PunkRatBoss.Gnaw).followUps.Add(PunkRatBoss.SmokeOut);
        }

        private static BossHitWindow Window(float start, float end, float x, float y, float width, float height, float share = 1f) =>
            new BossHitWindow { start = start, end = end, offset = new Vector2(x, y), size = new Vector2(width, height), damageScale = share };
    }
}
