using System;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>
    /// The seconds in which Funky performs a Remix Attack and everything else stands still: first the pictures, then the show in the
    /// arena. It keeps the time and moves Funky's picture (his body stays where the fight goes on). PlayerController decides when it may
    /// start and what it does, the interface shows the pictures, PresentationRoot the effects.
    /// </summary>
    public sealed class RemixPerformance : MonoBehaviour
    {
        /// <summary>The pictures: seconds until they explode, and until the arena is back. Then the show begins.</summary>
        public const float CinematicImpact = 2.1f, CinematicSeconds = 2.7f, SkipAfter = 0.4f;
        /// <summary>Without pictures: seconds until the finisher goes off.</summary>
        public const float ShortImpact = RemixShow.ShortStrike;
        /// <summary>Over every hazard, under the slashes.</summary>
        public const int FunkyOrder = 23;
        private const float LongestStep = 0.05f;   // a slow frame must not swallow the scene
        private static readonly Vector2 Waist = new Vector2(0f, 0.9f);   // he turns around it

        /// <summary>Some Remix Attack is on screen. Nothing may pause the game meanwhile.</summary>
        public static bool Playing { get; private set; }
        /// <summary>The part in the arena is on.</summary>
        public static bool OnStage { get; private set; }

        private float time, restore, before = -1f, sincePress;
        private bool cinematic, struck, exploded;
        private RemixShow show;
        private ShowStage stage;
        private SpriteRenderer picture;
        private SpriteAnimator animator;
        private HitReact react;
        private Vector3 localPosition;
        private Quaternion localRotation;
        private int order;
        private Action onImpact, onEnd;
        private Action<float, Vector2> onHit;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => Playing = OnStage = false;

        public bool Running { get; private set; }
        /// <summary>Seconds into the show, on its own clock.</summary>
        public float ShowTime => time;
        public ShowStage Stage => stage;
        public RemixShow Show => show;

        internal void Begin(bool withPictures, RemixShow performed, in ShowStage where, SpriteRenderer funky, SpriteAnimator clips, Action impactReached, Action<float, Vector2> hit, Action ended)
        {
            HitstopController.Drop();
            restore = Time.timeScale > 0f ? Time.timeScale : 1f;
            Time.timeScale = 0f;
            Playing = Running = true;
            struck = exploded = false;
            time = sincePress = 0f;
            cinematic = withPictures;
            show = performed;
            stage = where;
            picture = funky;
            animator = clips;
            onImpact = impactReached;
            onHit = hit;
            onEnd = ended;
            if (!cinematic) GoOnStage();
        }

        /// <summary>Jumps to the finisher, but never in the first moment, so the press that started it cannot skip it.</summary>
        public void Skip()
        {
            if (!Running || struck || sincePress < SkipAfter) return;
            if (!OnStage)
            {
                Explode();
                GoOnStage();
            }
            // The light and the camera must be right for the finisher; everything else on the way is left out.
            foreach (ShowCue c in show.Cues) if (c.At > before && c.At < show.Strike && (c.Kind == ShowCueKind.Dim || c.Kind == ShowCueKind.Camera)) Fire(c);
            time = show.Strike;
            before = show.Strike - 0.0001f;
        }

        private void Update()
        {
            if (!Running) return;
            Time.timeScale = 0f;
            float dt = Mathf.Min(Time.unscaledDeltaTime, LongestStep);
            sincePress += dt;
            if (!OnStage)
            {
                time += dt;
                if (time >= CinematicImpact) Explode();
                if (time >= CinematicSeconds) GoOnStage();
                return;
            }
            // The short version hurries to the strike; from there on both take the same time.
            time += !cinematic && !struck ? dt * (show.Strike - show.ShortFrom) / RemixShow.ShortStrike : dt;
            if (!struck && time >= show.Strike) time = show.Strike;   // no slow frame may jump over it
            foreach (ShowCue c in show.Cues) if (c.At > before && c.At <= time) Fire(c);
            before = time;
            if (!struck && time >= show.Strike)
            {
                struck = true;
                Explode();
                GameEvents.RemixShowStruck?.Invoke(gameObject, show.Id);
            }
            Pose();
            if (time >= (cinematic ? show.Length : Mathf.Min(show.Length, show.Strike + RemixShow.ShortRest))) Finish(true);
        }

        private void Explode()
        {
            if (exploded) return;
            exploded = true;
            onImpact?.Invoke();
        }

        private void GoOnStage()
        {
            OnStage = true;
            time = cinematic ? 0f : show.ShortFrom;
            before = cinematic ? -1f : show.ShortFrom - 0.0001f;
            if (picture != null)
            {
                localPosition = picture.transform.localPosition;
                localRotation = picture.transform.localRotation;
                order = picture.sortingOrder;
                picture.sortingOrder = FunkyOrder;
                if (picture.TryGetComponent(out react)) react.enabled = false;
            }
            GameEvents.RemixShowStarted?.Invoke(gameObject, show, stage, cinematic ? show.Strike : RemixShow.ShortStrike);
            // What the short version leaves out still has to have set the scene.
            if (!cinematic) foreach (ShowCue c in show.Cues) if (c.At < show.ShortFrom && c.Kind == ShowCueKind.Dim) Fire(c);
            Pose();
        }

        private void Fire(ShowCue cue)
        {
            // Things on him and copies of him need the picture of exactly that moment, not of the frame before.
            if (cue.OnFunky) Pose(cue.At);
            else if (cue.Kind == ShowCueKind.Copy) Pose(cue.At - 0.001f);
            if (cue.Kind == ShowCueKind.Hit) onHit?.Invoke(cue.Amount, stage.Raw(cue.Spot));
            else if (cue.Kind == ShowCueKind.Sound) GameEvents.RemixShowSound?.Invoke(gameObject, show.Id, cue.Name);
            else GameEvents.RemixShowCue?.Invoke(gameObject, cue);
        }

        private void Pose() => Pose(time);

        private void Pose(float when)
        {
            if (picture == null) return;
            ShowPose p = show.PoseAt(when, stage);
            Quaternion turn = Quaternion.Euler(0f, 0f, p.Angle);
            picture.transform.position = PixelMath.Snap((Vector3)(p.Position + Waist - (Vector2)(turn * Waist))) + Vector3.forward * picture.transform.position.z;
            picture.transform.rotation = turn;
            picture.flipX = p.Facing < 0f;
            picture.enabled = !p.Hidden;
            if (animator != null) animator.Pose(p.Clip, p.Frame);
        }

        private void Finish(bool land)
        {
            if (!Running) return;
            bool wasOnStage = OnStage;
            Playing = Running = OnStage = false;
            Time.timeScale = restore;
            if (wasOnStage && picture != null)
            {
                picture.transform.localPosition = localPosition;
                picture.transform.localRotation = localRotation;
                picture.sortingOrder = order;
                picture.enabled = true;
                if (react != null) react.enabled = true;
            }
            react = null;
            if (wasOnStage) GameEvents.RemixShowEnded?.Invoke(gameObject);
            if (land) onEnd?.Invoke();
        }

        private void OnDisable() => Finish(false);
    }
}
