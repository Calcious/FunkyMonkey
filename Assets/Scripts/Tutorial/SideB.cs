using System.Collections.Generic;
using UnityEngine;
using FunkyMonkey.UI;

namespace FunkyMonkey
{
    /// <summary>The off-hand.</summary>
    public sealed class OtherHand : TutorialTrack
    {
        private bool emptied;
        private int left;

        public override string Name => "Other Hand";
        public override string[] Intro => new[] { "Side B. The good stuff.", "My left hand got bored. So now it throws things." };
        public override string Outro => "Both hands busy. Mama would be proud.";
        public override float StartX => 13f;

        protected override void Write()
        {
            int moves = OffHands.Find(OffHands.Kunai).MovesPerCharge;
            Add("Throw a kunai. {OffHand}", "This is your off-hand. It has its own button.", "Look at the dummy and press {OffHand}.");
            Add("Attack {Attack}, then throw in the middle of it. {OffHand}", "The combo just goes on.", "Press {Attack}, and while the sword is moving press {OffHand}.", 2);
            Add("Throw until the hand is empty. Then hit the dummy with the sword.", "Every " + moves + " moves that land give you one back.", "Press {OffHand} until nothing flies, then walk up and press {Attack}.",
                begin: () => { emptied = false; left = 99; }, check: Refilled).Linger = 1f;
        }

        public override void Setup() => Dummy.Show(true);

        private bool Refilled()
        {
            int now = Funky.OffHandCharges;
            if (now == 0) emptied = true;
            bool back = emptied && now > left;
            left = now;
            return back;
        }

        public override void OnThrow(bool duringMove) { if (Step == 0 || Step == 1 && duringMove) Count(); }
    }

    /// <summary>The Remix Attack.</summary>
    public sealed class TheBigOne : TutorialTrack
    {
        public const float Start = 0.65f;

        public override string Name => "The Big One";
        public override string[] Intro => new[] { "You have one big song of your own. Every rival has one too: beat them, and you may play it.", "This one belongs to a goat. I borrowed it. He knows. He is not happy." };
        public override string Outro => "And that was the quiet version.";
        public override float StartX => 16f;

        protected override void Write()
        {
            Add("Fill the Remix Meter, top left. {Attack}", "Every hit on a boss fills it. Getting hurt lowers it, until it is full.", "Keep the combos going until the meter glows. {Attack}", check: () => Funky.RemixMeter >= 1f);
            Add("It glows. Play your Remix Attack! {Remix}", "It never misses, however far away the boss is.", "The meter has to be full. Then press {Remix}.").Linger = 1.2f;
        }

        public override void Setup()
        {
            Dummy.Show(true);
            Tape.Lend(new[] { BossIds.MetalGoat }, remix: RemixAttacks.OfBoss(BossIds.MetalGoat).Id);
            Funky.FillRemixMeter(Start);
        }

        public override void OnRemix() { if (Step == 1) Count(); }
    }

    /// <summary>What moves build up: Volume, Tempo and Discord.</summary>
    public sealed class TurnItUp : TutorialTrack
    {
        public const int Loud = 5, Fast = 4;
        private static readonly string[] Bands = { BossIds.MetalGoat, BossIds.SynthHawk, BossIds.KurtCrowbain, BossIds.BassPeacock, BossIds.ElectroPopFlamingo };
        public static readonly string[]
            VolumeSet = { MoveIds.QuickDraw, MoveIds.Rake, MoveIds.WubWubWaltzRemix, MoveIds.FunkyCyclone, MoveIds.EarthshakerRemix },
            TempoSet = { MoveIds.LaserDrawRemix, MoveIds.NeonCrossRemix, MoveIds.AfterimageArrayRemix, MoveIds.StarSpinRemix, MoveIds.SupernovaFinaleRemix },
            DiscordSet = { MoveIds.RustCutRemix, MoveIds.FeedbackRemix, MoveIds.BrokenChordRemix, MoveIds.SteelTempestRemix, MoveIds.ApocalypseRemix };

