using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>World-space limits of the duel. Bosses move inside these instead of probing for walls.</summary>
    public class BossArena : MonoBehaviour
    {
        public float minX = -10f;
        public float maxX = 10f;
        public float floorY;
        [Tooltip("Where the boss's feet rest during a raised-stage gimmick.")]
        public Vector2 raisedStage = new Vector2(7f, 3.5f);

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Palette.Gold;
            Gizmos.DrawLine(new Vector3(minX, floorY), new Vector3(maxX, floorY));
            Gizmos.DrawLine(new Vector3(minX, floorY), new Vector3(minX, floorY + 8f));
            Gizmos.DrawLine(new Vector3(maxX, floorY), new Vector3(maxX, floorY + 8f));
            Gizmos.DrawWireSphere(raisedStage, 0.3f);
        }
    }
}
