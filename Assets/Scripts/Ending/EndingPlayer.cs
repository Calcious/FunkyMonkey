using System;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>Pictures played over a number of beats.</summary>
    [Serializable]
    public class EndingPart
    {
        public Sprite[] frames;
        [Min(1)] public int beats = 2;
        [Tooltip("There and back within the beats, for a few frames of strumming.")] public bool thereAndBack;

        public bool Ready => frames != null && frames.Length > 0;

        public Sprite At(float beat)
        {
            float share = Mathf.Repeat(beat, beats) / beats;
            if (thereAndBack) share = 1f - Mathf.Abs(share * 2f - 1f);
            return frames[Mathf.Clamp(Mathf.FloorToInt(share * frames.Length), 0, frames.Length - 1)];
        }
    }

    /// <summary>
    /// One of the nine on the stage: where he stands, his light and what he plays. It holds its own few clips, so the scene does not
    /// load whole sprite sets. The director tells it the beat; it decides nothing.
    /// </summary>
    public class EndingPlayer : MonoBehaviour
    {
        private const float Pixel = 1f / 32f, Dark = 0.05f;

        public string bossId;
        public SpriteRenderer picture, beam, pool;
        [Tooltip("Song beat on which the light finds him.")] public int joinsAt;
        public Color color = Color.white;
        [Tooltip("What he plays all along, and what he does when it is his turn.")] public EndingPart groove = new EndingPart(), solo = new EndingPart();

        public bool OnStage { get; private set; }
        public bool Soloing { get; private set; }

        private Vector3 home;
        private float light, soloFrom;

        private void Awake()
        {
            home = picture.transform.position;
            Show(0f, 0f, 0f);
        }

        public void Join() => OnStage = true;

        /// <summary>His turn, from the next first beat on. False lets him finish at once.</summary>
        public void Solo(bool on, float beat)
        {
            on &= solo.Ready;
            if (on && !Soloing) soloFrom = Mathf.Floor(beat);
            Soloing = on;
        }

        /// <param name="beat">Song position; it stands still in a hush, and so does he.</param>
        /// <param name="stage">How bright the whole stage is, 0 to 1.</param>
        /// <param name="spot">How strong his own light is, 0 to 1.</param>
        public void Play(float beat, float stage, float spot, float dt)
        {
            light = Mathf.MoveTowards(light, OnStage ? spot : 0f, dt * 5f);
            Show(OnStage ? Mathf.Max(stage, light) : 0f, light, EndingSong.Pulse(beat));
            if (!OnStage) return;
            EndingPart part = Soloing ? solo : groove;
            if (part.Ready) picture.sprite = part.At(Soloing ? beat - soloFrom : beat);
            // Everybody nods: one pixel down on the beat.
            picture.transform.position = home + Vector3.down * (EndingSong.Pulse(beat) > 0.45f ? Pixel : 0f);
        }

        private void Show(float lit, float own, float pulse)
        {
            picture.enabled = OnStage;
            picture.color = Color.Lerp(new Color(Dark, Dark, Dark, 1f), Color.white, 0.25f + lit * 0.75f);
            float strength = own * (PresentationSettings.ReducedFlashing ? 0.8f : 0.72f + 0.28f * pulse);
            beam.enabled = pool.enabled = own > 0.01f;
            beam.color = Palette.Alpha(color, strength * 0.75f);
            pool.color = Palette.Alpha(color, strength);
        }
    }
}
