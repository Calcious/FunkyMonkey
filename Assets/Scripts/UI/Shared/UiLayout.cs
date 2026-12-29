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
            public const int ItemsBottom = 340, Step = 23;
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
            public static readonly UiRect FlaskKey = new UiRect(97, 28, 22, 16);
            /// <summary>Frame around the Move Tech in its owner's color. Its width follows the button hint.</summary>
            public static readonly UiRect TechPlate = new UiRect(120, 27, 0, 20);
            public static readonly UiRect TechEmblem = new UiRect(128, 27, 20, 20);
            public static readonly UiRect Tech = new UiRect(151, 29, 16, 16);
            public static readonly UiRect TechBar = new UiRect(171, 34, 44, 6);
            public static readonly UiRect TechKey = new UiRect(220, 29, 42, 16);
            public static readonly UiRect Combo = new UiRect(150, 338, 71, 16);
            /// <summary>Inside a combo tab. The emblem is taller than the tab, so it reads as a badge pinned to it.</summary>
            public static readonly UiRect ComboEmblem = new UiRect(2, -2, 20, 20), ComboName = new UiRect(23, 0, 42, 16);
            public const int FlaskStep = 15, ComboStep = 67, ComboLift = 5;
            private const int FlaskFloor = 2, FlaskLiquid = 8;
            /// <summary>Pixel rows of gold in a flask that is being earned back, counted from its bottom edge.</summary>
            public static int FlaskRows(float fraction)
            {
                if (fraction <= 0f) return 0;
                int rows = (int)(FlaskLiquid * fraction + .5f);
                return FlaskFloor + (rows < 1 ? 1 : rows > FlaskLiquid ? FlaskLiquid : rows);
            }
            /// <summary>Under the health bar: how close the boss is to losing his balance, then how long he stays open.</summary>
            public static readonly UiRect StaggerWord = new UiRect(396, 28, 62, 10), Stagger = new UiRect(460, 30, 169, 7);
            public static readonly UiRect BossName = new UiRect(396, 42, 160, 10);
            /// <summary>Showtime: one light per second without being hit, then the extra damage.</summary>
            public static readonly UiRect Showtime = new UiRect(50, 48, 12, 12), ShowtimeText = new UiRect(116, 48, 100, 12);
            public const int ShowtimeStep = 13;
            public static readonly UiRect BossHealth = new UiRect(396, 10, 234, 16);
            public static readonly UiRect Act = new UiRect(560, 41, 12, 12);
            public const int ActStep = 14, Acts = 5;
            public static readonly UiRect Untouchable = new UiRect(494, 57, 136, 16);
        }

        public static class Dialogue
        {
            public static readonly UiRect Panel = new UiRect(60, 50, 520, 92);
            public static readonly UiRect Portrait = new UiRect(64, 46, 100, 100);
            public static readonly UiRect Name = new UiRect(168, 46, 180, 20);
            public static readonly UiRect Text = new UiRect(176, 76, 390, 44);
            public static readonly UiRect Next = new UiRect(552, 126, 12, 10);
            /// <summary>The button that turns the page, beside the arrow.</summary>
            public static readonly UiRect NextButton = new UiRect(530, 121, 16, 16);
        }

        public static class Result
        {
            public static readonly UiRect Banner = new UiRect(130, 28, 380, 44);
            public static readonly UiRect Portrait = new UiRect(104, 88, 96, 96);
            public static readonly UiRect Panel = new UiRect(92, 80, 456, 114);
            public static readonly UiRect Stat = new UiRect(222, 89, 108, 12), StatValue = new UiRect(336, 89, 92, 12);
            public const int StatStep = 17;
            public static readonly UiRect Grade = new UiRect(440, 82, 96, 84), GradeNote = new UiRect(428, 170, 120, 12);
            public static readonly UiRect Line = new UiRect(92, 204, 456, 44);
            public static readonly UiRect Button = new UiRect(230, 262, 180, 22);
            public static readonly UiRect FirstOfTwo = new UiRect(230, 250, 180, 22);
            public const int ButtonStep = 27;
        }

        public static class Pause
        {
            public static readonly UiRect Panel = new UiRect(220, 58, 200, 240);
            public static readonly UiRect Items = new UiRect(238, 104, 164, 22);
            public const int Step = 27;
        }

        public static class Options
        {
            public static readonly UiRect Panel = new UiRect(110, 48, 420, 278);
            public static readonly UiRect Rows = new UiRect(130, 60, 380, 24);
            public const int Step = 25;
            public static readonly UiRect Note = new UiRect(154, 260, 350, 12);
            public static readonly UiRect Controls = new UiRect(134, 284, 170, 22);
            public static readonly UiRect Back = new UiRect(326, 284, 170, 22);
        }

        public static class Loadout
        {
            public static readonly UiRect Slots = new UiRect(16, 52, 280, 26);
            public const int SlotStep = 28, TechGap = 4;
            public static readonly UiRect ListPanel = new UiRect(316, 52, 308, 152);
            public static readonly UiRect List = new UiRect(328, 80, 268, 22);
            public static readonly UiRect Bar = new UiRect(613, 82, 4, 114);
            public const int ListStep = 24, ListRows = 5;
            public static readonly UiRect Info = new UiRect(316, 212, 308, 112);
            public static readonly UiRect InfoName = new UiRect(16, 10, 280, 20), InfoOwner = new UiRect(16, 34, 280, 12), InfoText = new UiRect(16, 51, 280, 30), InfoBonus = new UiRect(16, 78, 280, 14); // inside Info

            /// <summary>Build bonuses, under the slots. The pie stands on the left. Three owners get an emblem and two lines each; up to five share the same space in one line each.</summary>
            public static readonly UiRect Bonus = new UiRect(16, 228, 280, 96);
            public static readonly UiRect BonusTitle = new UiRect(12, 5, 256, 14);                       // inside Bonus
            public const int BonusTop = 20, RoomyRows = 3, RoomyStep = 25, TightStep = 12, BonusRows = 6;
            public static readonly UiRect BonusEmblem = new UiRect(76, 1, 20, 22), BonusCount = new UiRect(98, 0, 16, 24), BonusFirst = new UiRect(119, 0, 159, 12), BonusSecond = new UiRect(119, 12, 159, 12);
            public static readonly UiRect BonusPie = new UiRect(9, 22, 64, 64);                         // inside Bonus
            public static readonly UiRect TightName = new UiRect(80, 0, 16, 12), TightText = new UiRect(98, 0, 178, 12);
        }

        public static class Relics
        {
            public static readonly UiRect Row = new UiRect(16, 52, 280, 25);
            public const int RowStep = 27, Rows = 7, RowIcon = 20;
            public static readonly UiRect SlotsTitle = new UiRect(16, 244, 280, 14);
            public static readonly UiRect Slot = new UiRect(16, 262, 60, 60);
            public const int SlotStep = 70, SlotIcon = 48;
            public static readonly UiRect Panel = new UiRect(316, 52, 308, 272);
            // Inside the panel:
            public static readonly UiRect Icon = new UiRect(16, 14, 96, 96);
            public static readonly UiRect Name = new UiRect(126, 22, 170, 46), State = new UiRect(126, 78, 170, 12);
            public static readonly UiRect Gain = new UiRect(16, 122, 276, 28), Cost = new UiRect(16, 154, 276, 28);
            public static readonly UiRect GoalTitle = new UiRect(16, 192, 276, 12), Goal = new UiRect(16, 208, 276, 12);
            public static readonly UiRect Bar = new UiRect(16, 228, 200, 16), Count = new UiRect(222, 228, 74, 16);
        }

        public static class Controls
        {
            public static readonly UiRect Panel = new UiRect(16, 48, 608, 280);
            public static readonly UiRect Name = new UiRect(34, 82, 150, 16);
            public static readonly UiRect Keyboard = new UiRect(190, 82, 214, 16);
            public static readonly UiRect Gamepad = new UiRect(424, 82, 186, 16);
            public const int HeaderY = 58, Step = 26, Gap = 5;
            public static readonly UiRect Back = new UiRect(240, 294, 160, 22);
        }

        public static class Patch
        {
            public static readonly UiRect List = new UiRect(16, 54, 172, 22);
            public const int ListStep = 25, ListRows = 11;
            public static readonly UiRect ListBar = new UiRect(203, 54, 4, 272);
            public static readonly UiRect Panel = new UiRect(214, 52, 410, 276);
            public static readonly UiRect View = new UiRect(230, 62, 370, 256);
            public static readonly UiRect Bar = new UiRect(610, 66, 4, 244);
            public const int BulletIndent = 12, ScrollStep = 26;
        }

        /// <summary>The Shrine jukebox. Its cabinet is painted in bg_jukebox, drawn from the same numbers.</summary>
        public static class Rematch
        {
            public static readonly UiRect Sign = new UiRect(212, 8, 216, 34);
            public const int CabinetInset = 6, ArchRadius = 110, WindowInset = 29, WindowBottom = 326;

            public static readonly UiRect Sleeve = new UiRect(40, 70, 150, 150);
            public static readonly UiRect Portrait = new UiRect(27, 16, 96, 96), SleeveName = new UiRect(8, 111, 134, 22); // inside the sleeve
            public static readonly UiRect Record = new UiRect(151, 74, 142, 142);
            public static readonly UiRect Label = new UiRect(47, 47, 48, 48);  // inside the record
            public const int SlideFrom = -107;                                // record offset while still in its sleeve
            public static readonly UiRect Arm = new UiRect(258, 62, 60, 112);

            public static readonly UiRect Name = new UiRect(328, 48, 178, 68); // grows upward from the genre
            public static readonly UiRect Genre = new UiRect(328, 121, 182, 12);
            public static readonly UiRect Stamp = new UiRect(512, 52, 82, 82);
            public static readonly UiRect Card = new UiRect(326, 138, 274, 78);
            public static readonly UiRect CardHead = new UiRect(4, 4, 266, 16);  // inside the card, as are the rows
            public static readonly UiRect BestLabel = new UiRect(14, 26, 60, 12), BestValue = new UiRect(84, 26, 44, 12);
            public static readonly UiRect AllLabel = new UiRect(144, 26, 72, 12), AllValue = new UiRect(222, 26, 44, 12);
            public static readonly UiRect CardNote = new UiRect(14, 26, 246, 40);
            public const int RowStep = 16;
            public static readonly UiRect Play = new UiRect(326, 219, 180, 19), Listen = new UiRect(326, 239, 180, 19);

            // The track list takes the place of the card and both buttons. Six songs and one line to stop them.
            public static readonly UiRect Tracks = new UiRect(326, 138, 274, 120);
            public const int TrackStep = 17;
            public static UiRect TrackRow(int index) => new UiRect(Tracks.X, Tracks.Y + index * TrackStep, Tracks.W, TrackStep);

            public static readonly UiRect Caption = new UiRect(40, 226, 240, 12), Playing = new UiRect(40, 241, 270, 12);
            public static readonly UiRect Hints = new UiRect(-6, 335, 608, 16); // the footer, moved in from the neon tubes
            public const int RackY = 264, RackSize = 48, RackStep = 54, RackLift = 5, RackPad = 8;
            public static UiRect RackSleeve(int index, int count) => new UiRect((Width - (count * RackStep - RackStep + RackSize)) / 2 + index * RackStep, RackY, RackSize, RackSize);
            public static UiRect Shelf(int count)
            {
                UiRect first = RackSleeve(0, count), last = RackSleeve(count - 1, count);
                return new UiRect(first.X - RackPad, RackY + RackSize, last.Right - first.X + RackPad * 2, 10);
            }

            /// <summary>Light bubbles climbing the two glass tubes of the cabinet, seven on each side.</summary>
            public static UiRect Bubble(int index, int rise)
            {
                const int top = 124, height = 200, perSide = 7;
                int y = (index % perSide * 29 + index * 13 + rise * (index % 3 + 2) / 3) % height, side = index / perSide;
                return new UiRect(side == 0 ? CabinetInset + 14 : Width - CabinetInset - 20, top + height - 6 - y, 6, 6);
            }

            public static readonly UiRect EmptyRecord = new UiRect(92, 98, 142, 142), EmptyArm = new UiRect(199, 86, 60, 112);
            public static readonly UiRect EmptyTitle = new UiRect(300, 100, 280, 24), EmptyText = new UiRect(300, 134, 270, 66), EmptyBack = new UiRect(300, 212, 160, 22);
        }

        /// <summary>The Shrine wardrobe. The furniture is painted in bg_closet, drawn from the same numbers.</summary>
        public static class RelicNote
        {
            public static readonly UiRect Box = new UiRect(200, 8, 240, 60);
            public static readonly UiRect Icon = new UiRect(6, 6, 48, 48), Title = new UiRect(62, 12, 172, 14), Name = new UiRect(62, 30, 172, 14); // inside the box
        }

        public static class Closet
        {
            public static readonly UiRect Sign = new UiRect(352, 10, 180, 34);
            public static readonly UiRect Glass = new UiRect(56, 68, 180, 252);
            public static readonly UiRect Mirror = new UiRect(98, 170, 96, 96); // for the portrait, when there are no animations
            public const int FootX = 146, FootY = 304;                          // where his feet stand
            public const int MirrorScale = 2;
            public static readonly UiRect Cabinet = new UiRect(264, 44, 360, 284);
            public const int RailY = 62, HangerY = 60, HangerStep = 74, Hangers = 4, HangerDrop = 6;
            private const int HangerW = 60, HangerH = 92, HangerMiddle = 444;
            public static UiRect Hanger(int index, int count) => new UiRect(HangerMiddle - (count * HangerStep - HangerStep + HangerW) / 2 + index * HangerStep, HangerY, HangerW, HangerH);
            public static UiRect Rail(int count) { UiRect first = Hanger(0, count); return new UiRect(first.X, first.Y + 10, Hanger(count - 1, count).Right - first.X, HangerH - 10); }
            public static readonly UiRect Drawer = new UiRect(280, 172, 328, 144);
            public static readonly UiRect Name = new UiRect(296, 182, 302, 24), Worn = new UiRect(500, 279, 66, 20);
            public static readonly UiRect Blurb = new UiRect(296, 212, 296, 40), Wear = new UiRect(296, 278, 180, 22), Count = new UiRect(296, 257, 100, 12);
        }

        public static class Records
        {
            public static readonly UiRect List = new UiRect(16, 54, 172, 22);
            public const int ListStep = 27, LineStep = 14;
            public static readonly UiRect Panel = new UiRect(214, 52, 410, 272);
            // Inside the panel:
            public static readonly UiRect Portrait = new UiRect(14, 12, 96, 96);
            public static readonly UiRect Name = new UiRect(124, 16, 180, 52);
            public static readonly UiRect Tally = new UiRect(124, 84, 180, 12);
            public static readonly UiRect Grade = new UiRect(314, 14, 80, 84);
            public static readonly UiRect Best = new UiRect(18, 120, 370, 12);
            public static readonly UiRect Recent = new UiRect(18, 176, 370, 12);
            public static readonly UiRect Empty = new UiRect(18, 124, 370, 40);
        }

        public static class Callout
        {
            /// <summary>Closest the callout may come to the top (health bars) and bottom (floor telegraphs) of the screen.</summary>
            public const int TopMargin = 75, BottomMargin = 96, SideMargin = 6, NameHeight = 20, EmblemGap = 4;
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
            public static readonly UiRect Location = new UiRect(10, 344, 176, 11);
            public static readonly UiRect Toast = new UiRect(500, 306, 124, 22);
            public static readonly UiRect Prompt = new UiRect(240, 296, 160, 22);
        }
    }
}
