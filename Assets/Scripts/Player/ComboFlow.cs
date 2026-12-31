using System;
using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>What a move needs to know about its target.</summary>
    public interface IFoe
    {
        /// <summary>He is winding up or attacking.</summary>
        bool IsCommitted { get; }
        float StaggerShare { get; }
        /// <summary>A Remix Attack may start: he is fighting and can be hurt.</summary>
        bool CanBeRemixed { get; }
        /// <summary>A blow would land on him now, even where a Remix Attack has no room.</summary>
        bool CanBeReached => CanBeRemixed;
        /// <summary>What a Remix Attack of this size will really take from him right now, for the numbers shown on the way.</summary>
        float RemixLoss(float amount) => amount;
        /// <summary>So many beats of an encore are still to come.</summary>
        void ExpectBeats(int beats) { }
        /// <summary>Nothing done to him counts: he is only there to be practiced on.</summary>
        bool IsPractice => false;
    }

    /// <summary>What a move needs to know about Funky when it starts.</summary>
    public struct FunkyNow
    {
        public float UnhitSeconds, HealthShare;
        public int FlasksGone;
    }

    /// <summary>
    /// The musical side of the combo: what each move's attribute builds up, and what others make of it.
    /// Pure rules without Unity objects, driven by PlayerController. Numbers live in ComboRules and here, all provisional.
    /// </summary>
    public sealed class ComboFlow
    {
        /// <summary>0 up to 1. Tests replace it.</summary>
        public Func<float> Roll = () => UnityEngine.Random.value;
        public event Action Changed;
        /// <summary>An attribute paid off. For effects only.</summary>
        public event Action<string> Fired;
        /// <summary>Discord was put on the boss or taken away.</summary>
        public event Action<bool> DiscordChanged;
        /// <summary>So many seconds of the Move Tech's recharge are over at once.</summary>
        public event Action<float> TechHastened;
        /// <summary>Set by the controller: his Move Tech is not ready yet.</summary>
        public bool TechRecharging { get; set; }

        private readonly List<string> played = new List<string>();
        private readonly List<Trait> active = new List<Trait>();   // of the move in progress: its own and a sampled one
        private FunkyNow now;
        private string moveId;
        private ComboSlot slot;
        private int openerVolume;                 // waits for the next combo
        private float downbeat, callDamage, closerStagger = 1f, criticalChance, discordLeft;
        private bool nextCritical, closerCritical, nextLaunched, nextSuspended;
        private bool landed, launched, suspended, powerChord, restFired, offBeatFired;
        private int hitsBefore, hitsNow, stepsLanded, steps, refrains;
        private float moveSpeed = 1f;
        /// <summary>What the combo had built before the move in progress, in case that move is taken back.</summary>
        private struct Built
        {
            public int volume, tempo;
            public float downbeat, call, closerStagger, critical, discord;
            public bool nextCritical, closerCritical, nextLaunched, nextSuspended;
        }
        private Built before;
        private bool keep;                        // a refrain or an encore: the next Opener continues instead of starting over
        private int encoreVolume, encoreTempo;
        private bool fresh;                       // the move in progress opened a new combo and used what was stored for it
        private (int volume, int tempo, int opener) stored;

        public int Volume { get; private set; }
        public int Tempo { get; private set; }
        public bool HasDiscord => discordLeft > 0f;
        /// <summary>Percent the combo adds to the chance of a critical.</summary>
        public float CriticalChance => criticalChance;
        /// <summary>The move in progress is a sure critical, whatever the dice say.</summary>
        public bool SureCritical { get; private set; }
        public float TempoSpeed => Tempo * ComboRules.PerTempo;
        /// <summary>The Chorus in progress has sent the combo back to its Opener.</summary>
        public bool Refraining { get; private set; }

        // ---------- The course of a combo ----------

        /// <summary>A move starts. Call before asking for its speed or damage.</summary>
        public void Begin(string id, ComboSlot at, in FunkyNow funky)
        {
            FinishStep();
            stored = (encoreVolume, encoreTempo, openerVolume);
            fresh = at == ComboSlot.Opener && !keep;
            if (fresh)
            {
                StartOver();
                encoreVolume = encoreTempo = openerVolume = 0;
            }
            keep = false;
            before = new Built
            {
                volume = Volume, tempo = Tempo, downbeat = downbeat, call = callDamage, closerStagger = closerStagger, critical = criticalChance, discord = discordLeft,
                nextCritical = nextCritical, closerCritical = closerCritical, nextLaunched = nextLaunched, nextSuspended = nextSuspended
            };
            moveId = MoveIds.Shown(id);
            slot = at;
            now = funky;
            hitsNow = 0;
            landed = powerChord = restFired = offBeatFired = Refraining = false;
            launched = nextLaunched;
            suspended = nextSuspended;
            SureCritical = nextCritical || at == ComboSlot.Closer && closerCritical;
            nextLaunched = nextSuspended = nextCritical = false;

            active.Clear();
            Trait own = MoveTraits.KindOf(moveId);
            active.Add(own);
            if (own == Trait.Sample && played.Count > 0) active.Add(MoveTraits.KindOf(Opener));
            foreach (Trait trait in active) OnBegin(trait);
            if (at == ComboSlot.Opener) { played.Clear(); }
            played.Add(moveId);
            steps++;
            Changed?.Invoke();
        }

        private string Opener => played.Count > 0 ? played[0] : null;

        private void OnBegin(Trait trait)
        {
            switch (trait)
            {
                case Trait.CountIn: nextCritical = true; break;
                case Trait.Downbeat: downbeat += 0.25f; Fire(); break;
                case Trait.TempoUp: AddTempo(2); break;
                case Trait.Backbeat: closerStagger = 1.6f; break;
                case Trait.Launch: nextLaunched = true; break;
                case Trait.KeyChange: if (Tempo > 0) AddVolume(Tempo * 2); break;
                case Trait.Sparkle: criticalChance += ComboRules.SparkleChance; Fire(); break;
                case Trait.Medley: { int styles = OtherStyles(BossIds.MainstreamMantis); if (styles > 0) AddVolume(styles * ComboRules.MedleyVolume); break; }
                case Trait.Harmony: AddVolume(MoveIds.BossOf(Opener) == null && Opener != null ? 5 : 2); break;
                case Trait.Improvisation:
                    int pick = Mathf.Min(2, Mathf.FloorToInt(Roll() * 3f));
                    if (pick == 0) AddVolume(5); else if (pick == 1) AddTempo(3); else { closerCritical = true; Fire(); }
                    break;
                case Trait.PowerChord:
                    powerChord = HasDiscord;
                    if (powerChord) { SetDiscord(0f); Fire(); }
                    break;
                case Trait.Encore:
                    encoreVolume = Mathf.CeilToInt(Volume * 0.5f);
                    encoreTempo = Mathf.CeilToInt(Tempo * 0.5f);
                    if (encoreVolume + encoreTempo > 0) Fire();
                    break;
            }
        }

        /// <summary>The move in progress was cancelled before its first swing: it did not happen.</summary>
        public void TakeBack()
        {
            if (moveId == null) return;
            if (played.Count > 0) played.RemoveAt(played.Count - 1);
            steps = Mathf.Max(0, steps - 1);
            moveId = null;
            active.Clear();
            Volume = before.volume;
            Tempo = before.tempo;
            downbeat = before.downbeat;
            callDamage = before.call;
            closerStagger = before.closerStagger;
            criticalChance = before.critical;
            nextCritical = before.nextCritical;
            closerCritical = before.closerCritical;
            nextLaunched = before.nextLaunched;
            nextSuspended = before.nextSuspended;
            if (before.discord > 0f && !HasDiscord) { SetDiscord(before.discord); DiscordChanged?.Invoke(true); }
            if (slot == ComboSlot.Closer) encoreVolume = encoreTempo = 0;
            keep = slot == ComboSlot.Opener && !fresh;
            if (fresh) (encoreVolume, encoreTempo, openerVolume) = stored;
            Changed?.Invoke();
        }

        private void FinishStep()
        {
            if (moveId == null) return;
            hitsBefore += hitsNow;
            if (landed) stepsLanded++;
            hitsNow = 0;
            moveId = null;
        }

        /// <summary>The combo was dropped, or its Closer is over.</summary>
        public void End()
        {
            FinishStep();
            active.Clear();
            StartOver();
            Changed?.Invoke();
        }

        /// <summary>Forgets everything, for a new fight.</summary>
        public void Clear()
        {
            encoreVolume = encoreTempo = openerVolume = 0;
            End();
            SetDiscord(0f);
        }

        private void StartOver()
        {
            played.Clear();
            Volume = Mathf.Min(ComboRules.MaxVolume, encoreVolume + openerVolume);
            Tempo = Mathf.Min(ComboRules.MaxTempo, encoreTempo);
            downbeat = callDamage = criticalChance = 0f;
            closerStagger = 1f;
            nextCritical = closerCritical = nextLaunched = nextSuspended = keep = Refraining = SureCritical = false;
            hitsBefore = hitsNow = stepsLanded = steps = refrains = 0;
        }

        public void Tick(float dt)
        {
            if (discordLeft <= 0f) return;
            discordLeft -= dt;
            if (discordLeft <= 0f) DiscordChanged?.Invoke(false);
        }

        /// <summary>The next combo starts this loud.</summary>
        public void StoreVolume(int points)
        {
            openerVolume = Mathf.Max(openerVolume, points);
            if (steps == 0) { Volume = Mathf.Min(ComboRules.MaxVolume, encoreVolume + openerVolume); Changed?.Invoke(); }
        }

        // ---------- Numbers for the blow about to land ----------

        /// <param name="speed">The attack speed of the move, 1 is normal.</param>
        public void SetSpeed(float speed) => moveSpeed = speed;

        /// <summary>Added to the damage bonuses, 0.03 is 3%.</summary>
        public float VolumeDamage
        {
            get
            {
                float each = ComboRules.PerVolume;
                if (active.Contains(Trait.Sustain)) each *= 3f;
                if (active.Contains(Trait.TheDrop)) each += 0.04f;
                return Volume * each;
            }
        }

        /// <summary>Multiplies the damage of a blow.</summary>
        /// <param name="foeHealth">Share of the boss's health that is left.</param>
        public float DamageTimes(bool airborne, bool foeStaggered, float foeHealth = 1f)
        {
            float times = (launched && airborne ? 1.4f : 1f) * (suspended ? 1.35f : 1f);
            foreach (Trait trait in active)
                switch (trait)
                {
                    case Trait.HeavyGroove: if (!foeStaggered) times *= 1.5f; break;
                    case Trait.Arpeggio: if (moveSpeed >= 1.1f - 0.0001f) times *= 2f; break;
                    case Trait.Dissonance: times *= 1f + 0.2f * OtherStyles(BossIds.KurtCrowbain); break;
                    case Trait.Showboat: if (now.UnhitSeconds >= ComboRules.ShowboatSeconds) times *= 1.6f; break;
                    case Trait.Burnout: times *= 1.8f; break;
                    case Trait.Resonance: times *= 1f + 0.04f * hitsBefore; break;
                    case Trait.Mosh: if (now.HealthShare < 0.5f) times *= 1.7f; break;
                    case Trait.Resolution: if (foeStaggered) times *= 2f; break;
                    case Trait.PowerChord: if (powerChord) times *= 1.6f; break;
                    case Trait.SignalBoost: times *= 1f + Mathf.Clamp((moveSpeed - 1f) * 1.5f, 0f, 0.6f); break;
                    case Trait.FullVerse: if (IsFullVerse) times *= 1.4f; break;
                    case Trait.NothingToLose: times *= 1f + 0.25f * Mathf.Max(0, now.FlasksGone); break;
                    case Trait.FadeOut: times *= 1f + 0.6f * (1f - Mathf.Clamp01(foeHealth)); break;
                    case Trait.CenterStage: if (TechRecharging) times *= 1.4f; break;
                    case Trait.BigFinish: times *= 1f + ComboRules.FinishPerTempo * Tempo; break;
                    case Trait.HeavyRotation: times *= 1f + ComboRules.RotationPerHit * hitsNow; break;
                    case Trait.ChartTopper: if (Volume >= ComboRules.TopperVolume) times *= 1f + ComboRules.TopperDamage; break;
                }
            return times;
        }

        /// <param name="foeShare">How full the boss's stagger bar is.</param>
        public float StaggerTimes(float foeShare)
        {
            float times = 1f + downbeat;
            if (slot == ComboSlot.Closer) times *= closerStagger;
            foreach (Trait trait in active)
                switch (trait)
                {
                    case Trait.FeedbackLoop: if (HasDiscord) times *= 3f; break;
                    case Trait.Breakdown: if (foeShare >= 0.5f) times *= 2f; break;
                    case Trait.PowerChord: if (powerChord) times *= 1.6f; break;
                    case Trait.FullVerse: if (IsFullVerse) times *= 2f; break;
                }
            return times;
        }

        /// <summary>What the Call adds to the Closer's first blow. It is paid once.</summary>
        public float ClaimAnswer()
        {
            if (slot != ComboSlot.Closer || callDamage <= 0f) return 0f;
            float answer = callDamage;
            callDamage = 0f;
            Fire();
            return answer;
        }

        /// <summary>Nothing interrupts the move in progress and blows hurt half as much.</summary>
        public bool IsWallOfSound => active.Contains(Trait.WallOfSound);
        public bool CostsHealth => active.Contains(Trait.Burnout);

        private bool IsFullVerse => steps >= 5 && stepsLanded >= steps - 1;

        private int OtherStyles(string own)
        {
            var styles = new List<string>();
            foreach (string id in played)
            {
                string style = MoveIds.BossOf(id) ?? "";
                if (style != own && !styles.Contains(style)) styles.Add(style);
            }
            return styles.Count;
        }

        // ---------- What happened ----------

        /// <summary>A blow of the move in progress hurt the boss.</summary>
        /// <param name="foeCommitted">He was winding up or attacking.</param>
        public void Land(float damage, bool foeCommitted)
        {
            if (moveId == null) return;
            bool first = !landed;
            landed = true;
            hitsNow++;
            foreach (Trait trait in active)
                switch (trait)
                {
                    case Trait.Crescendo: AddVolume(1); break;
                    case Trait.Call: callDamage += damage; break;
                    case Trait.OffBeat:
                        if (foeCommitted && !offBeatFired) { offBeatFired = true; AddVolume(4); }
                        break;
                    case Trait.Distortion:
                    case Trait.Dissonance: if (first) MarkDiscord(); break;
                    case Trait.FeedbackLoop: if (HasDiscord) MarkDiscord(); break;
                    case Trait.Hush: if (first) AddVolume(ComboRules.HushVolume); break;
                    case Trait.Cue: if (first) { TechHastened?.Invoke(ComboRules.CueSeconds); Fire(); } break;
                    case Trait.Advance: if (first) { AddVolume(ComboRules.AdvanceVolume); AddTempo(ComboRules.AdvanceTempo); } break;
                    case Trait.TheCatch: if (hitsNow == ComboRules.CatchHits) { nextCritical = true; Fire(); } break;
                    case Trait.Strobe: AddTempo(1); break;
                    case Trait.Rubato: AddVolume(2); break;
                    case Trait.Suspension:
                        if (nextSuspended) break;
                        nextSuspended = true;
                        Fire();
                        break;
                    case Trait.MinorKey:
                        if (!first) break;
                        if (HasDiscord) AddVolume(4); else MarkDiscord();
                        break;
                    case Trait.Sequencer: if (hitsNow == 3) AddTempo(3); break;
                    case Trait.Sixteenths: criticalChance += 5f; Changed?.Invoke(); break;
                    case Trait.Refrain:
                        if (!first || refrains >= ComboRules.MaxRefrains || Roll() >= ComboRules.RefrainChance) break;
                        refrains++;
                        Refraining = keep = true;
                        Fire();
                        break;
                }
        }

        /// <summary>A blow went over his head while he leaned back.</summary>
        public void Evade()
        {
            if (restFired || moveId == null || !active.Contains(Trait.Rest)) return;
            restFired = true;
            AddVolume(10);
        }

        public void MarkDiscord()
        {
            bool fresh = !HasDiscord;
            discordLeft = ComboRules.DiscordSeconds;
            if (fresh) DiscordChanged?.Invoke(true);
        }

        private void SetDiscord(float seconds)
        {
            bool had = HasDiscord;
            discordLeft = seconds;
            if (had && seconds <= 0f) DiscordChanged?.Invoke(false);
        }

        private void AddVolume(int points)
        {
            Volume = Mathf.Min(ComboRules.MaxVolume, Volume + points);
            Fire();
            Changed?.Invoke();
        }

        private void AddTempo(int points)
        {
            Tempo = Mathf.Min(ComboRules.MaxTempo, Tempo + points);
            Fire();
            Changed?.Invoke();
        }

        private void Fire() => Fired?.Invoke(moveId);
    }
}
