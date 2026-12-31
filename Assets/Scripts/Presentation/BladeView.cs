using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>How the katana and the slash of a move share the picture. Old is 0.15, One a quieter try, Two the look of the game.</summary>
    public enum BladeLook { Old, One, Two }

    /// <summary>
    /// The slash tells you the move, the blade tells you the katana. Looks only: nothing here is read by the rules, and no time, reach or hit depends on it.
    /// </summary>
    public sealed class BladeView
    {
        /// <summary>For developers: the look the game starts with. Two is the one that was chosen.</summary>
        public const BladeLook InGame = BladeLook.Two;
        /// <summary>The look now. Only tests change it.</summary>
        public static BladeLook Look = InGame;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => Look = InGame;

        /// <summary>Null: as in 0.15.</summary>
        public static BladeView Now => Look == BladeLook.Old ? null : Look == BladeLook.One ? one : two;

        private static readonly BladeView one = new BladeView();
        private static readonly BladeView two = new BladeView { Length = 1.5f, Body = 1f, Fist = 16f, Order = FxOrder.Spark + 1, ArcPixels = 9f, ArcStrength = 1f, ArcSeconds = 0.13f, Gap = 6f, MarkStrength = 0.9f };

        // the blade, only while he strikes
        public float Length = 1.33f;
        /// <summary>Rows of its own colour that the blade gains. Back, edge, guard and grip stay as they are.</summary>
        public float Body;
        /// <summary>So many pixels round the grip Funky himself lies in front of hit sparks too, so that the sword never floats.</summary>
        public float Fist;
        /// <summary>The longer blade may end at most this many pixels behind the end of the hit.</summary>
        public float Beyond = 16f;
        public int Order = FxOrder.Slash + 2;
        // the slash of the move
        /// <summary>A sweep keeps this many pixels, counted from its outer edge.</summary>
        public float ArcPixels = 14f;
        public float ArcStrength = 1f, ArcSeconds = 0.17f;
        /// <summary>Free pixels between the blade and the slash.</summary>
        public float Gap = 4f;
        // the pose at the end
        public float HoldSeconds = 0.07f, GleamSeconds = 0.12f;
        // the mark behind him
        public float MarkScale = 0.5f, MarkStrength = 1f;
    }

    /// <summary>What the game has to know about the picture of a slash to let the blade lead it.</summary>
    public readonly struct SlashShape
    {
        /// <summary>Middle of the sweep in its picture, from the left and from the top.</summary>
        public readonly Vector2 Middle;
        /// <summary>Way round on the screen while he looks to the right: 1 with the clock, -1 against it, 0 no single sweep.</summary>
        public readonly int Way;
        public readonly bool Upside, Mark;

        private SlashShape(float x, float y, int way, bool upside = false, bool mark = false) { Middle = new Vector2(x, y); Way = way; Upside = upside; Mark = mark; }

        // Quick Draw is drawn from the sheath upwards, but its slash went down over his head: upside down it ends where the blade is.
        private static readonly Dictionary<string, SlashShape> known = new Dictionary<string, SlashShape>
        {
            [Vfx.SlashQuickDraw] = new SlashShape(58, 34, -1, true), [Vfx.SlashRakeA] = new SlashShape(24, 64, 1), [Vfx.SlashRakeB] = new SlashShape(24, 64, -1),
            [Vfx.SlashBananaBoogie] = new SlashShape(76, 80, 1),
        };

        public static SlashShape Of(string effect) => effect.StartsWith("mark_") ? new SlashShape(0, 0, 0, false, true) : known.TryGetValue(effect, out SlashShape shape) ? shape : default;
    }
}
