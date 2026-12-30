using UnityEngine;

namespace FunkyMonkey.EditorTools
{
    /// <summary>Puts the chart of act 6 into its arena. In the scene: boss.chart = MantisChartBuilder.Build(chartArea);</summary>
    public static class MantisChartBuilder
    {
        private const string Folder = "Assets/Art/Environments/main_chart/";
        private const int Ranks = MantisChartRules.Columns;

        public static MantisChart Build(EnvironmentBuilder area) => Build(area.Root.transform, area.At(Vector2.zero));

        /// <param name="origin">Left end of the arena, on the floor.</param>
        public static MantisChart Build(Transform parent, Vector2 origin) => MantisChart.Assemble(parent, origin, Art());

        public static MantisChartArt Art() => new MantisChartArt
        {
            body = Strip("bar_body", Ranks, 96, 32, 1f),
            cap = Strip("bar_cap", Ranks, 96, 40, 0.8f),        // the standing line is eight pixels below the top
            capLit = Strip("bar_cap_lit", Ranks, 96, 40, 0.8f),
            capLitDown = Strip("bar_cap_lit_down", Ranks, 96, 40, 0.8f),
            plate = Strip("plate", Ranks, 48, 48, 0.5f),
            marker = Strip("marker", 8, 32, 32, 0.5f)
        };

        private static Sprite[] Strip(string file, int frames, int width, int height, float pivotY) =>
            CharacterArtImporter.SliceStrip(Folder + file + ".png", frames, width, height, new Vector2(0.5f, pivotY));
    }
}
