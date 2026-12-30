namespace FunkyMonkey.UI
{
    /// <summary>Where the small cream words of the HUD stand on white. There they get ink all around.</summary>
    public static class HudContrast
    {
        /// <summary>The white studio of act 5 is the only white place of the game.</summary>
        public static bool OnWhite(string bossId, int act) => bossId == BossIds.MainstreamMantis && act == MainstreamMantisBoss.CoverAct;
    }
}
