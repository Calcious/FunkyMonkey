using System;
using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey
{
    [Serializable]
    public struct BossDialogueLine
    {
        public string speaker;
        [TextArea] public string text;
        public BossDialogueLine(string speaker, string text) { this.speaker = speaker; this.text = text; }
    }

    /// <summary>One swing. Times are seconds after the attack becomes active; x offset is towards the facing side.</summary>
    [Serializable]
    public class BossHitWindow
    {
        public float start;
        public float end = 0.2f;
        public Vector2 offset = new Vector2(1.5f, 1f);
        public Vector2 size = new Vector2(2f, 2f);
        public float damageScale = 1f;
    }

    [Serializable]
    public class BossAttackDefinition
    {
        public string id;
        [Header("Timing (seconds)")]
        public float telegraph = 0.7f;
        public float active = 0.3f;
        public float recovery = 0.8f;
        public float cooldown = 1f;
        [Header("Hit")]
        public List<BossHitWindow> windows = new List<BossHitWindow>();
        public float damage = 10f;
        public float knockback = 6f;
        public float hitstop = 0.06f;
        public bool heavy;
        [Header("Selection")]
        public float minRange;
        public float maxRange = 4f;
        [Tooltip("Zero means the attack is only started by script.")]
        public float weight = 1f;
        public List<int> acts = new List<int> { 1, 2, 3, 4, 5 };
        [Tooltip("Attacks that may chain after this one when the act allows combos.")]
        public List<string> followUps = new List<string>();
        [Tooltip("Travel speed while active, for attacks that move.")]
        public float moveSpeed;

        public bool AllowedIn(int act) => acts.Contains(act);
        public bool InRange(float distance) => distance >= minRange && distance <= maxRange;
    }

    [Serializable]
    public class BossActTuning
    {
        public float telegraphScale = 1f;
        public float recoveryScale = 1f;
        public float idleScale = 1f;
        public float moveScale = 1f;
        [Range(0f, 1f)] public float comboChance;
        [Tooltip("The most attacks in a row in this act. Zero takes maxComboLength.")] public int chain;
    }

    /// <summary>Damage from touching the body outside of an attack. Off unless a boss needs it.</summary>
    [Serializable]
    public class BossContactRules
    {
        public bool enabled;
        public float damage = 5f;
        public float knockback = 5f;
        public float interval = 1f;
    }

    /// <summary>All tuning for one boss. Every number is provisional until playtested.</summary>
    [CreateAssetMenu(menuName = "Funky Monkey/Boss Definition")]
    public class BossDefinition : ScriptableObject
    {
        [Header("Identity")]
        public string id;
        public string displayName;
        public string titleLine;
        public string sceneName;
        [Tooltip("Move Tech unlocked by the first clear. Granted by progression, not by the boss.")]
        public string moveTechRewardId;

        [Header("Audio")]
        public string outerMusicId;
        public string duelMusicId;

        [Header("Health and acts")]
        [Tooltip("Finishing within this many seconds costs no points in the grade.")] public float targetSeconds = 180f;
        public float maxHealth = 1000f;
        [Tooltip("Entry N is the health fraction that ends act N+1. Zero means that act ends by its own script.")]
        public List<float> actThresholds = new List<float>();
        public List<BossActTuning> actTuning = new List<BossActTuning>();
        public float transitionSeconds = 1.4f;

        [Header("Stagger")]
        public float staggerMax = 120f;
        public float staggerSeconds = 2.2f;
        public float staggerDecayPerSecond = 3.75f;
        [Tooltip("When false, a full stagger bar waits until the current attack ends.")]
        public bool staggerInterruptsAttacks;

        [Header("Behaviour")]
        public Vector2 bodySize = new Vector2(1.6f, 2.6f);
        public float moveSpeed = 2.4f;
        public float stopDistance = 1.6f;
        public float idleSeconds = 0.6f;
        public float maxApproachSeconds = 2.5f;
        public float minTelegraphSeconds = 0.45f;
        public float minRecoverySeconds = 0.45f;
        public int maxComboLength = 2;
        [Tooltip("Extra recovery for every attack of a chain after the first.")] public float breathPerAttack;
        [Tooltip("After this many moves in one opening he answers with the attack below, without a pause. Zero turns it off.")] public int patience;
        public string answerId;
        public BossContactRules contact = new BossContactRules();
        public List<BossAttackDefinition> attacks = new List<BossAttackDefinition>();

        [Header("Dialogue")]
        public List<BossDialogueLine> introLines = new List<BossDialogueLine>();
        [Tooltip("Spoken when the boss is beaten.")]
        public List<BossDialogueLine> defeatLines = new List<BossDialogueLine>();
        [Tooltip("Spoken when the player loses.")]
        public List<BossDialogueLine> playerLostLines = new List<BossDialogueLine>();

        public BossAttackDefinition FindAttack(string attackId) => attacks.Find(a => a.id == attackId);

        private static readonly BossActTuning DefaultTuning = new BossActTuning();
        public BossActTuning Tuning(int act) =>
            act >= 1 && act <= actTuning.Count ? actTuning[act - 1] : DefaultTuning;
        public float ActEndHealth(int act) =>
            act >= 1 && act <= actThresholds.Count ? Mathf.Max(0f, actThresholds[act - 1]) * maxHealth : 0f;
    }
}
