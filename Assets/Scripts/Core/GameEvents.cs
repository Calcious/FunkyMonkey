using System;
using UnityEngine;

namespace FunkyMonkey
{
    public enum EncounterState { Inactive, OuterArea, GateOpening, Intro, Fighting, PhaseTransition, Victory, Defeat, Leaving }

    public enum DamageKind { Dealt, Critical, Small, Blocked, Taken, Healed }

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
        /// <summary>What the combo has built up: points of Volume and of Tempo.</summary>
        public static Action<int, int> ComboFlowChanged;
        public static Action<GameObject, string> TraitFired;                       // the attribute of a move paid off: player, move id
        public static Action<GameObject> ComboRefrained;                           // the combo goes back to its Opener
        public static Action<bool> DiscordChanged;                                 // the boss carries the mark, or no longer
        /// <summary>Remix Meter from 0 to 1, and whether a Remix Attack is equipped at all.</summary>
        public static Action<float, bool> RemixMeterChanged;
        /// <summary>A Remix Attack begins and everything stands still: player, attack id, seconds until the impact, true with a cinematic.</summary>
        public static Action<GameObject, string, float, bool> RemixAttackStarted;
        public static Action<GameObject, string> RemixAttackImpact;                // the picture explodes; with a skipped scene at the skip, without scenes with the finisher
        public static Action<GameObject, string> RemixAttackEnded;                 // the fight goes on and the blow lands
        /// <summary>The part of a Remix Attack in the arena (RemixShows): player, choreography, stage, seconds until its finisher. Only Funky moves.</summary>
        public static Action<GameObject, RemixShow, ShowStage, float> RemixShowStarted;
        public static Action<GameObject, ShowCue> RemixShowCue;                    // effects, light and camera
        /// <summary>A moment that wants a sound: player, attack id, name of the sound (Docs/Production/24-remix-performances.md).</summary>
        public static Action<GameObject, string, string> RemixShowSound;
        /// <summary>Part of the coming blow, shown on the way: boss, amount, where. Nothing is lost yet; the last number is what remains.</summary>
        public static Action<GameObject, float, Vector2> RemixShowHit;
        public static Action<GameObject, string> RemixShowStruck;                  // the finisher goes off; the world still stands
        public static Action<GameObject> RemixShowEnded;                           // always, also when it is broken off
        /// <summary>The Remix Meter has just become full and he can use it: once per filling, never at the practice dummy.</summary>
        public static Action<GameObject> RemixMeterReady;
        public static Action<GameObject> RemixAttackDenied;                        // pressed too early, or nobody can be hit
        /// <summary>How full Funky's own stagger bar is, 0 to 1.</summary>
        public static Action<float> PlayerBalanceChanged;
        public static Action<GameObject, float> PlayerStaggered;                   // player, seconds
        public static Action<GameObject> SwordDrawn;                               // the blade comes out by the button, when the picture shows it; an attack does not send this
        public static Action<GameObject> SwordSheathed;                            // the blade clicks into the sheath; not when the sheathing was cut short
        public static Action PlayerDied;
        public static Action<GameObject> PlayerRegenerated;                        // a relic restored some health

        // Off-hand and walls
        public static Action<GameObject, string, Vector2, float> OffHandThrown;    // player, off-hand id, from where, facing
        /// <summary>It did something of its own on the way: burst, pulsed or struck a second time. Hits come through HitResolved with Thrown set.</summary>
        public static Action<string, Vector2> OffHandBurst;
        public static Action<string, Vector2> OffHandBounced;
        /// <summary>Charges left, how many there can be, and the way to the next one, 0 to 1.</summary>
        public static Action<int, int, float> OffHandChanged;
        public static Action<GameObject> OffHandDenied, OffHandCaught;             // no charge left; the record is back in his hand
        public static Action<GameObject, float> WallGrabbed;                       // player, side of the wall
        public static Action<GameObject, Vector2, float> WallJumped;               // player, where on the wall, direction he leaves in

        /// <summary>What somebody really lost or got back, after armor and bonuses: who, how much, where, what kind.</summary>
        public static Action<GameObject, float, Vector2, DamageKind> DamageShown;

