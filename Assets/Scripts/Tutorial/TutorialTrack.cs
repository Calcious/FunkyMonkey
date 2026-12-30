using System;
using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>
    /// One thing to do. The goal is a single short line. Buttons stand in it as {Jump}, {Attack} and so on (see PromptAction)
    /// and are drawn as the button of the device in use.
    /// </summary>
    public sealed class TutorialStep
    {
        public readonly string Goal;
        /// <summary>A second line that says why, or what to watch. May be empty.</summary>
        public string Note = "";
        /// <summary>More precise help for somebody who has been trying for a while.</summary>
        public string Hint = "";
        /// <summary>How often it has to be done.</summary>
        public int Need = 1;
        /// <summary>Seconds it stays after the last time, for something that has to be seen or read.</summary>
        public float Linger = 0.7f;
        /// <summary>Runs when the step begins, and again when it starts over.</summary>
        public Action Begin;
        /// <summary>Asked all the time. True counts once.</summary>
        public Func<bool> Check;
        public int Done { get; private set; }
        public bool Finished => Done >= Need;

        public TutorialStep(string goal) => Goal = goal;
        public void Count() { if (!Finished) Done++; }
        public void Reset() => Done = 0;
    }

    public enum TutorialHudMode { Hidden, Fighter, Duel }

    /// <summary>
    /// One track of the tape: what it lends, how the room looks, what Funky says, and the things to do.
    /// The director runs it and tells it what happens. Whatever a track changes, the director puts back.
    /// </summary>
    public abstract class TutorialTrack
    {
        public abstract string Name { get; }
        /// <summary>At most two short lines before the player may act.</summary>
        public abstract string[] Intro { get; }
        /// <summary>One dry word when it is done.</summary>
        public abstract string Outro { get; }
        /// <summary>Where Funky stands when it begins.</summary>
        public virtual float StartX => 14f;
        public virtual TutorialHudMode Hud => TutorialHudMode.Fighter;
        /// <summary>The stagger bar is only up once it has been explained.</summary>
        public virtual bool ShowsStagger => false;
        public readonly List<TutorialStep> Steps = new List<TutorialStep>();

        protected TutorialDirector Tape { get; private set; }
        protected PlayerController Funky => Tape.Player;
        protected TutorialDummy Dummy => Tape.Dummy;
        protected TutorialRoom Room => Tape.Room;
        protected int Step => Tape.StepIndex;

        public void Attach(TutorialDirector director) { Tape = director; if (Steps.Count == 0) Write(); }

        /// <summary>Writes the steps.</summary>
        protected abstract void Write();
        /// <summary>Builds the room and lends what the track needs.</summary>
        public abstract void Setup();
        /// <summary>He was about to fall and the tape was rewound. The current step begins again after this.</summary>
        public virtual void Rewound() { }

        protected TutorialStep Add(string goal, string note = "", string hint = "", int need = 1, Action begin = null, Func<bool> check = null)
        {
            var step = new TutorialStep(goal) { Note = note, Hint = hint, Need = need, Begin = begin, Check = check };
            Steps.Add(step);
            return step;
        }

        protected void Count() => Tape.Count();

        // What happens, as it happens. Only called while the player is at it.
        public virtual void Tick(float dt) { }
        public virtual void OnAttack(string moveId, ComboSlot slot) { }
        /// <param name="outOfAttack">He was in the middle of a move.</param>
        public virtual void OnMoveTech(string techId, bool outOfAttack) { }
        public virtual void OnThrow(bool duringMove) { }
        public virtual void OnHit(in DamageInfo hit, HitOutcome outcome, bool onFunky) { }
        /// <summary>The dummy's swing is over: whether Funky had been in its reach when it began, and whether it touched him in any way.</summary>
        public virtual void OnSwingOver(bool wasNear, bool touched) { }
        public virtual void OnDummyStaggered() { }
        public virtual void OnFunkyStaggered() { }
        public virtual void OnWallJump() { }
        public virtual void OnRemix() { }
        public virtual void OnTrait(string moveId) { }
        public virtual void OnRegenerated() { }
        public virtual void OnTechStruck() { }
        public virtual void OnInteract() { }
        public virtual void OnDice() { }
    }

    /// <summary>The tape. Side A is what everybody needs, side B what makes it fun.</summary>
    public static class TutorialTape
    {
        public const int SideA = 5;

        public static TutorialTrack[] Record() => new TutorialTrack[]
        {
            new WalkTheWalk(), new FivePartHarmony(), new NotTheFace(), new Refreshments(), new OffBalance(),
            new OtherHand(), new TheBigOne(), new TurnItUp(), new MakeItYours(), new BorrowedSteps(), new HouseTour(), new Showtime()
        };

        /// <summary>"A1" to "A5", then "B1" to "B7".</summary>
        public static string Label(int index) => index < SideA ? "A" + (index + 1) : "B" + (index - SideA + 1);
    }
}
