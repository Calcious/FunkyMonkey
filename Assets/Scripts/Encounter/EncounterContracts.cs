namespace FunkyMonkey
{
    /// <summary>Implemented by progression. Called exactly once per won encounter, never for a loss or a quit.</summary>
    public interface IEncounterRewards
    {
        void RecordVictory(string bossId);
        /// <summary>How many other bosses are already beaten.</summary>
        int Rivals(string bossId);
    }

    /// <summary>Implemented by scene flow. Called once when the encounter is over.</summary>
    public interface ISceneExit
    {
        void ReturnToShrine();
    }
}
