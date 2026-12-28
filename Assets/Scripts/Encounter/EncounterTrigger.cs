using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>Trigger zone in front of the gate.</summary>
    [RequireComponent(typeof(Collider2D))]
    public class EncounterTrigger : MonoBehaviour
    {
        public EncounterDirector director;

        private void OnTriggerEnter2D(Collider2D other)
        {
            Rigidbody2D body = other.attachedRigidbody;
            bool isPlayer = other.CompareTag("Player") || (body != null && body.CompareTag("Player"));
            if (isPlayer && director != null) director.NotifyGateReached();
        }
    }
}
