using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>What Funky learned from Mainstream Mantis, and his own five moves in their true style.</summary>
    public partial class PresentationRoot
    {
        private const float GlintAt = 0.5f;
        /// <summary>Where the ten quick cuts of the Swarm hang: way from his middle and angle. The sword is there in the picture.</summary>
        private static readonly Vector3[] SwarmCuts =
        {
            new Vector3(1.6f, 0.3f, 10f), new Vector3(-1.4f, 0.3f, 150f), new Vector3(-1.6f, 0.8f, 120f), new Vector3(0.9f, 1.6f, 70f), new Vector3(-0.3f, -0.8f, 250f),
            new Vector3(1.6f, -0.4f, -20f), new Vector3(-1.4f, -0.4f, 200f), new Vector3(1.6f, 0.9f, 40f), new Vector3(-0.6f, 1.7f, 100f), new Vector3(1.8f, 0f, -10f)
        };
        /// <summary>Where the emblems of the eight rivals show up around the boss: left, right, left and above him, never where the last one of that side still fades.</summary>
        private static readonly Vector2[] EncoreSpots = { new Vector2(-2.6f, 0.1f), new Vector2(2.6f, 2.2f), new Vector2(-2.6f, 2.2f), new Vector2(0f, 3.6f) };
        private const float EmblemHalf = 1.4f;
        /// <summary>Several criticals of the true style in a row would hide the boss: one large effect at a time, the rest small and see-through.</summary>
        private readonly ImpactCap trueImpacts = new ImpactCap(0.8f);
        private static readonly Color Faint = new Color(1f, 1f, 1f, 0.5f);
        private float untilGlint;

        public static Vector2 EncoreSpot(int beat) => EncoreSpots[beat % EncoreSpots.Length];

        private void HookHitmaker()
        {
            GameEvents.StoodStill += OnStoodStill;
            GameEvents.StillStruck += OnStillStruck;
            GameEvents.StillnessPaid += OnStillnessPaid;
            GameEvents.EncoreBeat += OnEncoreBeat;
        }

        private void UnhookHitmaker()
        {
            GameEvents.StoodStill -= OnStoodStill;
            GameEvents.StillStruck -= OnStillStruck;
            GameEvents.StillnessPaid -= OnStillnessPaid;
            GameEvents.EncoreBeat -= OnEncoreBeat;
        }

        private Vector2 AtHisFace(float facing) => (Vector2)player.transform.position + new Vector2(facing * 0.35f, 1.45f);

        private void BeginHitmaker(GameObject attacker, string moveId)
        {
            untilGlint = 0f;
            if (attacker == null || playerController == null) return;
            if (moveId == MoveIds.FinalCutRemix) untilGlint = GlintAt / playerController.AttackSpeed;
            else if (moveId == MoveIds.LeafSwayRemix) fx.Play(Vfx.LeafFall, attacker.transform.position, playerController.Facing, FxOrder.UnderFunky, null, 0, null, 0.46f / playerController.AttackSpeed);
            else if (moveId == MoveIds.SwarmRemix || moveId == MoveIds.TrueBananaBoogie) FootDust(attacker, Vfx.DustJump);
        }

        private void TickHitmaker()
        {
            if (untilGlint <= 0f) return;
            if (playerController == null || playerController.CurrentMoveId != MoveIds.FinalCutRemix) { untilGlint = 0f; return; }
            untilGlint -= Time.deltaTime;
            if (untilGlint <= 0f) fx.Play(Vfx.FinalGlint, AtHisFace(playerController.Facing), playerController.Facing, FxOrder.Glint, player.transform);
        }

        /// <returns>False when the move is none of these.</returns>
        private bool HitmakerRemix(Transform attacker, string moveId, Vector2 center, float facing, int hitNumber)
        {
            Vector2 feet = attacker.position;
            var side = new Vector2(feet.x, center.y);
            switch (moveId)
            {
                case MoveIds.SignHereRemix:
                    fx.Play(Vfx.SignLine, center, facing, FxOrder.Slash, attacker, 1);
                    fx.Play(Vfx.SignName, center + new Vector2(facing * 0.4f, 0.7f), 1f, FxOrder.UnderFunky);   // never mirrored: it is writing
                    Shake(remixSlamShake * 0.3f);
                    return true;
                case MoveIds.FinePrintRemix:
                    fx.Play(Vfx.PrintCut + Mathf.Min(hitNumber + 1, 3), center, facing, FxOrder.Slash, attacker, 1);
                    if (hitNumber == 2) fx.Play(Vfx.PrintPaper, center, facing, FxOrder.UnderFunky);
                    Shake(remixSlamShake * (hitNumber == 2 ? 0.5f : 0.2f));
                    return true;
                case MoveIds.LeafSwayRemix:
                    fx.Play(Vfx.LeafCut, feet, facing, FxOrder.Slash, attacker, 1);
                    Shake(remixSlamShake * 0.8f);
                    return true;
                case MoveIds.SwarmRemix:
                    if (hitNumber >= SwarmCuts.Length)
                    {
                        fx.Play(Vfx.SwarmEnd, center, facing, FxOrder.Slash, null, flashes.Allow(Time.unscaledTime) ? 0 : fx.CalmStart(Vfx.SwarmEnd));
                        Shake(remixSlamShake * 0.7f);
                        return true;
                    }
                    Vector3 cut = SwarmCuts[hitNumber];
                    fx.Play(Vfx.SwarmCut, center + new Vector2(cut.x * facing, cut.y), facing, FxOrder.Slash, attacker, 1, null, 0f, default, cut.z * facing);
                    Shake(remixSlamShake * 0.12f);
                    return true;
                case MoveIds.FinalCutRemix:
                    fx.Play(Vfx.FinalCut + Mathf.Min(hitNumber + 1, 3), center, facing, FxOrder.Slash, null, 1);
                    if (hitNumber == 2) fx.Play(Vfx.FinalBreak, center, facing, FxOrder.Slash, null, flashes.Allow(Time.unscaledTime) ? 0 : fx.CalmStart(Vfx.FinalBreak));
                    Shake(remixSlamShake * (hitNumber == 2 ? 1.4f : 0.4f));
                    return true;

                case MoveIds.TrueQuickDraw:
                    fx.Play(hitNumber == 0 ? Vfx.TrueQuickDraw : Vfx.TrueQuickDraw2, side, facing, FxOrder.Slash, attacker, 1);
                    return true;
                case MoveIds.TrueRake:
                    if (hitNumber < 2) { fx.Play(hitNumber == 0 ? Vfx.TrueRakeA : Vfx.TrueRakeB, side, facing, FxOrder.Slash, attacker, 1); return true; }
                    fx.Play(Vfx.TrueRake3, center, facing, FxOrder.Slash, attacker, 1);
                    Shake(remixSlamShake * 0.4f);
                    return true;
                case MoveIds.TrueBananaBoogie:
                    if (hitNumber == 0) { fx.Play(Vfx.TrueBananaBoogie, side, facing, FxOrder.Slash, attacker, 1); return true; }
                    if (playerController != null && playerController.IsGrounded)
                    {
                        fx.Play(Vfx.TrueBananaLand, feet, facing, FxOrder.UnderFunky);
                        fx.Play(Vfx.DustLand, feet, facing, FxOrder.Dust);
                    }
                    else fx.Play(Vfx.HitRing, center, facing, FxOrder.UnderFunky);   // begun in the air there is no floor to land on
                    Shake(remixSlamShake * 0.6f);
                    return true;
                case MoveIds.TrueCyclone:
                    if (hitNumber == 0) fx.Play(Vfx.TrueCyclone, side, facing, FxOrder.Slash, attacker);
                    else if (hitNumber == 3) { fx.Play(Vfx.TrueCycloneOut, side, facing, FxOrder.Slash, attacker, 1); Shake(remixSlamShake * 0.5f); }
                    return true;
                case MoveIds.TrueExecution:
                    if (hitNumber == 0) { fx.Play(Vfx.TrueExecution, side, facing, FxOrder.Slash, attacker); return true; }
                    fx.Play(Vfx.TrueExecutionBloom, center, facing, FxOrder.Slash, null, flashes.Allow(Time.unscaledTime) ? 0 : fx.CalmStart(Vfx.TrueExecutionBloom));
                    Shake(remixSlamShake * 0.8f);
                    return true;
                default: return false;
            }
        }

        // ---------------------------------------------------------------- Stand Still

        private void FreezeLikeALeaf(GameObject user)
        {
            style = MoveStyles.For(MoveTechIds.StandStill);
            StampMark(user.transform, MoveTechIds.StandStill);
            fx.Play(Vfx.LeafFall, user.transform.position, playerController != null ? playerController.Facing : 1f, FxOrder.UnderFunky, null, 0, null, playerController != null ? playerController.standStill.window : 0.35f);
        }

        private void OnStoodStill(GameObject user, Vector2 from, Vector2 to, float facing, bool moved)
        {
            SetPlayer(user);
            var body = new Vector2(0f, 0.8f);
            fx.Play(Vfx.StillLeaf, from, facing, FxOrder.Slash);
            if (!moved) return;
            fx.Play(Vfx.StillGo, from + body, facing, FxOrder.UnderFunky);
            fx.Play(Vfx.StillCome, to + body, playerController != null ? playerController.Facing : facing, FxOrder.UnderFunky);
        }

        private void OnStillStruck(GameObject user, Vector2 center, float facing)
        {
            fx.Play(Vfx.StillCut, center, facing, FxOrder.Slash, null, 1);
            Shake(remixSlamShake * 0.5f);
        }

        /// <summary>A short light in his glasses: this combo is stronger.</summary>
        private void OnStillnessPaid(GameObject user)
        {
            SetPlayer(user);
            fx.Play(Vfx.FinalGlint, AtHisFace(playerController != null ? playerController.Facing : 1f), 1f, FxOrder.Glint, user.transform);
        }

        // ---------------------------------------------------------------- Greatest Hits

        /// <summary>With the boss at the edge of the picture his emblems move in.</summary>
        private static Vector2 InThePicture(Vector2 at)
        {
            Camera view = Camera.main;
            if (view == null || !view.orthographic) return at;
            float half = view.orthographicSize * view.aspect - EmblemHalf, middle = view.transform.position.x;
            return new Vector2(Mathf.Clamp(at.x, middle - half, middle + half), at.y);
        }

        /// <summary>One rival after another: his emblem behind the boss, his star on him.</summary>
        private void OnEncoreBeat(GameObject user, string bossId, Vector2 at)
        {
            MoveStyle rival = MoveStyles.OfBoss(bossId);
            if (rival == null) return;
            int beat = System.Array.IndexOf(BossIds.Standard, bossId);
            var shift = new Vector2(beat % 2 == 0 ? -0.6f : 0.6f, (beat % 4 - 1.5f) * 0.35f);
            fx.Play(rival.Mark, InThePicture(at + EncoreSpot(beat)), 1f, FxOrder.Behind);
            fx.Play(rival.HitStar, at + shift, beat % 2 == 0 ? 1f : -1f, FxOrder.Spark, null, fx.CalmStart(rival.HitStar));
        }
    }
}
