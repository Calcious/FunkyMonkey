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
        public static Action<GameObject> PlayerJumped, PlayerAirJumped, PlayerLanded, Footstep;
        public static Action<float, float> PlayerHealthChanged;                    // current, max
        public static Action<int, int> FlasksChanged;                              // left, max
        /// <summary>Progress towards earning a flask back by attacking, 0 to 1, and whether it can be earned right now.</summary>
        public static Action<float, bool> FlaskCharge;
        /// <summary>Showtime: seconds without being hit that count, how many can count, and the extra damage in percent.</summary>
        public static Action<int, int, int> ShowtimeChanged;
        /// <summary>A strike of an echo: player, move id, center, facing.</summary>
        public static Action<GameObject, string, Vector2, float> AttackEchoed;
        public static Action<GameObject> EchoBegan;                                // the attack in progress will be repeated
        public static Action<GameObject, Vector2, float> MoveTechStruck;           // a Move Tech hit the ground: player, where, facing
        public static Action<GameObject, Vector2, float> WordReturned;             // Funky knocked a word back: player, where, facing
        public static Action<Vector2> WordAnswered;                                // it reached the boss
        public static Action PlayerDied;
        public static Action<GameObject> PlayerRegenerated;                        // a relic restored some health

        // Boss
        public static Action<GameObject, string, float> BossTelegraph;             // boss, attack id, seconds until active
        public static Action<string, float, float> BossHealthChanged;              // boss id, current, max
        public static Action<string, int> BossPhaseChanged;                        // boss id, act, from 1
        /// <summary>A dash he will make later: boss, from, to, seconds until it starts. He leaves an image of himself at the end of it.</summary>
        public static Action<GameObject, Vector2, Vector2, float> BossDashMarked;
        public static Action<Vector2> PadBounced;                                  // a bass pad threw Funky up: where
        public static Action<GameObject, Vector2, Vector2> BossBlinked;             // he is suddenly somewhere else: from, to
        public static Action<string> BossDied;
        public static Action<GameObject, Vector2> BossAbsorbed;                    // he swallowed a blow, and where
        public static Action<GameObject> BossStaggered;                            // he is open
        public static Action<Vector2> VinylTurned;                                 // a record scratches and rolls back
        public static Action<Vector2, bool> SignalWarned;                          // something races towards the roof of the train: where, high
        public static Action<Vector2> SceneryBroken;                               // where something was smashed

        // Encounter
        public static Action<string, EncounterState> EncounterStateChanged;        // boss id, state
        public static Action<string, string> DialogueLine;                         // speaker display name, text ("" hides)
        public static Action<string, DuelResult> DuelFinished;                     // boss id, stats and grade of the fight that just ended
        public static Action<string> RelicUnlocked;                                // relic id
        public static Action<string> LocationEntered;                              // display name of the place
        public static Action<string, bool> VictoryRecorded;                        // boss id, true when first clear

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void ResetAll()
        {
            HitResolved = null; PlayerAttackStarted = null; AttackActive = null; MoveTechUsed = null;
            PlayerJumped = PlayerAirJumped = PlayerLanded = Footstep = null; PlayerHealthChanged = null; FlasksChanged = null; FlaskCharge = null; PlayerDied = null;
            BossTelegraph = null; BossHealthChanged = null; BossPhaseChanged = null; BossDashMarked = null; BossBlinked = null; PadBounced = null; BossDied = null; BossStaggered = null; BossAbsorbed = null; SceneryBroken = null;
            EncounterStateChanged = null; DialogueLine = null; VictoryRecorded = null; DuelFinished = null; LocationEntered = null; RelicUnlocked = null; PlayerRegenerated = null;
            ShowtimeChanged = null; AttackEchoed = null; EchoBegan = null; MoveTechStruck = null; WordReturned = null; WordAnswered = null; VinylTurned = null; SignalWarned = null;
        }
    }
}
