using System.Collections.Generic;

namespace FunkyMonkey
{
    public enum BridgePieceKind
    {
        /// <summary>A piece of the way itself. It falls when the collapse reaches it.</summary>
        Slab,
        /// <summary>A loose stone over a gap. It holds for a moment once Funky stands on it.</summary>
        Crumble,
        /// <summary>A broken pier across the way: climb over it.</summary>
        Wall,
        /// <summary>A fallen flying arch: run under it, or take the high road over it.</summary>
        Arch,
        /// <summary>A heavy censer on a long chain that swings across the way.</summary>
        Censer,
        /// <summary>Parade: a confetti cannon at an edge. It shoots Funky over a gap nobody could jump.</summary>
        Cannon,
        /// <summary>Parade: a drum that throws him up.</summary>
        Drum,
        /// <summary>Parade: a star that rises with him as soon as he stands on it.</summary>
        Lift
    }

    /// <summary>
    /// The course over the owl's bridge, as plain numbers. Distances run from 0, the broken edge of the nave, to Length, the edge
    /// of the spire. Four parts: gaps and a low wall; loose stones, a censer and an arch; stones that climb, then wall and censer
    /// together; loose stones at two heights, an arch and the widest gap. Each part ends on a long quiet slab where the owl dives.
    /// All values are provisional; BridgeRulesTests keeps every jump within reach.
    /// </summary>
    public static class BridgeLayout
    {
        public readonly struct Span
        {
            public readonly float From, To;
            public Span(float from, float to) { From = from; To = to; }
            public float Width => To - From;
        }

        public readonly struct Piece
        {
            public readonly BridgePieceKind Kind;
            /// <summary>The middle, half the width, and the height of the top. For a censer Top is the share of its swing it starts at.</summary>
            public readonly float At, Half, Top;
            public Piece(BridgePieceKind kind, float at, float half, float top) { Kind = kind; At = at; Half = half; Top = top; }
        }

        /// <summary>Passage with four backdrop lengths of 45 and two ends of 5 that lie 3 over their places.</summary>
        public const float Length = 184f, TileLength = 45f;
        public const int Tiles = 4;
        /// <summary>One falling piece of the way.</summary>
        public const float SlabTile = 2f;
        /// <summary>How far past the edge of a span Funky is set down.</summary>
        public const float SafeInset = 1.4f;
        public const float ArchBottom = 2.1f, ArchTop = 3.1f, LowWall = 1.3f, HighWall = 2.2f;

        /// <summary>Solid ground at the height of the floor. Each is a safe place to be set down on.</summary>
        public static readonly IReadOnlyList<Span> Spans = new[]
        {
            new Span(0f, 14f), new Span(16.5f, 24.5f), new Span(27.5f, 39.5f), new Span(49f, 61f),
            new Span(64.25f, 78.25f), new Span(81.5f, 93.5f), new Span(98.25f, 110.25f),
            new Span(124f, 138f), new Span(141.5f, 153.5f),
            new Span(162.75f, 170.75f), new Span(176f, 184f)
        };

        public static readonly IReadOnlyList<Piece> Pieces = new[]
        {
            new Piece(BridgePieceKind.Wall, 33.5f, 0.75f, LowWall),
            Stone(42.25f, 0f), Stone(46.25f, 0f),
            new Piece(BridgePieceKind.Censer, 72f, 0.5f, 0.1f),
            new Piece(BridgePieceKind.Arch, 88f, 2.5f, ArchTop),
            Stone(113f, 0.8f), Stone(117f, 1.8f), Stone(121f, 1f),
            new Piece(BridgePieceKind.Wall, 127.6f, 0.75f, HighWall),
            new Piece(BridgePieceKind.Censer, 134.9f, 0.5f, 0f),
            Stone(156.25f, 0f), Stone(160f, 0.9f),
            new Piece(BridgePieceKind.Arch, 167f, 2.5f, ArchTop)
        };

        /// <summary>Where Funky is when the owl shows the glint. Always with free ground before and after.</summary>
        public static readonly IReadOnlyList<float> Dives = new[] { 53f, 102.5f, 145.5f, 178.5f };

        private static Piece Stone(float at, float top) => new Piece(BridgePieceKind.Crumble, at, 1.25f, top);
    }
}
