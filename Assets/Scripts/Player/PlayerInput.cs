using System;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>Input since the previous read. The pressed flags are edges, not held states.</summary>
    public struct PlayerInputFrame
    {
        public Vector2 Move;
        public bool JumpHeld, JumpPressed, AttackPressed, MoveTechPressed, HealPressed;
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

        public void SetActive(bool active)
        {
            if (active) controls.Player.Enable();
            else controls.Player.Disable();
        }

        public PlayerInputFrame Read()
        {
            PlayerControls.PlayerActions player = controls.Player;
            return new PlayerInputFrame
            {
                Move = player.Move.ReadValue<Vector2>(),
                JumpHeld = player.Jump.IsPressed(),
                JumpPressed = player.Jump.WasPressedThisFrame(),
                AttackPressed = player.Attack.WasPressedThisFrame(),
                MoveTechPressed = player.Dash.WasPressedThisFrame(),
                HealPressed = player.Heal.WasPressedThisFrame()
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

        public void PressJump(bool hold = true) { frame.JumpPressed = true; frame.JumpHeld = hold; }
        public void PressAttack() => frame.AttackPressed = true;
        public void PressMoveTech() => frame.MoveTechPressed = true;
        public void PressHeal() => frame.HealPressed = true;

        public void SetActive(bool active) { }

        public PlayerInputFrame Read()
        {
            PlayerInputFrame result = frame;
            frame.JumpPressed = frame.AttackPressed = frame.MoveTechPressed = frame.HealPressed = false;
            return result;
        }
    }
}
