using System;
using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>
    /// Mainstream Mantis, in seven acts. His own blows begin with complete stillness and one glint on the glasses, always equally long
    /// before the blow. Everything else he plays is somebody else's: the covers (.Covers.cs), Funky's five moves (.Stolen.cs), the
    /// true form (.Finale.cs) and what he takes from every rival who falls (.Growth.cs). See Docs/Production/22-mainstream-mantis.md.
    /// </summary>
    public partial class MainstreamMantisBoss : StagedBoss
    {
        public const string SignHere = "sign_here", FinePrint = "fine_print", LeafSway = "leaf_sway", LeafStrike = "leaf_strike", Pounce = "pounce", ExclusiveDeal = "exclusive_deal",
            Swarm = "swarm", FinalCut = "final_cut", Hook = "hook", Medley = "medley", NumberOne = "number_one";
        /// <summary>Warning ids for the spots where he comes down.</summary>
        public const string PounceLanding = "pounce_land", FinalLanding = "final_cut_land";
        public const int MeetingAct = 1, SideAAct = 2, PlantAct = 3, SideBAct = 4, CoverAct = 5, ChartAct = 6, FinaleAct = 7;
        /// <summary>From the glint to the blow. Never anything else.</summary>
        public const float Glint = 0.33f;

        [Header("Own attacks")]
        [Tooltip("Seconds of the three flicks, and how far apart the lines hang.")] public float[] printFlicks = { 0.07f, 0.29f, 0.5f };
        public float printSpacing = 3.4f, printLife = 0.12f;
        [Tooltip("The pulse of the panda. The crow's wave is of the same kind.")] public HazardArt pulseArt;
        [Tooltip("A Move Tech pressed before the lines close still counts for so long afterwards.")] public float printGrace = 0.08f;
        [Tooltip("The angle, length and middle of the drawn line; its lower end is on the floor.")] public float printAngle = 49.8f, printMiddle = 3.25f;
        public Vector2 printSize = new Vector2(8f, 0.35f);
        [Tooltip("Share of the sway in which touching him is a mistake.")] public float swayShare = 0.75f;
        public float behind = 1.9f;
        public int contractCount = 5;
        [Tooltip("How far beside Funky he stands when he strikes at him from a contract.")] public float dealReach = 2.2f;
        public float contractSpacing = 2.6f, contractWidth = 1.5f, contractLife = 8f, contractSlow = 0.5f;
        [Tooltip("How fast he closes in before the hook and before Funky's moves.")] public float closeIn = 26f, closeInStolen = 13f;

        [Header("Act 6")]
        [Tooltip("The chart. Without one the act is skipped.")] public MantisGimmick chart;

        public MainstreamMantisBoss()
        {
            // The pounce goes right out of the picture and locks its spot late.
            riseSeconds = 0.25f; hangHeight = 11f; aimAt = 0.25f; fallSeconds = 0.13f;
        }

        private int nextGlint, fired;
        private float clock, swayAgainAt;
        private bool listening;
        private ISlowable slowed;
        private readonly List<BossHazard> contracts = new List<BossHazard>();

        protected override int ShowAct => 0;
        protected override string ShowAttack => "";
        protected override float LandingHeight() => CurrentAttackId == Pounce ? GroundUnderTarget() : FloorY;
        protected override float Overreach => State == BossState.Attacking && CurrentAttackId == Swarm ? 3.5f : 0f;
        protected override bool CanStagger => Act != ChartAct;
        public override bool ShowsBarrier => Act != ChartAct && State != BossState.PhaseTransition;
        /// <summary>Touching him now is what he waits for.</summary>
        public bool IsSwaying => State == BossState.Attacking && CurrentAttackId == LeafSway && StateTime < StateDuration * swayShare;

        // ---------------------------------------------------------------- the stillness

        /// <summary>Seconds after the attack begins at which something of his own strikes. Each of them has its glint.</summary>
        public static float[] Strikes(BossAttackDefinition attack)
        {
            if (attack.id == FinePrint) return new[] { 0.79f };
            if (attack.windows.Count == 0) return Array.Empty<float>();
            // Two claws after one leap, or the second cut of a combo, are one blow with one warning.
            if (attack.id != Swarm && attack.id != ExclusiveDeal && attack.id != FinalCut) return new[] { attack.windows[0].start };
            var all = new float[attack.windows.Count];
            for (int i = 0; i < all.Length; i++) all[i] = attack.windows[i].start;
            return all;
        }

        /// <param name="time">Seconds since the attack began; negative while it is only announced.</param>
        private void Watch(BossAttackDefinition attack, float time)
        {
            float[] strikes = Strikes(attack);
            while (nextGlint < strikes.Length && time >= strikes[nextGlint] - Glint)
            {
                float left = strikes[nextGlint] - time;
                OnGlint(attack, nextGlint++, left);
                GameEvents.BossGlint?.Invoke(gameObject, GlintSpot, left);
            }
        }

        private Vector2 GlintSpot => new Vector2(Mathf.Clamp(Position.x + Facing * 0.3f, MinX, MaxX), Position.y + 2.6f);

        /// <summary>From here on nothing about the blow changes any more.</summary>
        private void OnGlint(BossAttackDefinition attack, int index, float left)
        {
            switch (attack.id)
            {
                case SignHere:
                case Hook: FaceTarget(); break;
                case ExclusiveDeal:
                    Appear(TargetPosition.x, dealReach);
                    break;
                case FinalCut: FinalGlint(index, left); break;
                default: if (IsStolen(attack.id)) FaceTarget(); break;
            }
        }

        /// <summary>Suddenly he stands beside the place he is going to strike, on the side he comes from.</summary>
        private void Appear(float place, float reach)
        {
            Vector2 before = Position;
            float x = place + (Position.x <= place ? -reach : reach);
            if (x < MinX || x > MaxX) x = 2f * place - x;
            Position = Clamped(x, FloorY);
            Face(place >= Position.x ? 1 : -1);
            GameEvents.BossBlinked?.Invoke(gameObject, before, Position);
        }

        // ---------------------------------------------------------------- attacks

        protected override void OnTick(float dt)
        {
            clock += dt;
            if (!listening && hazards != null) { hazards.Answered += OnAnswered; listening = true; }
            TickContracts();
            // The base class only knows "turn", not the turns of his other forms.
            if (State == BossState.Idle && animator != null && animator.Current.EndsWith("_turn", StringComparison.Ordinal) && animator.Finished) Play("idle");
        }

        private void OnDestroy()
        {
            if (listening && hazards != null) hazards.Answered -= OnAnswered;
        }

        protected override bool MayUse(string attackId) =>
            attackId == LeafSway ? clock >= swayAgainAt : !IsCover(attackId) && attackId != Medley || MayCover(attackId);

        protected override float TelegraphSeconds(BossAttackDefinition attack, float usual) =>
            attack.id == Hook ? HookAfter - attack.windows[0].start : attack.id == LeafStrike ? attack.telegraph : usual;

        protected override void OnTelegraphStarted(BossAttackDefinition attack, float seconds)
        {
            base.OnTelegraphStarted(attack, seconds);
            nextGlint = fired = 0;
            encoreId = null;
            if (IsCover(attack.id) || attack.id == Medley) Announce(attack, seconds);
            if (attack.id == StolenOrder[0]) stolenLanded = false;
        }

        protected override void OnTelegraphTick(BossAttackDefinition attack, float time, float seconds, float dt)
        {
            if (Act != ChartAct) base.OnTelegraphTick(attack, time, seconds, dt);
            if (nextGlint == 0 && (attack.id == Hook || IsStolen(attack.id))) CloseIn(attack.id == Hook ? closeIn : closeInStolen, attack.id == Hook ? 2.3f : 1.5f, dt);
            Watch(attack, time - seconds);
            if (attack.id == FinalCut) ShowPlaces(time, seconds);
        }

        /// <summary>He is there, without a step anybody could see.</summary>
        private void CloseIn(float speed, float distance, float dt)
        {
            FaceTarget();
            float left = DistanceToTarget - distance;
            if (left > 0f) Advance(Mathf.Min(left, speed * dt));
        }

        protected override void OnAttackStarted(BossAttackDefinition attack)
        {
            base.OnAttackStarted(attack);
            fired = 0;
            if (attack.id == LeafSway) swayAgainAt = clock + attack.cooldown;
            if (IsCover(attack.id) || attack.id == Medley) BeginScores(attack);
            if (attack.id == Swarm) BeginSwarm();
            if (attack.id == NumberOne && chart != null) chart.Begin(this);
        }

        protected override bool OnAttackTick(BossAttackDefinition attack, float time, float dt)
        {
            Watch(attack, time);
            if (IsStolen(attack.id)) { TickStolen(attack, time, dt); return false; }
            if (scores.Count > 0) return TickScores(time);
            switch (attack.id)
            {
                case FinePrint:
                    while (fired < printFlicks.Length && time >= printFlicks[fired]) Print(attack, fired++, time);
                    break;
                case Pounce: Drop(attack, time, PounceLanding); break;
                case ExclusiveDeal:
                    if (fired == 0 && time >= 0.22f) { fired++; Deal(attack); }
                    break;
                case Swarm: TickSwarm(attack, time); break;
                case FinalCut: TickFinalCut(attack, time); break;
                case NumberOne:
                    if (chart == null) return true;
                    chart.Tick(dt);
                    return chart.Finished;
            }
            return false;
        }

        protected override bool OnAttackEnded(BossAttackDefinition attack)
        {
            if (attack.id == NumberOne) { BeginNextAct(); return true; }
            if (scores.Count > 0)
            {
                scores.Clear();
                lastWasCover = true;
                BeginTelegraph(definition.FindAttack(Hook));
                return true;
            }
            if (attack.id != Hook) lastWasCover = false;
            else if (PlaysEncore) { BeginEncore(); return true; }
            int step = Array.IndexOf(StolenOrder, attack.id);
            if (step < 0 || step == StolenOrder.Length - 1 || !CanAct) return false;
            BeginTelegraph(definition.FindAttack(StolenOrder[step + 1]));
            return true;
        }

        /// <summary>One line runs through Funky, the others beside him. They all close at the same moment, so the gap stays the gap.</summary>
        private void Print(BossAttackDefinition attack, int index, float time)
        {
            if (index == 0)
            {
                printAt = Clamped(TargetPosition.x, FloorY).x;
                printSide = Rng.Next(2) == 0 ? -1 : 1;
            }
            float x = printAt + (index == 0 ? 0f : index == 1 ? printSpacing : -printSpacing) * printSide;
            // It crosses that x at the height of his chest.
            float lean = (printMiddle - 0.75f) / Mathf.Tan(printAngle * Mathf.Deg2Rad);
            BossHazard line = Hazard(BossHazardKind.Print, attack, attack.damage, new Vector2(x + printSide * lean, FloorY + printMiddle), Vector2.zero, printSize, Mathf.Max(0f, Strikes(attack)[0] - time), printLife, 0.18f,
                flip: printSide < 0, angle: printSide > 0 ? printAngle : 180f - printAngle);
            if (line != null) line.Forgive(printGrace);
        }
        private float printAt;
        private int printSide = 1;

        // ---------------------------------------------------------------- contracts

        private void Deal(BossAttackDefinition attack)
        {
            float first = Mathf.Clamp(TargetPosition.x - contractSpacing * (contractCount - 1) * 0.5f, MinX + 1f, Mathf.Max(MinX + 1f, MaxX - 1f - contractSpacing * (contractCount - 1)));
            for (int i = 0; i < contractCount; i++)
            {
                BossHazard sheet = Hazard(BossHazardKind.Contract, attack, 0f, new Vector2(first + i * contractSpacing, FloorY), Vector2.zero, new Vector2(contractWidth, 0.3f), 0.5f, contractLife, harmless: true);
                if (sheet == null) continue;
                sheet.Lob(sheet.Position + new Vector2(0f, 6f), 0.5f, 0f);
                contracts.Add(sheet);
            }
        }

        private void TickContracts()
        {
            for (int i = contracts.Count - 1; i >= 0; i--)
            {
                BossHazard sheet = contracts[i];
                if (sheet == null || !sheet.InUse || sheet.Spec.Kind != BossHazardKind.Contract) { contracts.RemoveAt(i); continue; }
                if (!sheet.Launched || target == null || Mathf.Abs(TargetPosition.x - sheet.Position.x) > contractWidth * 0.5f || TargetPosition.y > FloorY + 0.25f) continue;
                if (slowed == null) slowed = target.GetComponent<ISlowable>();
                slowed?.Slow(contractSlow, 0.1f);
            }
        }

        // ---------------------------------------------------------------- the leaf

        /// <summary>A cut at the swaying leaf meets nobody. Late echoes and poison are no mistake of the player and count as usual.</summary>
        protected override float DamageShare(in DamageInfo hit) =>
            IsSwaying && !hit.Echo ? 0f : Act == CoverAct && IsFunkysOwn(hit.AttackId) ? originalBonus : 1f;

        protected override void OnAbsorbed(in DamageInfo hit)
        {
            if (!IsSwaying || target == null) return;
            Vector2 from = Position;
            int side = TargetPosition.x >= Position.x ? 1 : -1;
            // Behind Funky, unless the wall is there.
            float x = TargetPosition.x + side * behind;
            if (x < MinX || x > MaxX) x = TargetPosition.x - side * behind;
            Position = Clamped(x, FloorY);
            GameEvents.BossBlinked?.Invoke(gameObject, from, Position);
            BeginTelegraph(definition.FindAttack(LeafStrike));
        }

        // ---------------------------------------------------------------- acts

        /// <summary>The course of act 3 is a stage like any other (its passage); the chart of act 6 is a component. Until somebody builds them the act is skipped.</summary>
        private bool IsBridged => Act == PlantAct && (stages == null || !stages.Has(Act)) || Act == ChartAct && chart == null;

        protected override void OnTransitionStarted()
        {
            base.OnTransitionStarted();
            scores.Clear();
            contracts.Clear();
            lastWasCover = false;
            Hang(0f);
        }

        protected override bool TickTransition(float dt) => IsBridged || base.TickTransition(dt);

        protected override void OnActStarted()
        {
            if (Act == PlantAct || IsBridged) BeginNextAct();
            else if (Act == ChartAct) BeginTelegraph(definition.FindAttack(NumberOne));
            else base.OnActStarted();
        }

        /// <summary>On the chart he loses a little, never more than this.</summary>
        protected override float HealthFloor => Act == ChartAct ? definition.ActEndHealth(CoverAct) * 0.88f : 0f;

        protected override void OnStruck(in DamageInfo hit)
        {
            if (Act == ChartAct && chart != null && State == BossState.Attacking) chart.Struck(hit);
        }

        // ---------------------------------------------------------------- pictures

        /// <summary>In act 5 the jacket is off, in act 7 there is nothing left of the suit. Clips that exist once have no prefix.</summary>
        private string Dressed(string clip)
        {
            string form = Act == CoverAct ? "vest_" : Act >= FinaleAct ? "true_" : "";
            return form != "" && animator != null && animator.set != null && animator.set.Find(form + clip) != null ? form + clip : clip;
        }

        protected override string AttackClip(BossAttackDefinition attack) => IsCover(attack.id) || attack.id == Medley ? "attack_cover" : "attack_" + attack.id;
        protected override bool LoopsWhileActive(BossAttackDefinition attack) => IsCover(attack.id) || attack.id == Medley;

        protected override void Play(string clip, float duration = 0f)
        {
            // These two are one clip from the warning to the end, drawn so that the blow falls on its frame.
            if (clip == "attack_" + Hook || clip == "attack_" + LeafStrike) return;
            if (clip == "telegraph_" + Hook) { clip = Hook; duration = HookAfter / 0.667f; }
            else if (clip == "telegraph_" + LeafStrike) { clip = LeafStrike; duration = (duration + definition.FindAttack(LeafStrike).windows[0].start) / 0.4f; }
            else if (clip.StartsWith("telegraph_cover_", StringComparison.Ordinal) || clip == "telegraph_" + Medley) clip = "telegraph_cover";
            if (clip == "attack_" + FinalCut) return;   // one swing at each place, see .Finale.cs
            if (clip == FinalCut + "_strike") clip = "attack_" + FinalCut;
            base.Play(Dressed(clip), duration);
        }
    }

    /// <summary>A part of the fight that is built by itself, like the chart of act 6. The boss calls it; it moves him with MoveTo.</summary>
    public abstract class MantisGimmick : MonoBehaviour
    {
        public abstract void Begin(MainstreamMantisBoss boss);
        public abstract void Tick(float dt);
        public abstract bool Finished { get; }
        public abstract void Struck(in DamageInfo hit);
    }
}
