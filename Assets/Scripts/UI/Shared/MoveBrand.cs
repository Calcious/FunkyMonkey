using System;

namespace FunkyMonkey.UI
{
    /// <summary>
    /// Who a move or Move Tech belongs to: one color and one emblem, the same everywhere in the interface.
    /// Moves that no boss taught are Funky's own. Engine-free, so UiForge draws its mocks from it too.
    /// </summary>
    public sealed class MoveBrand
    {
        private const int Ink = 0x0B1418, Cream = 0xF3E3C3, FunkyColor = 0xF0227A;
        private const double Readable = 4.5, ReadableWithShadow = 3.0;

        public static readonly MoveBrand Funky = new MoveBrand(null, "Funky", "brand_funky_15", FunkyColor, 0);
        /// <summary>His true style: still his own, with an emblem that says which of the two sets it is.</summary>
        public static readonly MoveBrand True = new MoveBrand(null, "Funky", "icon_funky_true_15", FunkyColor, 0, MoveIds.TrueStyle);
        private static readonly BossCard[] Teachers = new System.Collections.Generic.List<BossCard>(BossCatalog.Bosses) { BossCatalog.Mantis }.ToArray();
        private static readonly MoveBrand[] Bosses = Array.ConvertAll(Teachers, b => new MoveBrand(b.Id, b.ShortName, b.Icon + "_15", b.Color, Array.IndexOf(Teachers, b) + 1));

        /// <summary>Null for Funky's own moves.</summary>
        public readonly string BossId;
        /// <summary>What MoveIds.SetOf, OwnsSet and EquipSet ask for: the boss id, null for the moves Funky started with, or MoveIds.TrueStyle.</summary>
        public readonly string Set;
        /// <summary>Short display name of the owner, and the 15 px emblem in the interface atlas.</summary>
        public readonly string Name, Emblem;
        /// <summary>0xRRGGBB. TextColor is the same hue, light enough to read on a dark panel.</summary>
        public readonly int Color, TextColor;
        /// <summary>True when text on a fill of Color must be dark.</summary>
        public readonly bool DarkText;
        /// <summary>Funky's own first, then the bosses in catalog order, Mainstream Mantis last.</summary>
        public readonly int Order;

        private MoveBrand(string bossId, string name, string emblem, int color, int order, string set = null)
        {
            BossId = bossId; Set = set ?? bossId; Name = name; Emblem = emblem; Color = TextColor = color; Order = order;
            for (int step = 1; step <= 10 && Contrast(TextColor, Ink) < Readable; step++) TextColor = Mix(color, Cream, step * .1);
            DarkText = Contrast(Cream, color) < ReadableWithShadow;
        }

        /// <param name="moveOrTechId">Any id from MoveIds, MoveTechIds or RemixAttacks.</param>
        public static MoveBrand Of(string moveOrTechId)
        {
            if (MoveIds.IsTrue(moveOrTechId)) return True;
            string boss = MoveIds.BossOf(moveOrTechId) ?? RemixAttacks.Find(moveOrTechId)?.Boss;
            return (boss == null ? null : Array.Find(Bosses, b => b.BossId == boss)) ?? Funky;
        }

        public static MoveBrand OfBoss(string bossId) => Array.Find(Bosses, b => b.BossId == bossId) ?? Funky;

        /// <summary>Where the move came from, in words.</summary>
        public string Origin => this == True ? "Funky's true style" : BossId == null ? "Funky's own" : "Learned from " + Name;

        /// <summary>The name for a big heading, which has no room for "Remix"; Origin says whose it is.</summary>
        public static string Headline(string moveName)
        {
            const string tail = " Remix";
            return moveName.EndsWith(tail, StringComparison.Ordinal) ? moveName.Substring(0, moveName.Length - tail.Length) : moveName;
        }

        public static int Mix(int a, int b, double t)
        {
            int Channel(int shift) { int x = a >> shift & 255, y = b >> shift & 255; return (int)Math.Round(x + (y - x) * t) << shift; }
            return Channel(16) | Channel(8) | Channel(0);
        }

        /// <summary>WCAG contrast ratio, 1 to 21.</summary>
        public static double Contrast(int a, int b)
        {
            double x = Luminance(a), y = Luminance(b);
            return (Math.Max(x, y) + .05) / (Math.Min(x, y) + .05);
        }

        private static double Luminance(int c)
        {
            double Channel(int shift) { double v = (c >> shift & 255) / 255.0; return v <= .03928 ? v / 12.92 : Math.Pow((v + .055) / 1.055, 2.4); }
            return .2126 * Channel(16) + .7152 * Channel(8) + .0722 * Channel(0);
        }
    }
}
