using FunkyMonkey;
using System.Linq;
using NUnit.Framework;

namespace FunkyMonkey.Tests
{
    public class ComboTests
    {
        private MoveLibrary library;

        [SetUp] public void SetUp() => library = MoveLibrary.CreateStarting();

        [Test]
        public void EveryMoveIsValid()
        {
            Assert.AreEqual(MoveIds.All.Length + MoveIds.Routines.Length, library.moves.Count);
            foreach (MoveDefinition move in library.moves) Assert.IsTrue(move.Validate(out string error), error);
        }

        [Test]
        public void MetalGoatTeachesOneMovePerSlot()
        {
            var goat = new ComboLoadout { moveIds = (string[])MoveIds.MetalGoat.Clone() };
            Assert.IsTrue(goat.Validate(library, out string error), error);
            foreach (string id in MoveIds.MetalGoat) Assert.AreEqual(BossIds.MetalGoat, MoveIds.BossOf(id));
            foreach (string id in MoveIds.Starting) Assert.IsNull(MoveIds.BossOf(id));
            Assert.AreEqual(BossIds.MetalGoat, MoveIds.BossOf(MoveTechIds.IronGuard));
            Assert.IsNull(MoveIds.BossOf(MoveTechIds.Dodge));

            var hawk = new ComboLoadout { moveIds = (string[])MoveIds.SynthHawk.Clone() };
            Assert.IsTrue(hawk.Validate(library, out error), error);
            foreach (string id in MoveIds.SynthHawk) Assert.AreEqual(BossIds.SynthHawk, MoveIds.BossOf(id));
            Assert.AreEqual(BossIds.SynthHawk, MoveIds.BossOf(MoveTechIds.PhaseShift));
            var crow = new ComboLoadout { moveIds = (string[])MoveIds.KurtCrowbain.Clone() };
            Assert.IsTrue(crow.Validate(library, out error), error);
            foreach (string id in MoveIds.KurtCrowbain) Assert.AreEqual(BossIds.KurtCrowbain, MoveIds.BossOf(id));
            Assert.AreEqual(BossIds.KurtCrowbain, MoveIds.BossOf(MoveTechIds.ShoulderRush));
            var bird = new ComboLoadout { moveIds = (string[])MoveIds.BassPeacock.Clone() };
            Assert.IsTrue(bird.Validate(library, out error), error);
            foreach (string id in MoveIds.BassPeacock) Assert.AreEqual(BossIds.BassPeacock, MoveIds.BossOf(id));
            Assert.AreEqual(BossIds.BassPeacock, MoveIds.BossOf(MoveTechIds.BassLeap));
            var panda = new ComboLoadout { moveIds = (string[])MoveIds.McBamboo.Clone() };
            Assert.IsTrue(panda.Validate(library, out error), error);
            foreach (string id in MoveIds.McBamboo) Assert.AreEqual(BossIds.McBamboo, MoveIds.BossOf(id));
            foreach (string id in library.Find(MoveIds.FreestyleRemix).routines) { Assert.IsNotNull(library.Find(id), id); Assert.AreEqual(MoveIds.FreestyleRemix, MoveIds.Shown(id)); CollectionAssert.DoesNotContain(MoveIds.All, id); }
            Assert.AreEqual(BossIds.McBamboo, MoveIds.BossOf(MoveTechIds.Parry));
            var rat = new ComboLoadout { moveIds = (string[])MoveIds.PunkRat.Clone() };
            Assert.IsTrue(rat.Validate(library, out error), error);
            foreach (string id in MoveIds.PunkRat) Assert.AreEqual(BossIds.PunkRat, MoveIds.BossOf(id));
            Assert.AreEqual(BossIds.PunkRat, MoveIds.BossOf(MoveTechIds.Scurry));
        }

        [Test]
        public void ThePeacockSetIsBuiltUpsideDown()
        {
            float Length(string id) { MoveDefinition m = library.Find(id); return m.startup + m.active + m.recovery; }
            Assert.AreEqual(MoveIds.BassPeacock.Max(id => Length(id)), Length(MoveIds.BassDropRemix), 1e-4f, "the build-up is the longest move");
            Assert.AreEqual(MoveIds.BassPeacock.Min(id => Length(id)), Length(MoveIds.EarthshakerRemix), 1e-4f, "the drop is the shortest");

            var mixed = new ComboLoadout();
            mixed[ComboSlot.Chorus] = MoveIds.ForgeHammerRemix;
            Assert.IsTrue(mixed.Validate(library, out _), "Moves from different bosses mix freely");
        }

        [Test]
        public void DefaultLoadoutIsStartingMovesAndValid()
        {
            var loadout = new ComboLoadout();
            Assert.IsTrue(loadout.Validate(library, out string error), error);
            CollectionAssert.AreEqual(MoveIds.Starting, loadout.moveIds);
            loadout[ComboSlot.Opener] = "changed";
            Assert.AreEqual(MoveIds.QuickDraw, MoveIds.Starting[0], "The shared default must not change");
        }

        [Test]
        public void InvalidLoadoutsAreRejected()
        {
            Assert.IsFalse(new ComboLoadout { moveIds = null }.Validate(library, out _));
            Assert.IsFalse(new ComboLoadout { moveIds = new[] { MoveIds.QuickDraw } }.Validate(library, out _));
            Assert.IsFalse(new ComboLoadout().Validate(null, out _));

            var unknown = new ComboLoadout();
            unknown[ComboSlot.Solo] = "nope";
            Assert.IsFalse(unknown.Validate(library, out _));

            var wrongSlot = new ComboLoadout();
            wrongSlot[ComboSlot.Opener] = MoveIds.Execution;
            Assert.IsFalse(wrongSlot.Validate(library, out _));
        }

        [Test]
        public void SequenceRunsInOrderAndWraps()
        {
            var sequencer = new ComboSequencer();
            for (int i = 0; i < 5; i++) Assert.AreEqual((ComboSlot)i, sequencer.Advance());
            Assert.AreEqual(ComboSlot.Opener, sequencer.Next);
        }

        [Test]
        public void SequenceResetsOnlyAfterTheWindow()
        {
            var sequencer = new ComboSequencer();
            sequencer.Advance();
            sequencer.OpenWindow(0.5f);
            sequencer.Tick(0.4f);
            Assert.AreEqual(ComboSlot.Groove, sequencer.Next);
            sequencer.Tick(0.2f);
            Assert.AreEqual(ComboSlot.Opener, sequencer.Next);
        }
    }
}
