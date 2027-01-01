namespace FunkyMonkey.UI
{
    public enum InputKind { KeyboardMouse, Xbox, PlayStation }
    public enum PromptAction { Confirm, Back, Navigate, Interact, Pause, Heal, Dash, Remix, Dice, Saves, OffHand, Terms, Filter, Move, Jump, Attack, Down }

    /// <summary>One key cap, pad glyph or word on the Controls screen, with the bindings it stands for.</summary>
    public sealed class ControlPiece
    {
        /// <summary>Plain words between glyphs. Null for a glyph.</summary>
        public readonly string Word;
        /// <summary>Text on a key cap. Null when a sprite is drawn.</summary>
        public readonly string Key;
        /// <summary>Set when the button has another name on a PlayStation pad.</summary>
        public string PlayStationKey { get; private set; }
        public readonly string Xbox, PlayStation;
        /// <summary>Input action and binding paths this glyph promises. Checked against the input asset by a test.</summary>
        public readonly string Action;
        public readonly string[] Paths;

        private ControlPiece(string word, string key, string xbox, string playStation, string action, string[] paths)
        {
            Word = word; Key = key; Xbox = xbox; PlayStation = playStation; Action = action; Paths = paths;
        }

        public static ControlPiece Say(string word) => new ControlPiece(word, null, null, null, null, new string[0]);
        public static ControlPiece Cap(string key, string action, params string[] paths) => new ControlPiece(null, key, null, null, action, paths);
        public static ControlPiece Pad(string xbox, string playStation, string action, params string[] paths) => new ControlPiece(null, null, xbox, playStation, action, paths);

        /// <summary>A pad button without a picture of its own, by its names. A menu button: UiInput reads it, not an input action.</summary>
        public static ControlPiece Named(string xbox, string playStation) => new ControlPiece(null, xbox, null, null, null, new string[0]) { PlayStationKey = playStation };

        public string Cap(InputKind kind) => kind == InputKind.PlayStation && PlayStationKey != null ? PlayStationKey : Key;
        public string Sprite(InputKind kind) => kind == InputKind.PlayStation ? PlayStation : Xbox;
    }

    public sealed class ControlRow
    {
        public readonly string Name;
        public readonly ControlPiece[] Keyboard, Gamepad;
        public ControlRow(string name, ControlPiece[] keyboard, ControlPiece[] gamepad) { Name = name; Keyboard = keyboard; Gamepad = gamepad; }
    }

    /// <summary>The one list of buttons shown to the player: the Controls screen, menu hints and HUD hints all read it.</summary>
    public static class ControlsGuide
    {
        private const string K = "<Keyboard>/", G = "<Gamepad>/";

        private static readonly ControlPiece
            Enter = ControlPiece.Cap("Enter", null), Wasd = ControlPiece.Cap("WASD", "Move", K + "w", K + "a", K + "s", K + "d"),
            Arrows = ControlPiece.Cap("Arrows", "Move", K + "upArrow", K + "downArrow", K + "leftArrow", K + "rightArrow"),
            Escape = ControlPiece.Cap("Esc", "Pause", K + "escape"), EKey = ControlPiece.Cap("E", "Interact", K + "e"),
            QKey = ControlPiece.Cap("Q", "Heal", K + "q"), Shift = ControlPiece.Cap("Shift", "Dash", K + "leftShift"),
            Space = ControlPiece.Cap("Space", "Jump", K + "space"),
            Stick = ControlPiece.Pad("pad_stick", "pad_stick", "Move", G + "leftStick"),
            South = ControlPiece.Pad("pad_a", "ps_cross", "Jump", G + "buttonSouth"), East = ControlPiece.Pad("pad_b", "ps_circle", "Dash", G + "buttonEast"),
            West = ControlPiece.Pad("pad_x", "ps_square", "Attack", G + "buttonWest"), North = ControlPiece.Pad("pad_y", "ps_triangle", "Interact", G + "buttonNorth"),
            Shoulder = ControlPiece.Pad("pad_lb", "ps_l1", "Heal", G + "leftShoulder"), Trigger = ControlPiece.Pad("pad_lt", "ps_l2", "Remix", G + "leftTrigger"), RKey = ControlPiece.Cap("R", "Remix", K + "r"), FKey = ControlPiece.Cap("F", null), Start = ControlPiece.Pad("pad_start", "pad_start", "Pause", G + "start"),
            LKey = ControlPiece.Cap("L", "Offhand", K + "l"), SKey = ControlPiece.Cap("S", "Move", K + "s"), LeftMouse = ControlPiece.Pad("mouse_left", "mouse_left", "Attack", "<Mouse>/leftButton"), RightMouse = ControlPiece.Pad("mouse_right", "mouse_right", "Offhand", "<Mouse>/rightButton"), RightTrigger = ControlPiece.Pad("pad_rt", "ps_r2", "Offhand", G + "rightTrigger"),
            AKey = ControlPiece.Cap("A", "Move", K + "a"), DKey = ControlPiece.Cap("D", "Move", K + "d"),
            TKey = ControlPiece.Cap("T", null), RightShoulder = ControlPiece.Pad("pad_rb", "ps_r1", null),
            MenuPad = ControlPiece.Pad("pad_dpad", "pad_dpad", "Move", G + "dpad"),
            Or = ControlPiece.Say("or");

        private static ControlPiece[] List(params ControlPiece[] pieces) => pieces;

        public static readonly ControlRow[] Rows =
        {
            new ControlRow("Move", List(Wasd, Or, Arrows), List(Stick, Or, MenuPad)),
            new ControlRow("Jump and double jump", List(Space), List(South)),
            new ControlRow("Hang on a wall in the air", List(AKey, DKey, ControlPiece.Say("into it,"), Space, ControlPiece.Say("leaps off")), List(Stick, ControlPiece.Say("into it,"), South, ControlPiece.Say("leaps off"))),
            new ControlRow("Attack", List(ControlPiece.Cap("J", "Attack", K + "j"), ControlPiece.Cap("Enter", "Attack", K + "enter"), Or,
                ControlPiece.Pad("mouse_left", "mouse_left", "Attack", "<Mouse>/leftButton")), List(West)),
            new ControlRow("Off-hand", List(LKey, Or, RightMouse), List(RightTrigger)),
            new ControlRow("Dash", List(Shift, ControlPiece.Cap("K", "Dash", K + "k"), ControlPiece.Say("or double-tap"),
                AKey, DKey), List(East, ControlPiece.Say("or double-tap"), Stick)),
            new ControlRow("Heal", List(QKey), List(Shoulder)),
            new ControlRow("Remix Attack", List(RKey), List(Trigger)),
            new ControlRow("Draw or sheathe", List(ControlPiece.Cap("Middle mouse", "Sword", "<Mouse>/middleButton")), List(ControlPiece.Say("press"), ControlPiece.Cap("Right stick", "Sword", G + "rightStickPress"))),
            new ControlRow("Interact", List(EKey), List(North)),
            new ControlRow("Drop through platform", List(ControlPiece.Cap("S", "Move", K + "s"), Or, ControlPiece.Cap("Down", "Move", K + "downArrow")), List(Stick, ControlPiece.Say("down"), Or, MenuPad, ControlPiece.Say("down"))),
            new ControlRow("Loadout", List(ControlPiece.Named("Tab", null)), List(ControlPiece.Named("View", "Share"))),
            new ControlRow("Pause", List(Escape), List(Start))
        };

        /// <summary>The glyph for a menu or HUD hint on the given device.</summary>
        public static ControlPiece Hint(PromptAction action, InputKind kind)
        {
            bool keys = kind == InputKind.KeyboardMouse;
            switch (action)
            {
                case PromptAction.Confirm: return keys ? Enter : South;
                case PromptAction.Back: return keys ? Escape : East;
                case PromptAction.Interact: return keys ? EKey : North;
                case PromptAction.Pause: return keys ? Escape : Start;
                case PromptAction.Heal: return keys ? QKey : Shoulder;
                case PromptAction.Dash: return keys ? Shift : East;
                case PromptAction.Remix: return keys ? RKey : Trigger;
                case PromptAction.OffHand: return keys ? RightMouse : RightTrigger;
                case PromptAction.Dice: return keys ? RKey : West;   // these two only exist in the loadout
                case PromptAction.Saves: return keys ? FKey : North;
                case PromptAction.Terms: return keys ? TKey : RightShoulder;   // menus only: explains the lit up words
                case PromptAction.Filter: return keys ? QKey : Shoulder;   // the loadout again
                // These four are only for the tutorial, which shows the one button to learn first.
                case PromptAction.Move: return keys ? Wasd : Stick;
                case PromptAction.Jump: return keys ? Space : South;
                case PromptAction.Attack: return keys ? LeftMouse : West;
                case PromptAction.Down: return keys ? SKey : Stick;
                default: return keys ? Wasd : MenuPad;
            }
        }
    }
}
