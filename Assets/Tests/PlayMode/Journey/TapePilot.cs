using System;
using UnityEngine;

namespace FunkyMonkey.Tests
{
    /// <summary>
    /// A patient beginner: does what the goal line says and nothing cleverer. It presses the same buttons a player has, so a
    /// track it can finish can be finished with what the track lends.
    /// </summary>
    public sealed class TapePilot
    {
        private readonly TutorialDirector tape;
        private readonly ScriptedPlayerInput input;
        private PlayerController Funky => tape.Player;
        private float X => Funky.transform.position.x;
        private float Y => Funky.transform.position.y;
        private float VelocityY => Funky.GetComponent<Rigidbody2D>().linearVelocity.y;
        private float warnedAt = -9f, landsAt = -9f, lastPress, wait;
        private string warned = "";
        private int plays;
        private ComboSlot lastSlot;

        public TapePilot(TutorialDirector director, ScriptedPlayerInput scripted)
        {
            tape = director;
            input = scripted;
            GameEvents.BossTelegraph += OnWarning;
            GameEvents.PlayerAttackStarted += OnAttack;
        }

        public void Dispose()
        {
            GameEvents.BossTelegraph -= OnWarning;
            GameEvents.PlayerAttackStarted -= OnAttack;
        }

        private void OnWarning(GameObject who, string id, float seconds) { warned = id; warnedAt = Time.time; landsAt = Time.time + seconds + (id == ShowtimeDummy.Pogo ? ShowtimeDummy.PogoFlight : 0f); }
        private void OnAttack(GameObject who, string id, ComboSlot slot) { lastSlot = slot; plays++; }

        private bool Every(float seconds)
        {
            if (Time.time - lastPress < seconds) return false;
            lastPress = Time.time;
            return true;
        }

        private bool Go(float x, float near = 0.3f)
        {
            float away = x - X;
            input.Move = Mathf.Abs(away) > near ? new Vector2(Mathf.Sign(away), 0f) : Vector2.zero;
            return Mathf.Abs(away) <= near;
        }

        private float RivalX => tape.Samurai != null ? tape.Samurai.transform.position.x : tape.Dummy.transform.position.x;

        /// <summary>Beside the rival, face to face.</summary>
        private bool Beside(float gap = 1.6f)
        {
            float away = RivalX - X;
            if (Mathf.Abs(away) > gap + 0.4f) { input.Move = new Vector2(Mathf.Sign(away), 0f); return false; }
            if (Mathf.Sign(away) != Funky.Facing) { input.Move = new Vector2(Mathf.Sign(away) * 0.6f, 0f); return false; }
            input.Move = Vector2.zero;
            return true;
        }

        private void Slash() { if (Beside() && Every(0.12f)) input.PressAttack(); }

        /// <summary>Once per frame while the player has the controls.</summary>
        public void Tick()
        {
            input.Move = Vector2.zero;
            input.AttackHeld = input.JumpHeld = false;
            switch (tape.TrackIndex)
            {
                case 0: Walk(); break;
                case 1: Combo(); break;
                case 2: Dodge(); break;
                case 3: Drink(); break;
                case 4: Stagger(); break;
                case 5: Throw(); break;
                case 6: if (tape.StepIndex == 0) Slash(); else if (Every(0.5f)) input.PressRemix(); break;
                case 7: Slash(); break;
                case 8: Loadout(); break;
                case 9: Steps(); break;
                case 10: Tour(); break;
                case 11: Duel(); break;
            }
        }

        private void Leap(float x)
        {
            input.JumpHeld = true;
            if (Funky.IsGrounded) { if (Every(0.3f)) input.PressJump(); }
            else if (VelocityY < 1f && Every(0.3f)) input.PressJump();
            if (Mathf.Abs(x - X) > 0.3f) input.Move = new Vector2(Mathf.Sign(x - X), 0f);
        }

        private void Walk()
        {
            float low = WalkTheWalk.Low.x, high = WalkTheWalk.High.x;
            bool onLow = Funky.IsGrounded && Mathf.Abs(Y - WalkTheWalk.Low.y) < 0.3f, onHigh = Funky.IsGrounded && Mathf.Abs(Y - WalkTheWalk.High.y) < 0.3f;
            bool onFloor = Funky.IsGrounded && Y < 0.3f;
            switch (tape.StepIndex)
            {
                case 0: Go(WalkTheWalk.MarkerX); break;
                case 1: if (!onFloor || Go(low)) { if (!Funky.IsGrounded || onFloor) Leap(low); } break;
                case 2:
                    if (onFloor) { if (Go(low)) Leap(low); }
                    else if (onLow) { if (Go(low + 1.6f)) Leap(high); }
                    else if (!onHigh) Leap(Y > WalkTheWalk.Low.y + 0.5f ? high : low + 1f);
                    break;
                case 3:
                    if (onHigh) input.Move = Every(0.4f) ? Vector2.down : Vector2.zero;
                    break;
                case 4:
                case 5:
                    input.JumpHeld = true;
                    if (Funky.State == PlayerState.OnWall) { input.Move = Vector2.right; if (tape.StepIndex == 5 && Every(0.4f)) input.PressJump(); }
                    else if (onFloor) { if (Go(WalkTheWalk.WallX - 1.6f)) Leap(WalkTheWalk.WallX); }
                    else if (Time.time - lastPress > 0.25f) input.Move = Vector2.right;
                    break;
                case 6:
                    if (onFloor) { if (Go(WalkTheWalk.Cassette.x)) Leap(WalkTheWalk.Cassette.x); }
                    else Leap(WalkTheWalk.Cassette.x);
                    break;
            }
        }

