using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>Electro Pop Flamingo: her steps, her copies, the light and the cameras, and what Funky learned from her.</summary>
    public partial class PresentationRoot
    {
        /// <summary>Length of the closing ring as it is drawn. A shorter warning starts further into it, so it always meets the flash.</summary>
        public const float PoseRingSeconds = 0.6f;
        private const float PoseRingFps = 20f, KickReach = 2.7f, SpinSize = 2.4f, BurstGap = 0.12f;

        private AuraFx popSpin, popLight, dazzle, ownLight, starSpin;
        private float dazzleLeft, popLightLeft, ownLightLeft, untilBurstShake, untilPetals;
        private bool stepping;
        private BossHazard novaMark;

        private bool IsPop => bossController != null && bossController.definition != null && bossController.definition.id == BossIds.ElectroPopFlamingo;

        private void CreatePop()
        {
            popSpin = AuraFx.Create(transform, "Pop Spin");
            popLight = AuraFx.Create(transform, "Pop Spotlight");
            dazzle = AuraFx.Create(transform, "Dazzled");
            ownLight = AuraFx.Create(transform, "Own Spotlight");
            starSpin = AuraFx.Create(transform, "Star Spin");
        }

        private void HookPop()
        {
            GameEvents.SpotMoved += OnSpotMoved;
            GameEvents.SpotFlashed += OnSpotFlashed;
            GameEvents.StepMarked += OnStepMarked;
            GameEvents.CopyAppeared += OnCopyAppeared;
            GameEvents.CopyBroken += OnCopyBroken;
            GameEvents.FunkySlowed += OnFunkySlowed;
            GameEvents.PoseTaken += OnPoseTaken;
            GameEvents.BossSpotlit += OnBossSpotlit;
            GameEvents.HoloPlatform += OnHoloPlatform;
            GameEvents.PlayerSpotlit += OnPlayerSpotlit;
        }

        private void UnhookPop()
        {
            GameEvents.SpotMoved -= OnSpotMoved;
            GameEvents.SpotFlashed -= OnSpotFlashed;
            GameEvents.StepMarked -= OnStepMarked;
            GameEvents.CopyAppeared -= OnCopyAppeared;
            GameEvents.CopyBroken -= OnCopyBroken;
            GameEvents.FunkySlowed -= OnFunkySlowed;
            GameEvents.PoseTaken -= OnPoseTaken;
            GameEvents.BossSpotlit -= OnBossSpotlit;
            GameEvents.HoloPlatform -= OnHoloPlatform;
            GameEvents.PlayerSpotlit -= OnPlayerSpotlit;
            ClearPop();
            ownLightLeft = 0f;
            ownLight.Hide();
            starSpin.Hide();
            stepping = false;
        }

        /// <summary>Whatever she was up to is over. Funky's own light stays.</summary>
        private void ClearPop()
        {
            popLightLeft = dazzleLeft = 0f;
            novaMark = null;
            popSpin.Hide();
            popLight.Hide();
            dazzle.Hide();
        }

        // ---------------------------------------------------------------- frame

        private void TickPop()
        {
            float dt = Time.deltaTime;
            untilBurstShake -= dt;
            untilPetals -= dt;
            popLightLeft -= dt;
            dazzleLeft -= dt;
            ownLightLeft -= dt;

            bool spins = IsPop && bossController.State == BossState.Attacking && bossController.CurrentAttackId == ElectroPopFlamingoBoss.StarSpin;
            if (spins) popSpin.Show(Vfx.PopSpin, boss.transform, new Vector2(0f, 0.65f), FxOrder.BossSlash, 1f, bossController.Facing < 0f);
            else popSpin.Hide();
            if (popLightLeft > 0f && boss != null) popLight.Show(Vfx.PopSpotlight, boss.transform, Vector2.zero, FxOrder.Behind);
            else popLight.Hide();

            bool alive = playerController != null && playerVitals != null && playerVitals.IsAlive;
            if (alive && dazzleLeft > 0f) dazzle.Show(Vfx.PopDazzle, player.transform, new Vector2(0f, 0.95f), FxOrder.Spark);
            else dazzle.Hide();
            if (alive && ownLightLeft > 0f) ownLight.Show(Vfx.SpotlightAura, player.transform, Vector2.zero, FxOrder.UnderFunky);
            else ownLight.Hide();
            if (alive && playerController.State == PlayerState.Attacking && playerController.CurrentMoveId == MoveIds.StarSpinRemix && swing > 0 && swing < 6)
                starSpin.Show(Vfx.StarSpinLoop, player.transform, new Vector2(0f, 0.7f), FxOrder.UnderFunky, 1f, playerController.Facing < 0f);
            else starSpin.Hide();

            // The light goes on again where the step ends.
            bool now = alive && playerController.MoveTech is SpotlightStepTech step && step.IsActive && !step.CanCancel;
            if (stepping && !now && alive) fx.Play(Vfx.SpotIn, (Vector2)player.transform.position + new Vector2(0f, 0.9f), playerController.Facing, FxOrder.UnderFunky, player.transform, fx.CalmStart(Vfx.SpotIn));
            stepping = now;
        }

        // ---------------------------------------------------------------- her steps and her copies

        /// <summary>A pool of light where somebody will stand, and in red how far the kick reaches from there.</summary>
        private void OnStepMarked(GameObject who, Vector2 where, float seconds)
        {
            if (!IsPop || player == null) return;
            fx.Play(Vfx.PopStepMark, where, 1f, FxOrder.Dust, null, 0, null, seconds);
            float side = player.transform.position.x >= where.x ? 1f : -1f;
            telegraphs.Dash(bossController, where.x - side * 0.1f, where.x + side * KickReach, seconds, where.y - bossController.FloorY);
        }

        private void OnCopyAppeared(GameObject copy, Vector2 at) =>
            fx.Play(Vfx.PopCopyOut, at + new Vector2(0f, 1.3f), 1f, FxOrder.Behind, null, fx.CalmStart(Vfx.PopCopyOut));

        private void OnCopyBroken(GameObject copy, Vector2 at)
        {
            Bright(Vfx.PopHoloBreak, at, FxOrder.Spark);
            Shake(swingShake);
            HitstopController.Request(0.04f);
        }

        /// <summary>One of her copies kicks. It is not the boss, so nothing may take it for her.</summary>
        private bool CopyKicks(GameObject attacker, Vector2 center, float facing)
        {
            if (attacker.GetComponent<PopHologram>() == null) return false;
            fx.Play(Vfx.PopRibbonLow, center, facing, FxOrder.BossSlash, null, 1);
            Shake(swingShake * 0.7f);
            return true;
        }

        // ---------------------------------------------------------------- light and cameras

        /// <summary>The floor draws the light itself. If it is outside the picture, a gold star at the edge says where.</summary>
        private void OnSpotMoved(Vector2 panel, float seconds)
        {
            if (arenaCamera == null) return;
            var lens = arenaCamera.GetComponent<Camera>();
            float half = lens != null ? lens.orthographicSize * lens.aspect : 10f, away = panel.x - arenaCamera.transform.position.x;
            if (Mathf.Abs(away) < half - 0.5f) return;
            fx.Play(Vfx.PopPoseOk, new Vector2(arenaCamera.transform.position.x + Mathf.Sign(away) * (half - 1.4f), panel.y + 2f), 1f, FxOrder.Glint, null, fx.CalmStart(Vfx.PopPoseOk));
        }

        private void OnSpotFlashed(Vector2 panel, bool inside, int count)
        {
            if (!inside)
            {
                fx.Play(Vfx.PopMiss, panel, 1f, FxOrder.Dust, null, fx.CalmStart(Vfx.PopMiss));
                Shake(slamShake);
                return;
            }
            Bright(Vfx.PopCheer, panel, FxOrder.Dust);
            confetti.Burst(panel + new Vector2(0f, 1.5f), 6 + count * 3, 0f);
            Shake(answerShake);
            if (arenaCamera != null) arenaCamera.PunchIn(Mathf.Min(1f, 0.3f + count * 0.1f));
        }

        private void OnFunkySlowed(GameObject user, float seconds)
        {
            SetPlayer(user);
            dazzleLeft = seconds;
            if (playerFlash != null) playerFlash.Flash(PopColors.Blush, PopColors.Aqua, false);
        }

        private void OnPoseTaken(GameObject user, bool still, float seconds)
        {
            SetPlayer(user);
            if (user == null) return;
            Vector2 middle = (Vector2)user.transform.position + new Vector2(0f, 0.95f);
            if (seconds > 0f)
            {
                fx.Play(Vfx.PopPoseRing, middle, 1f, FxOrder.Signal, user.transform, PoseRingStart(seconds));
                return;
            }
            // Only ever stars of light, never the whole picture.
            Vector2 view = arenaCamera != null ? (Vector2)arenaCamera.transform.position : middle;
            Bright(Vfx.PopCameraFlash, view + new Vector2(-6.5f, 2.6f), FxOrder.Behind);
            fx.Play(Vfx.PopCameraFlash, view + new Vector2(6.8f, 3.2f), -1f, FxOrder.Behind, null, fx.CalmStart(Vfx.PopCameraFlash));
            if (still) fx.Play(Vfx.PopPoseOk, middle + new Vector2(0f, 1.9f), 1f, FxOrder.Signal, null, fx.CalmStart(Vfx.PopPoseOk));
        }

        /// <summary>First picture of the ring, so that the last one falls together with the flash.</summary>
        public static int PoseRingStart(float seconds) => Mathf.Clamp(Mathf.RoundToInt((PoseRingSeconds - seconds) * PoseRingFps), 0, 11);

        private void OnBossSpotlit(GameObject source, float seconds) => popLightLeft = seconds;

        private void OnPlayerSpotlit(float seconds, int percent) => ownLightLeft = seconds;

        private void OnHoloPlatform(Vector2 where, bool solidAgain)
        {
            string effect = solidAgain ? Vfx.PopRing : Vfx.PopHoloBreak;
            fx.Play(effect, where, 1f, FxOrder.Behind, null, fx.CalmStart(effect));
        }

        // ---------------------------------------------------------------- her attacks

        private void PopHazardSpawned(BossHazard hazard)
        {
            switch (hazard.Spec.Kind)
            {
                case BossHazardKind.NovaMark:
                    // She leaps out of the picture; from here on only her mark is there.
                    novaMark = hazard;
                    var feet = new Vector2(hazard.Position.x, bossController != null ? bossController.FloorY : hazard.Position.y);
                    fx.Play(Vfx.PopRing, feet + new Vector2(0f, 0.6f), 1f, FxOrder.BossSlash);
                    fx.Play(Vfx.DustSlam, feet, 1f, FxOrder.Dust);
                    Shake(slamShake);
                    break;
                case BossHazardKind.Petals:
                    if (untilPetals > 0f) break;   // one snap sends a wave to each side
                    untilPetals = BurstGap;
                    Bright(Vfx.PopCascade, BossCenter(), FxOrder.BossSlash);
                    Shake(swingShake);
                    break;
                case BossHazardKind.FloorStar when arenaCamera != null:
                    // It comes from outside the picture.
                    var lens = arenaCamera.GetComponent<Camera>();
                    float half = (lens != null ? lens.orthographicSize * lens.aspect : 10f) - 0.6f, middle = arenaCamera.transform.position.x;
                    fx.Play(Vfx.TelGlint, new Vector2(Mathf.Clamp(hazard.Position.x, middle - half, middle + half), hazard.Position.y), 1f, FxOrder.Glint);
                    break;
            }
        }

        private void PopHazardLaunched(BossHazardKind kind)
        {
            if (kind == BossHazardKind.NovaMark && novaMark != null)
            {
                // It stops, fills with light, and from now on it is where she lands.
                fx.Play(Vfx.PopRing, novaMark.Position, 1f, FxOrder.Dust);
                Shake(slamShake);
            }
            if (kind == BossHazardKind.NovaRay) Shake(slamShake);
            if (kind != BossHazardKind.StarBurst || untilBurstShake > 0f) return;
            untilBurstShake = BurstGap;   // eight of them go off together
            Shake(swingShake);
        }

        /// <summary>Where the warning of a landing belongs: her mark follows Funky, but not as fast as he runs.</summary>
        private Transform LandingTarget(string attackId) =>
            attackId == ElectroPopFlamingoBoss.NovaLanding && novaMark != null && novaMark.InUse ? novaMark.transform : player != null ? player.transform : null;

        /// <returns>False if the attack is not hers.</returns>
        private bool PopStrike(string attackId, Vector2 feet, Vector2 center, float facing)
        {
            Transform follow = boss.transform;
            int kick = OwlSwing(attackId);
            switch (attackId)
            {
                case ElectroPopFlamingoBoss.SpotlightStep:
                    fx.Play(Vfx.PopRibbonLow, center, facing, FxOrder.BossSlash, follow, 1);
                    Shake(swingShake);
                    return true;
                case ElectroPopFlamingoBoss.SupernovaFinale when kick >= 3:
                    if (kick > 3) return true;
                    Bright(Vfx.PopNova, feet, FxOrder.BossSlash);
                    fx.Play(Vfx.DustSlam, feet, facing, FxOrder.Dust);
                    fx.Play(Vfx.DustSlam, feet, -facing, FxOrder.Dust);
                    Shake(slamShake + 0.35f);
                    if (arenaCamera != null) arenaCamera.PunchIn(closerPunch);
                    return true;
                case ElectroPopFlamingoBoss.FlashDance:
                case ElectroPopFlamingoBoss.SupernovaFinale:
                    // Low, high, low.
                    fx.Play(kick == 1 ? Vfx.PopRibbonHigh : Vfx.PopRibbonLow, center + new Vector2(0f, kick == 1 ? -0.3f : 0.15f), facing, FxOrder.BossSlash, follow, 1);
                    if (bossFlash != null) bossFlash.Trail(0.2f);
                    Shake(swingShake);
                    return true;
                case ElectroPopFlamingoBoss.GlitterBurst:
                    fx.Play(Vfx.PopRing, center, facing, FxOrder.BossSlash, follow);
                    Shake(swingShake);
                    return true;
                case ElectroPopFlamingoBoss.PrismFan:
                    fx.Play(Vfx.PopRayFlash, feet + new Vector2(facing * 1.1f, 2.7f), facing, FxOrder.BossSlash, null, fx.CalmStart(Vfx.PopRayFlash));
                    Shake(swingShake * 0.7f);
                    return true;
                case ElectroPopFlamingoBoss.StarSpin:
                    fx.Play(Vfx.DustDodge, feet, facing, FxOrder.Dust);
                    if (bossFlash != null) bossFlash.Trail(SpinSize * 0.4f);
                    Shake(swingShake);
                    return true;
                case ElectroPopFlamingoBoss.Copycat:
                    // The first call is only the copies stepping out.
                    if (bossController.StateTime < 0.3f) return true;
                    fx.Play(Vfx.PopRibbonLow, center, facing, FxOrder.BossSlash, follow, 1);
                    Shake(swingShake);
                    return true;
                case ElectroPopFlamingoBoss.StarlightCascade:   // the snaps come with their petals
                case ElectroPopFlamingoBoss.FollowSpot:
                case ElectroPopFlamingoBoss.Searchlights:
                case ElectroPopFlamingoBoss.Paparazzi: return true;
                default: return false;
            }
        }

        // ---------------------------------------------------------------- Funky's remixes

        /// <returns>False if the move is not from the flamingo.</returns>
        private bool PopRemix(Transform attacker, string moveId, Vector2 center, float facing, int hitNumber)
        {
            Vector2 feet = attacker.position;
            switch (moveId)
            {
                case MoveIds.SpotlightStepRemix:
                    // The star sits where the blow ends.
                    fx.Play(Vfx.SpotKick, feet + new Vector2(-facing * 0.85f, 0.95f), facing, FxOrder.UnderFunky, attacker, 1);
                    Shake(remixSlamShake * 0.4f);
                    return true;
                case MoveIds.FlashDanceRemix:
                    string ribbon = hitNumber == 0 ? Vfx.RibbonA : hitNumber == 1 ? Vfx.RibbonB : hitNumber == 2 ? Vfx.RibbonC : Vfx.RibbonTail;
                    Vector2 shift = hitNumber == 0 ? new Vector2(-0.15f, -0.15f) : hitNumber == 1 ? new Vector2(-0.15f, 0.2f) : hitNumber == 2 ? new Vector2(-0.45f, 0.6f) : new Vector2(0f, 0.15f);
                    fx.Play(ribbon, center + new Vector2(shift.x * facing, shift.y), facing, FxOrder.Slash, attacker, 1);
                    Shake(remixSlamShake * (hitNumber == 3 ? 0.7f : 0.25f));
                    return true;
                case MoveIds.GlitterBurstRemix:
                    if (hitNumber == 0) { fx.Play(Vfx.GlitterRing, center, facing, FxOrder.UnderFunky, attacker); Shake(remixSlamShake * 0.3f); return true; }
                    fx.Play(Vfx.GlitterGo, center, facing, FxOrder.UnderFunky, null, flashes.Allow(Time.unscaledTime) ? 0 : fx.CalmStart(Vfx.GlitterGo));
                    Shake(remixSlamShake);
                    return true;
                case MoveIds.StarSpinRemix:   // the star itself hangs on him, see TickPop
                    Shake(remixSlamShake * (hitNumber == 5 ? 0.7f : 0.15f));
                    return true;
                case MoveIds.SupernovaFinaleRemix:
                    var floor = new Vector2(feet.x, GroundUnder(feet));
                    if (hitNumber == 0)
                    {
                        fx.Play(Vfx.NovaLand, floor, facing, FxOrder.UnderFunky, null, flashes.Allow(Time.unscaledTime) ? 0 : fx.CalmStart(Vfx.NovaLand));
                        fx.Play(Vfx.DustSlam, floor, facing, FxOrder.Dust);
                        Shake(remixSlamShake * 1.7f);
                        return true;
                    }
                    fx.Play(Vfx.NovaStars, floor, facing, FxOrder.Slash, null, fx.CalmStart(Vfx.NovaStars));
                    Shake(remixSlamShake * 0.5f);
                    return true;
                default: return false;
            }
        }

        /// <summary>The light goes out where he stood; it goes on again behind the boss (see TickPop).</summary>
        private void StepIntoTheLight(GameObject user)
        {
            style = MoveStyles.For(MoveTechIds.SpotlightStep);
            StampMark(user.transform, MoveTechIds.SpotlightStep);
            fx.Play(Vfx.SpotOut, (Vector2)user.transform.position + new Vector2(0f, 0.9f), 1f, FxOrder.UnderFunky, null, fx.CalmStart(Vfx.SpotOut));
            if (playerFlash != null) playerFlash.Trail(0.3f);
        }

        /// <summary>Costume Change is over: the whole stage goes off once more.</summary>
        private void EndCostumeChange(Vector2 feet)
        {
            Bright(Vfx.NovaLand, feet, FxOrder.Slash);
            fx.Play(Vfx.PopCheer, feet, 1f, FxOrder.Spark, null, fx.CalmStart(Vfx.PopCheer));
        }

        /// <summary>The diary bursts, and the six feathers that go after the boss (PlayerController) come out of it: they leave his middle upwards and to both sides.</summary>
        private void BurstDiary(Vector2 middle, Vector2 feet)
        {
            Bright(Vfx.SongLand, feet, FxOrder.Slash);
            fx.Play(Vfx.SilenceBroken, middle, 1f, FxOrder.Spark, null, fx.CalmStart(Vfx.SilenceBroken));
            fx.Play(Vfx.OwlFeathers, middle, 1f, FxOrder.Spark);
            for (int side = -1; side <= 1; side += 2) fx.Play(Vfx.OwlFeathers, middle + new Vector2(side * 0.5f, 0.4f), side, FxOrder.Slash, null, 0, null, 0f, new Vector2(side * 4f, 3f));
        }
    }

    /// <summary>Colors of Electro Pop Flamingo.</summary>
    public static class PopColors
    {
        public static readonly Color Hot = new Color32(0xFF, 0x14, 0x93, 255), Pink = new Color32(0xFF, 0x69, 0xBA, 255), Blush = new Color32(0xFF, 0xB6, 0xE8, 255), Aqua = new Color32(0x00, 0xFF, 0xFF, 255);
    }
}
