namespace FunkyMonkey.UI
{
    /// <summary>Whole-pixel rectangle in the 640x360 frame. Origin top-left, Y down.</summary>
    public readonly struct UiRect
    {
        public readonly int X, Y, W, H;
        public UiRect(int x, int y, int w, int h) { X = x; Y = y; W = w; H = h; }
        public int Right => X + W;
        public int Bottom => Y + H;
        public UiRect Row(int index, int step) => new UiRect(X, Y + index * step, W, H);
        public UiRect Column(int index, int step) => new UiRect(X + index * step, Y, W, H);
    }

    /// <summary>Every screen position in one place. UiForge draws its mocks from the same numbers.</summary>
    public static class UiLayout
    {
        public const int Width = 640, Height = 360;
        public static readonly UiRect Full = new UiRect(0, 0, Width, Height);
        public static readonly UiRect Heading = new UiRect(16, 12, 320, 28);
        public static readonly UiRect Footer = new UiRect(16, 336, 608, 16);

        public static class Title
        {
            public static readonly UiRect Items = new UiRect(24, 0, 156, 22); // rows are stacked upward from ItemsBottom
            public const int ItemsBottom = 330, Step = 26;
            public static readonly UiRect Subtitle = new UiRect(312, 300, 312, 30);
        }

        public static class Story
        {
            public static readonly UiRect Picture = new UiRect(120, 36, 400, 190);
            public static readonly UiRect Text = new UiRect(100, 244, 440, 64);
            public static readonly UiRect Dots = new UiRect(296, 318, 10, 10);
        }

        public static class Select
        {
            public static readonly UiRect Cell = new UiRect(16, 52, 100, 88);
            public const int StepX = 104, StepY = 92;
            public static readonly UiRect Icon = new UiRect(26, 6, 48, 48);
            public static readonly UiRect Name = new UiRect(4, 58, 92, 10);
            public static readonly UiRect Status = new UiRect(4, 72, 92, 10);
            public static readonly UiRect Details = new UiRect(340, 52, 284, 272);
            public static readonly UiRect BigIcon = new UiRect(358, 70, 96, 96);
            public static readonly UiRect BigName = new UiRect(466, 66, 152, 66);
            public static readonly UiRect Genre = new UiRect(466, 142, 150, 24);
            public static readonly UiRect Blurb = new UiRect(360, 184, 246, 40);
            public static readonly UiRect Place = new UiRect(360, 234, 66, 12);
            public static readonly UiRect PlaceName = new UiRect(428, 234, 184, 12);
            public static readonly UiRect State = new UiRect(360, 292, 246, 16);
        }

        public static class Hud
        {
            public static readonly UiRect Badge = new UiRect(10, 8, 34, 34);
            public static readonly UiRect Health = new UiRect(42, 10, 172, 16);
            public static readonly UiRect Flask = new UiRect(50, 28, 12, 16);
            public static readonly UiRect Tech = new UiRect(104, 28, 16, 16);
            public static readonly UiRect TechBar = new UiRect(124, 33, 60, 6);
            public static readonly UiRect Combo = new UiRect(189, 338, 54, 16);
            public const int FlaskStep = 15, ComboStep = 52;
            public static readonly UiRect BossName = new UiRect(396, 28, 180, 10);
            public static readonly UiRect BossHealth = new UiRect(396, 10, 234, 16);
            public static readonly UiRect Act = new UiRect(586, 28, 12, 12);
            public const int ActStep = 14;
        }

        public static class Dialogue
        {
            public static readonly UiRect Panel = new UiRect(60, 50, 520, 92);
            public static readonly UiRect Portrait = new UiRect(64, 46, 100, 100);
            public static readonly UiRect Name = new UiRect(168, 46, 180, 20);
            public static readonly UiRect Text = new UiRect(176, 76, 390, 44);
            public static readonly UiRect Next = new UiRect(552, 126, 12, 10);
        }

        public static class Result
        {
            public static readonly UiRect Banner = new UiRect(130, 84, 380, 44);
            public static readonly UiRect Portrait = new UiRect(272, 140, 96, 96);
            public static readonly UiRect Line = new UiRect(120, 246, 400, 34);
            public static readonly UiRect Button = new UiRect(230, 292, 180, 22);
        }

        public static class Pause
        {
            public static readonly UiRect Panel = new UiRect(220, 74, 200, 212);
            public static readonly UiRect Items = new UiRect(238, 126, 164, 22);
            public const int Step = 28;
        }

        public static class Options
        {
            public static readonly UiRect Panel = new UiRect(110, 52, 420, 272);
            public static readonly UiRect Rows = new UiRect(130, 72, 380, 24);
            public const int Step = 32;
            public static readonly UiRect Back = new UiRect(240, 290, 160, 22);
        }

        public static class Loadout
        {
            public static readonly UiRect Slots = new UiRect(16, 68, 280, 30);
            public const int SlotStep = 36;
            public static readonly UiRect ListPanel = new UiRect(316, 52, 308, 176);
            public static readonly UiRect List = new UiRect(328, 80, 284, 22);
            public const int ListStep = 24, ListRows = 6;
            public static readonly UiRect Info = new UiRect(316, 236, 308, 88);
        }

        public static class Confirm
        {
            public static readonly UiRect Panel = new UiRect(160, 116, 320, 128);
            public static readonly UiRect Text = new UiRect(180, 134, 280, 56);
            public static readonly UiRect Yes = new UiRect(176, 206, 140, 22);
            public static readonly UiRect No = new UiRect(324, 206, 140, 22);
        }

        public static class Overlay
        {
            public static readonly UiRect AreaBand = new UiRect(0, 96, 330, 48);
            public static readonly UiRect Toast = new UiRect(500, 306, 124, 22);
            public static readonly UiRect Prompt = new UiRect(240, 296, 160, 22);
        }
    }
}