        public override string Name => "Turn It Up";
        public override string[] Intro => new[] { "Some moves don't just hit. They build something up for the rest of the combo.", "I borrowed three bands for this. Please don't scratch them." };
        public override string Outro => "My neighbors love me. From far away.";
        public override float StartX => 16.2f;

        protected override void Write()
        {
            Add("Get " + Loud + " Volume, then play to the Closer. {Attack}", "Volume: every hit is louder and hurts more. See the number under your callouts.", "Play the whole combo right beside the dummy, without a break. {Attack}",
                begin: () => Tape.Lend(Bands, VolumeSet)).Linger = 1f;
            Add("New band. Get " + Fast + " Tempo, then play to the Closer. {Attack}", "Tempo: you attack faster and faster.", "Every hit has to land. Stand close and play the whole combo. {Attack}",
                begin: () => Tape.Lend(Bands, TempoSet)).Linger = 1f;
            Add("Last band. Play all five parts. {Attack}", "The Opener puts Discord on the boss. The Closer cashes it in for a huge hit.", "Play from the Opener to the Closer without a break. {Attack}",
                begin: () => Tape.Lend(Bands, DiscordSet)).Linger = 1.4f;
        }

        public override void Setup()
        {
            Dummy.Show(true);
            Tape.Lend(Bands, VolumeSet);
        }

        public override void OnAttack(string moveId, ComboSlot slot)
        {
            if (slot != ComboSlot.Closer) return;
            if (Step == 0 && Funky.Flow.Volume >= Loud || Step == 1 && Funky.Flow.Tempo >= Fast) Count();
        }

        public override void OnTrait(string moveId) { if (Step == 2 && moveId == MoveIds.ApocalypseRemix) Count(); }
    }

    /// <summary>The loadout: a new move, what it changes, and the dice.</summary>
    public sealed class MakeItYours : TutorialTrack
    {
        public const float DeckX = 4.6f;
        private bool looked, rolled;

        public override string Name => "Make It Yours";
        public override string[] Intro => new[] { "Every rival you beat teaches you five moves. Mix them any way you like.", "The goat lent us his. The tape deck puts them into your combo. In the Shrine, the altar does that." };
        public override string Outro => "That is not a combo. That is a statement.";
        public override float StartX => 7f;
        public override bool ShowsStagger => true;

        protected override void Write()
        {
            Add("Go to the tape deck and put in a goat move. {Interact}", "Your build bonuses change with every move.", "Stand at the arrow and press {Interact}. Choose a part, choose a Metal Goat move, then go back.",
                begin: () => { Room.ShowMarker(new Vector2(DeckX, 0f)); looked = false; }, check: () => looked && !Tape.Ui.Loadout.IsOpen && Goats() > 0);
            Add("Now play it to the Closer. {Attack}", "", "Walk back to the dummy and play a whole combo. {Attack}", begin: () => Room.HideMarker());
            Add("Back to the deck. Shuffle for a surprise. {Interact}", "Shuffle mixes a new combo from everything you know.", "Open the deck with {Interact}, press {Dice}, then go back.",
                begin: () => { Room.ShowMarker(new Vector2(DeckX, 0f)); rolled = false; }, check: () => rolled && !Tape.Ui.Loadout.IsOpen);
        }

        public override void Setup()
        {
            Dummy.Show(true);
            Dummy.Calm(118f);
            Tape.Lend(new[] { BossIds.MetalGoat });
        }

        private static int Goats()
        {
            int n = 0;
            foreach (string id in GameProgress.Loadout) if (MoveIds.BossOf(id) == BossIds.MetalGoat) n++;
            return n;
        }

        public override void OnInteract()
        {
            if (Step == 1 || Mathf.Abs(Funky.transform.position.x - DeckX) > 1.8f) return;
            looked = true;
            Tape.Ui.OpenLoadout(Step == 0 ? "Put in a Metal Goat move." : "Press {Dice} to shuffle.");
        }

        public override void OnAttack(string moveId, ComboSlot slot) { if (Step == 1 && slot == ComboSlot.Closer) Count(); }
        public override void OnDice() => rolled = true;
    }

