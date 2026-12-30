using System;

namespace FunkyMonkey
{
    /// <summary>How hard the blows of the bosses are on Funky's balance, of which he has 100. Provisional.</summary>
    public static class BossBlows
    {
        /// <summary>These stagger him at once when they land. Thrown things and shock waves are listed as "attack_kind".</summary>
        private static readonly string[] Floorers =
        {
            MetalGoatBoss.Apocalypse, MetalGoatBoss.StageDive,
            SynthHawkBoss.NeonDivebomb, SynthHawkBoss.FinalTransmission, SynthHawkBoss.FinalTransmission + "_beam",
            KurtCrowbainBoss.LastEncore, KurtCrowbainBoss.CarrionDrop,
            BassPeacockBoss.PeacockDrop, BassPeacockBoss.FreezeFrame,
            McBambooBoss.BarBreaker, McBambooBoss.FlowAnswer, McBambooBoss.FinalVerse,
            PunkRatBoss.Anarchy, PunkRatBoss.AnarchyCrash + "_crash", PunkRatBoss.Billboard + "_billboard",
            EmoOwlBoss.LastSong, EmoOwlBoss.BleedingMoon + "_arch", EmoOwlBoss.BleedingMoon + "_arcv",
            ElectroPopFlamingoBoss.SupernovaFinale,
            MainstreamMantisBoss.FinalCut, MainstreamMantisBoss.Pounce, MainstreamMantisBoss.CoverRat + "_crash", MainstreamMantisBoss.CoverOwl + "_arch", MainstreamMantisBoss.CoverOwl + "_arcv", MainstreamMantisBoss.StolenOrder[4]
        };

        /// <param name="scale">Only the last slam of a long finale floors him, not the blows before it.</param>
        public static bool Floors(string blowId, float scale = 1f) => (blowId != PunkRatBoss.Anarchy && blowId != EmoOwlBoss.LastSong && blowId != ElectroPopFlamingoBoss.SupernovaFinale && blowId != MainstreamMantisBoss.FinalCut || scale > 1.2f) && Array.IndexOf(Floorers, blowId) >= 0;

        public static float Stagger(string bossId, float damage, bool heavy)
        {
            // Metal is heavy and boom-bap lives on the kick; the rat only ever scratches.
            float weight = bossId == BossIds.MetalGoat || bossId == BossIds.McBamboo ? 2f : bossId == BossIds.PunkRat ? 1.25f : 1.5f;
            return damage * weight * (heavy ? 1.25f : 1f);
        }
    }
}
