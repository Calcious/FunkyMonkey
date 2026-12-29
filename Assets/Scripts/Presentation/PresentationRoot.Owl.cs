using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>Emo Owl: the pause and its glint, the belfry, the dark, and what Funky learned from him.</summary>
    public partial class PresentationRoot
    {
        /// <summary>Length of the glint as it is drawn. A shorter warning starts further into it, so it always ends with the blow.</summary>
        public const float GlintSeconds = 0.3f;
        private const float GlintFps = 30f, HoldHeight = 1.3f, PartnerSide = 1.25f, BellFall = 0.7f;

        private AuraFx owlHold, owlEyes, waltzPartner, glideShadow, longPause;
        private Transform eyesAt;
        private NightFx dark;
        private bool holding, gliding, owlHidden;
        private float eyesLeft, untilOwlLands;

        private bool IsOwl => bossController != null && bossController.definition != null && bossController.definition.id == BossIds.EmoOwl;

        private void CreateOwl()
        {
            owlHold = AuraFx.Create(transform, "Held Breath");
            owlEyes = AuraFx.Create(transform, "Owl Eyes");
            waltzPartner = AuraFx.Create(transform, "Waltz Partner");
            glideShadow = AuraFx.Create(transform, "Glide Shadow");
            longPause = AuraFx.Create(transform, "Long Pause");
            dark = Child<NightFx>("Dark");
            eyesAt = new GameObject("Eyes At").transform;
            eyesAt.SetParent(transform, false);
        }

        private void HookOwl()
        {
            GameEvents.BossHeld += OnBossHeld;
            GameEvents.BossGlint += OnBossGlint;
            GameEvents.SilenceBroken += OnSilenceBroken;
            GameEvents.BellRung += OnBellRung;
            GameEvents.EyesOpened += OnEyesOpened;
            GameEvents.MothCut += OnMothCut;
            GameEvents.CandleSnuffed += OnCandleSnuffed;
            GameEvents.BinBlownOut += OnBinBlownOut;
        }

        private void UnhookOwl()
        {
            GameEvents.BossHeld -= OnBossHeld;
            GameEvents.BossGlint -= OnBossGlint;
            GameEvents.SilenceBroken -= OnSilenceBroken;
            GameEvents.BellRung -= OnBellRung;
            GameEvents.EyesOpened -= OnEyesOpened;
            GameEvents.MothCut -= OnMothCut;
            GameEvents.CandleSnuffed -= OnCandleSnuffed;
            GameEvents.BinBlownOut -= OnBinBlownOut;
            ClearOwl();
            waltzPartner.Hide();
            glideShadow.Hide();
            longPause.Hide();
            dark.Clear();
            gliding = false;
        }

        /// <summary>Whatever he was up to is over.</summary>
        private void ClearOwl()
        {
            holding = owlHidden = false;
            eyesLeft = untilOwlLands = 0f;
            owlHold.Hide();
            owlEyes.Hide();
        }

        // ---------------------------------------------------------------- frame

        private void TickOwl()
        {
            BossState state = bossController != null ? bossController.State : BossState.Dormant;
            if (state != BossState.Telegraph) holding = false;
            if (holding) owlHold.Show(Vfx.OwlHold, boss.transform, new Vector2(0f, HoldHeight), FxOrder.Dust);
            else owlHold.Hide();

            if (state != BossState.Attacking) eyesLeft = 0f;
            eyesLeft -= Time.deltaTime;
            if (eyesLeft > 0f) owlEyes.Show(Vfx.OwlEyes, eyesAt, Vector2.zero, FxOrder.Eyes);
            else owlEyes.Hide();

            // Where he was a moment ago there are only feathers.
            bool hidden = bossController is EmoOwlBoss owl && owl.IsHidden && state == BossState.Attacking;
            if (hidden && !owlHidden) fx.Play(Vfx.OwlFeathers, BossCenter(), 1f, FxOrder.Dust, null, fx.CalmStart(Vfx.OwlFeathers));
            owlHidden = hidden;

            if (untilOwlLands > 0f)
            {
                untilOwlLands -= Time.deltaTime;
                if (untilOwlLands <= 0f && boss != null) OwlHitsTheFloor();
            }

            bool night = state == BossState.Attacking && bossController.CurrentAttackId == EmoOwlBoss.NightTerror;
            Vector2 light = player != null ? (Vector2)player.transform.position + new Vector2(0f, 1f) : Vector2.zero;
            dark.Tick(night, holding, light, arenaCamera != null ? (Vector2)arenaCamera.transform.position : light, Time.deltaTime);
            ShowOwlMoves();
        }

        private void ShowOwlMoves()
        {
            bool alive = playerController != null && playerVitals != null && playerVitals.IsAlive;
            float facing = alive && playerController.Facing < 0f ? -1f : 1f;
            bool dancing = alive && playerController.State == PlayerState.Attacking && playerController.CurrentMoveId == MoveIds.MidnightWaltzRemix && swing < 4;
            if (dancing) waltzPartner.Show(Vfx.WaltzPartner, player.transform, new Vector2(facing * PartnerSide, 0f), FxOrder.UnderFunky, 1f, facing < 0f);
            else waltzPartner.Hide();

            bool now = alive && playerController.MoveTech is ShadowGlideTech glide && glide.IsActive;
            if (now) glideShadow.Show(Vfx.GlideShadow, player.transform, new Vector2(0f, 0.9f), FxOrder.UnderFunky, 1f, facing < 0f);
            else glideShadow.Hide();
            if (gliding && !now && alive) fx.Play(Vfx.GlideOut, (Vector2)player.transform.position + new Vector2(0f, 0.9f), facing, FxOrder.Dust);
            gliding = now;

            if (alive && playerController.LongPauseReady) longPause.Show(Vfx.LongPauseAura, player.transform, Vector2.zero, FxOrder.UnderFunky);
            else longPause.Hide();
        }

        // ---------------------------------------------------------------- the pause

        /// <summary>He freezes. No bar and no clock: nothing here may tell how long.</summary>
        private void OnBossHeld(GameObject source, string attackId)
        {
            SetBoss(source);
            holding = true;
        }

        /// <summary>The one signal that counts. It lies above everything, follows his blade and ends with the blow.</summary>
        private void OnBossGlint(GameObject source, Vector2 at, float seconds)
        {
            SetBoss(source);
            holding = false;
            if (source != null) fx.Play(Vfx.OwlGlint, at, bossController != null ? bossController.Facing : 1f, FxOrder.Signal, source.transform, GlintStart(seconds));
        }

        /// <summary>First picture of the glint, so that the last one falls together with the blow.</summary>
        public static int GlintStart(float seconds) => Mathf.Clamp(Mathf.RoundToInt((GlintSeconds - seconds) * GlintFps), 0, 7);

        private void OnSilenceBroken(GameObject source, Vector2 at)
        {
            SetBoss(source);
            Bright(Vfx.SilenceBroken, at, FxOrder.Spark);
            if (bossFlash != null) bossFlash.Flash(Palette.Cream, OwlColors.Violet, flashes.Allow(Time.unscaledTime));
            Shake(answerShake);
            HitstopController.Request(0.08f);
        }

        // ---------------------------------------------------------------- belfry, dark and small things

        private void OnBellRung(Vector2 at, bool broughtDown)
        {
            if (!broughtDown) { fx.Play(Vfx.BellDull, at, 1f, FxOrder.Dust); return; }
            Bright(Vfx.BellWave, at, FxOrder.Dust);
            Shake(shieldBreakShake);
            HitstopController.Request(0.08f);
            eyesLeft = 0f;
            // He falls for most of the time he hears nothing (see EmoOwlBoss, Deaf).
            untilOwlLands = (bossController is EmoOwlBoss owl ? owl.fallSecondsFromBell : 0.7f) * BellFall;
        }

        private void OwlHitsTheFloor()
        {
            var feet = new Vector2(bossController.Position.x, bossController.FloorY);
            fx.Play(Vfx.DustSlam, feet, 1f, FxOrder.Dust);
            fx.Play(Vfx.OwlFeathers, feet + new Vector2(0f, 1f), 1f, FxOrder.Dust);
            Shake(slamShake);
        }

        private void OnEyesOpened(GameObject source, Vector2 at, float seconds)
        {
            SetBoss(source);
            eyesAt.position = at;
            eyesLeft = seconds;
        }

        private void OnMothCut(Vector2 at) => fx.Play(Vfx.MothDust, at, 1f, FxOrder.Spark);

        private void OnCandleSnuffed(Vector2 at) => fx.Play(Vfx.CandleOut, at, 1f, FxOrder.Dust);

        /// <summary>Punk Rat's last bin goes up and takes the street with it.</summary>
        private void OnBinBlownOut(Vector2 at)
        {
            Bright(Vfx.BinBlowout, at, FxOrder.UnderFunky);
            for (int side = -1; side <= 1; side += 2)
            {
                fx.Play(Vfx.DustSlam, at + new Vector2(side * 2.5f, 0f), side, FxOrder.Dust);
                fx.Play(Vfx.ChipsMetal, at + new Vector2(side, 2f), side);
            }
            Shake(killShake);
            HitstopController.Request(killHitstop);
            if (arenaCamera != null) arenaCamera.Rumble(gateRumble, 0.8f);
        }

        // ---------------------------------------------------------------- his attacks

        /// <returns>False if the attack is not his.</returns>
        private bool OwlStrike(string attackId, Vector2 feet, Vector2 center, float facing)
        {
            Transform follow = boss.transform;
            switch (attackId)
            {
                case EmoOwlBoss.SilentWing:
                    fx.Play(Vfx.WingCut, feet + new Vector2(facing * 2.5f, 0.9f), facing, FxOrder.BossSlash, null, 1);
                    if (bossFlash != null) bossFlash.Trail(0.24f);
                    Shake(swingShake * 0.7f);   // quiet, like all he does
                    return true;
                case EmoOwlBoss.FallingFeather:
                    fx.Play(Vfx.FeatherFall, feet + new Vector2(-facing * 2.4f, 2.5f), facing, FxOrder.BossSlash, null, 1);
                    Bright(Vfx.FeatherLand, feet, FxOrder.BossSlash);
                    fx.Play(Vfx.DustLand, feet, facing, FxOrder.Dust);
                    Shake(slamShake);
                    return true;
                case EmoOwlBoss.MoonlitLament:
                    int ring = OwlSwing(attackId);
                    fx.Play(ring <= 0 ? Vfx.LamentRingSmall : ring == 1 ? Vfx.LamentRing : Vfx.LamentRingBig, feet + new Vector2(0f, 0.5f), facing, FxOrder.BossSlash, follow);
                    Shake(swingShake * (1f + 0.5f * Mathf.Max(0, ring)));
                    return true;
                case EmoOwlBoss.LastSong when OwlSwing(attackId) == 3:
                    Bright(Vfx.SongLand, feet, FxOrder.BossSlash);
                    fx.Play(Vfx.DustSlam, feet, facing, FxOrder.Dust);
                    fx.Play(Vfx.DustSlam, feet, -facing, FxOrder.Dust);
                    Shake(slamShake + 0.3f);
                    return true;
                case EmoOwlBoss.MidnightWaltz:
                case EmoOwlBoss.LastSong:
                case EmoOwlBoss.NightTerror:
                case EmoOwlBoss.SilentHunt:
                    fx.Play(Vfx.WaltzCut, center, facing, FxOrder.BossSlash, follow);
                    if (bossFlash != null) bossFlash.Trail(attackId == EmoOwlBoss.SilentHunt ? 0.8f : 0.24f);
                    Shake(swingShake * 0.7f);
                    return true;
                case EmoOwlBoss.FinalGoodbye:
                    fx.Play(Vfx.GoodbyeX, center + new Vector2(facing * 1.2f, 0f), facing, FxOrder.BossSlash, null, flashes.Allow(Time.unscaledTime) ? 0 : fx.CalmStart(Vfx.GoodbyeX));
                    if (bossFlash != null) bossFlash.Trail(0.2f);
                    Shake(swingShake + 0.1f);
                    return true;
                case EmoOwlBoss.QuillRain:
                case EmoOwlBoss.Moths:
                case EmoOwlBoss.BleedingMoon:
                    fx.Play(Vfx.OwlFeathers, center, facing, FxOrder.Behind);
                    Shake(swingShake * 0.7f);
                    return true;
                case EmoOwlBoss.CandlesOut: return true;   // the smoke comes with each candle
                default: return false;
            }
        }

        /// <summary>Which swing of the attack this is, from 0: the last one whose time has come.</summary>
        private int OwlSwing(string attackId)
        {
            BossAttackDefinition attack = bossController != null && bossController.definition != null ? bossController.definition.FindAttack(attackId) : null;
            if (attack == null) return -1;
            int found = 0;
            for (int i = 0; i < attack.windows.Count; i++) if (attack.windows[i].start <= bossController.StateTime + 0.03f) found = i;
            return found;
        }

        // ---------------------------------------------------------------- Funky's remixes

        /// <summary>A cut that opens after he has gone on to something else: it has its own place and is no swing of the present move.</summary>
        private bool CameLate(string moveId) =>
            (moveId == MoveIds.SilentWingRemix || moveId == MoveIds.FinalGoodbyeRemix) && playerController != null
            && (playerController.State != PlayerState.Attacking || playerController.CurrentMoveId != moveId);

        private void OpenLateCut(string moveId, Vector2 center, float facing)
        {
            if (moveId == MoveIds.SilentWingRemix)
            {
                fx.Play(Vfx.LateCut, center - new Vector2(facing * 2.25f, 0f), facing, FxOrder.Slash);
                Shake(remixSlamShake * 0.6f);
                return;
            }
            Bright(Vfx.GoodbyeLate, center, FxOrder.UnderFunky);
            Shake(remixSlamShake * 1.6f);
        }

        /// <returns>False if the move is not from the owl.</returns>
        private bool OwlRemix(Transform attacker, string moveId, Vector2 center, float facing, int hitNumber)
        {
            Vector2 feet = attacker.position;
            switch (moveId)
            {
                case MoveIds.SilentWingRemix: OpenLateCut(moveId, center, facing); return true;
                case MoveIds.FallingFeatherRemix:
                    fx.Play(Vfx.QuillDrop, feet + new Vector2(-facing * 0.6f, 1.8f), facing, FxOrder.Slash, null, 1);
                    fx.Play(Vfx.DustLand, new Vector2(feet.x, GroundUnder(feet)), facing, FxOrder.Dust);
                    Shake(remixSlamShake * 0.9f);
                    return true;
                case MoveIds.MoonlitLamentRemix:
                    fx.Play(hitNumber == 0 ? Vfx.LamentSmall : hitNumber == 1 ? Vfx.LamentMid : Vfx.LamentBig, center, facing, FxOrder.UnderFunky, attacker);
                    Shake(remixSlamShake * (0.25f + 0.25f * hitNumber));
                    return true;
                case MoveIds.MidnightWaltzRemix:
                    fx.Play(hitNumber % 2 == 0 ? Vfx.WaltzA : Vfx.WaltzB, center + new Vector2(facing * 0.3f, 0f), hitNumber < 2 ? facing : -facing, FxOrder.Slash, attacker);
                    if (hitNumber == 3)
                    {
                        // He lets go, and she comes apart.
                        fx.Play(Vfx.WaltzA, center + new Vector2(facing * 0.3f, 0f), facing, FxOrder.Slash, attacker);
                        fx.Play(Vfx.OwlFeathers, feet + new Vector2(facing * PartnerSide, 1.2f), facing, FxOrder.Dust, null, fx.CalmStart(Vfx.OwlFeathers));
                    }
                    Shake(remixSlamShake * (hitNumber == 3 ? 0.9f : 0.3f));
                    return true;
                case MoveIds.FinalGoodbyeRemix:
                    if (hitNumber >= 2) { OpenLateCut(moveId, center, facing); return true; }
                    fx.Play(Vfx.GoodbyeCut, center, hitNumber == 0 ? facing : -facing, FxOrder.Slash);
                    Shake(remixSlamShake * 0.4f);
                    return true;
                default: return false;
            }
        }
    }
}
