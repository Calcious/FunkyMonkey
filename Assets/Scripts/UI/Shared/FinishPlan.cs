using System;
using System.Collections.Generic;

namespace FunkyMonkey.UI
{
    /// <summary>How big the show at the end of a duel is. Each step adds something the one before does not have.</summary>
    public enum FinishLevel { Defeat, Plain, C, B, A, S }

    /// <summary>Moments of the show. The sound of the finishing screens hangs on these; see Docs/Production/25-finishing-screens.md.</summary>
    public enum FinishCue { Open, Gong, Lamp, Record, Funky, Title, Panel, Slash, Count, Hush, Grade, Burst, Rain, BestRun, FirstWin, Ready, Skipped, Defeat }

    public readonly struct FinishBeat
    {
        public readonly FinishCue Cue;
        /// <summary>Counts beats of the same kind: the third lamp has index 2.</summary>
        public readonly int Index;
        public readonly float At;
        public FinishBeat(FinishCue cue, float at, int index) { Cue = cue; At = at; Index = index; }
    }

    /// <summary>The timetable of one finishing screen, in seconds since it opened.</summary>
    public sealed class FinishPlan
    {
        public const float Never = float.PositiveInfinity;
        private readonly List<FinishBeat> beats = new List<FinishBeat>();

        public readonly FinishLevel Level;
        public IReadOnlyList<FinishBeat> Beats => beats;
        /// <summary>From here on the player can choose.</summary>
        public float Ready => At(FinishCue.Ready);

        private FinishPlan(FinishLevel level) { Level = level; }

        /// <param name="first">The first win against this boss.</param>
        /// <param name="best">The best run so far.</param>
        public static FinishPlan For(FinishLevel level, bool first = false, bool best = false)
        {
            var p = new FinishPlan(level);
            switch (level)
            {
                case FinishLevel.Defeat: p.Add(FinishCue.Defeat, 0f); p.Add(FinishCue.Ready, 0f); return p;
                case FinishLevel.Plain: p.Add(FinishCue.Open, 0f); p.Add(FinishCue.Ready, 0f); return p;
                case FinishLevel.C:
                    p.Add(FinishCue.Open, 0f); p.Add(FinishCue.Slash, .55f); p.Add(FinishCue.Grade, 1f);
                    p.Touches(first, best, 1.15f, .15f); p.Add(FinishCue.Ready, 1.5f); break;
                case FinishLevel.B:
                    p.Add(FinishCue.Open, 0f); p.Add(FinishCue.Lamp, .15f); p.Add(FinishCue.Record, .3f); p.Add(FinishCue.Funky, .65f); p.Add(FinishCue.Title, .8f);
                    p.Add(FinishCue.Panel, .9f); p.Add(FinishCue.Slash, 1.3f); p.Add(FinishCue.Count, 1.3f); p.Add(FinishCue.Grade, 1.95f); p.Add(FinishCue.Burst, 1.95f);
                    p.Touches(first, best, 2.1f, .15f); p.Add(FinishCue.Ready, 2.4f); break;
                case FinishLevel.A:
                    p.Add(FinishCue.Open, 0f); p.Add(FinishCue.Lamp, .1f); p.Add(FinishCue.Lamp, .35f); p.Add(FinishCue.Record, .5f); p.Add(FinishCue.Funky, .9f);
                    p.Add(FinishCue.Title, 1.2f); p.Add(FinishCue.Panel, 1.45f); p.Add(FinishCue.Slash, 1.9f); p.Add(FinishCue.Count, 1.9f); p.Add(FinishCue.Grade, 2.8f);
                    p.Add(FinishCue.Burst, 2.8f); p.Touches(first, best, 3f, .2f); p.Add(FinishCue.Ready, 3.5f); break;
                case FinishLevel.S:
                    p.Add(FinishCue.Open, 0f); p.Add(FinishCue.Gong, .4f); for (int i = 0; i < 4; i++) p.Add(FinishCue.Lamp, .85f + i * .16f);
                    p.Add(FinishCue.Record, 1.1f); p.Add(FinishCue.Funky, 1.55f); p.Add(FinishCue.Title, 1.9f); p.Add(FinishCue.Panel, 2.25f); p.Add(FinishCue.Slash, 2.65f);
                    p.Add(FinishCue.Count, 2.65f); p.Add(FinishCue.Hush, 3.35f); p.Add(FinishCue.Grade, 3.85f); p.Add(FinishCue.Burst, 3.85f); p.Add(FinishCue.Burst, 4.25f);
                    p.Add(FinishCue.Rain, 4.05f); p.Touches(first, best, 4.35f, .2f); p.Add(FinishCue.Ready, 4.8f); break;
            }
            p.beats.Sort((a, b) => a.At.CompareTo(b.At));
            return p;
        }

        private void Touches(bool first, bool best, float at, float step)
        {
            if (best) { Add(FinishCue.BestRun, at); at += step; }
            if (first) Add(FinishCue.FirstWin, at);
        }

        private void Add(FinishCue cue, float at) => beats.Add(new FinishBeat(cue, at, Count(cue)));

        public int Count(FinishCue cue) { int n = 0; foreach (FinishBeat b in beats) if (b.Cue == cue) n++; return n; }

        /// <summary>When something happens; never, if this show does not have it.</summary>
        public float At(FinishCue cue, int index = 0)
        {
            foreach (FinishBeat b in beats) if (b.Cue == cue && b.Index == index) return b.At;
            return Never;
        }
    }

    /// <summary>
    /// Decides what a press does while the show runs: the first one ends the show, and only a later, separate one can choose.
    /// Presses in the first moments are left over from the fight. Whoever keeps hammering has to let go for a moment first.
    /// </summary>
    public sealed class FinishGate
    {
        /// <summary>Seconds in which presses do nothing, seconds of quiet before a choice counts, and the longest wait for that quiet.</summary>
        public const float Guard = .6f, Quiet = .3f, LongestWait = 1f;
        private float lastPress = -10f, over = FinishPlan.Never;
        private readonly float ready;

        public FinishGate(float readyAt) { ready = readyAt; }

        /// <summary>The show has ended, by itself or by a press.</summary>
        public bool Over => over < FinishPlan.Never;
        public bool Skipped { get; private set; }
        /// <summary>The buttons work.</summary>
        public bool Open { get; private set; }

        public void Step(float time, bool pressed)
        {
            if (pressed) lastPress = time;
            if (!Over)
            {
                if (time >= ready) over = time;
                else if (pressed && time >= Guard) { over = time; Skipped = true; }
                else return;
            }
            // Never in the frame of a press: the button would take it.
            if (!Open && !pressed && (time - lastPress >= Quiet || time - over >= LongestWait)) Open = true;
        }
    }
}
