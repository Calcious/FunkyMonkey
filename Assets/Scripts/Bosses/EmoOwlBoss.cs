using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>
    /// Emo Owl, in five acts. He makes you wait: many blows stop in the middle for a time nobody can know, and only a glint on
    /// his blade, always equally long before the blow, tells when it comes. Hurting him in that pause throws him off balance.
    /// 1: duel on the roof. 2: he glides unseen through the belfry; three bells bring him down. 3: the nave and its candles.
    /// 4: the spire. 5: eclipse. See Docs/Production/18-emo-owl.md.
    /// </summary>
    public class EmoOwlBoss : StagedBoss
    {
        public const string SilentWing = "silent_wing", FallingFeather = "falling_feather", MoonlitLament = "moonlit_lament", MidnightWaltz = "midnight_waltz", QuillRain = "quill_rain",
            Moths = "moths", SilentHunt = "silent_hunt", CandlesOut = "candles_out", FinalGoodbye = "final_goodbye", BleedingMoon = "bleeding_moon", LastSong = "last_song", NightTerror = "night_terror";
        /// <summary>Warning ids for the spots where he comes down.</summary>
        public const string FeatherLanding = "falling_feather_land", SongLanding = "last_song_land";
        public const int RoofAct = 1, BelfryAct = 2, NaveAct = 3, SpireAct = 4, EclipseAct = 5;
        /// <summary>From the glint to the blow. Never anything else.</summary>
        public const float Glint = 0.3f;

        [Header("The Pause")]
        [Tooltip("How long he may freeze. Never the same twice in a row.")] public float[] pauses = { 0f, 0.3f, 0.65f, 1.05f };
        [Tooltip("How much more a blow in the pause shakes him.")] public float brokenSilence = 3f;
        [Tooltip("Longest chain, by act.")] public int[] chain = { 2, 1, 3, 3, 4 };
        public float chainTelegraph = 0.8f, shortestTelegraph = 0.38f;

        [Header("Feathers")]
        public float featherRise = 4.6f, featherSide = 3.2f, quillDamage = 8f, quillSpeed = 13f, quillFall = 15f;
        public Vector2 quillSize = new Vector2(0.7f, 0.45f);
        public int rainQuills = 9;
        public float rainFirst = 0.85f, rainEvery = 0.14f, rainSpread = 1.5f;

        [Header("Moths")]
        public int mothCount = 4;
        public float mothSpeed = 2.9f, mothTurn = 9f, mothLife = 7f, mothDamage = 7f;

        [Header("The belfry")]
        public int ringsNeeded = 3;
        [Tooltip("Seconds his eyes are seen before he comes, and seconds he flies, by rings so far.")] public float[] eyes = { 1.05f, 0.9f, 0.78f };
        public float[] flight = { 1.35f, 1.2f, 1.08f };
        public float darkSeconds = 0.55f, fallSecondsFromBell = 0.7f, downSeconds = 2.5f, felledSeconds = 3.4f, huntDamage = 14f, eyesHeight = 4.4f, eyesFar = 8f;
        public BelfryBell[] bells = new BelfryBell[0];

        [Header("Candles")]
        public float candleWarning = 1.3f, candleDamage = 18f, partWidth = 6f;

        [Header("Goodbye and the moon")]
        public Vector2 ghostSize = new Vector2(4.2f, 3f);
        public float ghostDamage = 16f, arcWarning = 0.8f, arcDamage = 20f, arcThick = 0.8f;

        [Header("Growth")]
        public float returnAfter = 0.35f, returnPause = 0.75f;
        [Tooltip("Damage of the first blow after a pause once he has his passive.")] public float longPauseBonus = 0.25f;

        private const float LongEnough = 0.25f;

        /// <summary>He has frozen in the middle of his swing.</summary>
        public bool IsHolding => State == BossState.Telegraph && holdFrom >= 0f && StateTime >= holdFrom;
        public int Rings { get; private set; }
        /// <summary>The belfry act is running.</summary>
        public bool IsHunting => Act == BelfryAct && State == BossState.Attacking;
        /// <summary>He is in the air: now a bell would bring him down.</summary>
        public bool CanBeRungDown => IsHunting && hunt == Hunt.Fly;
        public bool IsHidden { get; private set; }

        private enum Hunt { None, Dark, Eyes, Fly, Deaf, Down }
        private struct Hanging { public BossHazard first; public Vector2 at; public float left; }

        private Hunt hunt;
        private float huntLeft, huntTime, holdFrom = -1f, drawnFor, strikesAfter, songTop;
        private int fired, lastPause = -1, swoops, litBefore = -1;
        private bool held, glinted, broken, felled, afterPause, twice;
        private Vector2 from, to, through;
        private readonly HashSet<IDamageable> met = new HashSet<IDamageable>();
        private readonly List<Hanging> hanging = new List<Hanging>();
        private Collider2D body;

        private float Middle => (MinX + MaxX) * 0.5f;

        protected override int ShowAct => BelfryAct;
        protected override string ShowAttack => SilentHunt;
        protected override bool ClimbsToShow => false;
        protected override bool IsExposed => hunt == Hunt.Down || hunt == Hunt.Deaf;
        protected override bool CanStagger => Act != BelfryAct;
        public override bool ShowsBarrier => !IsHidden && Act != BelfryAct && State != BossState.PhaseTransition;
        public override bool CanBeReached => base.CanBeReached && !IsHidden;
        public override bool CanBeRemixed => base.CanBeRemixed && Act != BelfryAct && !IsHidden;
        public override float StaggerShare => Act == BelfryAct && ringsNeeded > 0 ? Mathf.Clamp01(Rings / (float)ringsNeeded) : base.StaggerShare;
        public override bool ShowsStagger => Act == BelfryAct && IsFighting && State != BossState.PhaseTransition || base.ShowsStagger;
        /// <summary>What he loses in the belfry comes off the next act, but never more than half of it.</summary>
        protected override float HealthFloor => Act == BelfryAct && definition != null ? definition.ActEndHealth(NaveAct) + 0.5f * (definition.ActEndHealth(RoofAct) - definition.ActEndHealth(NaveAct)) : 0f;
        protected override float Overreach => State == BossState.Attacking && (CurrentAttackId == SilentHunt || CurrentAttackId == NightTerror) ? 3f : 0f;

        protected override float LandingHeight() => GroundUnderTarget();

        protected override void Play(string clip, float duration = 0f)
        {
            // The last picture of the warning stays while he waits: its length is no clue.
            if (State == BossState.Telegraph && holdFrom >= 0f && clip.StartsWith("telegraph_", System.StringComparison.Ordinal)) duration = drawnFor;
            IsHidden = clip == "hidden" || clip == "eyes" || clip == "attack_" + SilentHunt;
            if (body == null) body = GetComponent<Collider2D>();
            if (body != null) body.enabled = !IsHidden;
            base.Play(clip, duration);
        }

        // ---------------------------------------------------------------- the Pause

        private static bool Pauses(string id) => id == SilentWing || id == MoonlitLament || id == FinalGoodbye;

        protected override int MaxChain => chain.Length > 0 ? chain[Mathf.Clamp(Act - 1, 0, chain.Length - 1)] : 1;

        protected override float TelegraphSeconds(BossAttackDefinition attack, float usual)
        {
            if (ChainLength > 1) usual = Mathf.Max(shortestTelegraph, usual * chainTelegraph);
            drawnFor = usual;
            holdFrom = -1f;
            held = glinted = broken = afterPause = false;
            if (!Pauses(attack.id) || pauses.Length == 0) return usual;
            int pick = Rng.Next(lastPause < 0 || pauses.Length == 1 ? pauses.Length : pauses.Length - 1);
            if (lastPause >= 0 && pauses.Length > 1 && pick >= lastPause) pick++;
            lastPause = pick;
            holdFrom = usual;
            afterPause = pauses[pick] >= LongEnough;
            strikesAfter = attack.windows[0].start;
            return usual + pauses[pick] + Glint - strikesAfter;
        }

        protected override void OnTelegraphTick(BossAttackDefinition attack, float time, float seconds, float dt)
        {
            base.OnTelegraphTick(attack, time, seconds, dt);
            if (holdFrom < 0f) return;
            if (!held && time >= holdFrom)
            {
                held = true;
                GameEvents.BossHeld?.Invoke(gameObject, attack.id);
            }
            if (glinted || time < seconds + strikesAfter - Glint) return;
            glinted = true;
            FaceTarget();   // no hiding behind him during a long one
            Shine(seconds + strikesAfter - time);
        }

        private void Shine(float seconds) => GameEvents.BossGlint?.Invoke(gameObject, Position + new Vector2(Facing * 0.9f, 1.5f), seconds);

        protected override float PassiveDamage => 1f + (afterPause ? longPauseBonus : 0f);

        protected override void OnStruck(in DamageInfo hit)
        {
            if (!IsHolding || hit.Echo) return;
            if (!broken)
            {
                broken = true;
                GameEvents.SilenceBroken?.Invoke(gameObject, Position + new Vector2(0f, 1.3f));
            }
            Unbalance(hit.Stagger * (brokenSilence - 1f));
            if (StaggerBuildup >= definition.staggerMax) EnterStagger(definition.staggerSeconds);   // nothing holds him up here
        }

        // ---------------------------------------------------------------- attacks

        protected override void OnTick(float dt)
        {
            if (IsStaggered || !CanAct) { hanging.Clear(); return; }
            for (int i = hanging.Count - 1; i >= 0; i--)
            {
                Hanging h = hanging[i];
                h.left -= dt;
                hanging[i] = h;
                if (h.left > 0f) continue;
                hanging.RemoveAt(i);
                if (h.first == null || !h.first.InUse) continue;   // it has hit something
                hazards.Release(h.first);
                Quill(definition.FindAttack(FallingFeather), h.at, returnPause);
            }
        }

        protected override void OnAttackStarted(BossAttackDefinition attack)
        {
            fired = 0;
            twice = false;
            base.OnAttackStarted(attack);
            from = to = Position;
            if (attack.id == SilentHunt) { Rings = 0; swoops = 0; foreach (BelfryBell b in bells) b.Restore(); Into(Hunt.Dark, darkSeconds); }
            if (attack.id == NightTerror) Play("hidden");
        }

        protected override bool OnAttackTick(BossAttackDefinition attack, float time, float dt)
        {
            if (attack.windows.Count > 0 && time > attack.windows[0].end) afterPause = false;   // only the first blow
            switch (attack.id)
            {
                case SilentWing:
                    if (time < attack.windows[0].end) Advance(attack.moveSpeed * dt);
                    break;
                case FallingFeather: Feather(attack, time); break;
                case MidnightWaltz: Waltz(attack, time, 4); break;
                case QuillRain:
                    if (fired == 0 && time >= 0.24f) { fired++; Rain(attack); }
                    break;
                case Moths:
                    if (fired == 0 && time >= 0.15f) { fired++; Release(attack); }
                    break;
                case SilentHunt: TickHunt(attack, dt); break;
                case CandlesOut:
                    if (fired < 2 && time >= 0.2f + fired * (candleWarning + 0.5f)) { Snuff(attack); fired++; }
                    break;
                case FinalGoodbye: Goodbye(attack, time); break;
                case BleedingMoon:
                {
                    int crosses = Act >= EclipseAct ? 3 : 2;
                    if (fired < crosses && time >= 0.35f + fired * 0.72f) { fired++; Cross(attack, arcWarning); }
                    break;
                }
                case LastSong: Song(attack, time); break;
                case NightTerror: Terror(attack, time); break;
            }
            return false;
        }

        protected override bool LoopsWhileActive(BossAttackDefinition attack) => base.LoopsWhileActive(attack);

        /// <summary>Up beside Funky, a wait in the air, and down across him.</summary>
        private void Feather(BossAttackDefinition attack, float time)
        {
            const float rise = 0.24f, fall = 0.18f;
            float slam = attack.windows[0].start, aim = slam - Glint;
            if (time >= slam) { Position = landing; return; }
            if (fired == 0)
            {
                fired++;
                float side = Position.x <= TargetPosition.x ? -1f : 1f;
                if (TargetPosition.x + side * featherSide < MinX || TargetPosition.x + side * featherSide > MaxX) side = -side;
                to = new Vector2(side * featherSide, featherRise);
            }
            if (time < aim)
            {
                Vector2 over = Clamped(TargetPosition.x + to.x, LandingHeight() + to.y);
                Position = Vector2.Lerp(moveFrom, over, Mathf.SmoothStep(0f, 1f, time / rise));
                FaceTarget();
                return;
            }
            if (fired == 1)
            {
                fired++;
                through = Position;
                landing = Clamped(TargetPosition.x, LandingHeight());
                GameEvents.BossTelegraph?.Invoke(gameObject, FeatherLanding, slam - time);
                Shine(slam - time);
            }
            float t = Mathf.Clamp01((time - (slam - fall)) / fall);
            Position = Vector2.Lerp(through, landing, t * t);
        }

        protected override void OnHitWindowOpened(BossAttackDefinition attack, int index)
        {
            if (attack.id == FallingFeather) Burst(attack, 2);
            if (attack.id == LastSong && index == 3) Burst(attack, 3);
        }

        /// <summary>Quills fly out to both sides, low and high. Grown, they stop, turn and come back.</summary>
        private void Burst(BossAttackDefinition attack, int each)
        {
            bool back = GrowthLevel >= BossGrowth.Twist && attack.id == FallingFeather;
            for (int side = -1; side <= 1; side += 2)
                for (int i = 0; i < each; i++)
                {
                    Vector2 at = Clamped(Position.x + side * 0.8f, Position.y + 0.6f + i * 1.7f);
                    BossHazard first = Hazard(BossHazardKind.Quill, attack, quillDamage, at, new Vector2(side * quillSpeed, 0f), quillSize, 0f, back ? returnAfter + 0.2f : 3f);
                    if (back) hanging.Add(new Hanging { first = first, at = new Vector2(Mathf.Clamp(at.x + side * quillSpeed * returnAfter, MinX, MaxX), at.y), left = returnAfter });
                }
        }

        private void Quill(BossAttackDefinition attack, Vector2 at, float wait)
        {
            BossHazard quill = Hazard(BossHazardKind.Quill, attack, quillDamage, at, Vector2.zero, quillSize, wait, 3f);
            if (quill != null && target != null) quill.AimAt(target, new Vector2(0f, 0.9f), quillFall);
        }

        private void Rain(BossAttackDefinition attack)
        {
            float first = Mathf.Clamp(TargetPosition.x - (rainQuills - 1) * 0.5f * rainSpread, MinX, Mathf.Max(MinX, MaxX - (rainQuills - 1) * rainSpread));
            // From the outside in, one side after the other.
            for (int i = 0; i < rainQuills; i++)
            {
                int spot = i % 2 == 0 ? i / 2 : rainQuills - 1 - i / 2;
                Quill(attack, new Vector2(first + spot * rainSpread, FloorY + 6f + 0.7f * (spot % 2)), rainFirst + i * rainEvery);
            }
        }

        private void Release(BossAttackDefinition attack)
        {
            for (int i = 0; i < mothCount; i++)
            {
                float way = i - (mothCount - 1) * 0.5f;
                BossHazard moth = Hazard(BossHazardKind.Moth, attack, mothDamage, Clamped(Position.x + way * 0.7f, Position.y + 1.8f), new Vector2(way * 2.4f, 3.4f), new Vector2(0.6f, 0.6f), 0f, mothLife);
                if (moth == null || target == null) continue;
                moth.Follow(target, new Vector2(way * 0.25f, 0.9f), mothSpeed, mothTurn);
            }
        }

        /// <summary>Swoops through Funky from the air, one after another. Each is aimed again and announced by the glint.</summary>
        private void Waltz(BossAttackDefinition attack, float time, int count)
        {
            const float length = 0.24f, high = 2f;
            if (fired >= count * 2) { Position = Vector2.Lerp(to, new Vector2(to.x, FloorY), (time - attack.windows[count - 1].end - 0.05f) / 0.3f); return; }
            int turn = fired / 2;
            float at = attack.windows[turn].start;
            if (time < at)
            {
                if (fired % 2 == 0 && time >= at - Glint)
                {
                    fired++;
                    FaceTarget();
                    float reach = Mathf.Clamp(Mathf.Abs(TargetPosition.x - Position.x) + 3f, 5f, 12f);
                    from = Position;
                    through = new Vector2(TargetPosition.x, Mathf.Max(FloorY, TargetPosition.y));
                    to = Clamped(Position.x + Facing * reach, FloorY + high);
                    Shine(at - time);
                }
                if (fired % 2 == 0)
                {
                    // Drifting like a feather until the next one.
                    Vector2 rest = turn == 0 ? moveFrom : to;
                    Position = Vector2.MoveTowards(Position, new Vector2(rest.x + Mathf.Sin(time * 3f) * 0.3f, FloorY + high + Mathf.Sin(time * 4f) * 0.25f), 9f * Time.fixedDeltaTime);
                    from = Position;
                }
                return;
            }
            float t = Mathf.Clamp01((time - at) / length);
            Position = Through(from, through, to, t);
            if (t >= 1f) fired = (turn + 1) * 2;
        }

        /// <summary>A curve that passes the middle point half way.</summary>
        private static Vector2 Through(Vector2 a, Vector2 middle, Vector2 b, float t)
        {
            Vector2 pull = middle * 2f - (a + b) * 0.5f;
            return (1f - t) * (1f - t) * a + 2f * t * (1f - t) * pull + t * t * b;
        }

        /// <summary>Five parts of the nave. One keeps its light: never where Funky is, always next to it.</summary>
        private void Snuff(BossAttackDefinition attack)
        {
            int here = Mathf.Clamp(Mathf.RoundToInt((TargetPosition.x - Middle) / partWidth) + 2, 0, 4);
            int lit = here == 0 ? 1 : here == 4 ? 3 : Rng.Next(2) == 0 ? here - 1 : here + 1;
            litBefore = lit;
            for (int i = 0, order = 0; i < 5; i++)
            {
                if (i == lit) continue;
                float x = Mathf.Clamp(Middle + (i - 2) * partWidth, MinX - EdgeReach, MaxX + EdgeReach);
                Hazard(BossHazardKind.Dark, attack, candleDamage, new Vector2(x, FloorY + 6f), Vector2.zero, new Vector2(partWidth - 0.3f, 12f), candleWarning - order * 0.06f, 0.2f, 0.3f);
                GameEvents.CandleSnuffed?.Invoke(new Vector2(x, FloorY + 1.4f));
                order++;
            }
        }
        /// <summary>Which part of the nave kept its light last, 0 to 4.</summary>
        public int LitPart => litBefore;

        /// <summary>Two cuts in an X through where Funky stood, and the same again when he has already turned away.</summary>
        private void Goodbye(BossAttackDefinition attack, float time)
        {
            if (fired == 0)
            {
                fired++;
                FaceTarget();
                from = Position;
                through = new Vector2(TargetPosition.x, FloorY);
                to = Clamped(TargetPosition.x + Facing * 2.6f, FloorY);
                float y = Mathf.Max(FloorY, TargetPosition.y) + 1.2f;
                bool bonus = afterPause;
                afterPause = false;   // that belongs to his own cut
                Hazard(BossHazardKind.Ghost, attack, ghostDamage, new Vector2(Mathf.Clamp(through.x, MinX, MaxX), y), Vector2.zero, ghostSize, 1.35f, 0.18f, 0.25f);
                afterPause = bonus;
            }
            Position = Vector2.Lerp(from, to, Mathf.InverseLerp(0.12f, 0.3f, time));
        }

        /// <summary>One arc through the whole width, one through the whole height, both through Funky.</summary>
        private void Cross(BossAttackDefinition attack, float warning)
        {
            Vector2 aim = TargetPosition + new Vector2(0f, 0.9f);
            aim.y = Mathf.Clamp(aim.y, FloorY + 0.9f, FloorY + 8f);
            aim.x = Mathf.Clamp(aim.x, MinX, MaxX);
            Hazard(BossHazardKind.ArcH, attack, arcDamage, new Vector2(Middle, aim.y), Vector2.zero, new Vector2(34f, arcThick), warning, 0.14f, 0.3f);
            Hazard(BossHazardKind.ArcV, attack, arcDamage, new Vector2(aim.x, FloorY + 5f), Vector2.zero, new Vector2(arcThick, 14f), warning, 0.14f, 0.3f);
        }

        private void Song(BossAttackDefinition attack, float time)
        {
            const float cross = 1.88f, rise = 2.5f, fall = 0.16f;
            float slam = attack.windows[3].start;
            if (time < rise)
            {
                if (time < attack.windows[2].end + 0.02f) Waltz(attack, time, 3);
                if (fired < 20 && time >= cross) { fired = 20; from = Position; Cross(attack, arcWarning); }
                if (fired >= 20) Position = Vector2.Lerp(from, new Vector2(from.x, FloorY + 2.4f), (time - cross) / 0.4f);
                return;
            }
            if (time >= slam) { Position = landing; return; }
            if (fired == 20) { fired++; from = Position; songTop = FloorY + 6f; }
            if (time < slam - Glint)
            {
                Position = Vector2.Lerp(from, new Vector2(Mathf.Clamp(TargetPosition.x, MinX, MaxX), songTop), Mathf.SmoothStep(0f, 1f, (time - rise) / 0.6f));
                return;
            }
            if (fired == 21)
            {
                fired++;
                from = Position;
                landing = Clamped(TargetPosition.x, LandingHeight());
                GameEvents.BossTelegraph?.Invoke(gameObject, SongLanding, slam - time);
                Shine(slam - time);
            }
            float t = Mathf.Clamp01((time - (slam - fall)) / fall);
            Position = Vector2.Lerp(from, landing, t * t);
        }

        /// <summary>Darkness. Three times two eyes open at the edge of the picture, and he comes from there.</summary>
        private void Terror(BossAttackDefinition attack, float time)
        {
            if (fired >= attack.windows.Count * 2)
            {
                if (!twice) { twice = true; from = Position; Play("recover"); }
                Position = Vector2.MoveTowards(Position, Clamped(Position.x, FloorY), 12f * Time.fixedDeltaTime);
                return;
            }
            int turn = fired / 2;
            float at = attack.windows[turn].start, end = attack.windows[turn].end;
            if (fired % 2 == 0)
            {
                if (time < at - 0.75f) return;
                fired++;
                OpenEyes(Rng.Next(2) == 0 ? -1f : 1f, at - time);
                return;
            }
            if (time < at - 0.25f) { through = TargetPosition; return; }
            if (time < at) return;
            if (IsHidden) { Face(through.x >= from.x ? 1 : -1); Play("glide"); }
            float t = Mathf.Clamp01((time - at) / (end - at));
            Position = Through(from, new Vector2(through.x, Mathf.Max(FloorY, through.y)), to, t);
            if (t < 1f) return;
            fired++;
            if (fired < attack.windows.Count * 2) Play("hidden");
        }

        /// <summary>He waits in the dark on this side of Funky and will leave on the other.</summary>
        private void OpenEyes(float side, float seconds)
        {
            through = TargetPosition;
            if (through.x + side * eyesFar < MinX - 1f || through.x + side * eyesFar > MaxX + 1f) side = -side;
            from = Position = new Vector2(Mathf.Clamp(through.x + side * eyesFar, MinX - 1f, MaxX + 1f), FloorY + eyesHeight);
            to = new Vector2(Mathf.Clamp(through.x - side * eyesFar, MinX - 2.5f, MaxX + 2.5f), FloorY + eyesHeight + 1f);
            Face(side > 0f ? -1 : 1);
            Play("eyes");
            GameEvents.EyesOpened?.Invoke(gameObject, from + new Vector2(0f, 1.6f), seconds);
        }

        // ---------------------------------------------------------------- the belfry

        private static float By(float[] values, int step) => values[Mathf.Clamp(step, 0, values.Length - 1)];

        private void Into(Hunt next, float seconds)
        {
            hunt = next;
            huntLeft = seconds;
            huntTime = 0f;
            if (next == Hunt.Dark) Play("hidden");
        }

        private void TickHunt(BossAttackDefinition attack, float dt)
        {
            if (!CanAct) return;
            huntLeft -= dt;
            huntTime += dt;
            switch (hunt)
            {
                case Hunt.Dark:
                    if (huntLeft > 0f) return;
                    Into(Hunt.Eyes, By(eyes, Rings));
                    // Once a bell has rung he sometimes turns round in the dark and comes again from the other side.
                    OpenEyes(twice ? Mathf.Sign(Position.x - TargetPosition.x) : Rng.Next(2) == 0 ? -1f : 1f, huntLeft);
                    twice = false;
                    return;
                case Hunt.Eyes:
                    if (huntLeft > 0.25f) through = TargetPosition;
                    if (huntLeft > 0f) return;
                    Into(Hunt.Fly, By(flight, Rings));
                    swoops++;
                    met.Clear();
                    Face(through.x >= from.x ? 1 : -1);
                    Play("glide");
                    GameEvents.AttackActive?.Invoke(gameObject, attack.id, Position + new Vector2(0f, 0.8f), Facing);
                    Hazard(BossHazardKind.Shade, attack, 0f, new Vector2(Mathf.Clamp(from.x, MinX - EdgeReach, MaxX + EdgeReach), FloorY + 0.1f), new Vector2((to.x - from.x) / huntLeft, 0f), Vector2.one, 0f, huntLeft, harmless: true);
                    return;
                case Hunt.Fly:
                {
                    float whole = By(flight, Rings), t = Mathf.Clamp01(huntTime / whole);
                    Position = Through(from, new Vector2(through.x, Mathf.Max(FloorY, through.y)), to, t);
                    DamageInfo hit = MakeHit(attack, huntDamage);
                    BossHits.Strike(Position + new Vector2(0f, 0.8f), new Vector2(2.2f, 1.1f), hit, Position - new Vector2(Facing, 0f), met);
                    if (hunt != Hunt.Fly || State != BossState.Attacking || t < 1f) return;
                    twice = Rings > 0 && Rng.Next(2) == 0;
                    Into(Hunt.Dark, twice ? 0.15f : darkSeconds);
                    return;
                }
                case Hunt.Deaf:
                    Position = Vector2.Lerp(from, to, Mathf.Clamp01(huntTime / (fallSecondsFromBell * 0.7f)) * Mathf.Clamp01(huntTime / (fallSecondsFromBell * 0.7f)));
                    if (huntLeft > 0f) return;
                    if (felled) { BeginNextAct(); return; }
                    Into(Hunt.Down, downSeconds);
                    Play("stagger");
                    return;
                case Hunt.Down:
                    if (huntLeft <= 0f) Into(Hunt.Dark, darkSeconds);
                    return;
            }
        }

        /// <summary>Somebody struck a bell.</summary>
        /// <returns>True if he was in the air and heard all of it.</returns>
        public bool Ring()
        {
            if (!CanBeRungDown) return false;
            Rings++;
            felled = Rings >= ringsNeeded;   // his time may run out while he falls
            from = Position;
            to = Clamped(Position.x, FloorY);
            hazards.Clear();
            Into(Hunt.Deaf, fallSecondsFromBell);
            Play("deaf", fallSecondsFromBell);
            GameEvents.BossCaught?.Invoke(gameObject, Position, Mathf.Clamp01(Rings / (float)Mathf.Max(1, ringsNeeded)));
            return true;
        }

        // ---------------------------------------------------------------- acts

        protected override void OnGrown(int level) => EmoOwlContent.Learn(definition, level);

        /// <summary>The great bell does not wait.</summary>
        protected override float TransitionLead => Act == NaveAct ? 0.35f : base.TransitionLead;

        protected override void OnTransitionStarted()
        {
            base.OnTransitionStarted();
            hanging.Clear();
            hunt = Hunt.None;
            holdFrom = -1f;
            if (felled) Play("deaf");
        }

        protected override void OnActStarted()
        {
            if (Act == NaveAct && felled)
            {
                felled = false;
                EnterStagger(felledSeconds);
                return;
            }
            base.OnActStarted();
        }
    }
}
