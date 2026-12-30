using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>Electro Pop Flamingo: light that jumps, copies, cameras and platforms made of nothing.</summary>
    public partial class AudioEventRouter
    {
        private const float PoseAfter = 0.08f;      // first the shutter, then the compliment
        private const float HighSpin = 1.5f;        // a spin that passes this far above her feet is the high one

        private bool IsPop => bossVoice == AudioRoutes.BossVoice(BossIds.ElectroPopFlamingo);

        private void ListenToPop()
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
        }

        private void LeavePop()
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
        }

        private void OnSpotMoved(Vector2 panel, float seconds) => Say("panel");

        private void OnSpotFlashed(Vector2 panel, bool inside, int count)
        {
            if (!inside) { Say("miss"); return; }
            director.PlayOneShot(AudioRoutes.Cheer(count));
            if (count < AudioRoutes.Cheers) return;
            Say("perch_down");   // the last light: her star comes down with her
            director.Duck(0.5f, 0.6f, 0.6f);
        }

        private void OnStepMarked(GameObject who, Vector2 spot, float seconds) => Say("step");
        private void OnCopyAppeared(GameObject copy, Vector2 at) => Say("copy_out");
        private void OnCopyBroken(GameObject copy, Vector2 at) => Say("copy_break");

        private void OnFunkySlowed(GameObject player, float seconds)
        {
            Say("slow");
            director.Duck(0.5f, seconds * 0.6f, 0.6f);
        }

        private void OnPoseTaken(GameObject player, bool still, float seconds)
        {
            if (seconds > 0f) { Say("camera_warn"); return; }
            Say("camera");
            if (still) director.PlayOneShot(AudioRoutes.BossSound(bossVoice, "pose_ok"), PoseAfter);
        }

        private void OnBossSpotlit(GameObject boss, float seconds) { if (seconds > 0f) Say("spotlight_on"); }
        private void OnHoloPlatform(Vector2 at, bool solid) => Say(solid ? "platform_on" : "platform_off");

        /// <summary>Jump or stay down: the height of her spin can be heard.</summary>
        private void OnSpinMarked(GameObject boss, Vector2 from) => Say(from.y - boss.transform.position.y > HighSpin ? "spin_high" : "spin_low");
    }
}