        // Boss
        /// <summary>He has been practicing: boss, growth level from 1. At the start of a fight.</summary>
        public static Action<GameObject, int> BossGrown;
        public static Action<GameObject, string> BossEchoed;                       // he is about to do an attack again: boss, attack id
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
        public static Action<GameObject> BossWinded;                               // a long chain is over and he has to catch his breath
        public static Action<GameObject, string> BossHeld;                         // he freezes in the middle of a swing: boss, attack id
        public static Action<GameObject, Vector2, float> BossGlint;                // the end of the pause: boss, where on him, seconds until the blow
        public static Action<GameObject, Vector2> SilenceBroken;                   // hurt during the pause
        public static Action<Vector2, bool> BellRung;                              // a bell in the belfry: where, true if it brought him down
        public static Action<GameObject, Vector2, float> EyesOpened;               // two eyes in the dark: boss, where, seconds until he comes
        public static Action<Vector2> MothCut;
        public static Action<Vector2> CandleSnuffed;
        public static Action<Vector2> BinBlownOut;                                 // the last catch: the bin takes the whole street with it
        // Electro Pop Flamingo
        /// <summary>The spotlight of the dance floor jumps: middle of the panel on the floor, seconds until it flashes.</summary>
        public static Action<Vector2, float> SpotMoved;
        public static Action<Vector2, bool, int> SpotFlashed;                      // where, whether Funky stood in it, how many so far
        public static Action<GameObject, Vector2, float> StepMarked;               // she will step to this spot: boss, where, seconds until the kick
        // Mainstream Mantis
        /// <summary>A gold record flips up beside him before a cover: boss, whose attack it is (boss id), where, seconds until the first note.</summary>
        public static Action<GameObject, string, Vector2, float> MantisRecordShown;
        /// <summary>He will strike this place, in the order of the marks: boss, where on the floor, seconds until then.</summary>
        public static Action<GameObject, Vector2, float> MantisMarked;
        public static Action<Vector2> MantisContractTorn;
        // What Funky learned from him
        /// <summary>Stand Still: a blow cut the leaf he left behind. Player, from where, to where, which way he faced before, whether he found room behind the boss.</summary>
        public static Action<GameObject, Vector2, Vector2, float, bool> StoodStill;
        public static Action<GameObject, Vector2, float> StillStruck;               // his strike from behind: player, middle of the blow, facing
        public static Action<GameObject> StillnessPaid;                            // he kept calm long enough: this combo is stronger
        /// <summary>The rest of a Remix Attack that the end of an act had cut off arrives. Boss, id of the attack, damage, where. DamageShown follows at once.</summary>
        public static Action<GameObject, string, float, Vector2> RemixAftershock;
        /// <summary>Greatest Hits: one beat of the encore. Player, whose style (boss id), where.</summary>
        public static Action<GameObject, string, Vector2> EncoreBeat;
        public static Action<GameObject, Vector2> CopyAppeared, CopyBroken;        // a hologram
        public static Action<GameObject, float> FunkySlowed;                       // player, seconds of slow motion
        public static Action<float> PoseCalled;                                    // cameras are up for so many seconds; 0 when they are gone
        public static Action<GameObject, bool, float> PoseTaken;                   // a flash is coming in so many seconds (> 0), or went off (0): player, whether he held still
        public static Action<GameObject, float> BossSpotlit;                       // the light stays on her for so many seconds, 0 when it goes out
        public static Action<Vector2, bool> HoloPlatform;                          // where, true when it is solid again
        /// <summary>Funky stands in his own spotlight for so many seconds, and the extra damage in percent. 0 when it goes out.</summary>
        public static Action<float, int> PlayerSpotlit;
        public static Action<Vector2> LidBounced;                                  // his lid comes back from a wall
        public static Action<GameObject, Vector2, float> BossCaught;                // he was dragged out of a bin: boss, where, share of the catches needed
        public static Action<GameObject, bool, float> PipeWarned;                  // he will shoot out of a pipe: boss, high mouth, seconds until then
        /// <summary>A flask changed hands without being drunk: where the boss is, and true when Funky got it back. Raised before FlasksChanged.</summary>
        public static Action<Vector2, bool> FlaskTaken;
        public static Action FlaskRefilled;                                         // a relic filled one; comes before FlasksChanged
        public static Action<GameObject> FlaskDrunk;                               // the boss drank what he stole
        /// <summary>The fight is on its way to another place, and has arrived.</summary>
        public static Action<PassageKind> TravelStarted;
        public static Action<PassageKind> TravelEnded;
        /// <summary>Funky has to run: -1 left, 1 right, 0 no longer.</summary>
        public static Action<int> RunSignal;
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
            SwordDrawn = SwordSheathed = null;
            HitResolved = null; PlayerAttackStarted = null; AttackActive = null; MoveTechUsed = null;
            PlayerJumped = PlayerAirJumped = PlayerLanded = Footstep = null; PlayerHealthChanged = null; FlasksChanged = null; FlaskCharge = null; PlayerDied = null;
            BossTelegraph = null; BossHealthChanged = null; BossPhaseChanged = null; BossDashMarked = null; BossBlinked = null; PadBounced = null; BossDied = null; BossStaggered = null; BossAbsorbed = null; SceneryBroken = null; TravelStarted = null; TravelEnded = null; RunSignal = null;
            EncounterStateChanged = null; DialogueLine = null; VictoryRecorded = null; DuelFinished = null; LocationEntered = null; RelicUnlocked = null; PlayerRegenerated = null;
            ComboFlowChanged = null; TraitFired = null; ComboRefrained = null; DiscordChanged = null; RemixMeterChanged = null; RemixAttackStarted = null; RemixAttackImpact = null; RemixAttackEnded = null; RemixAttackDenied = null; RemixShowStarted = null; RemixShowCue = null; RemixShowSound = null; RemixShowHit = null; RemixShowStruck = null; RemixShowEnded = null; RemixMeterReady = null; PlayerBalanceChanged = null; PlayerStaggered = null;
            OffHandThrown = null; OffHandBurst = null; OffHandBounced = null; OffHandChanged = null; OffHandDenied = OffHandCaught = null; WallGrabbed = null; WallJumped = null; BossGrown = null; BossEchoed = null;
            DamageShown = null; SpotMoved = null; SpotFlashed = null; StepMarked = null; CopyAppeared = CopyBroken = null; FunkySlowed = null; PoseCalled = null; PoseTaken = null; BossSpotlit = null; HoloPlatform = null; PlayerSpotlit = null;
            MantisRecordShown = null; MantisMarked = null; MantisContractTorn = null; StoodStill = null; StillStruck = null; StillnessPaid = null; EncoreBeat = null; RemixAftershock = null;
            BossHeld = null; BossGlint = null; SilenceBroken = null; BellRung = null; EyesOpened = null; MothCut = null; CandleSnuffed = null; BinBlownOut = null; ShowtimeChanged = null; AttackEchoed = null; EchoBegan = null; MoveTechStruck = null; WordReturned = null; WordAnswered = null; VinylTurned = null; SignalWarned = null; BossWinded = null; LidBounced = null; BossCaught = null; PipeWarned = null; FlaskTaken = null; FlaskRefilled = null; FlaskDrunk = null;
        }
    }
}
