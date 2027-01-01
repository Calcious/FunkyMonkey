using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>Starting data for Mainstream Mantis. All numbers are provisional.</summary>
    public static class MainstreamMantisContent
    {
        /// <summary>Damage for a flask in this duel (elsewhere 240). About as many refills as against a grown rival.</summary>
        public const float FlaskPrice = 450f;

        public static void Fill(BossDefinition d)
        {
            d.id = BossIds.MainstreamMantis;
            d.displayName = "Mainstream Mantis";
            d.titleLine = "The Hitmaker";
            d.sceneName = "Main";
            d.moveTechRewardId = "";
            d.outerMusicId = "music.main.lounge";
            d.duelMusicId = "music.main.meeting";

            // Act 1: 980, act 2: 1330, act 4: 1400, act 5: 1050, act 6 takes up to 270, act 7 the rest. Acts 3 and 6 end by themselves.
            d.maxHealth = 7000f;
            d.targetSeconds = 330f;
            d.actThresholds = new List<float> { 0.86f, 0.67f, 0f, 0.47f, 0.32f, 0f };
            d.actTuning = new List<BossActTuning>
            {
                new BossActTuning { comboChance = 0.5f, chain = 2 },
                new BossActTuning { telegraphScale = 0.95f, idleScale = 0.9f, comboChance = 0.5f, chain = 2 },
                new BossActTuning(),
                new BossActTuning { telegraphScale = 0.92f, idleScale = 0.8f, moveScale = 1.1f, comboChance = 0.6f, chain = 2 },
                new BossActTuning { telegraphScale = 0.95f, idleScale = 0.8f, moveScale = 1.2f },
                new BossActTuning(),
                new BossActTuning { telegraphScale = 0.88f, recoveryScale = 0.92f, idleScale = 0.6f, moveScale = 1.3f, comboChance = 0.75f, chain = 3 }
            };
            d.transitionSeconds = 1.4f;
            d.staggerMax = 190f;
            d.staggerSeconds = 2.6f;
            d.staggerDecayPerSecond = 3.75f;
            d.staggerInterruptsAttacks = false;
            d.bodySize = new Vector2(1.2f, 2.8f);
            d.moveSpeed = 3.6f;
            d.stopDistance = 2.4f;
            d.idleSeconds = 0.4f;
            d.maxApproachSeconds = 1.3f;
            d.minTelegraphSeconds = 0.4f;
            d.minRecoverySeconds = 0.6f;
            d.maxComboLength = 2;
            d.breathPerAttack = 0.35f;
            d.contact = new BossContactRules();

            const string sign = MainstreamMantisBoss.SignHere, print = MainstreamMantisBoss.FinePrint, sway = MainstreamMantisBoss.LeafSway, pounce = MainstreamMantisBoss.Pounce;
            d.attacks = new List<BossAttackDefinition>
            {
                new BossAttackDefinition
                {
                    id = sign, telegraph = 0.55f, active = 0.4f, recovery = 1f, cooldown = 2.5f,
                    damage = 19f, knockback = 7f, hitstop = 0.08f, minRange = 0f, maxRange = 7f, weight = 2f, acts = Acts(1, 4, 7), followUps = new List<string> { print, pounce },
                    windows = new List<BossHitWindow> { Window(0.08f, 0.18f, 3.2f, 1.55f, 5.8f, 1.3f) }
                },
                new BossAttackDefinition
                {
                    id = print, telegraph = 0.6f, active = 1.3f, recovery = 1f, cooldown = 4f,
                    damage = 18f, knockback = 4f, hitstop = 0.07f, minRange = 0f, maxRange = 30f, weight = 1.5f, acts = Acts(1, 2, 7), followUps = new List<string> { sign, pounce }
                },
                new BossAttackDefinition
                {
                    id = sway, telegraph = 0.5f, active = 1.6f, recovery = 1.3f, cooldown = 9f,
                    damage = 0f, minRange = 0f, maxRange = 4.5f, weight = 1.6f, acts = Acts(1, 5, 7)
                },
                new BossAttackDefinition
                {
                    // Only as the answer to a cut at the swaying leaf.
                    id = MainstreamMantisBoss.LeafStrike, telegraph = 0.25f, active = 0.5f, recovery = 0.9f, cooldown = 0f,
                    damage = 18f, knockback = 6f, hitstop = 0.08f, weight = 0f, acts = Acts(1, 5, 7),
                    windows = new List<BossHitWindow> { Window(0.2f, 0.32f, 1.2f, 1f, 3.2f, 1.6f) }
                },
                new BossAttackDefinition
                {
                    id = pounce, telegraph = 0.6f, active = 1.5f, recovery = 1.1f, cooldown = 6f,
                    damage = 21f, knockback = 7f, hitstop = 0.1f, heavy = true, minRange = 0f, maxRange = 30f, weight = 1.3f, acts = Acts(1, 2, 4, 7), followUps = new List<string> { sign, print },
                    windows = new List<BossHitWindow> { Window(0.82f, 0.94f, 0f, 0.9f, 2.8f, 1.8f), Window(1.2f, 1.32f, 0f, 0.55f, 5.6f, 0.9f, 0.7f) }
                },
                new BossAttackDefinition
                {
                    id = MainstreamMantisBoss.ExclusiveDeal, telegraph = 0.8f, active = 2.2f, recovery = 1.2f, cooldown = 14f,
                    damage = 18f, knockback = 4f, hitstop = 0.08f, minRange = 0f, maxRange = 30f, weight = 1.3f, acts = Acts(4, 7),
                    windows = new List<BossHitWindow> { Window(0.99f, 1.11f, 2.2f, 1.3f, 2.4f, 2.6f), Window(1.76f, 1.88f, 2.2f, 1.3f, 2.4f, 2.6f) }
                },
                new BossAttackDefinition
                {
                    id = MainstreamMantisBoss.Swarm, telegraph = 0.9f, active = 3.6f, recovery = 1.4f, cooldown = 13f,
                    damage = 18f, knockback = 6f, hitstop = 0.07f, minRange = 0f, maxRange = 30f, weight = 1.3f, acts = Acts(7),
                    windows = new List<BossHitWindow> { Lane(0.6f), Lane(1.4f), Lane(2.2f), Lane(3f) }
                },
                new BossAttackDefinition
                {
                    id = MainstreamMantisBoss.FinalCut, telegraph = 1.33f, active = 2.9f, recovery = 2.8f, cooldown = 18f,
                    damage = 20f, knockback = 7f, hitstop = 0.12f, heavy = true, minRange = 0f, maxRange = 30f, weight = 1f, acts = Acts(7),
                    windows = new List<BossHitWindow> { Window(0.4f, 0.52f, 2.35f, 1.8f, 4.7f, 3.6f), Window(0.9f, 1.02f, 2.35f, 1.8f, 4.7f, 3.6f), Window(1.4f, 1.52f, 2.35f, 1.8f, 4.7f, 3.6f), Window(2.5f, 2.66f, 0f, 1.4f, 10.4f, 2.8f, 1.6f) }
                },
                Cover(MainstreamMantisBoss.CoverGoat, 2, 10f), Cover(MainstreamMantisBoss.CoverHawk, 2, 16f), Cover(MainstreamMantisBoss.CoverCrow, 2, 12f), Cover(MainstreamMantisBoss.CoverPeacock, 2, 13f),
                Cover(MainstreamMantisBoss.CoverBamboo, 4, 11f), Cover(MainstreamMantisBoss.CoverRat, 4, 21f), Cover(MainstreamMantisBoss.CoverOwl, 4, 20f), Cover(MainstreamMantisBoss.CoverFlamingo, 4, 13f),
                new BossAttackDefinition { id = MainstreamMantisBoss.Medley, telegraph = 0.8f, active = 8f, recovery = 1f, cooldown = 7f, damage = 0f, maxRange = 30f, weight = 2.6f, acts = Acts(7) },
                new BossAttackDefinition
                {
                    // After every cover, 0.6 s after its last beat. Then he bows.
                    id = MainstreamMantisBoss.Hook, telegraph = 0.5f, active = 0.3f, recovery = 1.7f, cooldown = 0f,
                    damage = 19f, knockback = 7f, hitstop = 0.1f, weight = 0f, acts = Acts(2, 4, 7),
                    windows = new List<BossHitWindow> { Window(0.05f, 0.17f, 1.5f, 1.3f, 3f, 2.4f) }
                },
                new BossAttackDefinition { id = MainstreamMantisBoss.NumberOne, telegraph = 1f, active = 30f, recovery = 1f, cooldown = 0f, damage = 12f, knockback = 5f, weight = 0f, acts = Acts(6) }
            };
            for (int i = 0; i < MainstreamMantisBoss.StolenOrder.Length; i++) d.attacks.Add(Stolen(i));

            const string mantis = "Mainstream Mantis", funky = "Funky";
            d.introLines = new List<BossDialogueLine>
            {
                new BossDialogueLine(mantis, "Funky! Sit, sit. I am your biggest fan. I own the paperwork that says so."),
                new BossDialogueLine(funky, "That song in the elevator. That is my song."),
                new BossDialogueLine(mantis, "WAS. We cleaned it up. Took out the dirt, the sweat, the you."),
                new BossDialogueLine(funky, "I came to put it back."),
                new BossDialogueLine(mantis, "Everybody signs in the end. Let us skip to the end.")
            };
            d.defeatLines = new List<BossDialogueLine>
            {
                new BossDialogueLine(mantis, "Forty number ones... and I cannot hum a single one of them."),
                new BossDialogueLine(funky, "Try this one. It goes on the two and the four."),
                new BossDialogueLine(mantis, "...It is a little rough."),
                new BossDialogueLine(funky, "That is the good part.")
            };
            d.playerLostLines = new List<BossDialogueLine> { new BossDialogueLine(mantis, "Lovely demo. We will be in touch. We will not.") };
        }

        /// <summary>What he learns from rivals who fell. See BossGrowth.</summary>
        public static void Grow(BossDefinition d, int level)
        {
            if (level >= BossGrowth.Ability) d.FindAttack(MainstreamMantisBoss.Medley).acts = Acts(MainstreamMantisBoss.SideBAct, MainstreamMantisBoss.FinaleAct);
        }

        /// <summary>His version: reach, rhythm and step come from the move itself, so a change there arrives here too.</summary>
        private static BossAttackDefinition Stolen(int index)
        {
            var move = ScriptableObject.CreateInstance<MoveDefinition>();
            StartingMoves.Fill(move, MainstreamMantisBoss.StolenFrom[index]);
            HitWindow first = move.hits[0];
            var attack = new BossAttackDefinition
            {
                id = MainstreamMantisBoss.StolenOrder[index], telegraph = index == 0 ? 0.55f : 0.45f, active = move.startup + move.active + move.recovery, recovery = 1.2f, cooldown = 0f,
                damage = first.damage + 4f, knockback = first.knockback + 2f, hitstop = first.hitstop, heavy = first.heavy,
                minRange = 0f, maxRange = 9f, weight = index == 0 ? 3f : 0f, acts = Acts(5), moveSpeed = move.forwardDistance / (move.hits[move.hits.Count - 1].time + move.hits[move.hits.Count - 1].duration)
            };
            foreach (HitWindow h in move.hits)
                attack.windows.Add(new BossHitWindow { start = h.time, end = h.time + h.duration, offset = h.offset, size = h.size, damageScale = (h.damage + 4f) / attack.damage });
            if (Application.isPlaying) Object.Destroy(move); else Object.DestroyImmediate(move);
            return attack;
        }

        private static BossAttackDefinition Cover(string id, int act, float damage) => new BossAttackDefinition
        {
            // The recovery belongs to the hook that always follows.
            id = id, telegraph = 0.7f, active = MainstreamMantisBoss.LastBeat(id) + 0.1f, recovery = 1f, cooldown = 0f,
            damage = damage, knockback = 5f, hitstop = 0.05f, minRange = 0f, maxRange = 30f, weight = 1.6f, acts = Acts(act)
        };

        private static List<int> Acts(params int[] acts) => new List<int>(acts);
        private static BossHitWindow Lane(float start) => Window(start, start + 0.26f, 0f, 0.95f, 3.6f, 1.6f);
        private static BossHitWindow Window(float start, float end, float x, float y, float width, float height, float share = 1f) =>
            new BossHitWindow { start = start, end = end, offset = new Vector2(x, y), size = new Vector2(width, height), damageScale = share };
    }
}
