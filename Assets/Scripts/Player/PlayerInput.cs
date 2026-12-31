using System;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>Input since the previous read. The pressed flags are edges, not held states.</summary>
    public struct PlayerInputFrame
    {
        public Vector2 Move;
        public bool JumpHeld, AttackHeld, JumpPressed, AttackPressed, MoveTechPressed, HealPressed, RemixPressed, OffHandPressed, SwordPressed;
        /// <summary>A direction was tapped twice. Only a Move Tech that travels answers to it.</summary>
        public bool DirectionTapped;
    }

    public interface IPlayerInputSource
    {
        void SetActive(bool active);
        /// <summary>Called once per rendered frame.</summary>
        PlayerInputFrame Read();
    }

    /// <summary>Real devices, through the generated Input System wrapper.</summary>
    public sealed class PlayerControlsInput : IPlayerInputSource, IDisposable
    {
        private readonly PlayerControls controls = new PlayerControls();
        private readonly DoubleTap doubleTap = new DoubleTap();

        public void SetActive(bool active)
        {
            doubleTap.Reset();
            if (active) controls.Player.Enable();
            else controls.Player.Disable();
        }

        public PlayerInputFrame Read()
        {
            PlayerControls.PlayerActions player = controls.Player;
            Vector2 move = player.Move.ReadValue<Vector2>();
            bool tapped = doubleTap.Tick(move.x, Time.unscaledDeltaTime);
            return new PlayerInputFrame
            {
                Move = move,
                JumpHeld = player.Jump.IsPressed(),
                JumpPressed = player.Jump.WasPressedThisFrame(),
                AttackHeld = player.Attack.IsPressed(),
                AttackPressed = player.Attack.WasPressedThisFrame(),
                MoveTechPressed = player.Dash.WasPressedThisFrame(),
                DirectionTapped = tapped,
                HealPressed = player.Heal.WasPressedThisFrame(),
                RemixPressed = player.Remix.WasPressedThisFrame(),
                OffHandPressed = player.Offhand.WasPressedThisFrame(),
                SwordPressed = player.Sword.WasPressedThisFrame()
            };
        }

        public void Dispose()
        {
            controls.Player.Disable();
            controls.Dispose();
        }
    }

    /// <summary>Input driven by code, for tests and scripted sequences. Presses wait until the next read.</summary>
    public sealed class ScriptedPlayerInput : IPlayerInputSource
    {
        private PlayerInputFrame frame;

        public Vector2 Move { get => frame.Move; set => frame.Move = value; }
        public bool JumpHeld { get => frame.JumpHeld; set => frame.JumpHeld = value; }

        public bool AttackHeld { get => frame.AttackHeld; set => frame.AttackHeld = value; }

        public void PressJump(bool hold = true) { frame.JumpPressed = true; frame.JumpHeld = hold; }
        public void PressAttack() => frame.AttackPressed = true;
        public void PressMoveTech() => frame.MoveTechPressed = true;
        public void PressHeal() => frame.HealPressed = true;
        public void PressRemix() => frame.RemixPressed = true;
        public void PressOffHand() => frame.OffHandPressed = true;
        public void PressSword() => frame.SwordPressed = true;

        public void SetActive(bool active) { }

        public PlayerInputFrame Read()
        {
            PlayerInputFrame result = frame;
            frame.JumpPressed = frame.AttackPressed = frame.MoveTechPressed = frame.HealPressed = frame.RemixPressed = frame.OffHandPressed = frame.SwordPressed = frame.DirectionTapped = false;
            return result;
        }
    }
}
