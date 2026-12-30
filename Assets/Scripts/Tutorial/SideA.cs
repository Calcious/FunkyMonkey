using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>Moving: run, both jumps, dropping through, walls.</summary>
    public sealed class WalkTheWalk : TutorialTrack
    {
        public const float MarkerX = 9f, WallX = 23f;
        public static readonly Vector2 Low = new Vector2(12f, 2.5f), High = new Vector2(16.5f, 6.3f), Cassette = new Vector2(19.4f, 4.6f);
        private const float HalfPlatform = 2.4f;
        private bool wasHigh;

        public override string Name => "Walk the Walk";
        public override string[] Intro => new[] { "Welcome to the rehearsal room. This is my mix tape. Everything in here is borrowed, so go easy on it.", "First song: feet." };
        public override string Outro => "You can walk. That's half the look.";
        public override float StartX => 5f;
        public override TutorialHudMode Hud => TutorialHudMode.Hidden;

        protected override void Write()
        {
            Add("Walk to the arrow. {Move}", "", "Hold {Move} to the right until you stand under the arrow.",
                begin: () => Room.ShowMarker(new Vector2(MarkerX, 0f)), check: () => Funky.IsGrounded && Mathf.Abs(X - MarkerX) < 0.8f);
            Add("Jump onto the low platform. {Jump}", "You can jump up through it from below.", "Walk under the platform, then press {Jump}. Hold it to jump higher.",
                begin: () => Room.ShowMarker(Low), check: () => On(Low));
            Add("Now the high one: {Jump} and {Jump} again in the air.", "You always have a second jump.", "From the low platform: {Jump}, then {Jump} again at the very top. Steer right.",
                begin: () => Room.ShowMarker(High), check: () => On(High));
            Add("Drop down through it. {Down}", "", "Stand on the high platform and press {Down}. No jump needed.",
                begin: () => { wasHigh = false; Room.HideMarker(); }, check: Dropped);
            Add("Jump at the tall stack of cases and keep holding toward it. {Jump}", "In the air, you grab any wall. This one will do.", "Stand close, hold {Jump} for a high jump, and hold {Move} toward the cases.",
                begin: () => Room.ShowMarker(new Vector2(WallX - 1.7f, 0f)), check: () => Funky.State == PlayerState.OnWall);
            Add("Jump off the wall. {Jump}", "You leap away from it on your own.", "Hang on the wall first, then press {Jump}. You slide down slowly, so there is time.", 2,
                begin: () => Room.HideMarker());
            Add("Grab the tape. {Jump}", "Any way you like.", "Stand under the tape, press {Jump}, then {Jump} again at the top.",
                begin: () => Room.ShowCassette(Cassette), check: Taken);
        }

        public override void Setup() => Room.SetCourse(Low, High, WallX);

        private float X => Funky.transform.position.x;
        private float Y => Funky.transform.position.y;
        private bool On(Vector2 platform) => Funky.IsGrounded && Mathf.Abs(X - platform.x) < HalfPlatform && Mathf.Abs(Y - platform.y) < 0.3f;

        private bool Dropped()
        {
            if (On(High)) { wasHigh = true; return false; }
            bool below = wasHigh && Mathf.Abs(X - High.x) < HalfPlatform && Y < High.y - 0.4f;
            if (Funky.IsGrounded) wasHigh = false;   // he walked off the edge: up again
            return below;
        }

        private bool Taken()
        {
            if (Mathf.Abs(X - Cassette.x) > 0.95f || Cassette.y < Y - 0.4f || Cassette.y > Y + 2f) return false;
            Room.TakeCassette();
            return true;
        }

        public override void OnWallJump() { if (Step == 5) Count(); }
    }

    /// <summary>The combo: one button, five moves.</summary>
    public sealed class FivePartHarmony : TutorialTrack
    {
        private ComboSlot last;
        private bool playing;
        private int inARow;

        public override string Name => "Five-Part Harmony";
        public override string[] Intro => new[] { "One button, five moves. That's the whole secret.", "Every part has a name. Watch them light up at the bottom." };
        public override string Outro => "Sounds like a band already.";
        public override float StartX => 16.2f;

        protected override void Write()
        {
            Add("Press {Attack} five times, all the way to the Closer.", "The parts light up below as you play them.", "Stand next to the dummy and keep pressing {Attack}. Do not wait between presses.", 2, () => inARow = 0);
            Add("Now just hold {Attack}. The combo plays on.", "You can turn this on for good in the Options.", "Press {Attack} and do not let go until the Closer.",
                begin: () => { inARow = 0; Funky.HoldToAttack = true; });
            Add("Attack twice. {Attack} Wait a moment. Attack again. {Attack}", "Wait too long and the combo starts over at the Opener.", "Press {Attack} twice, count to two, then press it once more.",
                begin: () => { playing = false; Funky.HoldToAttack = Tape.UsualHold; });
        }

        public override void Setup() => Dummy.Show(true);

        public override void OnAttack(string moveId, ComboSlot slot)
        {
            bool startedOver = playing && slot == ComboSlot.Opener && last != ComboSlot.Closer;
            inARow = slot == ComboSlot.Opener ? 1 : (int)slot == (int)last + 1 ? inARow + 1 : 0;
            last = slot;
            playing = true;
            if (Step < 2 && slot == ComboSlot.Closer && inARow >= MoveIds.Starting.Length) Count();
            else if (Step == 2 && startedOver) Count();
        }
    }

    /// <summary>Reading a warning and not being there.</summary>
    public sealed class NotTheFace : TutorialTrack
    {
        public override string Name => "Not the Face";
        public override string[] Intro => new[] { "This one hits back. With foam. Only your pride is at risk.", "The floor turns red where a hit will land. It fills up, then it falls." };
        public override string Outro => "Pretty. Very pretty.";
        public override float StartX => 12f;

        protected override void Write()
        {
            Add("Walk up to the dummy. When the floor turns red, step out of it. {Move}", "", "Wait right next to the dummy until it lifts the mallet, then run to the left. {Move}", begin: Fight);
            Add("Now dodge right through the mallet. {Dash}", "Dodge is your Move Tech. Nothing can touch you during it.", "Stay close. Press {Dash} at the moment the red floor is full.", 2, Fight);
            Add("Attack {Attack}, then dodge out of it. {Dash}", "You never have to wait for a move to end.", "Press {Attack}, and while the sword is still moving press {Dash}.", 2, Rest);
            Add("Dodge twice and watch the small ring beside Funky. {Dash}", "It fills up. When it closes, your Move Tech is ready again.", "Press {Dash}, wait for the ring to close, press {Dash} again.", 2, Rest).Linger = 1f;
        }

        private void Fight() => Dummy.Swings = true;
        private void Rest() { Dummy.Swings = false; Dummy.Relax(); }

        public override void Setup()
        {
            Room.ShowRail(true);
            Dummy.Show(true);
        }

        public override void OnSwingOver(bool wasNear, bool touched) { if (Step == 0 && wasNear && !touched) Count(); }

        public override void OnHit(in DamageInfo hit, HitOutcome outcome, bool onFunky)
        {
            if (Step == 1 && onFunky && outcome == HitOutcome.Evaded && Tape.FirstTouchOfSwing) Count();
        }

        public override void OnMoveTech(string techId, bool outOfAttack)
        {
            if (Step == 2 && outOfAttack || Step == 3) Count();
        }
    }

    /// <summary>Health and flasks.</summary>
    public sealed class Refreshments : TutorialTrack
    {
        public const float Hurt = 60f;
        private int before;

        public override string Name => "Refreshments";
        public override string[] Intro => new[] { "Top left: your health. Next to it, a Funky Flask. The recipe stays in the family.", "Let me just take some health away. Nothing personal." };
        public override string Outro => "Same again, bartender.";

        protected override void Write()
        {
            Add("Drink the flask. {Heal}", "Stand still for it. A hit would spill the drink.", "Stand on the floor, let go of everything else and press {Heal}.",
                begin: () => { Funky.Vitals.RefillForEncounter(); Funky.Vitals.Spend(Hurt); before = Funky.Vitals.Flasks; }, check: () => Funky.Vitals.Flasks < before);
            Add("Empty! Hit the dummy until the flask is full again. {Attack}", "A fight gives you " + Tape.UsualFlasks + " flasks. Hits on the boss win the last one back.",
                "Whole combos fill it fastest. Watch the flask fill up. {Attack}", begin: () => { Dummy.CountsAsBoss = true; before = Funky.Vitals.Flasks; }, check: () => Funky.Vitals.Flasks > before).Linger = 1.4f;
        }

        public override void Setup()
        {
            Dummy.Show(true);
            Funky.Vitals.maxFlasks = 1;
            Funky.Vitals.RefillForEncounter();
        }
    }

    /// <summary>The dummy's balance, and Funky's own.</summary>
    public sealed class OffBalance : TutorialTrack
    {
        public const float DummyBalance = 60f, FunkyBalance = 30f;
        private int blows;
        private string lastBlow;

        public override string Name => "Off Balance";
        public override string[] Intro => new[] { "Everybody has a balance. Take it away, and they just stand there and sway." };
        public override string Outro => "Remember that feeling. Then give it to others.";
        public override bool ShowsStagger => true;
        public override float StartX => 16.2f;

        protected override void Write()
        {
            Add("Fill the Stagger bar, top right. {Attack}", "Every hit adds a little. Heavy moves add more.", "Keep the combos going. The bar drains when you stop. {Attack}");
            Add("It is staggered! Hit it while it sways. {Attack}", "It cannot fight back now. Best time for your big moves.", "Fill the Stagger bar once more, then hit on without a break. {Attack}", 5);
            Add("Now yours: let the mallet hit you until you lose your Balance.", "See the marks beside your health? When all are lit, you are staggered.", "Just stand next to the dummy and do nothing. It happens to the best.",
                begin: () =>
                {
                    Dummy.Calm();
                    Dummy.Relax();
                    Dummy.Swings = true;
                    Funky.Vitals.balanceMax = FunkyBalance;
                    Funky.Vitals.balanceRecovery = 0f;
                }).Linger = 1.8f;
        }

        public override void Setup()
        {
            Room.ShowRail(true);
            Dummy.Show(true);
            Dummy.Calm(DummyBalance);
        }

        public override void OnDummyStaggered() { if (Step == 0) Count(); }

        public override void OnHit(in DamageInfo hit, HitOutcome outcome, bool onFunky)
        {
            if (Step == 1 && !onFunky && hit.OnStaggered && outcome == HitOutcome.Hit) Count();
        }

        public override void OnFunkyStaggered()
        {
            if (Step != 2) return;
            Dummy.Swings = false;
            Count();
        }
    }
}
