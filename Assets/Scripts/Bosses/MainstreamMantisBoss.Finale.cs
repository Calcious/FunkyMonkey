using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>Act 7: the true form. Wings that cross the whole arena, and everything at once, in an order he shows first.</summary>
    public partial class MainstreamMantisBoss
    {
        [Header("Act 7")]
        [Tooltip("A lane is marked this long before he uses it, and crossed in this time.")] public float laneWarning = 0.55f;
        public float laneSeconds = 0.26f, laneTop = 5.2f;
        [Tooltip("In flight his body is drawn this far above his feet.")] public float flightHeight = 1.7f;
        [Tooltip("When the three places are shown, as shares of the warning, and how far apart they are.")] public float[] placesAt = { 0.35f, 0.55f, 0.75f };
        public float finalSpread = 5.4f, finalReach = 2.35f;
        [Tooltip("Over the middle he is announced this long before the claws close.")] public float finalLeap = 0.85f;

        private int side, shown;
        private Vector2 laneFrom, laneTo;
        private readonly Vector2[] places = new Vector2[3];

        /// <summary>Only the picture moves; the danger stays where the lane was marked.</summary>
        private void Hang(float below)
        {
            if (spriteRenderer != null && spriteRenderer.sprite != PlaceholderSprite.Square) spriteRenderer.transform.localPosition = new Vector3(0f, -below, 0f);
        }

        private void BeginSwarm() => side = Position.x < Centre ? -1 : 1;

        private void TickSwarm(BossAttackDefinition attack, float time)
        {
            float Out(int s) => s < 0 ? MinX - 3f : MaxX + 3f;
            if (fired < attack.windows.Count && time >= attack.windows[fired].start - laneWarning)
            {
                float y = Mathf.Clamp(TargetPosition.y, FloorY, FloorY + laneTop);
                laneFrom = new Vector2(Out(side), y);
                laneTo = new Vector2(Out(-side), y);
                GameEvents.BossDashMarked?.Invoke(gameObject, laneFrom + new Vector2(0f, 0.9f), laneTo + new Vector2(0f, 0.9f), attack.windows[fired].start - time);
                side = -side;
                fired++;
            }
            float start = attack.windows[Mathf.Max(0, fired - 1)].start, t = (time - start) / laneSeconds;
            Hang(flightHeight);
            if (time < start)
            {
                Position = fired == 1 ? Vector2.Lerp(moveFrom, laneFrom, 1f - Mathf.Clamp01((start - time - 0.15f) / 0.3f)) : laneFrom;
                Face(laneTo.x > laneFrom.x ? 1 : -1);
            }
            else if (t <= 1f) Position = Vector2.Lerp(laneFrom, laneTo, t);
            else if (fired == attack.windows.Count)
            {
                // Back inside, where he can be reached.
                Vector2 rest = Clamped(laneTo.x, FloorY) + new Vector2(laneTo.x > laneFrom.x ? -2f : 2f, 0f);
                float back = Mathf.Clamp01((time - start - laneSeconds) / 0.3f);
                Position = Vector2.Lerp(laneTo, rest, back);
                Hang(flightHeight * (1f - back));
            }
        }

        // ---------------------------------------------------------------- final cut

        /// <summary>Where Funky is, then beside him, then on the other side. He strikes in this order, so a place that was struck is free.</summary>
        private void ShowPlaces(float time, float seconds)
        {
            if (time < 0.05f) shown = 0;
            while (shown < 3 && time >= seconds * placesAt[shown])
            {
                if (shown == 0)
                {
                    int first = Rng.Next(2) == 0 ? -1 : 1;
                    float x = Mathf.Clamp(TargetPosition.x, MinX + finalSpread, MaxX - finalSpread);
                    for (int i = 0; i < 3; i++) places[i] = Clamped(x + (i == 0 ? 0f : i == 1 ? first : -first) * finalSpread, FloorY);
                }
                GameEvents.MantisMarked?.Invoke(gameObject, places[shown], seconds - time + definition.FindAttack(FinalCut).windows[shown].start);
                shown++;
            }
        }

        private void FinalGlint(int index, float left)
        {
            if (index > 2) return;
            Appear(places[index].x, finalReach);
            Play(FinalCut + "_strike", left / 0.3f);
        }

        private void TickFinalCut(BossAttackDefinition attack, float time)
        {
            const float gone = 0.25f, contact = 0.45f;   // seconds in the clips of the leap and of the closing claws
            float close = attack.windows[3].start;
            if (fired == 0 && time >= close - finalLeap)
            {
                fired++;
                landing = Clamped(Centre, FloorY);
                Play("final_cut_leap", 0.4f);
                GameEvents.BossTelegraph?.Invoke(gameObject, FinalLanding, close - time);
            }
            if (fired == 1 && time >= close - contact)
            {
                fired++;
                Position = landing;
                Play("final_cut_close", 1f);
            }
            if (fired == 1 && time >= close - finalLeap + gone) Position = landing + new Vector2(0f, 9f);
        }
    }
}
