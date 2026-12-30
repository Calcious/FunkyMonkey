using System.Collections.Generic;

namespace FunkyMonkey
{
    /// <summary>
    /// The flamingo's parade, as plain numbers: from the club, 0, to the hall of holograms, Length. A giant mirror ball rolls behind.
    /// Unlike the owl's bridge the way goes up and down: drums throw Funky over walls of screens, stars lift him to roads of glass,
    /// and confetti cannons shoot him over gaps that nobody could jump.
    /// All values are provisional; ParadeRulesTests keeps everything within reach.
    /// </summary>
    public static class ParadeLayout
    {
        public readonly struct Span
        {
            public readonly float From, To, Top;
            public Span(float from, float to, float top = 0f) { From = from; To = to; Top = top; }
            public float Width => To - From;
            /// <summary>A road of glass high up. One can jump through it from below.</summary>
            public bool High => Top > 0f;
        }

        public readonly struct Piece
        {
            public readonly BridgePieceKind Kind;
            /// <summary>The middle, half the width, the height of the top, and what a lift rises or a cannon throws.</summary>
            public readonly float At, Half, Top, Power;
            public Piece(BridgePieceKind kind, float at, float half, float top, float power = 0f) { Kind = kind; At = at; Half = half; Top = top; Power = power; }
        }

        /// <summary>Passage with four backdrop lengths of 45 and two ends of 5 that lie 3 over their places.</summary>
        public const float Length = 184f;
        public const int Tiles = 4;
        public const float ScreenTop = 2.75f, CannonPower = 25f, DrumPower = 21f;

        public static readonly IReadOnlyList<Span> Spans = new[]
        {
            new Span(0f, 12f), new Span(15f, 29f), new Span(32f, 40f), new Span(48.5f, 62.5f),
            new Span(69.5f, 79.5f, 3.4f), new Span(82f, 94f), new Span(99f, 109f, 4.2f),
            new Span(112f, 126f), new Span(139f, 149f, 4.2f), new Span(151.5f, 165.5f), new Span(174f, 184f)
        };

        public static readonly IReadOnlyList<Piece> Pieces = new[]
        {
            Drum(20.5f), Screen(23.3f), Cannon(39f),
            Lift(65.5f, 0f, 3f),
            Drum(85f), Screen(87.8f), Cannon(93f),
            Lift(129f, 0f, 3f), Lift(134.5f, 2.2f, 2.4f),
            Cannon(164.5f)
        };

        /// <summary>Her Star Spin: she leaps ahead to From and comes back when Funky is at At. Low is jumped, high wants him to stay down.</summary>
        public static readonly IReadOnlyList<ParadeSpin> Spins = new[]
        {
            new ParadeSpin { at = 51.5f, from = 61.5f }, new ParadeSpin { at = 115.5f, from = 125f, high = true }, new ParadeSpin { at = 154.5f, from = 163f }
        };

        private static Piece Drum(float at) => new Piece(BridgePieceKind.Drum, at, 0.75f, 0f, DrumPower);
        private static Piece Screen(float at) => new Piece(BridgePieceKind.Wall, at, 0.75f, ScreenTop);
        private static Piece Cannon(float at) => new Piece(BridgePieceKind.Cannon, at, 1f, 0f, CannonPower);
        private static Piece Lift(float at, float top, float rise) => new Piece(BridgePieceKind.Lift, at, 1.5f, top, rise);
    }
}
