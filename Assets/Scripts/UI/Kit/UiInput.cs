using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.DualShock;

namespace FunkyMonkey.UI
{
    /// <summary>Tracks the last used device and the few menu buttons the event system does not cover.</summary>
    public static class UiInput
    {
        private static int polledFrame, consumedFrame;
        private static bool back, advance, pause, dice, saves, terms, filter, loadout, press;

        public static InputKind Kind { get; private set; }
        public static bool PointerLast { get; private set; } = true;
        public static event Action KindChanged;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            polledFrame = consumedFrame = -1; back = advance = pause = dice = saves = terms = filter = loadout = false;
            Kind = InputKind.KeyboardMouse; PointerLast = true; KindChanged = null;
        }

        // One press does one thing: whoever takes it first hides it from every other screen this frame.
        public static bool TakeBack() { Poll(); return Take(back); }
        /// <summary>Any key, mouse button or pad button went down this frame. It is only looked at, so whoever owns the press can still take it.</summary>
        public static bool AnyPress { get { Poll(); return press; } }
        public static bool TakeAdvance() { Poll(); return Take(advance); }
        public static bool TakePause() { Poll(); return Take(pause); }
        /// <summary>Opens the loadout from the game and closes it again.</summary>
        public static bool TakeLoadout() { Poll(); return Take(loadout); }
        /// <summary>Loadout only: shuffle the combo, open the saved combos.</summary>
        public static bool TakeDice() { Poll(); return Take(dice); }
        public static bool TakeSaves() { Poll(); return Take(saves); }
        /// <summary>Loadout only: choose a keyword, or show everything again.</summary>
        public static bool TakeFilter() { Poll(); return Take(filter); }
        /// <summary>Explains the next glossary term on the screen.</summary>
        public static bool TakeTerms() { Poll(); return Take(terms); }

        private static bool Take(bool pressed)
        {
            if (!pressed || consumedFrame == Time.frameCount) return false;
            consumedFrame = Time.frameCount;
            return true;
        }

        public static void Poll()
        {
            if (polledFrame == Time.frameCount) return;
            polledFrame = Time.frameCount;
            back = advance = pause = dice = saves = terms = filter = loadout = press = false;

            Keyboard keys = Keyboard.current;
            if (keys != null)
            {
                back = keys.escapeKey.wasPressedThisFrame || keys.backspaceKey.wasPressedThisFrame;
                pause = keys.escapeKey.wasPressedThisFrame;
                dice = keys.rKey.wasPressedThisFrame;
                saves = keys.fKey.wasPressedThisFrame;
                filter = keys.qKey.wasPressedThisFrame;
                terms = keys.tKey.wasPressedThisFrame;
                loadout = keys.tabKey.wasPressedThisFrame && !keys.altKey.isPressed;   // Alt+Tab belongs to Windows
                advance = keys.enterKey.wasPressedThisFrame || keys.numpadEnterKey.wasPressedThisFrame || keys.spaceKey.wasPressedThisFrame;
                if (keys.anyKey.wasPressedThisFrame) { press = true; PointerLast = false; SetKind(InputKind.KeyboardMouse); }
            }
            Mouse mouse = Mouse.current;
            if (mouse != null)
            {
                bool click = mouse.leftButton.wasPressedThisFrame;
                press |= click || mouse.rightButton.wasPressedThisFrame;
                advance |= click;
                if (click || mouse.delta.ReadValue().sqrMagnitude > 9f) { PointerLast = true; SetKind(InputKind.KeyboardMouse); }
            }
            Gamepad pad = Gamepad.current;
            if (pad != null)
            {
                back |= pad.buttonEast.wasPressedThisFrame;
                advance |= pad.buttonSouth.wasPressedThisFrame;
                pause |= pad.startButton.wasPressedThisFrame;
                loadout |= pad.selectButton.wasPressedThisFrame;
                dice |= pad.buttonWest.wasPressedThisFrame;
                saves |= pad.buttonNorth.wasPressedThisFrame;
                filter |= pad.leftShoulder.wasPressedThisFrame;
                terms |= pad.rightShoulder.wasPressedThisFrame;
                press |= AnyButton(pad);
                if (AnyInput(pad)) { PointerLast = false; SetKind(pad is DualShockGamepad ? InputKind.PlayStation : InputKind.Xbox); }
            }
        }

        private static bool AnyInput(Gamepad pad) => AnyButton(pad) || pad.dpad.ReadValue().sqrMagnitude > .2f || pad.leftStick.ReadValue().sqrMagnitude > .2f;

        private static bool AnyButton(Gamepad pad) =>
            pad.buttonSouth.wasPressedThisFrame || pad.buttonEast.wasPressedThisFrame || pad.buttonWest.wasPressedThisFrame || pad.buttonNorth.wasPressedThisFrame ||
            pad.startButton.wasPressedThisFrame || pad.selectButton.wasPressedThisFrame || pad.leftShoulder.wasPressedThisFrame || pad.rightShoulder.wasPressedThisFrame ||
            pad.leftTrigger.wasPressedThisFrame || pad.rightTrigger.wasPressedThisFrame;

        private static void SetKind(InputKind kind)
        {
            if (Kind == kind) return;
            Kind = kind;
            KindChanged?.Invoke();
        }

        /// <summary>Which pad to picture when both devices are shown side by side.</summary>
        public static InputKind PadKind => Kind == InputKind.PlayStation || (Kind == InputKind.KeyboardMouse && Gamepad.current is DualShockGamepad) ? InputKind.PlayStation : InputKind.Xbox;
    }
}