    /// <summary>Three other Move Techs.</summary>
    public sealed class BorrowedSteps : TutorialTrack
    {
        private static readonly string[] Lenders = { BossIds.SynthHawk, BossIds.MetalGoat, BossIds.BassPeacock };

        public override string Name => "Borrowed Steps";
        public override string[] Intro => new[] { "Dodge is mine. But every rival has a step worth stealing.", "You wear one Move Tech at a time. Same button, very different manners." };
        public override string Outro => "Give them back. Eventually.";
        public override float StartX => 13f;

        protected override void Write()
        {
            Add("Phase Shift: hold {Move} and blink through the dummy. {Dash}", "Works in every direction, even straight up.", "Hold {Move} toward the dummy and press {Dash}.", 2, () => { Dummy.Swings = false; Tape.Lend(Lenders, tech: MoveTechIds.PhaseShift); });
            Add("Iron Guard: stand firm just before the mallet lands. {Dash}", "You feel almost nothing, and your next attack staggers far more.", "Stand next to the dummy. Press {Dash} when the red floor is almost full.",
                begin: () => { Tape.Lend(Lenders, tech: MoveTechIds.IronGuard); Dummy.Swings = true; });
            Add("Bass Drop: up, steer, and down with a bang. {Dash}", "Big steps need longer to come back. Watch the ring.", "Press {Dash} once and hold {Move} to steer.",
                begin: () => { Dummy.Swings = false; Dummy.Relax(); Tape.Lend(Lenders, tech: MoveTechIds.BassLeap); }).Linger = 1.4f;
        }

        public override void Setup()
        {
            Room.ShowRail(true);
            Dummy.Show(true);
            Tape.Lend(Lenders, tech: MoveTechIds.PhaseShift);
        }

        public override void OnMoveTech(string techId, bool outOfAttack) { if (Step == 0 && techId == MoveTechIds.PhaseShift) Count(); }
        public override void OnHit(in DamageInfo hit, HitOutcome outcome, bool onFunky) { if (Step == 1 && onFunky && outcome == HitOutcome.Guarded) Count(); }
        public override void OnTechStruck() { if (Step == 2) Count(); }
    }

    /// <summary>Relics, and what stands in the Shrine.</summary>
    public sealed class HouseTour : TutorialTrack
    {
        public const float Hurt = 45f;
        private static readonly string[] Words =
        {
            "Relics: something good, something bad, always on. You earn them.",
            "Arcade: fight a rival you have beaten again.",
            "Jukebox: choose the music.",
            "Closet: every rival leaves you an outfit. Each has a bonus.",
            "Glossary: explains every word that lights up. Also in the pause menu."
        };
        private const string Rack = "They hang on the big record wheel in the Shrine. Choose one there.";
        private readonly bool[] seen = new bool[TutorialRoom.Devices];
        private int standing;
        private float dwelt;
        private bool opened;

        public override string Name => "House Tour";
        public override string[] Intro => new[] { "This is my home, only smaller: the Funky Shrine. You come back here between fights.", "Wipe your feet." };
        public override string Outro => "Rent is one good song a month.";
        public override float StartX => 7.5f;

        protected override void Write()
        {
            Add("Take the relic from the shelf and wear it. {Interact}", "A relic gives you something and takes something.", "Stand at the arrow and press {Interact}. Choose Health Regen, then go back.",
                begin: () => { opened = false; Room.ShowMarker(new Vector2(TutorialRoom.DeviceX(0), 0.7f)); }, check: () => opened && !Tape.Ui.Relics.IsOpen && Wears);
            Add("Look at your health, top left.", "It comes back bit by bit. The price: you have a little less of it.", "Just wait and watch the bar.", 3,
                () => { Room.HideMarker(); Room.Light(0, true); Funky.Vitals.Spend(Hurt); }).Linger = 1.2f;
            Add("Now walk past the other four. {Move}", "Each one lights up and says what it does.", "Walk to the right and stop at everything that is still dark.", TutorialRoom.Devices - 1,
                () => { for (int i = 1; i < seen.Length; i++) seen[i] = false; standing = -1; }).Linger = 3f;
            Add("Now swing the goat's katana. {Attack}", "Every boss you beat leaves you a katana. Each has one bonus.", "Press {Attack} five times and watch the light on the blade.", 5,
                () => GameServices.WearKatana(KatanaIds.Goat)).Linger = 3f;
        }

