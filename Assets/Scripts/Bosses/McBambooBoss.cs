using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>
    /// MC Bamboo, in five acts. Call and response: his words can be knocked back at him, and whoever swings while he listens
    /// gets an answer. 1: duel in the subway station. 2: the Cypher, out of reach on the station sign; six answers knock him off.
    /// 3: the roof of a speeding train, where signals race past on their own clock. 4: the ring. 5: the final verse.
    /// See Docs/Production/11-mc-bamboo.md.
    /// </summary>
    public class McBambooBoss : StagedBoss
    {
        public const string MicCheck = "mic_check", SpitBars = "spit_bars", BarBreaker = "bar_breaker", FlowState = "flow_state", FlowAnswer = "flow_answer", Scratch = "scratch",
            MicDrop = "mic_drop", Headspin = "headspin", TagWall = "tag_wall", LastTrain = "last_train", MuralFist = "mural_fist", FinalVerse = "final_verse", DoubleTime = "double_time";
        /// <summary>Warning id for the spot where his vault comes down.</summary>
        public const string BreakerLanding = "bar_breaker_land";
        /// <summary>Attack id of a word that comes back to him.</summary>
        public const string WordReturn = "word_return";
        public const int DuelAct = 1, CypherAct = 2, TrainAct = 3, RingAct = 4, VerseAct = 5;

        [Header("Words")]
        [Tooltip("The second one is for words that come down from the sign, which are harder to time.")] public float wordSpeed = 8.5f, wordSpeedAbove = 6.5f;
        public float wordDamage = 8f, wordLift = 1f;
        [Tooltip("The danger is smaller than the picture, and much smaller than what Funky can hit.")] public Vector2 wordSize = new Vector2(1.1f, 0.7f);
        public float[] barsAt = { 0.1f, 0.55f, 0.8f };
        [Tooltip("What a word does to him when it comes back.")] public float answerDamage = 14f, answerStagger = 28f;

        [Header("Pulses")]
        public float pulseSpeed = 8.5f, pulseDamage = 8f;
        public Vector2 pulseSize = new Vector2(1.1f, 0.9f);

        [Header("Flow State")]
        [Range(0f, 1f), Tooltip("Share of the stance after which he has nodded off.")] public float dozeAt = 0.85f;

        [Header("Scratch")]
        public float vinylSpeed = 10f, vinylBack = 14f, vinylOut = 0.85f, vinylPause = 0.35f, vinylDamage = 11f;
        public Vector2 vinylSize = new Vector2(1.1f, 1.1f);

        [Header("The Cypher")]
        public int answersNeeded = 6;
        public float barLength = 2.7f, cypherTail = 2.2f, shortDrop = 4f;
        public float fallenSeconds = 3.6f;

        [Header("Signals over the train")]
        public float signalEvery = 3.1f, signalWarning = 0.95f, signalSpeed = 15f, signalDamage = 9f;
        public Vector2 signalLow = new Vector2(1f, 1.3f), signalHigh = new Vector2(2.6f, 1.6f);
        [Tooltip("Height of the middle of a high signal. Standing Funky passes under it.")] public float signalHeight = 2.85f;

        [Header("The beat")]
        [Tooltip("From the ring on the speakers join in: one boom from the far side, to be jumped.")] public float beatEvery = 5.4f, beatLast = 4.4f, beatWarning = 0.9f;

        [Header("Headspin")]
        public float spinTurn = 0.88f;

        [Header("Tags")]
        public int tags = 4;
        public float tagInterval = 0.36f, tagWarning = 0.85f, tagLife = 0.2f, tagSize = 3.4f, tagDamage = 11f;

        [Header("Ghost train")]
        public float trainWarning = 1f, trainLife = 0.45f, trainHeight = 1.9f, trainDamage = 18f, trainHop = 3.4f;

        [Header("Mural")]
        public float[] fistsAt = { 0.05f, 0.6f, 1.15f };
        public float fistWarning = 0.72f, fistLife = 0.28f, fistDamage = 16f;
        public Vector2 fistSize = new Vector2(2.3f, 5.6f);

        [Header("Final Verse")]
        public float[] boomsAt = { 0.2f, 1f, 1.36f, 2.62f };
        public float[] bapsAt = { 0.6f, 1.75f };

        [Header("Growth")]
        [Tooltip("Seconds a record rolls back before it stops again, and how long it stands there.")] public float encoreAfter = 0.75f, encorePause = 0.5f;
        [Tooltip("Double Time: five words, low and high in turns. There is just enough time to jump one, land under the next and jump again.")] public float[] doubleAt = { 0.1f, 0.52f, 0.94f, 1.36f, 1.78f };
        [Tooltip("Middle of a high word. Funky fits under it, and his sword reaches it.")] public float wordHigh = 2.35f;
        [Tooltip("His kick drum: how much harder his blows shake Funky's balance.")] public float boom = 1.4f;

        /// <summary>Words that came back to him in the Cypher.</summary>
        public int Answers { get; private set; }
        public bool IsListening => State == BossState.Attacking && CurrentAttackId == FlowState && !caught && StateTime < StateDuration * dozeAt;

        protected override int ShowAct => CypherAct;
        protected override string ShowAttack => MicDrop;

        // In the Cypher the bar shows how close he is to losing his balance.
        public override float StaggerShare => Act == CypherAct && answersNeeded > 0 ? Mathf.Clamp01(Answers / (float)answersNeeded) : base.StaggerShare;
        public override bool ShowsStagger => Act == CypherAct && IsFighting && State != BossState.PhaseTransition || base.ShowsStagger;

        private static readonly bool[] SignalPattern = { false, true, false, false, true };   // true is high
        private int fired, spoken, signals;
        private float nextBarAt, nextSignalAt;
        private bool caught, fell, listeningToPool;

        // ---------------------------------------------------------------- answers

        protected override void OnTelegraphStarted(BossAttackDefinition attack, float seconds)
        {
            base.OnTelegraphStarted(attack, seconds);
            Listen();
        }

        private void Listen()
        {
            if (listeningToPool || hazards == null) return;
            hazards.Answered += OnAnswered;
            listeningToPool = true;
        }

        private void OnDestroy()
        {
            if (listeningToPool && hazards != null) hazards.Answered -= OnAnswered;
        }

        private void OnAnswered(BossHazard word)
        {
            if (!IsFighting || !IsAlive) return;
            if (Act == CypherAct)
            {
                if (State == BossState.PhaseTransition) return;
                Answers++;
                if (Answers < answersNeeded) return;
                fell = true;
                BeginNextAct();
                return;
            }
            var hit = new DamageInfo
            {
                AttackId = WordReturn, Team = Team.Player, Amount = answerDamage, Stagger = answerStagger * word.ReturnStagger, StaggerTimes = word.ReturnStagger,
                Point = word.Position, Direction = new Vector2(word.Position.x < Position.x ? 1f : -1f, 0f), Hitstop = 0.08f, Heavy = true
            };
            HitOutcome outcome = ReceiveHit(hit);
            if (outcome != HitOutcome.Ignored) GameEvents.HitResolved?.Invoke(hit, outcome, gameObject);
        }

        // ---------------------------------------------------------------- he listens

        protected override float DamageShare(in DamageInfo hit) => IsListening && hit.AttackId != WordReturn ? 0f : 1f;

        protected override void OnAbsorbed(in DamageInfo hit)
        {
            caught = true;
            GameEvents.BossAbsorbed?.Invoke(gameObject, hit.Point);
        }

        protected override bool OnAttackEnded(BossAttackDefinition attack)
        {
            if (base.OnAttackEnded(attack)) return true;
            if (attack.id != FlowState || !caught) return false;
            BossAttackDefinition answer = definition.FindAttack(FlowAnswer);
            if (answer == null) return false;
            BeginTelegraph(answer);
            return true;
        }

        // ---------------------------------------------------------------- attacks

        protected override void OnAttackStarted(BossAttackDefinition attack)
        {
            fired = spoken = 0;
            nextBarAt = 0f;
            caught = false;
            base.OnAttackStarted(attack);
            Listen();
        }

        protected override bool OnAttackTick(BossAttackDefinition attack, float time, float dt)
        {
            switch (attack.id)
            {
                case MicCheck:
                    // Two small steps with the jabs, one long one into the sweep.
                    if (time < 0.5f || time > 0.7f && time < 1f) Advance(attack.moveSpeed * dt);
                    return false;
                case SpitBars:
                    if (spoken < barsAt.Length && time >= barsAt[spoken]) Word(attack);
                    return false;
                case DoubleTime:
                    if (spoken < doubleAt.Length && time >= doubleAt[spoken]) Word(attack, spoken % 2 == 0 ? 1.05f : wordHigh);
                    return false;
                case BarBreaker:
                    Drop(attack, time, BreakerLanding);
                    return false;
                case FlowState: return caught;
                case FlowAnswer:
                    if (time < 0.16f) Advance(attack.moveSpeed * dt);
                    return false;
                case Scratch:
                    if (fired > 0) return false;
                    fired++;
                    Record(attack, Facing, 0f);
                    // On the big stage one goes the other way too; before that both take the same way, one behind the other.
                    if (Act >= RingAct) Record(attack, -Facing, 0f);
                    else Record(attack, Facing, 0.5f);
                    return false;
                case MicDrop:
                    bool show = Act == CypherAct;
                    if (show) Position = RaisedStage;
                    TickCypher(attack, time, show ? attack.active - cypherTail : shortDrop - cypherTail * 0.5f);
                    return !show && time >= shortDrop;
                case Headspin:
                    if (time > 0.08f && time < attack.active - 0.12f) Position = new Vector2(Mathf.Clamp(Position.x + Facing * (time < spinTurn ? 1f : -1f) * attack.moveSpeed * dt, MinX, MaxX), FloorY);
                    return false;
                case TagWall:
                    if (fired >= (Act == TrainAct ? tags - 1 : tags) || time < fired * tagInterval) return false;
                    fired++;
                    Hazard(BossHazardKind.Tag, attack, tagDamage, new Vector2(TargetPosition.x, TargetPosition.y + 0.8f), Vector2.zero, Vector2.one * tagSize, tagWarning, tagLife);
                    return false;
                case LastTrain:
                    if (fired == 0)
                    {
                        fired++;
                        Hazard(BossHazardKind.Train, attack, trainDamage, new Vector2((MinX + MaxX) * 0.5f, FloorY + trainHeight * 0.5f), Vector2.zero, new Vector2(MaxX - MinX + 6f, trainHeight), trainWarning, trainLife);
                    }
                    // He hops over it on his staff.
                    Position = Arc(moveFrom, moveFrom, trainHop, (time - trainWarning + 0.18f) / (trainLife + 0.36f));
                    return false;
                case MuralFist:
                    if (fired >= fistsAt.Length || time < fistsAt[fired]) return false;
                    fired++;
                    Hazard(BossHazardKind.Fist, attack, fistDamage, new Vector2(TargetPosition.x, FloorY + 3f), Vector2.zero, fistSize, fistWarning, fistLife, hitOffset: new Vector2(0f, fistSize.y * 0.5f - 3f));
                    return false;
                case FinalVerse:
                    if (fired < boomsAt.Length && time >= boomsAt[fired]) { fired++; Pulses(attack, Position.x, 0.12f); }
                    if (spoken < bapsAt.Length && time >= bapsAt[spoken]) Word(attack);
                    return false;
                default: return false;
            }
        }

        /// <summary>One bar of music: boom (jump it), bap, bap (answer them).</summary>
        private void TickCypher(BossAttackDefinition attack, float time, float lastStart)
        {
            if (fired % 3 == 0)
            {
                if (time < nextBarAt || time > lastStart || Act != CypherAct && fired > 0) return;
                fired++;
                GameEvents.AttackActive?.Invoke(gameObject, attack.id, Position + new Vector2(0f, 1.2f), Facing);
                Pulses(attack, Position.x, 0.55f);
                return;
            }
            float at = nextBarAt + (fired % 3 == 1 ? 0.95f : 1.4f);
            if (time < at) return;
            Word(attack);
            fired++;
            if (fired % 3 == 0) nextBarAt += barLength;
        }

        protected override void OnHitWindowOpened(BossAttackDefinition attack, int index)
        {
            if (attack.id == BarBreaker) Pulses(attack, Position.x, 0.1f);
        }

        /// <summary>He comes down on whatever Funky stands on, not just on the floor.</summary>
        protected override float LandingHeight() => GroundUnderTarget();

        // ---------------------------------------------------------------- what he throws

        private void Word(BossAttackDefinition attack, float height = 1.05f)
        {
            spoken++;
            Vector2 from = Position + new Vector2(Facing * 1.1f, 1.7f), to = TargetPosition + new Vector2(0f, wordLift);
            // From the floor they fly level, so a jump clears them; from the sign they come down at him.
            Vector2 way = Position.y > FloorY + 1f ? (to - from).normalized : new Vector2(Facing, 0f);
            if (way.y == 0f) from.y = Position.y + height;
            from.x = Mathf.Clamp(from.x, MinX - EdgeReach, MaxX + EdgeReach);
            Hazard(BossHazardKind.Word, attack, wordDamage, from, way * (way.y == 0f ? wordSpeed : wordSpeedAbove), wordSize, 0f, 5f);
        }

        private void Pulses(BossAttackDefinition attack, float x, float warning)
        {
            for (int side = -1; side <= 1; side += 2)
                Hazard(BossHazardKind.WaveLow, attack, pulseDamage, new Vector2(Mathf.Clamp(x + side * 1.4f, MinX - EdgeReach, MaxX + EdgeReach), FloorY + 0.625f),
                    new Vector2(side * pulseSpeed, 0f), pulseSize, warning, 5f, hitOffset: new Vector2(0f, -0.15f));
        }

        private void Record(BossAttackDefinition attack, int side, float warning)
        {
            BossHazard record = Hazard(BossHazardKind.Vinyl, attack, vinylDamage, new Vector2(Mathf.Clamp(Position.x + side * 1.2f, MinX - EdgeReach, MaxX + EdgeReach), FloorY + 0.75f),
                new Vector2(side * vinylSpeed, 0f), vinylSize, warning, vinylOut * 2f + vinylPause + 0.4f);
            if (record == null) return;
            record.TurnBack(vinylOut, vinylPause, vinylBack);
            if (GrowthLevel >= BossGrowth.Twist) rolls.Add(new Roll { disc = record, side = side });
        }

        // ---------------------------------------------------------------- growth

        private struct Roll { public BossHazard disc; public int side; public float back; }
        private readonly List<Roll> rolls = new List<Roll>();

        protected override void OnGrown(int level) => McBambooContent.Learn(definition, level);

        protected override float PassiveStagger => boom;

        /// <summary>A record that came back stops once more, scratches, and rolls out again.</summary>
        private void TickRolls(float dt)
        {
            if (GrowthLevel < BossGrowth.Twist) return;
            if (IsStaggered || !CanAct)
            {
                rolls.Clear();
                if (IsStaggered) DropWaitingRecords();
                return;
            }
            for (int i = rolls.Count - 1; i >= 0; i--)
            {
                Roll roll = rolls[i];
                if (!roll.disc.InUse || roll.disc.Spec.Kind != BossHazardKind.Vinyl) { rolls.RemoveAt(i); continue; }
                if (roll.disc.Spec.Velocity.x * roll.side >= 0f) continue;
                roll.back += dt;
                rolls[i] = roll;
                float x = roll.disc.Position.x;
                if (roll.back < encoreAfter && (roll.side > 0 ? x > MinX : x < MaxX)) continue;
                rolls.RemoveAt(i);
                hazards.Release(roll.disc);
                var at = new Vector2(Mathf.Clamp(x, MinX - EdgeReach, MaxX + EdgeReach), FloorY + 0.75f);
                Hazard(BossHazardKind.Vinyl, definition.FindAttack(Scratch), vinylDamage, at, new Vector2(roll.side * vinylBack, 0f), vinylSize, encorePause, 3f);
                GameEvents.VinylTurned?.Invoke(at);
            }
        }

        private void DropWaitingRecords()
        {
            for (int i = 0; i < hazards.All.Count; i++)
                if (hazards.All[i].InUse && !hazards.All[i].Launched && hazards.All[i].Spec.Kind == BossHazardKind.Vinyl) hazards.Release(hazards.All[i]);
        }

        /// <summary>Until Double Time has pictures of its own he winds up as for the Cypher and speaks as in Spit Bars.</summary>
        protected override void Play(string clip, float duration = 0f)
        {
            bool drawn = animator != null && animator.set != null && animator.set.Find(clip) != null;
            if (!drawn && clip == "telegraph_" + DoubleTime) clip = "telegraph_" + MicDrop;
            else if (!drawn && clip == "attack_" + DoubleTime) clip = "attack_" + SpitBars;
            base.Play(clip, duration);
        }

        // ---------------------------------------------------------------- the train

        private float nextBeatAt;

        private void TickBeat(float dt)
        {
            if (!CanAct || State == BossState.Staggered) return;
            // What already fills the floor needs no help.
            if ((State == BossState.Telegraph || State == BossState.Attacking) && (CurrentAttackId == FinalVerse || CurrentAttackId == DoubleTime || CurrentAttackId == LastTrain || CurrentAttackId == MicDrop || CurrentAttackId == BarBreaker)) return;
            nextBeatAt -= dt;
            BossAttackDefinition source = definition.FindAttack(SpitBars);
            if (nextBeatAt > 0f || source == null) return;
            nextBeatAt = Act == VerseAct ? beatLast : beatEvery;
            float side = TargetPosition.x > (MinX + MaxX) * 0.5f ? 1f : -1f;
            Hazard(BossHazardKind.WaveLow, source, pulseDamage, new Vector2(side > 0f ? MinX - EdgeReach : MaxX + EdgeReach, FloorY + 0.625f), new Vector2(side * pulseSpeed, 0f), pulseSize, beatWarning, 5f, hitOffset: new Vector2(0f, -0.15f));
        }

        protected override void OnTick(float dt)
        {
            TickRolls(dt);
            if (Act >= RingAct) TickBeat(dt);
            if (Act != TrainAct || !CanAct) return;
            nextSignalAt -= dt;
            if (nextSignalAt > 0f) return;
            nextSignalAt = signalEvery;
            bool high = SignalPattern[signals++ % SignalPattern.Length];
            Vector2 size = high ? signalHigh : signalLow;
            var at = new Vector2(MaxX + EdgeReach, FloorY + (high ? signalHeight : size.y * 0.5f));
            BossAttackDefinition source = definition.FindAttack(TagWall) ?? definition.attacks[0];
            BossHazard signal = Hazard(high ? BossHazardKind.SignalHigh : BossHazardKind.SignalLow, source, signalDamage, at, Vector2.left * signalSpeed, size, signalWarning, 4f);
            if (signal != null) GameEvents.SignalWarned?.Invoke(at, high);
        }

        // ---------------------------------------------------------------- acts

        protected override void OnTransitionStarted()
        {
            base.OnTransitionStarted();
            Answers = Act == CypherAct ? 0 : Answers;
            nextSignalAt = 2.4f;
            nextBeatAt = beatEvery;
            signals = 0;
            rolls.Clear();
            if (fell) Play("stagger");
        }

        protected override void OnActStarted()
        {
            if (Act == TrainAct && fell)
            {
                fell = false;
                EnterStagger(fallenSeconds);
                return;
            }
            base.OnActStarted();
        }
    }
}
