using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>
    /// Kurt Crowbain's passive: a grey Funky who repeats an attack a moment later, on the same spot, exactly as it was
    /// played. It records what the real one does and plays it back, so a cancelled attack is repeated only as far as it went.
    /// </summary>
    public sealed class AttackEcho : MonoBehaviour
    {
        public const float Delay = 0.32f, FadeSeconds = 0.18f;

        private struct Pose { public float time; public Vector2 position; public Sprite sprite; public bool flip; }
        private struct Blow { public float time; public int index; public HitWindow window; public Vector2 center; public float facing, power, stagger; public bool airborne; }

        private readonly List<Pose> poses = new List<Pose>();
        private readonly List<Blow> blows = new List<Blow>();
        private readonly HashSet<IDamageable> struck = new HashSet<IDamageable>();
        private PlayerController owner;
        private SpriteRenderer picture;
        private bool critical, recording;
        private float age, ended;
        private int nextPose, nextBlow, lastWindow;

        public bool InUse { get; private set; }
        public bool IsRecording => InUse && recording;
        public string MoveId { get; private set; }

        internal static AttackEcho Create(PlayerController player)
        {
            var echo = new GameObject("Echo of Funky").AddComponent<AttackEcho>();
            echo.owner = player;
            echo.picture = echo.gameObject.AddComponent<SpriteRenderer>();
            echo.picture.enabled = false;
            return echo;
        }

        internal void Begin(string moveId, bool isCritical)
        {
            MoveId = moveId;
            critical = isCritical;
            InUse = recording = true;
            age = ended = 0f;
            nextPose = nextBlow = 0;
            lastWindow = -1;
            poses.Clear();
            blows.Clear();
            struck.Clear();
            picture.enabled = false;
            if (owner.spriteRenderer == null) return;
            picture.sortingLayerID = owner.spriteRenderer.sortingLayerID;
            picture.sortingOrder = owner.spriteRenderer.sortingOrder - 1;
            transform.localScale = owner.spriteRenderer.transform.lossyScale;
        }

        internal void RecordPose()
        {
            SpriteRenderer real = owner.spriteRenderer;
            if (real != null) poses.Add(new Pose { time = age, position = real.transform.position, sprite = real.sprite, flip = real.flipX });
        }

        internal void RecordBlow(int index, HitWindow window, Vector2 center, float facing, bool airborne, float power, float stagger) =>
            blows.Add(new Blow { time = age, index = index, window = window, center = center, facing = facing, airborne = airborne, power = power, stagger = stagger });

        internal void StopRecording()
        {
            if (!recording) return;
            recording = false;
            ended = age;
        }

        internal void Clear()
        {
            InUse = recording = false;
            if (picture != null) picture.enabled = false;
        }

        /// <summary>Called by the controller every step, so both stay in the same time.</summary>
        internal void Tick(float dt)
        {
            if (!InUse) return;
            age += dt;
            float now = age - Delay;
            while (nextPose < poses.Count && poses[nextPose].time <= now) Show(poses[nextPose++]);
            while (InUse && nextBlow < blows.Count && blows[nextBlow].time <= now)
            {
                Blow blow = blows[nextBlow++];
                if (blow.index != lastWindow)
                {
                    lastWindow = blow.index;
                    struck.Clear();
                    GameEvents.AttackEchoed?.Invoke(owner.gameObject, MoveId, blow.center, blow.facing);
                }
                owner.StrikeAsEcho(MoveId, blow.window, blow.center, blow.facing, critical, blow.airborne, blow.power, blow.stagger, struck);
            }
            if (!InUse || recording) return;
            float over = now - ended;
            picture.color = Palette.Alpha(Palette.Bone, 0.62f * Mathf.Clamp01(1f - over / FadeSeconds));
            if (over >= FadeSeconds) Clear();
        }

        private void Show(in Pose pose)
        {
            picture.enabled = true;
            picture.sprite = pose.sprite;
            picture.flipX = pose.flip;
            picture.color = Palette.Alpha(Palette.Bone, 0.62f);
            transform.position = pose.position;
        }
    }
}
