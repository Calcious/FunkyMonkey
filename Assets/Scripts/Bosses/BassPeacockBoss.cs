using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>
    /// Bass Peacock, in five acts. Total stillness, then the drop: the floor is a speaker whose equalizer bars shoot up.
    /// Tall bars: leave the spot. Low bars: jump. 1: duel in the pavilion. 2: Wub Display, from the booth in the dark.
    /// 3: the mirror hall, beside his own reflections. 4: the festival. 5: the headliner, with The Drop.
    /// See Docs/Production/10-bass-peacock.md.
    /// </summary>
    public class BassPeacockBoss : StagedBoss
    {
        public const string FanCut = "fan_cut", PlumeVolley = "plume_volley", PeacockDrop = "peacock_drop", BassLine = "bass_line", FreezeFrame = "freeze_frame",
            WubDisplay = "wub_display", MirrorMatch = "mirror_match", GlassRain = "glass_rain", Resonance = "resonance", TheDrop = "the_drop", PlumeHalo = "plume_halo";
        /// <summary>Warning id for the spot where he will come down.</summary>
        public const string DropLanding = "peacock_drop_land";
        public const int DuelAct = 1, DisplayAct = 2, MirrorAct = 3, FestivalAct = 4, HeadlineAct = 5;

        [Header("Equalizer")]
        public float barWidth = 2f, tallHeight = 4f, lowHeight = 1.25f;
        [Tooltip("The danger is a little narrower than the picture.")] public Vector2 tallHit = new Vector2(1.6f, 3.8f), lowHit = new Vector2(1.9f, 0.9f);
        public float barLife = 0.3f, tallDamage = 9f, lowDamage = 7f;
        public float lineWarning = 0.55f, lineStep = 0.12f;

        [Header("Fan Cut")]
        [Range(0f, 1f), Tooltip("Share of the attack in which he glides forward.")] public float fanGlide = 0.75f;

        [Header("Plume Volley")]
        public float volleyAt = 0.28f, secondVolleyAt = 0.62f, featherSpeed = 12f, featherDamage = 7f;
        public float[] featherAngles = { -3f, 7f, 17f, 27f, 37f };

        [Header("Wave")]
        public float waveSpeed = 9f, waveDamage = 9f;
        public Vector2 waveSize = new Vector2(1.1f, 0.9f);

        [Header("Freeze Frame")]
        [Tooltip("Extra stillness, picked anew each time.")] public float holdMax = 0.8f;
        [Tooltip("Shares of the attack: the gleam that gives him away, the dash, its end.")] public float gleamAt = 0.46f, dashFrom = 0.65f, dashTo = 0.8f;
        public float dashReach = 16f;

        [Header("Wub Display")]
        public float displayInterval = 3f, displayTail = 2.6f, displayWarning = 0.85f, displayBeat = 0.8f, displayShort = 4f;

        [Header("Mirror Match")]
        public float mirrorGap = 3f, reflectionDamage = 10f, reflectionLead = 0.12f, reflectionLife = 0.14f, reflectionFade = 0.5f;
        public Vector2 reflectionSize = new Vector2(3.8f, 2f), reflectionOffset = new Vector2(1.7f, -0.9f);

        [Header("Glass Rain")]
        public int panes = 4;
        public float paneInterval = 0.4f, paneWarning = 0.75f, paneSpeed = 16f, paneDamage = 11f, paneHeight = 9.5f;
        public Vector2 paneSize = new Vector2(2.6f, 0.9f);

        [Header("Resonance")]
        public int rings = 3;
        public float ringInterval = 0.5f, ringWarning = 0.95f, ringLife = 0.2f, ringSize = 4.4f, ringDamage = 13f;

        [Header("The Drop")]
        public float[] beats = { 0.9f, 1.68f, 2.46f };
        public float beatWarning = 0.68f, dropHeight = 4.2f, dropDamage = 14f;

        /// <summary>Freeze Frame, once he has practiced: when he poses again after the first dash, and how long the second one takes.</summary>
        public const float BackAt = 1.62f, BackSeconds = 1.25f;
        [Header("Growth")]
        [Tooltip("Seconds from the second pose to the second gleam.")] public float backGleam = 0.25f;
        public int plumes = 7;
        public float haloRadius = 1.8f, haloHeight = 2.2f, haloFirst = 0.35f, haloEvery = 0.3f, haloSpeed = 11f, haloDamage = 7f;
        [Tooltip("A feather turns to Funky this long before it leaves.")] public float haloAim = 0.35f;
        [Tooltip("Damage gained for every second nobody touched him.")] public float showtimeStep = 0.04f;
        public int showtimeSteps = 5;

        public int PatternsFired { get; private set; }
        /// <summary>Seconds in a row without a blow, as steps of his own Showtime.</summary>
        public int Showtime => Mathf.Min(showtimeSteps, Mathf.FloorToInt(untouched));

        protected override int ShowAct => DisplayAct;
        protected override string ShowAttack => WubDisplay;

        private int fired;
        private float nextPatternAt, dashStart, dashEnd;
        private bool gleamed, posedAgain, launchHeard;
        private float untouched, freezeSeconds;
        private AuraFx glow;
        private readonly List<BossHazard> halo = new List<BossHazard>();

        private int Columns => Mathf.Max(1, Mathf.FloorToInt((MaxX - MinX + 2f * EdgeReach) / barWidth));
        private float ColumnX(int index) => (MinX + MaxX) * 0.5f + (index - (Columns - 1) * 0.5f) * barWidth;
        private int ColumnAt(float x) => Mathf.Clamp(Mathf.RoundToInt((x - (MinX + MaxX) * 0.5f) / barWidth + (Columns - 1) * 0.5f), 0, Columns - 1);

        // ---------------------------------------------------------------- telegraphs

        /// <summary>Nobody knows how long he will stand still.</summary>
        protected override float TelegraphSeconds(BossAttackDefinition attack, float usual) =>
            attack.id == FreezeFrame ? usual + (float)Rng.NextDouble() * holdMax : usual;

        protected override void OnTelegraphStarted(BossAttackDefinition attack, float seconds)
        {
            base.OnTelegraphStarted(attack, seconds);
            if (attack.id == PlumeHalo) Halo(attack, seconds);
            if (attack.id != MirrorMatch) return;
            // He steps out of a mirror on one side of Funky, his reflection out of one on the other.
            float mine = Room(CommittedTarget.x, Rng.Next(2) == 0 ? 1 : -1), other = CommittedTarget.x - (mine - CommittedTarget.x);
            GameEvents.BossBlinked?.Invoke(gameObject, Position, Clamped(mine, FloorY));
            Position = moveFrom = Clamped(mine, FloorY);
            FaceTarget();
            Reflect(attack, other, seconds - 0.3f);
        }

        /// <summary>The side of x that has room for him, the wished one if both have.</summary>
        private float Room(float x, int side)
        {
            float at = x + side * mirrorGap;
            return at < MinX || at > MaxX ? x - side * mirrorGap : at;
        }

        private void Reflect(BossAttackDefinition attack, float x, float warning)
        {
            int facing = TargetPosition.x >= x ? 1 : -1;
            Hazard(BossHazardKind.EchoCut, attack, reflectionDamage, Clamped(x, FloorY + 2f), Vector2.zero, reflectionSize, warning, reflectionLife, reflectionFade,
                new Vector2(reflectionOffset.x * facing, reflectionOffset.y), facing < 0, reflectionLead);
        }

        // ---------------------------------------------------------------- attacks

        protected override void OnAttackStarted(BossAttackDefinition attack)
        {
            nextPatternAt = 0f;
            fired = PatternsFired = 0;
            gleamed = posedAgain = false;
            base.OnAttackStarted(attack);
            // The picture keeps the pace of the first dash; the second one has its own.
            if (attack.id == FreezeFrame && GrowthLevel >= BossGrowth.Twist) Play(AttackClip(attack), freezeSeconds);
        }

        protected override bool OnAttackTick(BossAttackDefinition attack, float time, float dt)
        {
            switch (attack.id)
            {
                case FanCut:
                    if (time < attack.active * fanGlide) Advance(attack.moveSpeed * dt);
                    return false;
                case PlumeVolley:
                    if (fired == 0 && time >= volleyAt) Volley(attack, 0f);
                    // On the big stage a second hand follows, half a step higher, so the gaps move.
                    if (fired == 1 && Act >= FestivalAct && time >= secondVolleyAt) Volley(attack, 5f);
                    return false;
                case PeacockDrop:
                    Drop(attack, time, DropLanding);
                    return false;
                case BassLine:
                    if (fired > 0) return false;
                    fired++;
                    Line(attack, Facing);
                    if (Act >= HeadlineAct) Line(attack, -Facing);
                    return false;
                case FreezeFrame:
                    TickFreeze(attack, time);
                    return GrowthLevel >= BossGrowth.Twist && !CrossesBack && time >= freezeSeconds;
                case PlumeHalo:
                    AimHalo();
                    return false;
                case MirrorMatch:
                    if (fired == 0 && time >= 0.05f)
                    {
                        fired++;
                        Reflect(attack, Room(TargetPosition.x, Rng.Next(2) == 0 ? 1 : -1), 0.75f);
                    }
                    return false;
                case GlassRain:
                    if (fired >= panes || time < fired * paneInterval) return false;
                    fired++;
                    Hazard(BossHazardKind.Girder, attack, paneDamage, new Vector2(TargetPosition.x, FloorY + paneHeight), Vector2.down * paneSpeed, paneSize, paneWarning, 3f);
                    return false;
                case Resonance:
                    if (fired >= rings || time < fired * ringInterval) return false;
                    fired++;
                    Hazard(BossHazardKind.Ring, attack, ringDamage, new Vector2(TargetPosition.x, FloorY + 1.3f), Vector2.zero, Vector2.one * ringSize, ringWarning, ringLife);
                    return false;
                case TheDrop:
                    // Up in silence, down on the first beat.
                    Position = time < beats[0] ? Arc(moveFrom, moveFrom, dropHeight, time / beats[0]) : new Vector2(Position.x, FloorY);
                    if (fired >= beats.Length || time < beats[fired] - beatWarning) return false;
                    float wait = beats[fired] - time;
                    fired++;
                    for (int i = 0; i < Columns; i++) Bar(attack, i, true, wait, dropDamage); // low: a jump or a platform is enough
                    return false;
                case WubDisplay:
                    bool show = Act == DisplayAct;
                    if (show) Position = RaisedStage;
                    if (time >= nextPatternAt && time <= (show ? attack.active - displayTail : displayShort - displayTail * 0.5f) && (show || PatternsFired < 1))
                    {
                        nextPatternAt += displayInterval;
                        FirePattern(attack);
                    }
                    return !show && time >= displayShort;
                default: return false;
            }
        }

        private void TickFreeze(BossAttackDefinition attack, float time)
        {
            bool again = CrossesBack && time >= BackAt;
            if (again && !posedAgain)
            {
                posedAgain = true;
                gleamed = false;
                Play(AttackClip(attack), BackSeconds);
            }
            float start = again ? BackAt : 0f, length = again ? BackSeconds : GrowthLevel >= BossGrowth.Twist ? freezeSeconds : attack.active;
            float gleam = start + (again ? backGleam : length * gleamAt), from = start + length * dashFrom, to = start + length * dashTo;
            if (time < gleam) return;
            if (!gleamed)
            {
                gleamed = true;
                FaceTarget();
                dashStart = Position.x;
                dashEnd = Mathf.Clamp(dashStart + Facing * dashReach, MinX, MaxX);
                GameEvents.BossDashMarked?.Invoke(gameObject, Position, new Vector2(dashEnd, FloorY), from - time);
            }
            if (time < from) return;
            float t = Mathf.Clamp01((time - from) / (to - from));
            Position = new Vector2(Mathf.Lerp(dashStart, dashEnd, t), FloorY);
        }

        protected override void OnHitWindowOpened(BossAttackDefinition attack, int index)
        {
            if (attack.id != PeacockDrop) return;
            for (int side = -1; side <= 1; side += 2)
                Hazard(BossHazardKind.WaveLow, attack, waveDamage, new Vector2(Mathf.Clamp(Position.x + side * 1.4f, MinX - EdgeReach, MaxX + EdgeReach), FloorY + 0.625f),
                    new Vector2(side * waveSpeed, 0f), waveSize, 0f, 5f, hitOffset: new Vector2(0f, -0.15f));
        }

        // ---------------------------------------------------------------- what he plays

        private void Volley(BossAttackDefinition attack, float raise)
        {
            fired++;
            foreach (float angle in featherAngles)
            {
                float a = (angle + raise) * Mathf.Deg2Rad;
                Hazard(BossHazardKind.Feather, attack, featherDamage, Position + new Vector2(Facing * 0.9f, 1.4f), new Vector2(Mathf.Cos(a) * Facing, Mathf.Sin(a)) * featherSpeed, new Vector2(0.9f, 0.3f), 0f, 4f);
            }
        }

        private void Line(BossAttackDefinition attack, int side)
        {
            int start = ColumnAt(Position.x);
            for (int n = 1; n <= Columns; n++)
            {
                int column = start + side * n;
                if (column < 0 || column >= Columns) return;
                Bar(attack, column, n % 4 == 3, lineWarning + n * lineStep);
            }
        }

        private void Bar(BossAttackDefinition attack, int column, bool low, float warning, float damage = 0f)
        {
            float height = low ? lowHeight : tallHeight;
            Vector2 hit = low ? lowHit : tallHit;
            Hazard(low ? BossHazardKind.BarLow : BossHazardKind.BarTall, attack, damage > 0f ? damage : low ? lowDamage : tallDamage, new Vector2(ColumnX(column), FloorY + height * 0.5f), Vector2.zero, hit, warning, barLife,
                hitOffset: new Vector2(0f, (hit.y - height) * 0.5f));
        }

        // ---------------------------------------------------------------- growth

        protected override void OnGrown(int level)
        {
            freezeSeconds = definition.FindAttack(FreezeFrame).active;
            BassPeacockContent.Learn(definition, level);
            if (level < BossGrowth.Ability || hazards == null || launchHeard) return;
            hazards.Launched += PointWhereItFlies;
            launchHeard = true;
        }

        private void OnDestroy()
        {
            if (launchHeard && hazards != null) hazards.Launched -= PointWhereItFlies;
        }

        /// <summary>Among his mirrors there is enough to watch already.</summary>
        private bool CrossesBack => GrowthLevel >= BossGrowth.Twist && Act != MirrorAct;

        /// <summary>The feathers open around him with his warning, and wait there. They leave one after another.</summary>
        private void Halo(BossAttackDefinition attack, float seconds)
        {
            halo.Clear();
            float x = Mathf.Clamp(Position.x, MinX + haloRadius - EdgeReach, MaxX - haloRadius + EdgeReach);
            for (int i = 0; i < plumes; i++)
            {
                float a = (90f + i * 360f / plumes) * Mathf.Deg2Rad;
                var way = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                BossHazard plume = Hazard(BossHazardKind.Feather, attack, haloDamage, new Vector2(x, FloorY + haloHeight) + way * haloRadius, way * haloSpeed, new Vector2(0.8f, 0.3f), seconds + haloFirst + i * haloEvery, 4f);
                if (plume == null) continue;
                plume.AimAt(target, new Vector2(0f, 0.8f), haloSpeed);
                halo.Add(plume);
            }
        }

        /// <summary>The next to leave turns its tip to Funky first.</summary>
        private void AimHalo()
        {
            foreach (BossHazard plume in halo)
                if (plume.InUse && !plume.Launched && plume.Spec.Kind == BossHazardKind.Feather && plume.SecondsToLaunch <= haloAim) Point(plume, TargetPosition + new Vector2(0f, 0.8f) - plume.Position);
        }

        private static void PointWhereItFlies(BossHazard hazard)
        {
            if (hazard.Spec.Kind == BossHazardKind.Feather) Point(hazard, hazard.Spec.Velocity);
        }

        private static void Point(BossHazard feather, Vector2 way)
        {
            feather.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(way.y, way.x) * Mathf.Rad2Deg);
            feather.spriteRenderer.flipX = false;
            feather.spriteRenderer.flipY = way.x < 0f;
        }

        protected override float PassiveDamage => 1f + Showtime * showtimeStep;

        /// <summary>Time in which nobody could touch him does not count.</summary>
        protected override void OnTick(float dt)
        {
            if (GrowthLevel >= BossGrowth.Passive && CanAct && !IsInvulnerable && !IsStaggered) untouched += dt;
        }

        protected override void OnStruck(in DamageInfo hit) => untouched = 0f;

        protected override void OnTransitionStarted()
        {
            base.OnTransitionStarted();
            untouched = 0f;
            halo.Clear();
        }

        /// <summary>His Showtime can be seen: the lights go round him, brighter with every step.</summary>
        private void Update()
        {
            if (GrowthLevel < BossGrowth.Passive) return;
            if (glow == null) glow = AuraFx.Create(transform, "Showtime");
            if (IsFighting && Showtime > 0) glow.Show(Vfx.ShowtimeFull, transform, Vector2.zero, FxOrder.UnderFunky, 0.25f + 0.75f * Showtime / Mathf.Max(1, showtimeSteps));
            else glow.Hide();
        }

        /// <summary>Until the halo has pictures of its own it borrows the ring of fans, which looks just like it.</summary>
        protected override void Play(string clip, float duration = 0f)
        {
            bool drawn = animator != null && animator.set != null && animator.set.Find(clip) != null;
            if (!drawn && clip == "telegraph_" + PlumeHalo) clip = "telegraph_" + Resonance;
            else if (!drawn && clip == "attack_" + PlumeHalo) clip = "attack_" + Resonance;
            base.Play(clip, duration);
        }

        // ---------------------------------------------------------------- Wub Display

        private void FirePattern(BossAttackDefinition attack)
        {
            int pattern = Act == DisplayAct ? PatternsFired % 5 : Rng.Next(5), here = ColumnAt(TargetPosition.x), count = Columns;
            PatternsFired++;
            GameEvents.AttackActive?.Invoke(gameObject, attack.id, Position + new Vector2(0f, 1.2f), Facing);
            switch (pattern)
            {
                case 0:   // every other bar, then the others, then the first again
                    for (int beat = 0; beat < 3; beat++)
                        for (int i = (beat + here) % 2; i < count; i += 2) Bar(attack, i, false, displayWarning + beat * displayBeat);
                    break;
                case 1:   // the whole floor hops twice
                    for (int beat = 0; beat < 2; beat++)
                        for (int i = 0; i < count; i++) Bar(attack, i, true, displayWarning + beat * (displayBeat + 0.2f));
                    break;
                case 2:   // a wave runs in from the far side; its crest is tall, with a low gap to jump
                    bool fromRight = here < count / 2;
                    for (int i = 0; i < count; i++) Bar(attack, fromRight ? count - 1 - i : i, i % 4 == 2, displayWarning + i * 0.14f);
                    break;
                case 3:   // both sides close in on him; the middle stays free and then hops
                    int safe = Mathf.Clamp(here, 1, count - 2), far = Mathf.Max(safe, count - 1 - safe);
                    for (int i = 0; i < count; i++)
                        if (Mathf.Abs(i - safe) > 1) Bar(attack, i, false, displayWarning + (far - Mathf.Abs(i - safe)) * 0.11f);
                    for (int i = safe - 1; i <= safe + 1; i++) Bar(attack, i, true, displayWarning + far * 0.11f + 0.35f);
                    break;
                default:  // blocks of three; the free ones trade places
                    for (int beat = 0; beat < 2; beat++)
                        for (int i = 0; i < count; i++)
                            if ((i / 3 + beat) % 2 == 0) Bar(attack, i, false, displayWarning + beat * (displayBeat + 0.25f));
                    break;
            }
        }
    }
}
