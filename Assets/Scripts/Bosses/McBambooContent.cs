using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>Starting data for MC Bamboo. All numbers are provisional.</summary>
    public static class McBambooContent
    {
        public static void Fill(BossDefinition d)
        {
            d.id = BossIds.McBamboo;
            d.displayName = "MC Bamboo";
            d.titleLine = "The Answer";
            d.sceneName = "Rap";
            d.moveTechRewardId = MoveTechIds.Parry;
            d.outerMusicId = "music.rap.lounge";
            d.duelMusicId = "music.rap.duel";

            // Act 1: 420, act 3: 420, act 4: 462, act 5: 798. Act 2 ends by script.
            d.maxHealth = 2100f;
            d.targetSeconds = 290f;
            d.actThresholds = new List<float> { 0.8f, 0f, 0.6f, 0.38f };
            d.actTuning = new List<BossActTuning>
            {
                new BossActTuning { comboChance = 0.5f, chain = 2 },
                new BossActTuning(),
                new BossActTuning { telegraphScale = 0.95f, idleScale = 0.85f, moveScale = 1.2f, comboChance = 0.6f, chain = 3 },
                new BossActTuning { telegraphScale = 0.9f, recoveryScale = 0.95f, idleScale = 0.7f, moveScale = 1.35f, comboChance = 0.75f, chain = 3 },
                new BossActTuning { telegraphScale = 0.84f, recoveryScale = 0.9f, idleScale = 0.5f, moveScale = 1.6f, comboChance = 0.8f, chain = 4 }
            };
            d.transitionSeconds = 1.4f;
            d.staggerMax = 125f;
            d.staggerSeconds = 2.6f;
            d.staggerDecayPerSecond = 3.75f;
            d.staggerInterruptsAttacks = false;
            d.bodySize = new Vector2(1.8f, 2.9f);
            d.moveSpeed = 2.6f;
            d.stopDistance = 2.1f;
            d.idleSeconds = 0.5f;
            d.maxApproachSeconds = 2f;
            d.minTelegraphSeconds = 0.5f;
            d.minRecoverySeconds = 0.5f;
            d.maxComboLength = 3;
            d.breathPerAttack = 0.2f;
            d.patience = 3;
            d.answerId = McBambooBoss.FlowState;
            d.contact = new BossContactRules();

            d.attacks = new List<BossAttackDefinition>
            {
                new BossAttackDefinition
                {
                    id = McBambooBoss.MicCheck, telegraph = 0.65f, active = 1.15f, recovery = 0.95f, cooldown = 1.5f,
                    damage = 18f, knockback = 6f, hitstop = 0.07f, minRange = 0f, maxRange = 5.5f, weight = 1.6f, moveSpeed = 2.6f,
                    acts = new List<int> { 1, 3, 4, 5 }, followUps = new List<string> { McBambooBoss.SpitBars, McBambooBoss.BarBreaker },
                    windows = new List<BossHitWindow> { Window(0.08f, 0.2f, 1.9f, 1.3f, 3.2f, 1.4f), Window(0.38f, 0.5f, 1.9f, 1.3f, 3.2f, 1.4f), Window(0.85f, 1f, 1.6f, 1.2f, 4.8f, 2.4f, 1.4f) }
                },
                new BossAttackDefinition
                {
                    id = McBambooBoss.SpitBars, telegraph = 0.6f, active = 1.5f, recovery = 0.9f, cooldown = 6f,
                    damage = 10f, knockback = 4f, hitstop = 0.05f, minRange = 3f, maxRange = 30f, weight = 1.2f, acts = new List<int> { 1, 4, 5 },
                    followUps = new List<string> { McBambooBoss.BarBreaker }
                },
                new BossAttackDefinition
                {
                    id = McBambooBoss.BarBreaker, telegraph = 0.8f, active = 1.2f, recovery = 1.1f, cooldown = 6f,
                    damage = 28f, knockback = 9f, hitstop = 0.12f, heavy = true, minRange = 0f, maxRange = 30f, weight = 1.1f, acts = new List<int> { 1, 4, 5 },
                    windows = new List<BossHitWindow> { Window(0.79f, 0.92f, 0f, 0.8f, 3.4f, 1.6f) }
                },
                new BossAttackDefinition
                {
                    id = McBambooBoss.FlowState, telegraph = 0.5f, active = 1.7f, recovery = 1.5f, cooldown = 10f,
                    damage = 0f, knockback = 0f, hitstop = 0f, minRange = 0f, maxRange = 6f, weight = 0.9f, acts = new List<int> { 1, 3, 4, 5 }
                },
                new BossAttackDefinition
                {
                    // Only ever an answer.
                    id = McBambooBoss.FlowAnswer, telegraph = 0.5f, active = 0.45f, recovery = 0.9f, cooldown = 0f,
                    damage = 26f, knockback = 10f, hitstop = 0.12f, heavy = true, weight = 0f, moveSpeed = 7f, acts = new List<int> { 1, 3, 4, 5 },
                    windows = new List<BossHitWindow> { Window(0.07f, 0.2f, 0.6f, 1.3f, 5.8f, 2.6f) }
                },
                new BossAttackDefinition
                {
                    id = McBambooBoss.Scratch, telegraph = 0.7f, active = 2f, recovery = 0.8f, cooldown = 9f,
                    damage = 11f, knockback = 5f, hitstop = 0.05f, minRange = 2f, maxRange = 30f, weight = 1f, acts = new List<int> { 1, 4, 5 },
                    followUps = new List<string> { McBambooBoss.MicCheck }
                },
                new BossAttackDefinition
                {
                    // Act 2 is all of it. In act 5 it is a few bars from the floor.
                    id = McBambooBoss.MicDrop, telegraph = 1.2f, active = 18f, recovery = 1f, cooldown = 18f,
                    damage = 10f, knockback = 5f, hitstop = 0.05f, minRange = 4f, maxRange = 30f, weight = 0.7f, acts = new List<int> { 2, 5 }
                },
                new BossAttackDefinition
                {
                    id = McBambooBoss.Headspin, telegraph = 0.7f, active = 1.8f, recovery = 1.3f, cooldown = 8f,
                    damage = 20f, knockback = 8f, hitstop = 0.09f, minRange = 0f, maxRange = 14f, weight = 1.1f, moveSpeed = 15f, acts = new List<int> { 4, 5 },
                    windows = new List<BossHitWindow> { Window(0.1f, 0.86f, 0f, 0.6f, 2.6f, 1.2f), Window(0.9f, 1.68f, 0f, 0.6f, 2.6f, 1.2f) }
                },
                new BossAttackDefinition
                {
                    id = McBambooBoss.TagWall, telegraph = 0.7f, active = 1.7f, recovery = 0.9f, cooldown = 7f,
                    damage = 11f, knockback = 5f, hitstop = 0.06f, minRange = 0f, maxRange = 30f, weight = 1.1f, acts = new List<int> { 3, 4, 5 }
                },
                new BossAttackDefinition
                {
                    id = McBambooBoss.LastTrain, telegraph = 1f, active = 1.7f, recovery = 1f, cooldown = 13f,
                    damage = 18f, knockback = 8f, hitstop = 0.1f, minRange = 0f, maxRange = 30f, weight = 0.9f, acts = new List<int> { 4, 5 }
                },
                new BossAttackDefinition
                {
                    id = McBambooBoss.MuralFist, telegraph = 0.9f, active = 1.8f, recovery = 1f, cooldown = 9f,
                    damage = 16f, knockback = 6f, hitstop = 0.08f, minRange = 0f, maxRange = 30f, weight = 1.1f, acts = new List<int> { 5 }
                },
                new BossAttackDefinition
                {
                    id = McBambooBoss.FinalVerse, telegraph = 1.3f, active = 3.4f, recovery = 2.1f, cooldown = 15f,
                    damage = 34f, knockback = 12f, hitstop = 0.15f, heavy = true, minRange = 0f, maxRange = 30f, weight = 0.9f, acts = new List<int> { 5 },
                    windows = new List<BossHitWindow> { Window(2.62f, 2.78f, 0.6f, 1f, 6f, 2.4f) }
                }
            };

            d.FindAttack(McBambooBoss.MicCheck).followUps = new List<string> { McBambooBoss.SpitBars, McBambooBoss.BarBreaker, McBambooBoss.Scratch };
            d.FindAttack(McBambooBoss.SpitBars).followUps = new List<string> { McBambooBoss.BarBreaker, McBambooBoss.MicCheck };
            d.FindAttack(McBambooBoss.BarBreaker).followUps = new List<string> { McBambooBoss.MicCheck, McBambooBoss.SpitBars };
            d.FindAttack(McBambooBoss.Headspin).followUps = new List<string> { McBambooBoss.SpitBars, McBambooBoss.BarBreaker };
            d.FindAttack(McBambooBoss.TagWall).followUps = new List<string> { McBambooBoss.Headspin, McBambooBoss.MicCheck };
            foreach (BossAttackDefinition a in d.attacks) a.damage = Mathf.Round(a.damage * 1.12f);

            const string panda = "MC Bamboo", funky = "Funky";
            d.introLines = new List<BossDialogueLine>
            {
                new BossDialogueLine(panda, "One, two. One, two. ...Is this thing awake?"),
                new BossDialogueLine(funky, "Is he?"),
                new BossDialogueLine(panda, "Oh, I heard you two stops ago. You walk on the one. Nobody walks on the one anymore."),
                new BossDialogueLine(funky, "That's where the funk lives, big man."),
                new BossDialogueLine(panda, "Then here's the rule down here. I say something, you say something back. Try to make it good.")
            };
            d.defeatLines = new List<BossDialogueLine>
            {
                new BossDialogueLine(panda, "Heh. Hah! Haven't sat down this hard since the nineties."),
                new BossDialogueLine(funky, "You left me room in every bar. You could've closed it any time."),
                new BossDialogueLine(panda, "Then it's just a fella talking to himself. Here. Mic's yours. Say something worth answering.")
            };
            d.playerLostLines = new List<BossDialogueLine> { new BossDialogueLine(panda, "No hurry, little brother. Beat's not going anywhere. Come back when you've got a reply.") };
        }

        /// <summary>What he has practiced since his rivals fell. Changes his own copy only. The second roll of the records lives in the boss.</summary>
        public static void Learn(BossDefinition d, int level)
        {
            if (level < BossGrowth.Ability) return;
            d.attacks.Add(new BossAttackDefinition
            {
                id = McBambooBoss.DoubleTime, telegraph = 0.8f, active = 2.2f, recovery = 1.1f, cooldown = 11f,
                damage = 9f, knockback = 4f, hitstop = 0.05f, minRange = 2.2f, maxRange = 30f, weight = 1.5f, acts = new List<int> { 1, 4, 5 },
                followUps = new List<string> { McBambooBoss.BarBreaker }
            });
            d.FindAttack(McBambooBoss.BarBreaker).followUps.Add(McBambooBoss.DoubleTime);
        }

        private static BossHitWindow Window(float start, float end, float x, float y, float width, float height, float share = 1f) =>
            new BossHitWindow { start = start, end = end, offset = new Vector2(x, y), size = new Vector2(width, height), damageScale = share };
    }
}