        private void Combo()
        {
            if (tape.StepIndex == 0) { Slash(); return; }
            if (!Beside()) return;
            if (tape.StepIndex == 1) { input.AttackHeld = true; if (Funky.State != PlayerState.Attacking && Every(0.6f)) input.PressAttack(); return; }
            // Two parts, a pause, one part.
            if (Funky.State == PlayerState.Attacking) { if (lastSlot == ComboSlot.Opener && Every(0.2f)) input.PressAttack(); wait = Time.time + 2.2f; return; }
            if (Time.time > wait && Every(0.5f)) input.PressAttack();
        }

        private void Dodge()
        {
            switch (tape.StepIndex)
            {
                case 0:
                    if (tape.Dummy.IsCommitted) input.Move = new Vector2(Mathf.Sign(X - RivalX), 0f);
                    else Beside(1.4f);
                    break;
                case 1:
                    if (tape.Dummy.IsCommitted) { if (Time.time > landsAt - 0.08f && Every(0.6f)) input.PressMoveTech(); }
                    else Beside(1.4f);
                    break;
                case 2:
                    if (Funky.State == PlayerState.Attacking) { if (Every(0.12f)) input.PressMoveTech(); }
                    else if (Every(0.9f)) input.PressAttack();
                    break;
                default: if (Every(1.4f)) input.PressMoveTech(); break;
            }
        }

        private void Drink()
        {
            if (tape.StepIndex == 0) { if (Every(1f)) input.PressHeal(); }
            else Slash();
        }

        private void Stagger() { if (tape.StepIndex < 2) Slash(); else Beside(1.4f); }

        private void Throw()
        {
            switch (tape.StepIndex)
            {
                case 0: if (Every(0.8f)) input.PressOffHand(); break;
                case 1:
                    if (Funky.State == PlayerState.Attacking) { if (Every(0.12f)) input.PressOffHand(); }
                    else if (Beside() && Every(0.7f)) input.PressAttack();
                    break;
                default:
                    if (Funky.OffHandCharges > 0 && !emptied) { if (Every(0.4f)) input.PressOffHand(); }
                    else { emptied = true; Slash(); }
                    break;
            }
        }
        private bool emptied;

        private void Loadout()
        {
            if (tape.StepIndex == 1) { Slash(); return; }
            if (tape.Ui.Loadout.IsOpen || !Go(MakeItYours.DeckX) || !Every(1f)) return;
            tape.Interact();
        }

        private void Steps()
        {
            if (tape.StepIndex == 1)
            {
                if (tape.Dummy.IsCommitted) { if (Time.time > landsAt - 0.12f && Every(1f)) input.PressMoveTech(); }
                else Beside(1.4f);
                return;
            }
            float side = Mathf.Sign(RivalX - X);
            input.Move = new Vector2(side, 0f);
            if (Mathf.Abs(RivalX - X) > 2.6f) return;
            if (Every(1.2f)) input.PressMoveTech();
        }

        private void Tour()
        {
            if (tape.StepIndex == 0) { if (!tape.Ui.Relics.IsOpen && Go(TutorialRoom.DeviceX(0)) && Every(1f)) tape.Interact(); }
            else if (tape.StepIndex == 2)
            {
                int next = 1 + tape.Current.Done;
                if (Go(TutorialRoom.DeviceX(next), 0.2f)) input.Move = Vector2.zero;
            }
            else if (tape.StepIndex == 3 && Every(0.3f)) input.PressAttack();
        }

        private void Duel()
        {
            if (tape.StepIndex == 0) { if (Go(Showtime.GateX) && Every(1f)) tape.Interact(); return; }
            ShowtimeDummy rival = tape.Samurai;
            if (rival == null) return;
            float left = landsAt - Time.time;
            bool coming = rival.IsCommitted;
            if (coming && warned == ShowtimeDummy.Encore)
            {
                float way = Mathf.Sign(X - RivalX);
                if (X < 2.5f || X > 26.5f) { if (Every(0.7f)) { input.Move = new Vector2(-way, 0f); input.PressMoveTech(); } }
                else input.Move = new Vector2(way, 0f);
                return;
            }
            if (coming && warned == ShowtimeDummy.Sweep) { if (left < 0.12f && Funky.IsGrounded && Every(0.5f)) input.PressJump(); input.JumpHeld = true; return; }
            if (coming) { if (left < 0.1f && left > -0.6f && Every(0.7f)) input.PressMoveTech(); return; }
            if (Funky.Vitals.Health < 40f && Funky.Vitals.Flasks > 0) { if (Every(0.8f)) input.PressHeal(); return; }
            if (Funky.RemixMeter >= 1f && Every(0.6f)) { input.PressRemix(); return; }
            Slash();
        }
    }
}
