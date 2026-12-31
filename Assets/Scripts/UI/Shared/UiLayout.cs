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
            /// <summary>One low strip along the lower edge, so the crew stays in view.</summary>
            public const int BarHeight = 28, TabPadding = 20, TabPaddingLeast = 8;
            public static readonly UiRect Tabs = new UiRect(4, 332, 632, 28);
            public static readonly UiRect Subtitle = new UiRect(178, 303, 284, 24);
            public const int PromptsUp = 32;
        }

        public static class Story
        {
            public static readonly UiRect Picture = new UiRect(120, 36, 400, 190);
            public static readonly UiRect Text = new UiRect(100, 244, 440, 64);
            public static readonly UiRect Dots = new UiRect(296, 318, 10, 10);
        }

        /// <summary>A boss is introduced: his picture on the left, the name on the right.</summary>
        public static class Showcase
        {
            public static readonly UiRect Boss = new UiRect(60, 40, 320, 320);
            public static readonly UiRect Band = new UiRect(372, 138, 268, 84);
            public static readonly UiRect Name = new UiRect(388, 142, 248, 52);
            public static readonly UiRect Genre = new UiRect(388, 196, 248, 20);
        }

        /// <summary>The sign that tells Funky to run.</summary>
        public static readonly UiRect RunSign = new UiRect(40, 132, 96, 64);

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
            /// <summary>The one line that says bosses have grown. Never what about them.</summary>
            public static readonly UiRect Rumor = new UiRect(344, 28, 280, 14);
            /// <summary>Inside a cell: where its fire stands, and the dark strips that keep the words readable in front of it.</summary>
            public static readonly UiRect Fire = new UiRect(3, 0, Flames.Width, 86);
            public const int WordsPad = 5;
        }

        /// <summary>Fire at the lower edge of a boss who has grown, higher for each level. Drawn by Tools/UiForge from the same numbers.</summary>
        public static class Flames
        {
            public const int Levels = 3, Frames = 6, Width = 94;
            public static int Height(int level) => level <= 1 ? 30 : level == 2 ? 54 : 78;
        }

        public static class Hud
        {
            public static readonly UiRect Badge = new UiRect(10, 8, 34, 34);
            public static readonly UiRect Health = new UiRect(42, 10, 172, 16);
            public static readonly UiRect Flask = new UiRect(50, 28, 12, 16);
            public static readonly UiRect FlaskKey = new UiRect(97, 28, 22, 16);
            /// <summary>Frame around the Move Tech in its owner's color. Its width follows the button hint.</summary>
            public static readonly UiRect TechPlate = new UiRect(120, 27, 0, 20);
            public static readonly UiRect TechEmblem = new UiRect(129, 29, 15, 16);
            public static readonly UiRect Tech = new UiRect(147, 29, 16, 16);
            public static readonly UiRect TechBar = new UiRect(167, 34, 48, 6);
            public static readonly UiRect TechKey = new UiRect(220, 29, 42, 16);
            public static readonly UiRect Combo = new UiRect(150, 338, 71, 16);
            /// <summary>Inside a combo tab.</summary>
            public static readonly UiRect ComboEmblem = new UiRect(4, 0, 15, 16), ComboName = new UiRect(20, 0, 45, 16);
            /// <summary>Right of the Move Tech, on a plate of its own. Everything after the plate is inside it; the button follows the last charge.</summary>
            public static readonly UiRect HandPlate = new UiRect(-2, 27, 0, 20);
            public static readonly UiRect HandIcon = new UiRect(9, 2, 16, 16), HandCharge = new UiRect(28, 4, 11, 12);
            public const int HandStep = 9, HandRows = 10;
            private const int HandGap = 5, HandEnd = 9;
            public static int HandKeyX(int charges) => HandCharge.X + (charges - 1) * HandStep + HandCharge.W + HandGap;
            /// <param name="techRight">Right edge of the Move Tech plate.</param>
            public static UiRect HandPlateFor(int techRight, int charges, int keyWidth) => new UiRect(techRight + HandPlate.X, HandPlate.Y, HandKeyX(charges) + keyWidth + HandEnd, HandPlate.H);
            /// <summary>Pixel rows of light in a charge that is on its way back. Only a charge that is really there is full.</summary>
            public static int HandFill(float progress)
            {
                int rows = (int)(HandRows * progress + .5f);
                return progress <= 0f ? 0 : rows < 1 ? 1 : rows > HandRows - 1 ? HandRows - 1 : rows;
            }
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
            public const int ShowtimeStep = 13, ShowtimeDrop = 17; // it makes room for the Remix Meter
            public static readonly UiRect RemixIcon = new UiRect(10, 44, 32, 32), RemixBar = new UiRect(46, 48, 122, 12), RemixKey = new UiRect(173, 46, 22, 16);
            /// <summary>Funky's own balance: slanted pips that light up one by one, right of his health.</summary>
            public static readonly UiRect BalanceWord = new UiRect(222, 7, 70, 10), BalancePip = new UiRect(220, 18, 9, 8);
            public const int BalanceStep = 8, BalancePips = 8;
            /// <summary>The Discord mark, at the open end of the boss's health bar.</summary>
            public static readonly UiRect Discord = new UiRect(374, 9, 18, 18);
            public static readonly UiRect BossHealth = new UiRect(396, 10, 234, 16);
            /// <summary>The rest of a Remix Attack waits at the far end of the bar.</summary>
            public static readonly UiRect BossRest = new UiRect(622, 3, 15, 15);
            public static readonly UiRect Act = new UiRect(560, 41, 12, 12);
            public const int ActStep = 14, Acts = 5, MostActs = 7;
            /// <summary>Lamp i of so many. More than the usual five grow to the left, so the last one stays at the end of the bar.</summary>
            public static UiRect ActLamp(int i, int of) => new UiRect(Act.X + (i - System.Math.Max(0, of - Acts)) * ActStep, Act.Y, Act.W, Act.H);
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
            public static readonly UiRect Banner = new UiRect(222, 6, 376, 46);
            public static readonly UiRect Panel = new UiRect(196, 62, 428, 152);
            public static readonly UiRect Portrait = new UiRect(216, 80, 96, 96), PortraitName = new UiRect(206, 188, 116, 14);
            public static readonly UiRect Stat = new UiRect(338, 82, 104, 12), StatValue = new UiRect(442, 82, 62, 12);
            public const int StatStep = 20;
            /// <summary>The middle of the seal behind the grade.</summary>
            public const int SealX = 562, SealY = 128;
            public static readonly UiRect Grade = new UiRect(514, 86, 96, 84), GradeNote = new UiRect(506, 187, 108, 14);
            /// <summary>The scroll below. A line of encouragement needs less of it than the rewards of a first win.</summary>
            public static readonly UiRect Strip = new UiRect(196, 218, 428, 78), ShortStrip = new UiRect(196, 218, 428, 40);
            public static readonly UiRect Line = new UiRect(212, 224, 396, 66), ShortLine = new UiRect(212, 223, 396, 30);
            public static readonly UiRect Button = new UiRect(320, 302, 180, 22), ShortButton = new UiRect(320, 276, 180, 22);
            public static readonly UiRect FirstOfTwo = new UiRect(320, 262, 180, 22);
            public const int ButtonStep = 27;
            /// <summary>The record behind Funky, and where he stands. He is drawn twice as large as the interface.</summary>
            public const int RecordX = 100, RecordY = 186, FootY = 296, FunkyScale = 2;
            /// <summary>A katana that was just won floats over Funky's head.</summary>
            public static readonly UiRect Katana = new UiRect(4, 46, 192, 64);
        }

        public static class Pause
        {
            public static readonly UiRect Panel = new UiRect(220, 40, 200, 276);
            public static readonly UiRect Items = new UiRect(238, 88, 164, 22);
            public const int Step = 27;
        }

        public static class Options
        {
            public static readonly UiRect Panel = new UiRect(110, 48, 420, 278);
            public static readonly UiRect Rows = new UiRect(130, 52, 380, 23);
            public const int Step = 21;
            public static readonly UiRect Note = new UiRect(154, 267, 350, 12);
            public static readonly UiRect Controls = new UiRect(134, 284, 170, 22);
            public static readonly UiRect Back = new UiRect(326, 284, 170, 22);
        }

        public static class Loadout
        {
            public static readonly UiRect Slots = new UiRect(16, 46, 280, 17);
            /// <summary>The five steps, then the Move Tech, the Remix Attack and the off-hand a little apart.</summary>
            public const int SlotStep = 18, TechGap = 3;
            public static UiRect Slot(int index) => new UiRect(Slots.X, Slots.Y + index * SlotStep + (index >= 5 ? TechGap : 0), Slots.W, Slots.H);
            public static readonly UiRect Dice = new UiRect(336, 15, 84, 22), Mode = new UiRect(422, 15, 130, 22), Saves = new UiRect(554, 15, 60, 22), ReadOnly = new UiRect(340, 12, 146, 28);
            /// <summary>One button per owner: all five moves at once. Funky, nine bosses and his true style fill the row.</summary>
            public static UiRect Set(int index) => new UiRect(316 + index * SetStep, 45, 28, 22);
            public const int SetStep = 28;
            public static readonly UiRect ListPanel = new UiRect(316, 71, 308, 121);
            /// <summary>Inside Mode: the two states of the dice.</summary>
            public static readonly UiRect ModeRandom = new UiRect(5, 3, 53, 16), ModeSuggested = new UiRect(56, 3, 69, 16);
            /// <summary>At the right end of the list's title line: which keyword the list is limited to.</summary>
            public static readonly UiRect Filter = new UiRect(468, 76, 140, 16);
            public static readonly UiRect List = new UiRect(328, 96, 268, 22);
            public static readonly UiRect Bar = new UiRect(613, 98, 4, 87);
            public const int ListStep = 23, ListRows = 4;
            public static readonly UiRect Info = new UiRect(316, 196, 308, 130);
            // Inside Info:
            public const int TextLines = 2;
            public static readonly UiRect InfoName = new UiRect(14, 7, 284, 20), InfoOwner = new UiRect(14, 29, 284, 12), InfoText = new UiRect(14, 44, 284, 24),
                TraitName = new UiRect(14, 70, 284, 12), TraitText = new UiRect(14, 84, 284, 24), InfoBonus = new UiRect(14, 111, 284, 12);
            /// <summary>A Remix Attack or an off-hand has a picture and a long name, so it is headed differently.</summary>
            public static readonly UiRect RemixIcon = new UiRect(14, 7, 32, 32), RemixName = new UiRect(54, 9, 244, 14), RemixOwner = new UiRect(54, 25, 244, 12);

            /// <summary>Build bonuses, under the slots. The pie stands on the left. Three owners get an emblem and two lines each; up to six share the same space in one line each. The katana and the outfit have a line each below.</summary>
            public static readonly UiRect Bonus = new UiRect(16, 195, 280, 131);
            public static readonly UiRect BonusTitle = new UiRect(8, 5, 264, 12), ConfigText = new UiRect(8, 17, 268, 12), Gear = new UiRect(8, 104, 264, 12); // inside Bonus; the configuration is named at the right end of the title line
            public const int BonusTop = 31, RoomyRows = 3, RoomyStep = 24, TightStep = 12, BonusRows = 6, GearStep = 12;
            public static readonly UiRect BonusEmblem = new UiRect(80, 1, 15, 22), BonusCount = new UiRect(98, 0, 16, 24), BonusFirst = new UiRect(117, 0, 161, 12), BonusSecond = new UiRect(117, 12, 161, 12);
            public static readonly UiRect BonusPie = new UiRect(10, 35, 64, 64);                         // inside Bonus
            public static readonly UiRect TightName = new UiRect(80, 0, 16, 12), TightText = new UiRect(98, 0, 178, 12);
        }

        /// <summary>Choosing a keyword, on top of the right half of the loadout.</summary>
        public static class Keywords
        {
            public static readonly UiRect Panel = new UiRect(304, 42, 320, 286);
            public const int Columns = 3, StepY = 22, Rows = 8;
            /// <summary>The first column has room for Famous Last Words.</summary>
            private static readonly int[] ColumnX = { 0, 124, 213 }, ColumnW = { 121, 86, 86 };
            // Inside the panel:
            public static readonly UiRect Title = new UiRect(14, 7, 290, 14), First = new UiRect(10, 24, 121, 20), Text = new UiRect(14, 206, 292, 48), Count = new UiRect(14, 264, 292, 12);
            public static UiRect Cell(int index) => new UiRect(First.X + ColumnX[index % Columns], First.Y + index / Columns * StepY, ColumnW[index % Columns], First.H);
        }

        /// <summary>The card that explains a glossary term. Name and text are inside it; it is as high as its text.</summary>
        public static class TermCard
        {
            public const int Width = 216, Gap = 6, Edge = 4, Bottom = 12;
            public static readonly UiRect Name = new UiRect(12, 7, 192, 14), Text = new UiRect(12, 24, 192, 12);
        }

        /// <summary>The window with the saved combos: ten slots on the left, one of them in full on the right.</summary>
        public static class Saves
        {
            public static readonly UiRect Row = new UiRect(16, 46, 296, 26);
            public const int RowStep = 28;
            // Inside a row:
            public static readonly UiRect Number = new UiRect(8, 0, 20, 26), Emblem = new UiRect(34, 0, 15, 26), Set = new UiRect(132, 0, 80, 26), Tech = new UiRect(213, 0, 16, 26), Remix = new UiRect(234, 0, 16, 26), Hand = new UiRect(255, 0, 16, 26), Mark = new UiRect(276, 0, 12, 26);
            public const int EmblemStep = 19;
            public static readonly UiRect Panel = new UiRect(328, 46, 296, 278);
            // Inside the panel:
            public static readonly UiRect Name = new UiRect(16, 9, 266, 20), SetName = new UiRect(16, 32, 266, 12), SetText = new UiRect(16, 45, 270, 12);
            public static readonly UiRect Step = new UiRect(16, 65, 66, 16), StepEmblem = new UiRect(84, 65, 15, 16), StepName = new UiRect(104, 65, 180, 16);
            public const int StepStep = 16;
            public static readonly UiRect Note = new UiRect(16, 212, 266, 24), Load = new UiRect(14, 238, 70, 22), Save = new UiRect(98, 238, 92, 22), Delete = new UiRect(204, 238, 72, 22);
        }

        public static class Relics
        {
            public static readonly UiRect Row = new UiRect(16, 52, 272, 25);
            public const int RowStep = 27, Rows = 7, RowIcon = 15;
            public static readonly UiRect ListBar = new UiRect(305, 54, 4, 183);
            public static readonly UiRect SlotsTitle = new UiRect(16, 244, 280, 14);
            public static readonly UiRect Slot = new UiRect(16, 262, 60, 60);
            public const int SlotStep = 70, SlotIcon = 48;
            public static readonly UiRect Panel = new UiRect(316, 52, 308, 272);
            // Inside the panel:
            public static readonly UiRect Icon = new UiRect(16, 14, 96, 96);
            public static readonly UiRect Name = new UiRect(126, 22, 170, 46), State = new UiRect(126, 78, 170, 12);
            public static readonly UiRect Gain = new UiRect(16, 122, 276, 28), Cost = new UiRect(16, 154, 276, 28);
            public static readonly UiRect GoalTitle = new UiRect(16, 192, 276, 12), Goal = new UiRect(16, 208, 276, 12);
            public static readonly UiRect Bar = new UiRect(16, 228, 180, 16), Count = new UiRect(200, 228, 96, 16);
        }

        public static class Controls
        {
            public static readonly UiRect Panel = new UiRect(16, 48, 608, 280);
            public static readonly UiRect Name = new UiRect(34, 74, 150, 16);
            public static readonly UiRect Keyboard = new UiRect(190, 74, 214, 16);
            public static readonly UiRect Gamepad = new UiRect(424, 74, 186, 16);
            public const int HeaderY = 54, Step = 18, Gap = 5, LineUp = 1;
            public static readonly UiRect Glossary = new UiRect(150, 298, 160, 22), Back = new UiRect(330, 298, 160, 22);
        }

        /// <summary>Every term in groups on the left, the one being looked at on the right.</summary>
        public static class Glossary
        {
            public static readonly UiRect Row = new UiRect(16, 50, 214, 20);
            public const int RowStep = 23, Rows = 12;
            public static readonly UiRect Bar = new UiRect(247, 52, 4, 270);
            public static readonly UiRect Panel = new UiRect(264, 50, 360, 188);
            // Inside the panel:
            public static readonly UiRect Group = new UiRect(18, 14, 240, 12), Name = new UiRect(18, 30, 322, 24), Text = new UiRect(18, 66, 322, 110), Picture = new UiRect(296, 12, 48, 48);
            /// <summary>The five steps as bars, for the words that name one.</summary>
            public static readonly UiRect Step = new UiRect(18, 152, 60, 18);
            public const int StepStep = 65;
            public static readonly UiRect Hint = new UiRect(264, 254, 360, 28);
        }

        /// <summary>Damage and healing over the fighters.</summary>
        public static class Numbers
        {
            public const int DigitW = 9, DigitH = 13, DigitStep = 8, Rise = 24, Side = 12, Bottom = 40, Top = 62;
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

        /// <summary>The arcade cabinet for rematches. Everything around the controls is painted in bg_arcade, drawn from the same numbers.</summary>
        public static class Arcade
        {
            public static readonly UiRect Sign = new UiRect(180, 6, 280, 34);
            public static readonly UiRect Screen = new UiRect(36, 48, 568, 190);
            public static readonly UiRect Panel = new UiRect(20, 244, 600, 84);
            public static readonly UiRect Portrait = new UiRect(50, 58, 108, 108);
            public static readonly UiRect Fire = new UiRect(7, 0, Flames.Width, 104);  // inside the portrait
            public static readonly UiRect Name = new UiRect(174, 58, 416, 24), Genre = new UiRect(174, 86, 320, 12);
            public static readonly UiRect Grade = new UiRect(506, 86, 84, 84);
            public static readonly UiRect Best = new UiRect(174, 106, 150, 14), BestValue = new UiRect(258, 106, 60, 14), All = new UiRect(340, 106, 150, 14), AllValue = new UiRect(430, 106, 60, 14);
            public const int LineStep = 15;
            public static readonly UiRect Note = new UiRect(174, 112, 330, 40);
            public const int RackY = 182, RackSize = 48, RackStep = 56, RackLift = 3;
            public static UiRect Rival(int index, int count) => new UiRect((Width - (count * RackStep - RackStep + RackSize)) / 2 + index * RackStep, RackY, RackSize, RackSize);
            public static readonly UiRect HeatTitle = new UiRect(36, 248, 440, 14), Heat = new UiRect(36, 265, 109, 24);
            public const int HeatStep = 112;
            public static readonly UiRect HeatName = new UiRect(9, 0, 80, 24), Spark = new UiRect(97, 0, 8, 24); // inside a heat button; the sparks go left from there
            public static readonly UiRect Intros = new UiRect(36, 297, 228, 22);
            public static readonly UiRect Start = new UiRect(488, 254, 116, 62);
            public static readonly UiRect EmptyTitle = new UiRect(150, 92, 340, 24), EmptyText = new UiRect(180, 126, 290, 56), EmptyBack = new UiRect(240, 276, 160, 22);
        }

        /// <summary>The Shrine jukebox. Its cabinet is painted in bg_jukebox, drawn from the same numbers.</summary>
        public static class Jukebox
        {
            public static readonly UiRect Sign = new UiRect(212, 8, 216, 34);
            public const int CabinetInset = 6, ArchRadius = 110, WindowInset = 29, WindowBottom = 326;

            public static readonly UiRect Sleeve = new UiRect(40, 70, 150, 150);
            public static readonly UiRect Portrait = new UiRect(27, 16, 96, 96), SleeveName = new UiRect(8, 111, 134, 22); // inside the sleeve
            public static readonly UiRect Record = new UiRect(151, 74, 142, 142);
            public static readonly UiRect Label = new UiRect(47, 47, 48, 48);  // inside the record
            public const int SlideFrom = -107;                                // record offset while still in its sleeve
            public static readonly UiRect Arm = new UiRect(258, 62, 60, 112);

            public static readonly UiRect Name = new UiRect(328, 48, 200, 68); // grows upward from the genre; wide enough for MAINSTREAM
            public static readonly UiRect Genre = new UiRect(328, 121, 182, 12);

            // Six or seven songs and one line to stop them. Eight lines stand a little closer.
            public static readonly UiRect Tracks = new UiRect(326, 142, 274, 120);
            public static int TrackStep(int rows) => rows <= 7 ? 17 : (Tracks.H - 6) / rows;
            public static UiRect TrackRow(int index, int rows) => new UiRect(Tracks.X, Tracks.Y + index * TrackStep(rows), Tracks.W, TrackStep(rows));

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
            /// <summary>Under the speech panel and its portrait, while somebody talks.</summary>
            public static readonly UiRect Lower = new UiRect(200, 152, 240, 60);
            public static readonly UiRect Icon = new UiRect(6, 6, 48, 48), Title = new UiRect(62, 12, 172, 14), Name = new UiRect(62, 30, 172, 14); // inside the box
        }

        /// <summary>Beside the katana wheel, which stays in view on the right: one plate with everything about the katana below.</summary>
        public static class Katana
        {
            public static readonly UiRect Plate = new UiRect(14, 16, 300, 300);
            public static readonly UiRect Sign = new UiRect(14, 24, 300, 24);
            public static readonly UiRect Blade = new UiRect(68, 54, 192, 64), Rail = new UiRect(62, 54, 204, 64);
            public const int Mote = 3;
            public static readonly UiRect Name = new UiRect(28, 122, 272, 24), State = new UiRect(28, 146, 190, 14), Count = new UiRect(220, 146, 80, 14);
            public static readonly UiRect Story = new UiRect(28, 166, 272, 42), Bonus = new UiRect(28, 212, 272, 42);
            public static readonly UiRect Equip = new UiRect(74, 278, 180, 22);
            /// <summary>Where a click may meet a katana of the wheel.</summary>
            public static readonly UiRect Wheel = new UiRect(318, 0, 322, 330);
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
            public static readonly UiRect Blurb = new UiRect(296, 212, 296, 40), Wear = new UiRect(296, 278, 180, 22), Bonus = new UiRect(296, 257, 300, 14), Count = new UiRect(520, 189, 76, 12);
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
            public const int TopMargin = 81, BottomMargin = 96, SideMargin = 6, NameHeight = 16, EmblemGap = 4;
            /// <summary>Volume and Tempo under the callout, at the height of his hat. Shouts move up while they show.</summary>
            public const int FlowHeight = 14, FlowIcon = 11, FlowGap = 3, FlowBetween = 9, TallestShout = 60;
            /// <summary>The Move Tech ring behind his shoulder, in world units from his feet.</summary>
            public const float RingBehind = .85f, RingUp = 1.75f;
            public const int RingFrames = 12, RingSize = 15;
        }

        /// <summary>A Remix Attack on the wide screen. The picture is as wide as the canvas and 2.35 times as wide as high.</summary>
        public static class Cinema
        {
            public const int PictureW = 640, PictureH = 272, FunkySize = 240;
            public static readonly UiRect Funky = new UiRect(200, 32, FunkySize, FunkySize); // inside the picture, as Tools/RemixForge draws it
            public const int TitleX = 20, TitleH = 30, ShortTitleY = 56; // the short version has no bar to put the name on
            /// <summary>The name stands on the lower black bar, so it hides nothing of the picture. Counted from the bottom.</summary>
            public static int TitleY(int bar) => bar > TitleH + 8 ? (bar - TitleH) / 2 : 4;
            /// <summary>Height of one black bar.</summary>
            public static int BarHeight(int canvasW, int canvasH) { int h = (canvasH - (int)(canvasW / 2.35f + .5f)) / 2; return h > 0 ? h : 0; }
        }

        /// <summary>The tutorial. The goal lies on the floor strip above the combo tabs.</summary>
        public static class Tutorial
        {
            public static readonly UiRect Card = new UiRect(196, 26, 248, 60), CardText = new UiRect(14, 8, 220, 28), ReelLeft = new UiRect(80, 38, 16, 16), ReelRight = new UiRect(152, 38, 16, 16);
            public static readonly UiRect Goal = new UiRect(8, 306, 624, 29), Chip = new UiRect(0, 0, 32, 20);
            public const int OneLine = 22, OneLineDrop = 3, LineStep = 13, TickStep = 14;
            /// <summary>On top of the heading of the loadout or the relics: what to do is the title now.</summary>
            public static readonly UiRect Cue = new UiRect(14, 11, 322, 29);
            public static readonly UiRect EndFirst = new UiRect(324, 104, 288, 24), EndSecond = new UiRect(324, 138, 288, 24);
            public static readonly UiRect PausePanel = new UiRect(48, 40, 200, 276), PauseTitle = new UiRect(48, 54, 200, 24), PauseItem = new UiRect(66, 92, 164, 22);
            public static readonly UiRect TapePanel = new UiRect(272, 14, 320, 316), TapeTitle = new UiRect(272, 20, 320, 24), TapeRow = new UiRect(288, 48, 278, 20);
            public const int TapeStep = 22, SideGap = 8;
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
