namespace FunkyMonkey.UI
{
    /// <summary>How a damage number is written and where it starts, so that quick ones do not cover each other. Engine-free.</summary>
    public static class NumberText
    {
        // Pixels from the hit, Y up. Neighbours in time are far apart on the screen.
        private static readonly int[] X = { 0, -26, 26, -13, 15, -34, 34 }, Y = { 0, 5, 9, 18, 22, 27, 30 };
        public static int Lanes => X.Length;
        public static int LaneX(int lane) => X[lane % Lanes];
        public static int LaneY(int lane) => Y[lane % Lanes];

        /// <summary>What Funky loses has a minus and what is won back a plus, so nobody depends on the color.</summary>
        public static string Write(int amount, DamageKind kind) => kind == DamageKind.Taken ? "-" + amount : kind == DamageKind.Healed ? "+" + amount : amount.ToString();

        /// <summary>Sprite of one character of a written number.</summary>
        public static string Sprite(char c) => c == '-' ? "num_minus" : c == '+' ? "num_plus" : "num_" + c;

        /// <summary>Whole pixels per art pixel. Poison and echoes use the small text font instead: 0.</summary>
        public static int Scale(DamageKind kind) => kind == DamageKind.Small || kind == DamageKind.Blocked ? 0 : kind == DamageKind.Critical ? 2 : 1;

        /// <summary>The last blow of a Remix Attack: nothing else is written as large.</summary>
        public const int FinisherScale = 4;

        public static int Width(string written, int scale) => (written.Length * UiLayout.Numbers.DigitStep + UiLayout.Numbers.DigitW - UiLayout.Numbers.DigitStep) * scale;
    }
}
