using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>Hanging on, sliding down and jumping off walls. Part of his normal movement. See Docs/Production/17.</summary>
    public partial class PlayerController
    {
        private const string WallHangClip = "wall_hang", WallSlideClip = "wall_slide", WallJumpClip = "wall_jump";

        private float wallSide;                   // 1: the wall is to his right
        private float lastWallSide;               // the wall he used last; 0 once he has touched the ground
        private int wallJumps;                    // off that wall without touching the ground
        private float hungFor;                    // on that wall, all visits together
        private float wallAway, wallGrace, wallPush, wallLetGo;
        private bool wallFresh;                   // gave him back his jump in the air

        /// <summary>Side of the wall he hangs on, or 0.</summary>
        public float WallSide => State == PlayerState.OnWall ? wallSide : 0f;
        public bool IsSliding => State == PlayerState.OnWall && !HangsOn;
        private bool HangsOn => wallJumps == 0 && hungFor < tuning.wallHangSeconds;

        private void TickWallTimers(float dt)
        {
            if (wallGrace > 0f) wallGrace -= dt;
            if (wallPush > 0f) wallPush -= dt;
            if (wallLetGo > 0f) wallLetGo -= dt;
            if (!IsGrounded) return;
            lastWallSide = 0f;
            wallJumps = 0;
            hungFor = wallGrace = wallPush = 0f;
            wallFresh = false;
        }

        private bool TryGrabWall()
        {
            // On the way from place to place there is nothing to hang on.
            if (IsGrounded || !controlEnabled || Travelling || wallLetGo > 0f || velocity.y > tuning.wallGrabRise || Mathf.Abs(moveInput.x) < 0.3f || moveInput.y < -0.5f) return false;
            float side = Mathf.Sign(moveInput.x);
            if (wallPush > 0f && side == wallSide || !TouchesWall(side) || HasFloorBelow(tuning.wallFloorGap)) return false;

            wallSide = side;
            if (side != lastWallSide)
            {
                lastWallSide = side;
                wallJumps = 0;
                hungFor = 0f;
                wallFresh = false;
            }
            if (!wallFresh) airJumpsUsed = 0;   // once per wall, or he could climb forever
            wallFresh = true;
            wallAway = wallGrace = 0f;
            jumpRising = flipping = false;
            throwPose = 0f;
            SetState(PlayerState.OnWall);
            Face(-side);
            velocity = new Vector2(0f, HangsOn ? 0f : Mathf.Max(velocity.y, -tuning.wallSlideSpeed));
            GameEvents.WallGrabbed?.Invoke(gameObject, side);
            return true;
        }

        private void TickWall(float dt)
        {
            Face(-wallSide);
            if (IsGrounded) { EnterNeutral(); return; }
            if (TryWallJump()) return;
            if (ActFromWall()) return;

            wallAway = moveInput.x * wallSide < -0.3f ? wallAway + dt : 0f;
            bool gone = !TouchesWall(wallSide);
            if (gone || downHeld || wallAway >= tuning.wallAwaySeconds || Travelling)
            {
                dropPress.Clear();
                wallGrace = gone || wallAway > 0f ? tuning.coyoteTime : 0f;
                wallLetGo = 0.2f;
                velocity.x = 0f;
                SetState(PlayerState.Airborne);
                return;
            }
            bool hangs = HangsOn;
            hungFor += dt;
            velocity = new Vector2(0f, hangs ? 0f : Mathf.MoveTowards(Mathf.Min(velocity.y, 0f), -tuning.wallSlideSpeed, tuning.gravity * dt));
        }

        // He looks out into the arena, so what he starts from here goes that way, even with the wall's direction held.
        private bool ActFromWall()
        {
            Vector2 held = moveInput;
            if (moveInput.x * wallSide > 0f) moveInput.x = 0f;
            bool acted = TryMoveTech() || TryAttack();
            moveInput = held;
            return acted;
        }

        private bool TryWallJump()
        {
            if (!jumpPress.Pending || State != PlayerState.OnWall && (wallGrace <= 0f || IsGrounded)) return false;
            float strength = Mathf.Max(0f, 1f - tuning.wallJumpFade * wallJumps);
            if (strength < 0.4f) strength = 0f;   // only a push off
            jumpPress.Clear();
            wallJumps++;
            wallGrace = 0f;
            wallPush = tuning.wallPushSeconds;
            Face(-wallSide);
            velocity = new Vector2(-wallSide * tuning.wallJumpSpeed.x, strength > 0f ? tuning.wallJumpSpeed.y * strength : 3f);
            jumpRising = strength > 0f;
            LeaveGround();
            flipping = true;
            if (HasClip(WallJumpClip)) Play(WallJumpClip);
            Bounds b = bodyCollider.bounds;
            GameEvents.WallJumped?.Invoke(gameObject, new Vector2(wallSide > 0f ? b.max.x : b.min.x, b.min.y + 0.5f), -wallSide);
            return true;
        }

        /// <summary>A wall stands beside his feet and beside his head, in one straight line.</summary>
        private bool TouchesWall(float side)
        {
            Bounds b = bodyCollider.bounds;
            float reach = b.extents.x + 0.09f;
            return Beside(b.min.y + 0.12f) && Beside(b.max.y - 0.05f) && Beside(b.max.y + 0.3f);

            bool Beside(float y)
            {
                int count = Physics2D.Raycast(new Vector2(b.center.x, y), new Vector2(side, 0f), Filter(tuning.wallMask, false), castHits, reach);
                for (int i = 0; i < count; i++) if (castHits[i].distance > 0f && castHits[i].normal.x * side < -0.95f) return true;
                return false;
            }
        }

        private bool HasFloorBelow(float within)
        {
            Bounds b = bodyCollider.bounds;
            int count = Physics2D.Raycast(new Vector2(b.center.x, b.min.y + 0.05f), Vector2.down, Filter(tuning.groundMask, false), castHits, within);
            for (int i = 0; i < count; i++) if (castHits[i].distance > 0f) return true;
            return false;
        }

        private void AnimateWall()
        {
            if (throwPose > 0f) return;
            string clip = HangsOn ? WallHangClip : WallSlideClip;
            animator.Play(HasClip(clip) ? clip : "fall");
        }
    }
}
