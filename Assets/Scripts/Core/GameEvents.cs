using System;
using UnityEngine;

namespace FunkyMonkey
{
    public enum EncounterState { Inactive, OuterArea, GateOpening, Intro, Fighting, PhaseTransition, Victory, Defeat, Leaving }

    /// <summary>
    /// One-way notifications from gameplay to presentation (effects, audio, UI).
    /// Gameplay raises them; listeners must never use them to change gameplay state.
    /// </summary>
    public static class GameEvents
    {
        // Combat
        public static Action<DamageInfo, HitOutcome, GameObject> HitResolved;       // hit, result, target
        public static Action<GameObject, string, ComboSlot> PlayerAttackStarted;   // player, move id, slot
        public static Action<GameObject, string, Vector2, float> AttackActive;     // attacker, attack id, center, facing
        public static Action<GameObject, string> MoveTechUsed;                     // player, tech id
        public static Action<GameObject> PlayerJumped, PlayerLanded, Footstep;
        public static Action<float, float> PlayerHealthChanged;                    // current, max
        public static Action<int, int> FlasksChanged;                              // left, max
        public static Action PlayerDied;

        // Boss
        public static Action<GameObject, string, float> BossTelegraph;             // boss, attack id, seconds until active
        public static Action<string, float, float> BossHealthChanged;              // boss id, current, max
        public static Action<string, int> BossPhaseChanged;                        // boss id, act 1..3
        public static Action<string> BossDied;

        // Encounter
        public static Action<string, EncounterState> EncounterStateChanged;        // boss id, state
        public static Action<string, string> DialogueLine;                         // speaker display name, text ("" hides)
        public static Action<string, bool> VictoryRecorded;                        // boss id, true when first clear

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void ResetAll()
        {
            HitResolved = null; PlayerAttackStarted = null; AttackActive = null; MoveTechUsed = null;
            PlayerJumped = PlayerLanded = Footstep = null; PlayerHealthChanged = null; FlasksChanged = null; PlayerDied = null;
            BossTelegraph = null; BossHealthChanged = null; BossPhaseChanged = null; BossDied = null;
            EncounterStateChanged = null; DialogueLine = null; VictoryRecorded = null;
        }
    }
}