        public override void Setup()
        {
            Room.ShowModel(true);
            Tape.Lend(new[] { BossIds.MetalGoat }, relics: new[] { RelicIds.Regeneration });
        }

        private static bool Wears => ((IList<string>)new List<string>(GameProgress.EquippedRelics)).Contains(RelicIds.Regeneration);

        public override void OnInteract()
        {
            if (Step != 0 || Mathf.Abs(Funky.transform.position.x - TutorialRoom.DeviceX(0)) > 1.3f) return;
            opened = true;
            Tape.Ui.OpenRelics("Wear Health Regen. Then go back.");
        }

        public override void OnRegenerated() { if (Step == 1) Count(); }

        public override void OnAttack(string moveId, ComboSlot slot) { if (Step == 3) Count(); }

        public override void Tick(float dt)
        {
            if (Step == 3 && Tape.Current.Done >= 3) Tape.Remark(Rack);
            if (Step != 2) return;
            int at = -1;
            for (int i = 0; i < seen.Length; i++) if (Mathf.Abs(Funky.transform.position.x - TutorialRoom.DeviceX(i)) < 0.9f) at = i;
            dwelt = at == standing ? dwelt + dt : 0f;
            standing = at;
            if (at < 0 || dwelt < 0.25f) return;
            Tape.Remark(Words[at]);
            Room.Light(at, true);
            if (at == 0 || seen[at]) return;
            seen[at] = true;
            Count();
        }
    }

    /// <summary>Everything together: a small duel in three acts, and a grade.</summary>
    public sealed class Showtime : TutorialTrack
    {
        public const float GateX = 26.3f, FunkyX = 9f, DummyX = 19f;
        private static readonly string[]
            Goals = { "Beat the Dummy Samurai! {Attack} {Dash} {Heal}", "Act two: it knows two new moves. {Attack} {Dash} {Heal}", "Last act: give it everything. {Remix} {OffHand} {Heal}" },
            Notes =
            {
                "Red on the floor? Step out or dodge. When it sweeps low, jump. Then hit back.",
                "It charges: jump or dodge. It hops: get away from the red spot.",
                "Keep away from the big spin. Afterward it is dizzy, and all yours."
            };

        public override string Name => "Showtime";
        public override string[] Intro => new[] { "Last song. You get everything: flasks, kunai, even the goat's solo.", "Behind that gate somebody has been practicing too." };
        public override string Outro => "";
        public override float StartX => 20f;
        public override bool ShowsStagger => true;
        public override TutorialHudMode Hud => TutorialHudMode.Hidden;

        /// <summary>What the act asks for.</summary>
        public static string Goal(int act) => Goals[Mathf.Clamp(act, 1, Goals.Length) - 1];
        public static string Note(int act) => Notes[Mathf.Clamp(act, 1, Notes.Length) - 1];

        protected override void Write()
        {
            Add("Open the gate. {Interact}", "", "Walk to the right, stand at the arrow and press {Interact}.", begin: () => Room.ShowMarker(new Vector2(GateX, 0f)));
            Add(Goals[0], Notes[0], "", begin: () => Tape.BeginDuel(), check: () => Tape.DuelWon).Linger = 0f;
        }

        public override void Setup()
        {
            Room.CloseGate();
            Tape.Lend(new[] { BossIds.MetalGoat }, remix: RemixAttacks.OfBoss(BossIds.MetalGoat).Id);
        }

        public override void OnInteract()
        {
            if (Step != 0 || Mathf.Abs(Funky.transform.position.x - GateX) > 1.8f) return;
            Room.HideMarker();
            Count();
        }
    }
}
