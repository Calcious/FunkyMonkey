using System;
using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>
    /// The covers: signature attacks of the eight in the same hazards with the same speeds and heights, only perfectly even.
    /// A test compares the numbers here with those of the originals. Every cover ends with the hook.
    /// </summary>
    public partial class MainstreamMantisBoss
    {
        public const string CoverGoat = "cover_goat", CoverHawk = "cover_hawk", CoverCrow = "cover_crow", CoverPeacock = "cover_peacock",
            CoverBamboo = "cover_bamboo", CoverRat = "cover_rat", CoverOwl = "cover_owl", CoverFlamingo = "cover_flamingo";
        public static readonly string[] SideA = { CoverGoat, CoverHawk, CoverCrow, CoverPeacock }, SideB = { CoverBamboo, CoverRat, CoverOwl, CoverFlamingo };
        /// <summary>From the last beat of a cover to the hook.</summary>
        public const float HookAfter = 0.6f;

        public readonly struct Pair
        {
            public readonly string A, B;
            /// <summary>Seconds by which the second one enters later.</summary>
            public readonly float Delay;
            public Pair(string a, string b, float delay) { A = a; B = b; Delay = delay; }
        }

        /// <summary>One of each side. In every pair one asks where Funky stands and the other when he jumps, never two places at once. A test plays them all.</summary>
        public static readonly Pair[] Medleys =
        {
            new Pair(CoverGoat, CoverFlamingo, 1.1f), new Pair(CoverPeacock, CoverFlamingo, 0.4f),
            new Pair(CoverPeacock, CoverBamboo, 0.4f), new Pair(CoverCrow, CoverRat, 0.5f), new Pair(CoverHawk, CoverOwl, 1.6f)
        };

        /// <summary>When each beat becomes dangerous. Even gaps: that is what he calls polish.</summary>
        public static float[] Beats(string cover)
        {
            switch (cover)
            {
                case CoverGoat: return new[] { 1.1f, 2.2f, 3.3f };
                case CoverHawk: return new[] { 1f, 1.7f, 2.4f };
                case CoverCrow: return new[] { 0.9f, 2f, 3.1f };
                case CoverPeacock: return new[] { 1f, 1.85f, 2.7f, 3.55f };
                case CoverBamboo: return new[] { 0.6f, 1.15f, 1.7f, 2.8f, 3.35f, 3.9f };
                case CoverRat: return new[] { 1.6f, 2.6f };
                case CoverOwl: return new[] { 1.15f, 1.95f };
                case CoverFlamingo: return new[] { 0.5f, 1.2f, 1.9f };
                default: return Array.Empty<float>();
            }
        }
        public static float LastBeat(string cover) { float[] beats = Beats(cover); return beats[beats.Length - 1]; }
        public static bool IsCover(string id) => id.StartsWith("cover_", StringComparison.Ordinal);

        public static string Original(string cover)
        {
            switch (cover)
            {
                case CoverGoat: return BossIds.MetalGoat;
                case CoverHawk: return BossIds.SynthHawk;
                case CoverCrow: return BossIds.KurtCrowbain;
                case CoverPeacock: return BossIds.BassPeacock;
                case CoverBamboo: return BossIds.McBamboo;
                case CoverRat: return BossIds.PunkRat;
                case CoverOwl: return BossIds.EmoOwl;
                default: return BossIds.ElectroPopFlamingo;
            }
        }

        [Header("Goat")] public float skullSize = 0.8f;
        public float rainWarning = 0.9f, rainSpeed = 7f, rainSpacing = 1.6f, rainHeight = 8f, rollerWarning = 0.8f, rollerSpeed = 7f, fanWarning = 0.7f, fanSpeed = 6.5f, fanStepDegrees = 16f;
        public int rainGapColumns = 2, fanCount = 5;
        [Header("Hawk")] public float diveHeight = 11f;
        public float columnWidth = 0.7f, rippleSpeed = 8.5f, rippleWarning = 0.25f, rippleLife = 1.7f;
        public Vector2 rippleSize = new Vector2(0.8f, 0.6f);
        [Header("Crowbain")] public float waveLow = 0.5f;
        public float waveHigh = 2.6f, waveSpeed = 7f, waveWarning = 0.8f;
        public Vector2 waveSize = new Vector2(1.1f, 0.9f);
        [Header("Peacock")] public float barWidth = 2f;
        public float barHeight = 4f, barWarning = 0.85f, barLife = 0.3f;
        public Vector2 barHit = new Vector2(1.6f, 3.8f);
        [Header("Bamboo")] public float pulseSpeed = 8.5f;
        public float wordSpeed = 8.5f, wordDamage = 14f, wordStagger = 28f;
        public Vector2 pulseSize = new Vector2(1.1f, 0.9f), wordSize = new Vector2(1.1f, 0.7f);
        [Header("Rat")] public float crashFlight = 0.55f;
        public float crashWarning = 1.4f;
        [Tooltip("Smaller than the original, because there are two.")] public Vector2 crashSize = new Vector2(7.5f, 4.6f);
        [Tooltip("Middle of its picture above the floor.")] public float crashMiddle = 1.67f;
        [Header("Owl")] public float arcWarning = 0.8f;
        public float arcThick = 0.8f;
        [Header("Flamingo")] public float petalSpeed = 11f;
        public float petalWarning = 0.25f;
        public Vector2 petalSize = new Vector2(0.9f, 1f);

        /// <summary>One cover while it is played. Two of them make a medley.</summary>
        private sealed class Score
        {
            public BossAttackDefinition cover;
            public float delay;
            public int next, side;
            public Vector2 at;
        }

        private readonly List<Score> scores = new List<Score>();
        private readonly HashSet<string> heard = new HashSet<string>();
        private readonly List<int> medleysHeard = new List<int>();
        private Pair medley;
        private bool lastWasCover;

        // ---------------------------------------------------------------- which one

        /// <summary>Everybody once before anybody twice, and after a cover something of his own.</summary>
        private bool MayCover(string id) => !lastWasCover && (id == Medley || !heard.Contains(id));

        private void Announce(BossAttackDefinition attack, float seconds)
        {
            Vector2 at = Position + new Vector2(0f, 3.6f);
            if (attack.id != Medley)
            {
                string[] side = Array.IndexOf(SideA, attack.id) >= 0 ? SideA : SideB;
                heard.Add(attack.id);
                if (Array.TrueForAll(side, heard.Contains)) foreach (string cover in side) heard.Remove(cover);
                GameEvents.MantisRecordShown?.Invoke(gameObject, Original(attack.id), at, seconds);
                return;
            }
            if (medleysHeard.Count == 0) for (int i = 0; i < Medleys.Length; i++) medleysHeard.Add(i);
            int pick = Rng.Next(medleysHeard.Count);
            medley = Medleys[medleysHeard[pick]];
            medleysHeard.RemoveAt(pick);
            GameEvents.MantisRecordShown?.Invoke(gameObject, Original(medley.A), at + new Vector2(-1f, 0f), seconds);
            GameEvents.MantisRecordShown?.Invoke(gameObject, Original(medley.B), at + new Vector2(1f, 0f), seconds);
        }

        private void BeginScores(BossAttackDefinition attack)
        {
            if (attack.id != Medley) { scores.Add(new Score { cover = attack }); return; }
            scores.Add(new Score { cover = definition.FindAttack(medley.A) });
            scores.Add(new Score { cover = definition.FindAttack(medley.B), delay = medley.Delay });
        }

        // ---------------------------------------------------------------- playing it

        /// <returns>True on the last beat; the hook counts from there.</returns>
        private bool TickScores(float time)
        {
            bool done = true;
            foreach (Score s in scores)
            {
                float[] beats = Beats(s.cover.id);
                float t = time - s.delay;
                while (s.next < beats.Length && t >= beats[s.next] - Lead(s.cover.id, s.next))
                {
                    float left = Mathf.Max(0f, beats[s.next] - t);
                    PlayBeat(s, s.next++, left);
                }
                if (s.cover.id == CoverHawk) TickDive(s, t, beats[0]);
                done &= t >= beats[beats.Length - 1];
            }
            return done;
        }

        /// <summary>How long before a beat its hazard is already seen, as with the original.</summary>
        private float Lead(string cover, int beat)
        {
            switch (cover)
            {
                case CoverGoat: return beat == 0 ? rainWarning : beat == 1 ? rollerWarning : fanWarning;
                case CoverHawk: return beat == 0 ? 0.78f : rippleWarning;
                case CoverCrow: return waveWarning;
                case CoverPeacock: return barWarning;
                case CoverBamboo: return beat % 3 == 0 ? 0.55f : 0f;
                case CoverRat: return crashWarning;
                case CoverOwl: return arcWarning;
                default: return petalWarning;
            }
        }

        private void PlayBeat(Score s, int beat, float left)
        {
            BossAttackDefinition a = s.cover;
            switch (a.id)
            {
                case CoverGoat:
                    if (beat == 0) Rain(a, left); else if (beat == 1) Roller(a, left); else Fan(a, left);
                    break;
                case CoverHawk:
                    if (beat == 0)
                    {
                        s.at = Clamped(TargetPosition.x, FloorY);
                        GameEvents.BossTelegraph?.Invoke(gameObject, CoverHawk + "_land", left);
                        Hazard(BossHazardKind.Column, a, a.damage, new Vector2(s.at.x, FloorY + 5.6f), Vector2.zero, new Vector2(columnWidth, 11.2f), left, 0.15f);
                        break;
                    }
                    for (int side = -1; side <= 1; side += 2)
                        Hazard(BossHazardKind.Ripple, a, a.damage * 0.5f, new Vector2(s.at.x, FloorY + rippleSize.y * 0.5f), new Vector2(side * rippleSpeed, 0f), rippleSize, left, rippleLife);
                    break;
                case CoverCrow:
                {
                    if (beat == 0) s.side = TargetPosition.x > Centre ? 1 : -1;   // from the far side, all three
                    bool high = beat == 1;
                    Hazard(high ? BossHazardKind.WaveHigh : BossHazardKind.WaveLow, a, a.damage, new Vector2(s.side > 0 ? MinX - EdgeReach : MaxX + EdgeReach, FloorY + (high ? waveHigh : waveLow)),
                        new Vector2(s.side * waveSpeed, 0f), waveSize, left, 5f);
                    break;
                }
                case CoverPeacock:
                {
                    int count = Mathf.Max(2, Mathf.RoundToInt((MaxX - MinX + 2f * EdgeReach) / barWidth / 2f) * 2);   // even, so that the mirror image is the other half
                    float width = (MaxX - MinX + 2f * EdgeReach) / count, left0 = MinX - EdgeReach + width * 0.5f;
                    if (beat == 0) s.side = Mathf.Clamp(Mathf.RoundToInt((TargetPosition.x - left0) / width), 0, count - 1) % 2;
                    for (int i = 0; i < count; i++)
                    {
                        int column = beat % 2 == 0 ? i : count - 1 - i;
                        if (i % 2 != s.side) continue;
                        Hazard(BossHazardKind.BarTall, a, a.damage, new Vector2(left0 + column * width, FloorY + barHeight * 0.5f), Vector2.zero, barHit, left, barLife, hitOffset: new Vector2(0f, (barHit.y - barHeight) * 0.5f));
                    }
                    break;
                }
                case CoverBamboo:
                    if (beat % 3 != 0)
                    {
                        FaceTarget();
                        Hazard(BossHazardKind.Word, a, a.damage, Clamped(Position.x + Facing * 1.1f, FloorY + 1.05f), new Vector2(Facing * wordSpeed, 0f), wordSize, 0f, 5f);
                        break;
                    }
                    for (int side = -1; side <= 1; side += 2)
                        hazards.Dress(Hazard(BossHazardKind.WaveLow, a, a.damage, Clamped(Position.x + side * 1.4f, FloorY + 0.625f), new Vector2(side * pulseSpeed, 0f), pulseSize, left, 5f, hitOffset: new Vector2(0f, -0.15f)), pulseArt);
                    break;
                case CoverRat:
                {
                    var spot = new Vector2(Mathf.Clamp(TargetPosition.x, MinX + 2f, MaxX - 2f), FloorY + 0.4f);
                    BossHazard record = Hazard(BossHazardKind.Grenade, a, 0f, spot, Vector2.zero, Vector2.one, left, 0.02f, harmless: true);
                    if (record != null) record.Lob(Position + new Vector2(Facing * 0.8f, 1.8f), crashFlight, 3f);
                    Hazard(BossHazardKind.Crash, a, a.damage, new Vector2(spot.x, FloorY + crashMiddle), Vector2.zero, crashSize, left, 0.22f, 0.4f, new Vector2(0f, crashSize.y * 0.5f - crashMiddle));
                    break;
                }
                case CoverOwl:
                {
                    float y = Mathf.Clamp(TargetPosition.y + 0.9f, FloorY + 0.9f, FloorY + 8f), x = Mathf.Clamp(TargetPosition.x, MinX, MaxX);
                    Hazard(BossHazardKind.ArcH, a, a.damage, new Vector2(Centre, y), Vector2.zero, new Vector2(34f, arcThick), left, 0.14f, 0.3f);
                    Hazard(BossHazardKind.ArcV, a, a.damage, new Vector2(x, FloorY + 5f), Vector2.zero, new Vector2(arcThick, 14f), left, 0.14f, 0.3f);
                    break;
                }
                case CoverFlamingo:
                    for (int side = -1; side <= 1; side += 2)
                        Hazard(BossHazardKind.Petals, a, a.damage, Clamped(Position.x + side * 0.9f, FloorY), new Vector2(side * petalSpeed, 0f), petalSize, left, 4f, hitOffset: new Vector2(0f, petalSize.y * 0.5f));
                    break;
            }
        }

        private float Centre => (MinX + MaxX) * 0.5f;

        private void Rain(BossAttackDefinition a, float left)
        {
            int columns = Mathf.Max(rainGapColumns + 1, Mathf.FloorToInt((MaxX - MinX) / rainSpacing) + 1);
            float step = (MaxX - MinX) / (columns - 1);
            int offset = (Rng.Next(2) == 0 ? -1 : 1) * Rng.Next(1, 4);
            int gap = Mathf.Clamp(Mathf.RoundToInt((TargetPosition.x - MinX) / step) + offset, 0, columns - rainGapColumns);
            for (int i = 0; i < columns; i++)
                if (i < gap || i >= gap + rainGapColumns) Record(a, new Vector2(MinX + i * step, FloorY + rainHeight), Vector2.down * rainSpeed, left);
        }

        private void Roller(BossAttackDefinition a, float left)
        {
            bool fromLeft = TargetPosition.x > Centre;
            Record(a, new Vector2(fromLeft ? MinX : MaxX, FloorY + skullSize * 0.5f), (fromLeft ? Vector2.right : Vector2.left) * rollerSpeed, left);
        }

        private void Fan(BossAttackDefinition a, float left)
        {
            Vector2 origin = Position + new Vector2(0f, 1.6f), aim = TargetPosition + new Vector2(0f, 0.75f) - origin;
            float middle = Mathf.Atan2(aim.y, aim.x) * Mathf.Rad2Deg;
            for (int i = 0; i < fanCount; i++)
            {
                float angle = (middle + (i - (fanCount - 1) * 0.5f) * fanStepDegrees) * Mathf.Deg2Rad;
                var way = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                Record(a, origin + way * 1.4f, way * fanSpeed, left);
            }
        }

        /// <summary>A golden record where the goat had a skull.</summary>
        private void Record(BossAttackDefinition a, Vector2 at, Vector2 velocity, float left) => Hazard(BossHazardKind.Skull, a, a.damage, at, velocity, Vector2.one * skullSize, left, 5f);

        /// <summary>He rises like the hawk and comes down on the marked spot.</summary>
        private void TickDive(Score s, float time, float slam)
        {
            const float rise = 0.2f, fall = 0.15f;
            if (time < 0f || time > slam + 0.1f) return;
            var top = new Vector2(s.next == 0 ? moveFrom.x : s.at.x, FloorY + diveHeight);
            Position = time < rise ? Vector2.Lerp(moveFrom, new Vector2(moveFrom.x, top.y), time / rise) : Vector2.Lerp(top, s.at, (time - (slam - fall)) / fall);
        }

        /// <summary>A word that comes back hurts him as it hurts the panda.</summary>
        private void OnAnswered(BossHazard word)
        {
            if (!IsFighting || !IsAlive) return;
            var hit = new DamageInfo
            {
                AttackId = McBambooBoss.WordReturn, Team = Team.Player, Amount = wordDamage, Stagger = wordStagger * word.ReturnStagger, StaggerTimes = word.ReturnStagger,
                Point = word.Position, Direction = new Vector2(word.Position.x < Position.x ? 1f : -1f, 0f), Hitstop = 0.08f, Heavy = true
            };
            HitOutcome outcome = ReceiveHit(hit);
            if (outcome != HitOutcome.Ignored) GameEvents.HitResolved?.Invoke(hit, outcome, gameObject);
        }
    }
}
