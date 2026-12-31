using FunkyMonkey.UI;

namespace FunkyMonkey
{
    /// <summary>The screen after a duel: one sound for every moment of its show. See Docs/Production/25-finishing-screens.md.</summary>
    public partial class AudioEventRouter
    {
        private bool gradeHeard;

        private void ListenToFinish() => UiSignals.FinishCued += OnFinish;
        private void LeaveFinish() => UiSignals.FinishCued -= OnFinish;

        private void OnFinish(FinishCue cue, DuelGrade grade, int index)
        {
            // The end of the tutorial is a plain screen over its own quiet song, whatever the grade.
            if (cue == FinishCue.Open && finishedBoss == ShowtimeDummy.Id) grade = DuelGrade.None;
            switch (cue)
            {
                case FinishCue.Open:
                    gradeHeard = false;
                    // Whoever hurries through the last words still has the victory sting in the air. The bigger the show, the sooner it needs the stage.
                    director.FadeOut(AudioRoutes.VictorySting, grade == DuelGrade.S ? 0.35f : grade >= DuelGrade.B ? 0.6f : 1.5f);
                    break;
                case FinishCue.Hush:
                    director.FadeOut(AudioRoutes.FinishPrefix, 0.12f);
                    director.PlayAmbience(null, 0.3f);
                    break;
                case FinishCue.Grade:
                    gradeHeard = true;
                    break;
                case FinishCue.Rain:
                    director.PlayAmbience(AudioRoutes.FinishRain, 1.2f);   // until the next place has its own
                    return;
                case FinishCue.Skipped:
                    director.FadeOut(AudioRoutes.VictorySting, 0.2f);
                    director.FadeOut(AudioRoutes.FinishPrefix, gradeHeard ? 0.8f : 0.1f);
                    if (grade == DuelGrade.S) director.PlayAmbience(AudioRoutes.FinishRain, 1.2f);
                    if (gradeHeard) return;   // the big chord has been, a second one would be an echo
                    break;
            }
            director.PlayOneShot(AudioRoutes.Finish(cue, grade, index));
        }
    }
}
