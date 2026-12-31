using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>Remix Attacks in the arena: plays the cues of their choreography (RemixShows), and the burst around Funky when the meter is full.</summary>
    public partial class PresentationRoot
    {
        private SpriteFx showPictures;     // its own pool: everything in fx stands still with the world
        private ShowFx showLight;
        private RemixPerformance performance;
        private ShowStage stage;
        private bool showing;
        private Vector2 viewFrom, viewTo, calmView;   // calmView: where the camera stood when the show began
        private float zoomFrom = 1f, zoomTo = 1f, tiltFrom, tiltTo, viewAge, viewSeconds = 1f;

        /// <summary>For tests: how the light and the lines stand.</summary>
        public ShowFx ShowLight => showLight;

        private void CreateShow()
        {
            var pool = new GameObject("Show Pictures");
            pool.transform.SetParent(transform, false);
            showPictures = pool.AddComponent<SpriteFx>();
            showPictures.OnStage = true;
            showLight = Child<ShowFx>("Show Light");
        }

        private void HookShow()
        {
            GameEvents.RemixShowStarted += OnShowStarted;
            GameEvents.RemixShowCue += OnShowCue;
            GameEvents.RemixShowEnded += OnShowEnded;
            GameEvents.RemixMeterReady += OnMeterReady;
            GameEvents.RemixAftershock += OnAftershock;
        }

        private void UnhookShow()
        {
            GameEvents.RemixShowStarted -= OnShowStarted;
            GameEvents.RemixShowCue -= OnShowCue;
            GameEvents.RemixShowEnded -= OnShowEnded;
            GameEvents.RemixMeterReady -= OnMeterReady;
            GameEvents.RemixAftershock -= OnAftershock;
            showing = false;
            showPictures.StopAll();
            showLight.Clear();
            if (arenaCamera != null) arenaCamera.Release();
        }

        private void OnShowStarted(GameObject user, RemixShow show, ShowStage where, float secondsToStrike)
        {
            SetPlayer(user);
            performance = user.GetComponent<RemixPerformance>();
            stage = where;
            showing = true;
            showPictures.StopAll();
            // If he plays it the moment the meter is full, its burst must not hang in the air the whole time.
            fx.Stop(Vfx.ReadyBurst);
            fx.Stop(Vfx.DustLand);
            if (playerFlash != null) playerFlash.Calm();
            showLight.Begin(show, where.Way);
            if (arenaCamera == null) return;
            calmView = viewFrom = viewTo = arenaCamera.transform.position;
            zoomFrom = zoomTo = 1f;
            tiltFrom = tiltTo = 0f;
            viewAge = viewSeconds = 1f;
            arenaCamera.Perform(viewFrom, 1f, 0f);
        }

        private void OnShowEnded(GameObject user)
        {
            showing = false;
            if (playerController != null && playerController.spriteRenderer != null) showPictures.StopFollowing(playerController.spriteRenderer.transform);
            showLight.End();
            if (arenaCamera != null) arenaCamera.Release();
        }

        private void OnShowCue(GameObject user, ShowCue cue)
        {
            if (!showing) return;
            bool calm = PresentationSettings.ReducedFlashing;
            if (calm && CalmShow.Skips(performance != null ? performance.Show : null, cue)) return;
            Vector2 at = cue.Kept ? stage.At(cue.Spot) : stage.Raw(cue.Spot);
            switch (cue.Kind)
            {
                case ShowCueKind.Effect:
                    Transform funky = cue.OnFunky && playerController != null && playerController.spriteRenderer != null ? playerController.spriteRenderer.transform : null;
                    // What he rides on goes his way; everything else points at the boss.
                    float facing = stage.Way;
                    if (funky != null)
                    {
                        facing = playerController.spriteRenderer.flipX ? -1f : 1f;
                        at = (Vector2)funky.position + new Vector2(cue.Spot.Shift.x * facing, cue.Spot.Shift.y);
                    }
                    int first = !cue.Bright || flashes.Allow(Time.unscaledTime) ? 0 : showPictures.CalmStart(cue.Name);
                    showPictures.Play(cue.Name, at, facing, cue.Order, funky, first, cue.Tint, cue.Seconds, new Vector2(cue.Drift.x * stage.Way, cue.Drift.y), cue.Angle * facing, calm ? CalmShow.Size(cue) : cue.Size);
                    break;
                case ShowCueKind.Shake: Shake(cue.Amount); break;
                case ShowCueKind.Dim: showLight.Dim(calm ? CalmShow.Darkness(cue.Amount) : cue.Amount, calm ? CalmShow.Seconds(cue.Seconds) : cue.Seconds); break;
                case ShowCueKind.Line: showLight.Cut(at, stage.Raw(cue.End), cue.Size, cue.Seconds); break;
                case ShowCueKind.Streaks: showLight.Rush(cue.Seconds, cue.Angle); break;
                case ShowCueKind.Copy: if (playerController != null) showLight.Copy(playerController.spriteRenderer, cue.Tint ?? Palette.Magenta); break;
                case ShowCueKind.Camera:
                    float t = ViewShare;
                    viewFrom = Vector2.Lerp(viewFrom, viewTo, t);
                    zoomFrom = Mathf.Lerp(zoomFrom, zoomTo, t);
                    tiltFrom = Mathf.Lerp(tiltFrom, tiltTo, t);
                    viewTo = calm ? CalmShow.View(calmView, at) : at;
                    zoomTo = calm ? CalmShow.Zoom(cue.Amount) : cue.Amount;
                    tiltTo = calm ? 0f : cue.Angle * stage.Way * PresentationSettings.ScreenShake;   // who turns the shaking off gets a level view
                    viewAge = 0f;
                    viewSeconds = Mathf.Max(0.01f, calm ? CalmShow.Seconds(cue.Seconds) : cue.Seconds);
                    break;
            }
        }

        private float ViewShare { get { float t = Mathf.Clamp01(viewAge / viewSeconds); return 1f - (1f - t) * (1f - t); } }

        private void TickShow()
        {
            if (!showing) return;
            float dt = PixelMath.ShowDelta, t;
            viewAge += dt;
            t = ViewShare;
            if (arenaCamera != null) arenaCamera.Perform(Vector2.Lerp(viewFrom, viewTo, t), Mathf.Lerp(zoomFrom, zoomTo, t), Mathf.Lerp(tiltFrom, tiltTo, t));
            if (performance == null || playerController == null || performance.Show == null) return;
            showLight.Trail(playerController.spriteRenderer, performance.Show.PoseAt(performance.ShowTime, stage).Ghosts, dt);
        }

        /// <summary>What was left of a Remix Attack arrives: its finisher once more, in small, on the boss.</summary>
        private void OnAftershock(GameObject boss, string attackId, float amount, Vector2 at)
        {
            RemixShow show = RemixShows.Find(attackId);
            ShowCue cue = show != null ? show.Finisher : null;
            if (cue == null || boss == null) return;
            Vector2 where = cue.Spot.Anchor == ShowAnchor.Boss ? at : (Vector2)boss.transform.position;   // most finishers stand on the floor
            fx.Play(cue.Name, where, 1f, FxOrder.Spark, null, flashes.Allow(Time.unscaledTime) ? 0 : fx.CalmStart(cue.Name), cue.Tint);
            Shake(0.4f);
        }

        /// <summary>The meter is full: the air around him bursts. The words come from the interface.</summary>
        private void OnMeterReady(GameObject user)
        {
            SetPlayer(user);
            Vector2 middle = (Vector2)user.transform.position + new Vector2(0f, 0.9f);
            fx.Play(Vfx.ReadyBurst, middle, 1f, FxOrder.UnderFunky, user.transform, flashes.Allow(Time.unscaledTime) ? 0 : fx.CalmStart(Vfx.ReadyBurst));
            fx.Play(Vfx.DustLand, user.transform.position, 1f, FxOrder.Dust);
            if (playerFlash != null) playerFlash.Flash(Palette.Gold, Palette.Magenta, false);
            Shake(0.35f);
        }
    }
}
