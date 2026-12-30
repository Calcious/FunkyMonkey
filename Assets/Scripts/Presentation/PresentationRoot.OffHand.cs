using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>The off-hand, walls, and bosses who have been practicing. The thrown things themselves are drawn by OffHandThrow.</summary>
    public partial class PresentationRoot
    {
        private const float WallReach = 0.35f, WallDustGap = 0.07f, SlideSpeed = 0.5f, EchoSeconds = 0.4f, EchoFade = 0.18f, EchoShift = 0.45f;

        private Rigidbody2D playerBody;
        private FighterRim bossRim;
        private float untilWallDust, echoLeft;
        private bool dustAtHand, inSmoke;

        private void HookOffHand()
        {
            GameEvents.OffHandThrown += OnOffHandThrown;
            GameEvents.OffHandBurst += OnOffHandBurst;
            GameEvents.OffHandBounced += OnOffHandBounced;
            GameEvents.OffHandDenied += OnOffHandDenied;
            GameEvents.OffHandCaught += OnOffHandCaught;
            GameEvents.WallGrabbed += OnWallGrabbed;
            GameEvents.WallJumped += OnWallJumped;
            GameEvents.BossGrown += OnBossGrown;
            GameEvents.BossEchoed += OnBossEchoed;
        }

        private void UnhookOffHand()
        {
            GameEvents.OffHandThrown -= OnOffHandThrown;
            GameEvents.OffHandBurst -= OnOffHandBurst;
            GameEvents.OffHandBounced -= OnOffHandBounced;
            GameEvents.OffHandDenied -= OnOffHandDenied;
            GameEvents.OffHandCaught -= OnOffHandCaught;
            GameEvents.WallGrabbed -= OnWallGrabbed;
            GameEvents.WallJumped -= OnWallJumped;
            GameEvents.BossGrown -= OnBossGrown;
            GameEvents.BossEchoed -= OnBossEchoed;
            EndEcho();
        }

        private void TickOffHand()
        {
            if (echoLeft > 0f)
            {
                echoLeft -= Time.deltaTime;
                if (echoLeft <= 0f) EndEcho();
            }
            ShowSmoke();
            untilWallDust -= Time.deltaTime;
            if (untilWallDust > 0f || playerController == null || !playerController.IsSliding) return;
            if (playerBody == null || playerBody.linearVelocity.y > -SlideSpeed) return;
            untilWallDust = WallDustGap;
            // His heels and his hand take turns.
            dustAtHand = !dustAtHand;
            WallDust(playerController.WallSide, dustAtHand ? 1.75f : 0.35f);
        }

        /// <summary>The rat drops his smoke and is gone. Its trails are his own business; only the cloud is drawn here.</summary>
        private void ShowSmoke()
        {
            bool now = bossController is PunkRatBoss rat && rat.IsHidden && rat.State == BossState.Attacking && rat.CurrentAttackId == PunkRatBoss.SmokeOut;
            if (now && !inSmoke) fx.Play(Vfx.SmokeOut, new Vector2(bossController.Position.x, bossController.FloorY), 1f, FxOrder.Dust);
            inSmoke = now;
        }

        private void WallDust(float side, float height) =>
            fx.Play(Vfx.WallDust, (Vector2)player.transform.position + new Vector2(side * WallReach, height), -side, FxOrder.Dust);

        private Vector2 Hand() => (Vector2)player.transform.position + new Vector2(playerController != null ? playerController.Facing * 0.45f : 0f, 0.95f);

        private void OnOffHandThrown(GameObject user, string id, Vector2 from, float facing)
        {
            SetPlayer(user);
            fx.Play(OffHandFx.Throw(id), from, facing, FxOrder.Spark, user != null ? user.transform : null);
        }

        private void OnOffHandBurst(string id, Vector2 at)
        {
            string effect = OffHandFx.Burst(id);
            if (effect == null) return;
            // The pulse comes four times and is large: it stays behind the fighters, and always without its bright start.
            if (id == OffHands.MirrorBall) { fx.Play(effect, at, 1f, FxOrder.Behind, null, fx.CalmStart(effect)); return; }
            Bright(effect, at, FxOrder.Slash);
            if (id == OffHands.CherryBomb) Shake(0.2f);
        }

        private void OnOffHandBounced(string id, Vector2 at)
        {
            string effect = OffHandFx.Bounce(id);
            if (effect != null) fx.Play(effect, at, 1f, id == OffHands.CherryBomb ? FxOrder.Dust : FxOrder.Spark, null, fx.CalmStart(effect));
        }

        /// <summary>An empty hand: a little grey puff where something should have been.</summary>
        private void OnOffHandDenied(GameObject user)
        {
            SetPlayer(user);
            if (player != null) fx.Play(Vfx.DustStep, Hand(), playerController != null ? playerController.Facing : 1f, FxOrder.Spark, player.transform, 0, Palette.Ash);
        }

        private void OnOffHandCaught(GameObject user)
        {
            SetPlayer(user);
            if (player != null) fx.Play(Vfx.HandHit, Hand(), 1f, FxOrder.Spark, player.transform, fx.CalmStart(Vfx.HandHit), Palette.Gold);
        }

        private void OnWallGrabbed(GameObject user, float side)
        {
            SetPlayer(user);
            if (player == null) return;
            WallDust(side < 0f ? -1f : 1f, 1.75f);
            WallDust(side < 0f ? -1f : 1f, 0.6f);
        }

        private void OnWallJumped(GameObject user, Vector2 at, float direction)
        {
            SetPlayer(user);
            fx.Play(Vfx.WallKick, at, direction, FxOrder.Dust);
        }

        /// <summary>A thrown thing landed. The sword keeps the big stars, the shake and the freeze.</summary>
        private void ThrownStruck(in DamageInfo hit, float direction)
        {
            fx.Play(OffHandFx.Hit(hit.AttackId), hit.Point, direction, FxOrder.Spark);
            if (bossFlash != null) bossFlash.Flash(Palette.Cream, Palette.BrightTeal, false);
            if (bossReact != null) bossReact.Hit(direction, 0.35f);
            float shake = OffHandFx.HitShake(hit.AttackId);
            if (shake > 0f) Shake(shake);
        }

        /// <summary>No words. He simply burns a little more than last time.</summary>
        private void OnBossGrown(GameObject source, int level)
        {
            SetBoss(source);
            string fire = OffHandFx.Fire(level);
            if (fire == null || source == null) return;
            fx.Play(fire, source.transform.position, 1f, FxOrder.Behind, source.transform);
            Shake(0.08f * Mathf.Min(level, OffHandFx.FireLevels));
        }

        /// <summary>The same again: he stands in a grey line, with a grey copy of him on either side. No red, no stars.</summary>
        private void OnBossEchoed(GameObject source, string attackId)
        {
            SetBoss(source);
            SpriteRenderer picture = bossController != null ? bossController.spriteRenderer : null;
            if (picture == null) return;
            bossRim = FighterRim.For(picture);
            bossRim.Color = Palette.Ash;
            echoLeft = EchoSeconds;
            if (PresentationSettings.ReducedFlashing) return;   // the copies light up at the end; the line is enough
            Vector2 at = bossController.Position;
            for (int side = -1; side <= 1; side += 2)
                images.Show(picture, at, at + new Vector2(side * EchoShift, 0f), picture.flipX ? -1f : 1f, Palette.Ash, EchoSeconds - EchoFade);
        }

        private void EndEcho()
        {
            echoLeft = 0f;
            if (bossRim != null) bossRim.Color = Color.clear;
        }
    }
}
