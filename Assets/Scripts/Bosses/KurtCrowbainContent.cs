using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>Starting data for Kurt Crowbain. All numbers are provisional.</summary>
    public static class KurtCrowbainContent
    {
        public static void Fill(BossDefinition d)
        {
            d.id = BossIds.KurtCrowbain;
            d.displayName = "Kurt Crowbain";
            d.titleLine = "The Feathered Philosopher";
            d.sceneName = "Grunge";
            d.moveTechRewardId = MoveTechIds.ShoulderRush;
            d.outerMusicId = "music.grunge.lounge";
            d.duelMusicId = "music.grunge.duel";

            // Act 1: 400, act 3: 400, act 4: 440, act 5: 760, the most of all. Act 2 ends by script.
            d.maxHealth = 2000f;
            d.targetSeconds = 280f;
            d.actThresholds = new List<float> { 0.8f, 0f, 0.6f, 0.38f };
            d.actTuning = new List<BossActTuning>
            {
                new BossActTuning { comboChance = 0.5f, chain = 2 },
                new BossActTuning(),
                new BossActTuning { telegraphScale = 0.95f, idleScale = 0.85f, moveScale = 1.2f, comboChance = 0.65f, chain = 3 },
                new BossActTuning { telegraphScale = 0.9f, recoveryScale = 0.95f, idleScale = 0.7f, moveScale = 1.35f, comboChance = 0.75f, chain = 3 },
                new BossActTuning { telegraphScale = 0.84f, recoveryScale = 0.9f, idleScale = 0.5f, moveScale = 1.6f, comboChance = 0.8f, chain = 4 }
            };
            d.transitionSeconds = 1.4f;
            d.staggerMax = 110f;
            d.staggerSeconds = 2.5f;
            d.staggerDecayPerSecond = 3.75f;
            d.staggerInterruptsAttacks = false;
            d.bodySize = new Vector2(1.4f, 2.5f);
            d.moveSpeed = 2.6f;
            d.stopDistance = 2f;
            d.idleSeconds = 0.5f;
            d.maxApproachSeconds = 2f;
            d.minTelegraphSeconds = 0.5f;
            d.minRecoverySeconds = 0.5f;
            d.maxComboLength = 3;
            d.breathPerAttack = 0.2f;
            d.patience = 3;
            d.answerId = KurtCrowbainBoss.Feedback;
            d.contact = new BossContactRules();

            var meltdown = new BossAttackDefinition
            {
                id = KurtCrowbainBoss.Meltdown, telegraph = 0.9f, active = 2f, recovery = 0.9f, cooldown = 10f, moveSpeed = 2.6f,
                damage = 11f, knockback = 6f, hitstop = 0.05f, minRange = 0f, maxRange = 6f, weight = 1.1f, acts = new List<int> { 4, 5 }
            };
            float[] swings = { 0.1f, 0.5f, 0.9f, 1.3f, 1.7f };
            foreach (float at in swings) meltdown.windows.Add(Window(at, at + 0.12f, 1.4f, 1.2f, 3.2f, 2.3f));

            d.attacks = new List<BossAttackDefinition>
            {
                new BossAttackDefinition
                {
                    id = KurtCrowbainBoss.RustCut, telegraph = 0.8f, active = 0.35f, recovery = 0.9f, cooldown = 1.5f,
                    damage = 17f, knockback = 7f, hitstop = 0.08f, minRange = 0f, maxRange = 6f, weight = 1.6f, moveSpeed = 10f,
                    acts = new List<int> { 1, 3, 4, 5 }, followUps = new List<string> { KurtCrowbainBoss.BrokenChord, KurtCrowbainBoss.CarrionDrop },
                    windows = new List<BossHitWindow> { Window(0.04f, 0.24f, 1.5f, 1.1f, 3f, 2f) }
                },
                new BossAttackDefinition
                {
                    id = KurtCrowbainBoss.Feedback, telegraph = 1.3f, active = 0.45f, recovery = 0.8f, cooldown = 7f,
                    damage = 9f, knockback = 9f, hitstop = 0.08f, minRange = 0f, maxRange = 4.5f, weight = 1.3f, acts = new List<int> { 1, 3, 4, 5 },
                    followUps = new List<string> { KurtCrowbainBoss.RustCut }
                },
                new BossAttackDefinition
                {
                    id = KurtCrowbainBoss.BrokenChord, telegraph = 0.7f, active = 1.5f, recovery = 0.9f, cooldown = 6f,
                    damage = 9f, knockback = 5f, hitstop = 0.05f, minRange = 2.5f, maxRange = 30f, weight = 1.1f, acts = new List<int> { 1, 4, 5 },
                    followUps = new List<string> { KurtCrowbainBoss.CarrionDrop }
                },
                new BossAttackDefinition
                {
                    id = KurtCrowbainBoss.CarrionDrop, telegraph = 0.6f, active = 1f, recovery = 1f, cooldown = 5f,
                    damage = 19f, knockback = 8f, hitstop = 0.1f, heavy = true, minRange = 2f, maxRange = 30f, weight = 1.2f, acts = new List<int> { 1, 3, 4, 5 },
                    windows = new List<BossHitWindow> { Window(0.7f, 0.82f, 0f, 0.8f, 3.2f, 1.6f) }
                },
                new BossAttackDefinition
                {
                    // Act 2 is all of it. In act 5 it is two patterns, and he sits still for them.
                    id = KurtCrowbainBoss.BleedingChorus, telegraph = 1.1f, active = 16f, recovery = 1f, cooldown = 18f,
                    damage = 8f, knockback = 5f, hitstop = 0.05f, minRange = 0f, maxRange = 30f, weight = 0.7f, acts = new List<int> { 2, 5 }
                },
                new BossAttackDefinition
                {
                    id = KurtCrowbainBoss.Undertow, telegraph = 0.9f, active = 1.4f, recovery = 0.9f, cooldown = 8f,
                    damage = 14f, knockback = 7f, hitstop = 0.06f, minRange = 0f, maxRange = 30f, weight = 1.2f, acts = new List<int> { 3 }
                },
                new BossAttackDefinition
                {
                    id = KurtCrowbainBoss.FallingBeam, telegraph = 0.8f, active = 1.3f, recovery = 0.9f, cooldown = 8f,
                    damage = 12f, knockback = 5f, hitstop = 0.06f, minRange = 0f, maxRange = 30f, weight = 0.9f, acts = new List<int> { 3, 5 }
                },
                new BossAttackDefinition
                {
                    id = KurtCrowbainBoss.Murder, telegraph = 0.7f, active = 2.2f, recovery = 0.9f, cooldown = 9f,
                    damage = 7f, knockback = 4f, hitstop = 0.04f, minRange = 0f, maxRange = 30f, weight = 0.9f, acts = new List<int> { 4, 5 }
                },
                meltdown,
                new BossAttackDefinition
                {
                    id = KurtCrowbainBoss.LastEncore, telegraph = 1.3f, active = 2.4f, recovery = 1.4f, cooldown = 13f,
                    damage = 25f, knockback = 9f, hitstop = 0.14f, heavy = true, minRange = 0f, maxRange = 30f, weight = 0.9f, acts = new List<int> { 5 },
                    windows = new List<BossHitWindow> { Window(0.72f, 0.84f, 0f, 0.9f, 4f, 1.8f) }
                }
            };

            d.FindAttack(KurtCrowbainBoss.Feedback).followUps = new List<string> { KurtCrowbainBoss.RustCut, KurtCrowbainBoss.CarrionDrop };
            d.FindAttack(KurtCrowbainBoss.BrokenChord).followUps = new List<string> { KurtCrowbainBoss.CarrionDrop, KurtCrowbainBoss.RustCut };
            d.FindAttack(KurtCrowbainBoss.CarrionDrop).followUps = new List<string> { KurtCrowbainBoss.RustCut, KurtCrowbainBoss.BrokenChord };
            d.FindAttack(KurtCrowbainBoss.Murder).followUps = new List<string> { KurtCrowbainBoss.CarrionDrop, KurtCrowbainBoss.RustCut };
            foreach (BossAttackDefinition a in d.attacks) a.damage = Mathf.Round(a.damage * 1.15f);

            const string crow = "Kurt Crowbain", funky = "Funky";
            d.introLines = new List<BossDialogueLine>
            {
                new BossDialogueLine(crow, "Oh. A visitor. I suppose that is happening now."),
                new BossDialogueLine(funky, "Cozy place. Did the roof quit, or did you fire it?"),
                new BossDialogueLine(crow, "Every note I play has been played before. We're all just echoes."),
                new BossDialogueLine(funky, "Then we'd better make this one worth repeating."),
                new BossDialogueLine(crow, "...Whatever. Try to keep up with the sad part.")
            };
            d.defeatLines = new List<BossDialogueLine>
            {
                new BossDialogueLine(crow, "Huh. I felt something. How inconvenient."),
                new BossDialogueLine(funky, "That's called a groove, my friend. It grows on you."),
                new BossDialogueLine(crow, "So does mold. ...Come back sometime.")
            };
            d.playerLostLines = new List<BossDialogueLine> { new BossDialogueLine(crow, "And so another song fades out. Mind the puddles.") };
        }

        /// <summary>What he has practiced since the others fell. Only for his own copy of the definition.</summary>
        public static void Grow(BossDefinition d, int level)
        {
            if (level >= BossGrowth.Twist) d.FindAttack(KurtCrowbainBoss.BrokenChord).active = 2.5f;   // room for the fourth strum
            if (level < BossGrowth.Ability) return;
            GrownAttacks.Learn(d, new BossAttackDefinition
            {
                // He plays until the walls are nearly gone, so they do not mix with what comes next.
                id = KurtCrowbainBoss.Static, telegraph = 0.85f, active = 2.4f, recovery = 1.1f, cooldown = 11f,
                damage = 10f, knockback = 5f, hitstop = 0.05f, minRange = 0f, maxRange = 30f, weight = 1.4f, acts = new List<int> { 1, 3, 4, 5 }
            });
        }

        private static BossHitWindow Window(float start, float end, float x, float y, float width, float height) =>
            new BossHitWindow { start = start, end = end, offset = new Vector2(x, y), size = new Vector2(width, height) };
    }
}
