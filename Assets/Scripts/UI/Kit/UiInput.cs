using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.DualShock;

namespace FunkyMonkey.UI
{
    public enum InputKind { KeyboardMouse, Xbox, PlayStation }
    public enum PromptAction { Confirm, Back, Navigate, Interact, Pause }

    /// <summary>Tracks the last used device and the few menu buttons the event system does not cover.</summary>
    public static class UiInput
    {
        private static int polledFrame, consumedFrame;
        private static bool back, advance, pause;

        public static InputKind Kind { get; private set; }
        public static bool PointerLast { get; private set; } = true;
        public static event Action KindChanged;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            polledFrame = consumedFrame = -1; back = advance = pause = false;
            Kind = InputKind.KeyboardMouse; PointerLast = true; KindChanged = null;
        }

        // One press does one thing: whoever takes it first hides it from every other screen this frame.
        public static bool TakeBack() { Poll(); return Take(back); }
        public static bool TakeAdvance() { Poll(); return Take(advance); }
        public static bool TakePause() { Poll(); return Take(pause); }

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
            back = advance = pause = false;

            Keyboard keys = Keyboard.current;
            if (keys != null)
            {
                back = keys.escapeKey.wasPressedThisFrame || keys.backspaceKey.wasPressedThisFrame;
                pause = keys.escapeKey.wasPressedThisFrame;
                advance = keys.enterKey.wasPressedThisFrame || keys.numpadEnterKey.wasPressedThisFrame || keys.spaceKey.wasPressedThisFrame;
                if (keys.anyKey.wasPressedThisFrame) { PointerLast = false; SetKind(InputKind.KeyboardMouse); }
            }
            Mouse mouse = Mouse.current;
            if (mouse != null)
            {
                bool click = mouse.leftButton.wasPressedThisFrame;
                advance |= click;
                if (click || mouse.delta.ReadValue().sqrMagnitude > 9f) { PointerLast = true; SetKind(InputKind.KeyboardMouse); }
            }
            Gamepad pad = Gamepad.current;
            if (pad != null)
            {
                back |= pad.buttonEast.wasPressedThisFrame;
                advance |= pad.buttonSouth.wasPressedThisFrame;
                pause |= pad.startButton.wasPressedThisFrame;
                if (AnyInput(pad)) { PointerLast = false; SetKind(pad is DualShockGamepad ? InputKind.PlayStation : InputKind.Xbox); }
            }
        }

        private static bool AnyInput(Gamepad pad) =>
            pad.buttonSouth.wasPressedThisFrame || pad.buttonEast.wasPressedThisFrame || pad.buttonWest.wasPressedThisFrame || pad.buttonNorth.wasPressedThisFrame ||
            pad.startButton.wasPressedThisFrame || pad.selectButton.wasPressedThisFrame || pad.leftShoulder.wasPressedThisFrame || pad.rightShoulder.wasPressedThisFrame ||
            pad.leftTrigger.wasPressedThisFrame || pad.rightTrigger.wasPressedThisFrame || pad.dpad.ReadValue().sqrMagnitude > .2f || pad.leftStick.ReadValue().sqrMagnitude > .2f;

        private static void SetKind(InputKind kind)
        {
            if (Kind == kind) return;
            Kind = kind;
            KindChanged?.Invoke();
        }

        /// <summary>Atlas glyph for an action, or null when a keycap with KeyName should be drawn.</summary>
        public static string GlyphName(PromptAction action, InputKind kind)
        {
            if (kind == InputKind.KeyboardMouse) return null;
            bool ps = kind == InputKind.PlayStation;
            switch (action)
            {
                case PromptAction.Confirm: return ps ? "ps_cross" : "pad_a";
                case PromptAction.Back: return ps ? "ps_circle" : "pad_b";
                case PromptAction.Interact: return ps ? "ps_triangle" : "pad_y";
                case PromptAction.Pause: return "pad_start";
                default: return "pad_dpad";
            }
        }

        public static string KeyName(PromptAction action)
        {
            switch (action)
            {
                case PromptAction.Confirm: return "Enter";
                case PromptAction.Interact: return "E";
                case PromptAction.Navigate: return "WASD";
                default: return "Esc";
            }
        }
    }
}
