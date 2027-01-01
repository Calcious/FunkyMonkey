using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>
    /// Runs one boss visit from the leisure area to the return to the Shrine. It decides the outcome;
    /// saving and scene loading belong to the injected IEncounterRewards and ISceneExit.
    /// </summary>
    public class EncounterDirector : MonoBehaviour
    {
        public BossController boss;
        public BossGate gate;
        [Tooltip("Crossing this x starts the intro. Empty uses the gate position plus 2.5 units.")]
        public Transform arenaEntry;
        [Tooltip("Component implementing IEncounterRewards. Empty: found in the scene.")]
        public MonoBehaviour rewardsSource;
        [Tooltip("Component implementing ISceneExit. Empty: found in the scene.")]
        public MonoBehaviour exitSource;

        [Header("Pacing (seconds)")]
        public float minIntroSeconds = 1.2f;
        public float victoryPause = 1.8f;
        public float defeatPause = 1.6f;
        public float leaveDelay = 0.6f;
        [Tooltip("He waits no further from the entry than this, so that both fit into the picture with his wings spread.")] public float meetingDistance = 15.7f;

        public EncounterState State { get; private set; } = EncounterState.Inactive;
        /// <summary>Set before Start on a retry: the visit opens with the boss, without the leisure area or dialogue.</summary>
        public bool StartInArena { get; set; }
        public bool IsDialoguePlaying => lineIndex >= 0;

        private IEncounterRewards rewards;
        private ISceneExit exit;
        private GameObject player;
        private IDamageable playerHealth;
        private IControllable playerControl;
        private bool playerLocked;
        private float stateTime;
        private bool endingLinesStarted;
        private bool left;
        private List<BossDialogueLine> lines;
        private int lineIndex = -1;

        private string BossId => boss != null && boss.definition != null ? boss.definition.id : "";

        // ---------------------------------------------------------------- setup

        public void Configure(IEncounterRewards rewardSink, ISceneExit sceneExit)
        {
            rewards = rewardSink;
            exit = sceneExit;
        }

        private void Start() => Begin();
        private void Update() => Tick(Time.deltaTime);
        // After every physics step of the frame, so deaths in the same frame are judged together.
        private void LateUpdate() => ResolveOutcome();

        private void OnDisable()
        {
            // Never leave the player frozen if the encounter is switched off early.
            if (State != EncounterState.Victory && State != EncounterState.Defeat && State != EncounterState.Leaving) SetPlayerLocked(false);
        }

        public void Begin()
        {
            if (State != EncounterState.Inactive) return;
            if (boss == null || boss.definition == null)
            {
                Debug.LogWarning("EncounterDirector has no configured boss.", this);
                return;
            }
            FindPlayer();
            FindSinks();
            if (rewards != null) boss.Grow(rewards.Rivals(BossId));
            StandInView();
            if (StartInArena) BeginIntro(); else Enter(EncounterState.OuterArea);
        }

        private void StandInView()
        {
            Vector2 at = boss.transform.position;
            if (boss.State != BossState.Dormant || EntryX == float.MinValue || at.x <= EntryX + meetingDistance) return;
            boss.MoveTo(new Vector2(EntryX + meetingDistance, at.y), null);
        }

        private void FindPlayer()
        {
            player = GameObject.FindGameObjectWithTag("Player");
            if (player == null)
            {
                Debug.LogWarning("EncounterDirector found no object tagged Player.", this);
                return;
            }
            playerHealth = player.GetComponentInChildren<IDamageable>();
            playerControl = player.GetComponentInChildren<IControllable>();
            boss.SetTarget(player);
        }

        // ---------------------------------------------------------------- requests from the scene

        /// <summary>The player reached the gate. Only the first call in the leisure area counts.</summary>
        public void NotifyGateReached()
        {
            if (State != EncounterState.OuterArea) return;
            if (player == null) FindPlayer();
            SetPlayerLocked(true);
            if (gate != null) gate.Open();
            Enter(EncounterState.GateOpening);
        }

        /// <summary>The only way a line ends: a line never leaves by itself, the player decides.</summary>
        public void AdvanceDialogue()
        {
            if (IsDialoguePlaying) ShowLine(lineIndex + 1);
        }

        public void SkipDialogue()
        {
            if (IsDialoguePlaying) EndDialogue();
        }

        // ---------------------------------------------------------------- flow

        public void Tick(float dt)
        {
            stateTime += dt;
            switch (State)
            {
                case EncounterState.GateOpening:
                    if (gate != null && !gate.IsOpen) return;
                    SetPlayerLocked(false);
                    if (player != null && player.transform.position.x >= EntryX) BeginIntro();
                    break;
                case EncounterState.Intro:
                    if (!IsDialoguePlaying && stateTime >= minIntroSeconds) BeginFight();
                    break;
                case EncounterState.Fighting:
                    if (boss.State == BossState.PhaseTransition) Enter(EncounterState.PhaseTransition);
                    break;
                case EncounterState.PhaseTransition:
                    if (boss.State != BossState.PhaseTransition) Enter(EncounterState.Fighting);
                    break;
                case EncounterState.Victory:
                    TickEnding(victoryPause, boss.definition.defeatLines);
                    break;
                case EncounterState.Defeat:
                    TickEnding(defeatPause, boss.definition.playerLostLines);
                    break;
                case EncounterState.Leaving:
                    if (stateTime >= leaveDelay) Leave();
                    break;
            }
        }

        private float EntryX => arenaEntry != null ? arenaEntry.position.x
            : gate != null ? gate.transform.position.x + 2.5f : float.MinValue;

        private void BeginIntro()
        {
            SetPlayerLocked(true);
            if (gate != null) gate.Close();
            boss.PlayIntro();
            Enter(EncounterState.Intro);
            if (!StartInArena) PlayDialogue(boss.definition.introLines);
        }

        private void BeginFight()
        {
            SetPlayerLocked(false);
            Enter(EncounterState.Fighting);
            boss.StartFight();
        }

        /// <summary>Decides the result once per frame. If both fighters fell, the player lost.</summary>
        public void ResolveOutcome()
        {
            if (State != EncounterState.Fighting && State != EncounterState.PhaseTransition) return;
            bool playerDead = player == null || (playerHealth != null && !playerHealth.IsAlive);
            if (playerDead)
            {
                Finish(EncounterState.Defeat);
            }
            else if (!boss.IsAlive)
            {
                Finish(EncounterState.Victory);
                FindSinks();
                if (rewards != null) rewards.RecordVictory(BossId);
                else Debug.LogWarning("EncounterDirector: no IEncounterRewards, victory was not saved.", this);
            }
        }

        private void Finish(EncounterState outcome)
        {
            boss.StopFight();
            SetPlayerLocked(true);
            endingLinesStarted = false;
            Enter(outcome);
        }

        private void TickEnding(float pause, List<BossDialogueLine> ending)
        {
            if (stateTime < pause) return;
            if (!endingLinesStarted)
            {
                endingLinesStarted = true;
                PlayDialogue(ending);
            }
            if (!IsDialoguePlaying) Enter(EncounterState.Leaving);
        }

        private void Leave()
        {
            if (left) return;
            left = true;
            FindSinks();
            if (exit != null) exit.ReturnToShrine();
            else Debug.LogWarning("EncounterDirector: no ISceneExit, staying in this scene.", this);
        }

        private void Enter(EncounterState next)
        {
            State = next;
            stateTime = 0f;
            GameEvents.EncounterStateChanged?.Invoke(BossId, next);
        }

        private void SetPlayerLocked(bool locked)
        {
            if (playerLocked == locked) return;
            playerLocked = locked;
            if (player != null) playerControl?.SetControlEnabled(!locked);
        }

        private void FindSinks()
        {
            if (rewards == null) rewards = rewardsSource as IEncounterRewards;
            if (exit == null) exit = exitSource as ISceneExit;
            if (rewards != null && exit != null) return;
            foreach (MonoBehaviour candidate in FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None))
            {
                if (rewards == null) rewards = candidate as IEncounterRewards;
                if (exit == null) exit = candidate as ISceneExit;
            }
        }

        // ---------------------------------------------------------------- dialogue

        private void PlayDialogue(List<BossDialogueLine> script)
        {
            lines = script;
            ShowLine(0);
        }

        private void ShowLine(int index)
        {
            if (lines == null || index >= lines.Count)
            {
                EndDialogue();
                return;
            }
            lineIndex = index;
            GameEvents.DialogueLine?.Invoke(lines[index].speaker, lines[index].text);
        }

        private void EndDialogue()
        {
            bool wasPlaying = IsDialoguePlaying;
            lineIndex = -1;
            if (wasPlaying) GameEvents.DialogueLine?.Invoke("", "");
        }
    }
}
