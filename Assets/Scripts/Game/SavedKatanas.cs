using FunkyMonkey.UI;

namespace FunkyMonkey
{
    /// <summary>The katanas of the saved game.</summary>
    public sealed class SavedKatanas : KatanaShelf
    {
        public override string Worn => GameProgress.Katana;
        public override bool Owns(string id) => GameProgress.OwnsKatana(id);
        public override void Wear(string id) => GameServices.WearKatana(id);
        public override bool IsNew(string id) => GameProgress.KatanaIsNew(id);
        public override void Remember(string id) => GameProgress.RememberKatana(id);
    }
}
