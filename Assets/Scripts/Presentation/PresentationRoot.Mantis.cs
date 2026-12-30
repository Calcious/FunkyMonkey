using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>Mainstream Mantis: his marks on the floor and the weight of his blows. The records and the torn suit are in MantisPictures, the glint is shared with the owl.</summary>
    public partial class PresentationRoot
    {
        private Transform mantisMiddle;

        private bool IsMantis => bossController != null && bossController.definition != null && bossController.definition.id == BossIds.MainstreamMantis;

        private void HookMantis() => GameEvents.MantisMarked += OnMantisMarked;
        private void UnhookMantis() => GameEvents.MantisMarked -= OnMantisMarked;

        /// <summary>Three places, each in red from its glint to its blow, as wide as the blow.</summary>
        private void OnMantisMarked(GameObject source, Vector2 at, float seconds)
        {
            SetBoss(source);
            if (!IsMantis) return;
            const float half = 2.35f;
            telegraphs.Dash(bossController, at.x - half, at.x + half, seconds);
        }

        /// <summary>The last blow closes over the middle of the place, not over Funky.</summary>
        private Transform MantisMiddle()
        {
            if (mantisMiddle == null)
            {
                mantisMiddle = new GameObject("Mantis Middle").transform;
                mantisMiddle.SetParent(transform, false);
            }
            mantisMiddle.position = new Vector3((bossController.MinX + bossController.MaxX) * 0.5f, bossController.FloorY, 0f);
            return mantisMiddle;
        }

        /// <returns>False if the attack is not one of his.</returns>
        private bool MantisStrike(string attackId, Vector2 feet, Vector2 center, float facing)
        {
            var ground = new Vector2(feet.x, bossController.FloorY);
            switch (attackId)
            {
                case MainstreamMantisBoss.Pounce:
                    fx.Play(Vfx.DustSlam, new Vector2(center.x, feet.y), facing, FxOrder.Dust);
                    Shake(slamShake);
                    return true;
                case MainstreamMantisBoss.FinalCut:
                    fx.Play(Vfx.DustSlam, new Vector2(center.x, ground.y), facing, FxOrder.Dust);
                    Shake(slamShake + 0.2f);
                    return true;
                case MainstreamMantisBoss.SignHere:
                case MainstreamMantisBoss.Hook:
                case MainstreamMantisBoss.LeafStrike:
                case MainstreamMantisBoss.ExclusiveDeal:
                case MainstreamMantisBoss.Swarm:
                    fx.Play(Vfx.DustKick, ground, facing, FxOrder.Dust);
                    Shake(swingShake + 0.08f);
                    return true;
            }
            if (!MainstreamMantisBoss.IsStolen(attackId)) return MainstreamMantisBoss.IsCover(attackId);
            Shake(swingShake);
            return true;
        }
    }
}
