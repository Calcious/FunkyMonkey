using System.Collections.Generic;

namespace FunkyMonkey
{
    /// <summary>
    /// The pressing plant of act 3, as plain numbers: from the stage of the awards, 0, to the loading dock, Length. Everything runs against
    /// Funky. Belts push him back under presses that stamp on the beat, trays come toward him over the pits, records roll and drop.
    /// All values are provisional; PlantRulesTests keeps everything within reach.
    /// </summary>
    public static class PlantLayout
    {
        public readonly struct Span
        {
            public readonly float From, To;
            public readonly bool Belt;
            public Span(float from, float to, bool belt = false) { From = from; To = to; Belt = belt; }
            public float Width => To - From;
        }

        public readonly struct Press
        {
            /// <summary>The middle, and the beat of the four on which it stamps.</summary>
            public readonly float At, Beat;
            public Press(float at, float beat) { At = at; Beat = beat; }
        }

        /// <summary>Trays on a chain that come toward him over a pit, high and low in turn.</summary>
        public readonly struct Line
        {
            public readonly float From, To, Low, High;
            public Line(float from, float to, float low, float high) { From = from; To = to; Low = low; High = high; }
        }

        /// <summary>A record that starts to roll toward him from From when he is at At.</summary>
        public readonly struct Roll
        {
            public readonly float At, From;
            public Roll(float at, float from) { At = at; From = from; }
        }

        /// <summary>Passage with four lengths of backdrop and two ends of 5 that lie 3 over their places.</summary>
        public const float Length = 168f, TileLength = 41f;
        public const int Tiles = 4;
        /// <summary>Speed of the belts, against the way.</summary>
        public const float Push = 2f;
        /// <summary>The song of the act has 157 beats a minute. Every press stamps once in four of them.</summary>
        public const float Beat = 60f / 157f;
        public const int Bar = 4;
        public const float PressHalf = 1.5f, DuctBottom = 2.1f, DuctTop = 3.1f;

        public static readonly IReadOnlyList<Span> Spans = new[]
        {
            new Span(0f, 10f), new Span(10f, 36f, true),
            new Span(39.5f, 57.5f),
            new Span(71.5f, 81.5f), new Span(81.5f, 111.5f, true),
            new Span(114.5f, 130.5f),
            new Span(148f, 162f, true), new Span(162f, 168f)
        };

        public static readonly IReadOnlyList<Press> Presses = new[]
        {
            new Press(17f, 0f), new Press(27f, 1f),
            new Press(95f, 0f), new Press(100.5f, 3f), new Press(106f, 2f),
            new Press(152.8f, 0f), new Press(158.3f, 3f)
        };

        public static readonly IReadOnlyList<Line> Lines = new[] { new Line(57.5f, 71.5f, 0.5f, 1.3f), new Line(130.5f, 148f, 0.6f, 2f) };

        public static readonly IReadOnlyList<Roll> Rolls = new[] { new Roll(83f, 98f), new Roll(115f, 130f) };

        /// <summary>Three records drop on the next beats when he is at the first number. Whoever just runs meets every one of them.</summary>
        public static readonly IReadOnlyList<float> Drops = new[] { 42f };

        /// <summary>Where Funky is when Mantis has had enough and strikes himself. Always over quiet ground.</summary>
        public static readonly IReadOnlyList<float> Strikes = new[] { 72.8f, 162.5f };

        public static readonly IReadOnlyList<BridgeLayout.Piece> Obstacles = new[]
        {
            new BridgeLayout.Piece(BridgePieceKind.Wall, 55.2f, 0.75f, BridgeLayout.LowWall), new BridgeLayout.Piece(BridgePieceKind.Arch, 127f, 2.5f, DuctTop)
        };

        /// <summary>Where he is set down after a mistake: never under a press.</summary>
        public static readonly IReadOnlyList<float> Rests = new[] { 1.4f, 12f, 22f, 31.5f, 41f, 73f, 83f, 91f, 97.8f, 103.3f, 109f, 116f, 149.6f, 155.6f, 163.4f };
    }
}
