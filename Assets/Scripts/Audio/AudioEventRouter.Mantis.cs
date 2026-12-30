using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>Mainstream Mantis: gold records, marks, contracts, and a suit that does not last. His glint is routed like the owl's.</summary>
    public partial class AudioEventRouter
    {
        private const float SuitAfter = 0.6f, WingsAfter = 1.1f;    // the suit with the flash of MantisPictures, the wings open with the chord of the new act

        private bool IsMantis => bossVoice == AudioRoutes.BossVoice(BossIds.MainstreamMantis);

        private void ListenToMantis()
        {
            GameEvents.MantisRecordShown += OnRecordShown;
            GameEvents.MantisMarked += OnMantisMarked;
            GameEvents.MantisContractTorn += OnContractTorn;
            PlantCourse.Stamped += OnStamped;
        }

        private void LeaveMantis()
        {
            GameEvents.MantisRecordShown -= OnRecordShown;
            GameEvents.MantisMarked -= OnMantisMarked;
            GameEvents.MantisContractTorn -= OnContractTorn;
            PlantCourse.Stamped -= OnStamped;
        }

        private void OnRecordShown(GameObject boss, string original, Vector2 at, float seconds) => Say("record_flip");
        private void OnMantisMarked(GameObject boss, Vector2 at, float seconds) => Say("mark");
        private void OnContractTorn(Vector2 at) => Say("contract_tear");

        private PlayerController listener;

        /// <summary>A press of the plant comes down on the beat; the far ones are only heard as the machine they belong to.</summary>
        private void OnStamped(Vector2 at)
        {
            if (listener == null) listener = FindFirstObjectByType<PlayerController>();
            float away = listener != null ? Mathf.Abs(at.x - listener.transform.position.x) : 0f;
            director.PlayOneShot(AudioRoutes.BossSound("mantis", "press_slam"), 0f, AudioRoutes.PressLoudness(away));
        }

        private void OnMantisAct(string bossId, int act)
        {
            if (bossId != BossIds.MainstreamMantis || act != MainstreamMantisBoss.FinaleAct) return;
            director.PlayOneShot(AudioRoutes.BossSound("mantis", "suit_tear"), SuitAfter);
            director.PlayOneShot(AudioRoutes.BossSound("mantis", "wings"), WingsAfter);
        }
    }
}
