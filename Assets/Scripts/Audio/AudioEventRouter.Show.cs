using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>
    /// Remix Attacks in the arena: each one a little piece of music that ends in its finisher. The boss song waits in the back and returns with the blow.
    /// Names and times: Docs/Production/24-remix-performances.md.
    /// </summary>
    public partial class AudioEventRouter
    {
        private const float BandBehind = 0.08f, BandSteps = 0.12f, BandReturns = 0.9f, PicturesRing = 0.4f;

        private int pass;             // of the car, in this show
        private bool hurried, struck;

        private void ListenToShow()
        {
            GameEvents.RemixShowStarted += OnShowStarted;
            GameEvents.RemixShowSound += OnShowSound;
            GameEvents.RemixShowStruck += OnShowStruck;
            GameEvents.RemixShowEnded += OnShowEnded;
            GameEvents.RemixMeterReady += OnMeterReady;
            GameEvents.RemixAftershock += OnAftershock;
        }

        private void LeaveShow()
        {
            GameEvents.RemixShowStarted -= OnShowStarted;
            GameEvents.RemixShowSound -= OnShowSound;
            GameEvents.RemixShowStruck -= OnShowStruck;
            GameEvents.RemixShowEnded -= OnShowEnded;
            GameEvents.RemixMeterReady -= OnMeterReady;
            GameEvents.RemixAftershock -= OnAftershock;
        }

        private void OnShowStarted(GameObject player, RemixShow show, ShowStage stage, float secondsToStrike)
        {
            pass = 0;
            struck = false;
            hurried = secondsToStrike < show.Strike - 0.01f;
            director.FadeOut(AudioRoutes.ShowPrefix, 0.05f);          // the last one, should it still ring
            director.FadeOut(AudioRoutes.ScenePrefix, PicturesRing);  // the blow of the pictures makes room for the first cue
            director.StepBack(BandBehind, BandSteps);
        }

        private void OnShowSound(GameObject player, string remixId, string cue)
        {
            if (cue == "hawk.pass") pass++;
            float rest = ShowRests.Before(cue);
            if (rest >= 0f) director.FadeOut(AudioRoutes.ShowPrefix, rest);
            if (hurried && director.PlayOneShot(AudioRoutes.ShowHurried(cue, pass))) return;
            director.PlayOneShot(AudioRoutes.Show(cue, pass));
        }

        private void OnShowStruck(GameObject player, string remixId)
        {
            struck = true;
            director.FadeOut(AudioRoutes.ShowPrefix, ShowRests.Finisher);
            director.FadeOut(AudioRoutes.ScenePrefix, ShowRests.Finisher);
            director.PlayOneShot(AudioRoutes.ShowStruck(remixId));
            director.StepBack(1f, BandReturns);
        }

        /// <summary>The finisher rings out under the first moments of the fight. A show that was broken off stops at once.</summary>
        private void OnShowEnded(GameObject player)
        {
            director.FadeOut(AudioRoutes.ShowPrefix, struck ? ShowRests.AfterTheShow : 0.1f);
            if (!struck) director.StepBack(1f, BandReturns);
        }

        /// <summary>What the end of an act had cut off arrives in the next one: the blow once more, small and short.</summary>
        private void OnAftershock(GameObject boss, string remixId, float damage, Vector2 where)
        {
            string blow = AudioRoutes.Special(remixId, false);
            if (!director.PlayOneShot(blow, 0f, ShowRests.AftershockGain)) return;
            director.FadeOut(blow, ShowRests.AftershockSeconds);
            director.Duck(0.6f, 0.15f, 0.4f);
        }

        private void OnMeterReady(GameObject player) => director.PlayOneShot(AudioRoutes.RemixReady);
    }
}
