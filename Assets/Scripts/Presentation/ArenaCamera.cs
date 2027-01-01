using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace FunkyMonkey
{
    /// <summary>Camera placement rules without Unity state.</summary>
    public static class CameraMath
    {
        /// <summary>Keeps the view inside the bounds; centers on an axis the bounds do not fill.</summary>
        public static Vector2 Clamp(Vector2 center, Vector2 halfView, Rect bounds)
        {
            return new Vector2(Axis(center.x, halfView.x, bounds.xMin, bounds.xMax), Axis(center.y, halfView.y, bounds.yMin, bounds.yMax));
        }

        private static float Axis(float v, float half, float min, float max) =>
            max - min <= half * 2f ? (min + max) * 0.5f : Mathf.Clamp(v, min + half, max - half);

        /// <summary>Leans from the player towards the boss, but never so far that the player nears the screen edge.</summary>
        public static float Frame(float player, float boss, float weight, float halfWidth, float margin)
        {
            float reach = Mathf.Max(0f, halfWidth - margin);
            return Mathf.Clamp(Mathf.Lerp(player, boss, weight), player - reach, player + reach);
        }

        /// <summary>Goes on from a framed view until all of the boss is in it, unless that would push the player out on the other side.</summary>
        public static float Meet(float view, float player, float boss, float halfWidth, float playerRoom, float bossRoom)
        {
            view = Mathf.Clamp(view, boss + bossRoom - halfWidth, boss - bossRoom + halfWidth);
            return Mathf.Clamp(view, player + playerRoom - halfWidth, player - playerRoom + halfWidth);
        }

        /// <summary>Shake grows with the square of trauma, so small hits stay small.</summary>
        public static float ShakeAmount(float trauma, float strength, float maxOffset) => trauma * trauma * strength * maxOffset;
    }

    /// <summary>
    /// Fight camera. Follows the player with look-ahead, leans towards the boss during a duel, and lands on
    /// whole pixels. Set outerBounds and arenaBounds per scene; PresentationRoot supplies everything else.
    /// Backgrounds should extend 0.5 units past the bounds to cover shake.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    [DefaultExecutionOrder(100)]
    public class ArenaCamera : MonoBehaviour
    {
        [Header("Targets (found automatically when empty)")]
        public Transform target;
        public Transform boss;

        [Header("World bounds (zero size = unlimited)")]
        [Tooltip("Shrine or leisure area.")] public Rect outerBounds;
        [Tooltip("Used from the boss intro onward.")] public Rect arenaBounds;

        [Header("Follow")]
        public float smoothTime = 0.16f;
        public float verticalSmoothTime = 0.22f;
        public float heightOffset = 1.8f;
        [Tooltip("Small jumps inside this height do not move the camera.")] public float verticalDeadZone = 1.2f;
        public float lookAhead = 1.4f;
        [Tooltip("Player speed that gives full look-ahead.")] public float lookAheadSpeed = 6f;
        public float lookAheadSmoothTime = 0.45f;

        [Header("Duel framing")]
        [Range(0f, 0.6f)] public float bossWeight = 0.42f;
        [Tooltip("Closest the player may get to the screen edge.")] public float playerMargin = 3f;
        public float framingBlendSeconds = 0.6f;
        [Tooltip("At the first meeting all of him is seen: room for the player and for the boss, from their middle to the screen edge.")] public float meetingPlayerRoom = 1.3f, meetingBossRoom = 3.2f;

        [Header("Shake and punch")]
        public float maxShake = 0.4f;
        public float traumaDecay = 1.7f;
        public float shakeFrequency = 22f;
        [Tooltip("In the show of a Remix Attack: slower and heavier. Fast shaking of its bright pictures would flicker.")] public float showShakeFrequency = 8f;
        [Range(0f, 1f), Tooltip("Strength of that shaking with Reduced flashing.")] public float calmShowShake = 0.5f;
        [Range(0f, 0.3f)] public float punchZoom = 0.12f;
        public float punchSeconds = 0.45f;

        /// <summary>When not zero, the view sits this far ahead of the player instead of framing both fighters.</summary>
        public float Lead { get; set; }

        private Camera cam;
        private PixelPerfectCamera pixelPerfect;
        private Vector2 position;
        private Vector2 velocity;
        private float focusY;
        private float look, lookVelocity;
        private float lastTargetX;
        private float framing;
        private bool inArena, duel, joined, meeting, fighting;
        private bool placed;
        private float trauma, rumble, rumbleLeft;
        private float punchLeft, punchStrength, baseSize;
        private bool punching, disabledPixelPerfect;

        private void Awake()
        {
            cam = GetComponent<Camera>();
            pixelPerfect = GetComponent<PixelPerfectCamera>();
            baseSize = cam.orthographicSize;
        }

        private void Start()
        {
            if (target != null) return;
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) target = player.transform;
        }

        private void OnDisable()
        {
            EndPunch();
            if (staged <= 0f) return;
            leading = false;
            staged = 0.0001f;
            Staged(position, 1f);
        }

        // ---------------------------------------------------------------- requests

        public void AddTrauma(float amount) => trauma = Mathf.Clamp01(trauma + amount);

        /// <summary>Holds a low shake, for example while a gate opens.</summary>
        public void Rumble(float level, float seconds)
        {
            rumble = level;
            rumbleLeft = seconds;
        }

        /// <summary>Short zoom. Full strength is for an act change and the finishing blow; a combo Closer uses a fraction.</summary>
        public void PunchIn(float strength = 1f)
        {
            if (strength <= 0f || staged > 0f) return;   // a show has its own zoom
            // The pixel perfect camera owns the zoom. It steps aside briefly, except where that would drop its black bars.
            bool controlled = pixelPerfect != null && pixelPerfect.enabled;
            if (controlled && pixelPerfect.cropFrame != PixelPerfectCamera.CropFrame.None) return;
            if (!punching) baseSize = cam.orthographicSize;
            if (controlled)
            {
                pixelPerfect.enabled = false;
                disabledPixelPerfect = true;
            }
            punchStrength = punching ? Mathf.Max(punchStrength, strength) : strength;
            punching = true;
            punchLeft = punchSeconds;
        }

        // ---------------------------------------------------------------- a Remix Attack in the arena

        private const float ReturnSeconds = 0.35f, NoZoom = 1f;
        private float staged, stagedZoom = NoZoom, stagedTilt;   // staged: 1 while a show leads the view, then back to 0
        private Vector2 stagedAt;
        private bool leading;
        private float stagedClock;   // the shaking of a show starts from the same place every time, so its picture does not depend on when it is played

        /// <summary>A show leads the view until Release, however the world stands. Called every frame. It never looks out of the bounds.</summary>
        /// <param name="zoom">2 is twice as near.</param>
        public void Perform(Vector2 focus, float zoom, float tilt)
        {
            if (staged <= 0f)
            {
                EndPunch();
                baseSize = cam.orthographicSize;
                if (pixelPerfect != null && pixelPerfect.enabled) { pixelPerfect.enabled = false; disabledPixelPerfect = true; }
            }
            if (!leading) stagedClock = 0f;
            staged = 1f;
            leading = true;
            stagedAt = focus;
            stagedZoom = Mathf.Max(0.5f, zoom);
            stagedTilt = tilt;
        }

        /// <summary>The view goes back to the fight.</summary>
        public void Release() => leading = false;

        public bool IsStaged => staged > 0f;

        private Vector2 Staged(Vector2 fight, float dt)
        {
            if (staged <= 0f) return fight;
            if (!leading) staged = Mathf.MoveTowards(staged, 0f, dt / ReturnSeconds);
            if (staged <= 0f)
            {
                cam.orthographicSize = baseSize;
                transform.rotation = Quaternion.identity;
                if (disabledPixelPerfect && pixelPerfect != null) pixelPerfect.enabled = true;
                disabledPixelPerfect = false;
                return fight;
            }
            float share = Mathf.SmoothStep(0f, 1f, staged), tilt = stagedTilt * share, size = baseSize * Mathf.Lerp(1f, 1f / stagedZoom, share);
            Rect bounds = Bounds();
            float cos = Mathf.Cos(tilt * Mathf.Deg2Rad), sin = Mathf.Abs(Mathf.Sin(tilt * Mathf.Deg2Rad));
            // A tilted view needs more room. If the place has less, it comes nearer.
            float wide = cam.aspect * cos + sin, high = cos + cam.aspect * sin;
            if (bounds.width > 0f && bounds.height > 0f) size = Mathf.Min(size, Mathf.Max(baseSize, Mathf.Min(bounds.width * 0.5f / wide, bounds.height * 0.5f / high)));
            if (bounds.width > 0f && bounds.height > 0f && tilt != 0f) size = Mathf.Min(size, Mathf.Min(bounds.width * 0.5f / wide, bounds.height * 0.5f / high));
            cam.orthographicSize = size;
            transform.rotation = Quaternion.Euler(0f, 0f, tilt);
            Vector2 at = Vector2.Lerp(fight, stagedAt, share);
            return bounds.width > 0f && bounds.height > 0f ? CameraMath.Clamp(at, new Vector2(size * wide, size * high), bounds) : at;
        }

        public void SetEncounterState(EncounterState state)
        {
            duel = state == EncounterState.Intro || state == EncounterState.Fighting || state == EncounterState.PhaseTransition || state == EncounterState.Victory;
            meeting = state == EncounterState.Intro || meeting && state == EncounterState.Fighting;
            joined = state == EncounterState.GateOpening;
            fighting = state == EncounterState.Fighting;
            inArena = duel || state == EncounterState.Defeat || state == EncounterState.Leaving;
        }

        /// <summary>Moves the view along with everything it shows, so nobody notices.</summary>
        public void Carry(Vector2 by)
        {
            position += by;
            focusY += by.y;
            lastTargetX += by.x;
            transform.position += (Vector3)by;
        }

        /// <summary>Jumps to the target without smoothing, for example after a teleport.</summary>
        public void Snap() => placed = false;

        // ---------------------------------------------------------------- frame

        private void LateUpdate()
        {
            float dt = Time.deltaTime, fxDelta = PixelMath.ShowDelta;
            TickPunch(fxDelta);
            float usual = staged > 0f ? baseSize : cam.orthographicSize;
            var half = new Vector2(usual * cam.aspect, usual);

            if (target != null) Follow(dt, half);
            else if (!placed) { position = transform.position; placed = true; }

            Vector2 shake = TickShake(fxDelta), at = Staged(position, fxDelta);
            transform.position = PixelMath.Snap(new Vector3(at.x + shake.x, at.y + shake.y, transform.position.z));
        }

        private void Follow(float dt, Vector2 half)
        {
            Vector2 player = target.position;
            if (!placed)
            {
                focusY = player.y;
                lastTargetX = player.x;
                look = lookVelocity = 0f;
                framing = duel && boss != null ? 1f : 0f;
            }

            if (dt > 0f)
            {
                float speed = (player.x - lastTargetX) / dt;
                lastTargetX = player.x;
                look = Mathf.SmoothDamp(look, Mathf.Clamp(speed / lookAheadSpeed, -1f, 1f) * lookAhead, ref lookVelocity, lookAheadSmoothTime, Mathf.Infinity, dt);
                framing = Mathf.MoveTowards(framing, duel && boss != null ? 1f : 0f, dt / Mathf.Max(0.01f, framingBlendSeconds));
            }
            if (player.y > focusY + verticalDeadZone) focusY = player.y - verticalDeadZone;
            else if (player.y < focusY) focusY = player.y;

            float x = player.x + look * (1f - framing * 0.6f);
            if (Lead != 0f) x = player.x + Lead;
            else if (boss != null && framing > 0f)
            {
                float framed = CameraMath.Frame(x, boss.position.x, bossWeight, half.x, playerMargin);
                if (meeting)
                {
                    float met = CameraMath.Meet(framed, player.x, boss.position.x, half.x, meetingPlayerRoom, meetingBossRoom);
                    // Once the usual view shows him too, the first meeting is over.
                    if (fighting && Mathf.Approximately(met, framed)) meeting = false;
                    framed = met;
                }
                x = Mathf.Lerp(x, framed, Mathf.SmoothStep(0f, 1f, framing));
            }

            Vector2 goal = new Vector2(x, focusY + heightOffset);
            Rect bounds = Bounds();
            if (bounds.width > 0f && bounds.height > 0f) goal = CameraMath.Clamp(goal, half, bounds);

            if (!placed)
            {
                placed = true;
                position = goal;
                velocity = Vector2.zero;
            }
            else if (dt > 0f)
            {
                position.x = Mathf.SmoothDamp(position.x, goal.x, ref velocity.x, smoothTime, Mathf.Infinity, dt);
                position.y = Mathf.SmoothDamp(position.y, goal.y, ref velocity.y, verticalSmoothTime, Mathf.Infinity, dt);
            }
        }

        private Rect Bounds()
        {
            bool hasArena = arenaBounds.width > 0f && arenaBounds.height > 0f;
            if (!hasArena || !(inArena || joined)) return outerBounds;
            if (inArena || outerBounds.width <= 0f) return arenaBounds;
            return Rect.MinMaxRect(Mathf.Min(outerBounds.xMin, arenaBounds.xMin), Mathf.Min(outerBounds.yMin, arenaBounds.yMin),
                Mathf.Max(outerBounds.xMax, arenaBounds.xMax), Mathf.Max(outerBounds.yMax, arenaBounds.yMax));
        }

        private Vector2 TickShake(float dt)
        {
            stagedClock += dt;
            trauma = Mathf.Max(0f, trauma - traumaDecay * dt);
            rumbleLeft -= dt;
            float level = rumbleLeft > 0f ? Mathf.Max(trauma, rumble) : trauma;
            if (level <= 0f || dt <= 0f) return Vector2.zero;
            float amount = CameraMath.ShakeAmount(level, PresentationSettings.ScreenShake, maxShake);
            if (IsStaged && PresentationSettings.ReducedFlashing) amount *= calmShowShake;
            float t = IsStaged ? stagedClock * showShakeFrequency : Time.unscaledTime * shakeFrequency;
            return new Vector2(Mathf.PerlinNoise(t, 3.7f) * 2f - 1f, Mathf.PerlinNoise(8.1f, t) * 2f - 1f) * amount;
        }

        private void TickPunch(float dt)
        {
            if (!punching) return;
            punchLeft -= dt;
            if (punchLeft <= 0f) { EndPunch(); return; }
            // Snaps in, holds, eases out.
            float t = punchLeft / Mathf.Max(0.01f, punchSeconds);
            cam.orthographicSize = baseSize * (1f - punchZoom * punchStrength * Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t * 2f)));
        }

        private void EndPunch()
        {
            if (!punching) return;
            punching = false;
            cam.orthographicSize = baseSize;
            if (disabledPixelPerfect && pixelPerfect != null) pixelPerfect.enabled = true;
            disabledPixelPerfect = false;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Palette.BrightTeal;
            Gizmos.DrawWireCube(outerBounds.center, outerBounds.size);
            Gizmos.color = Palette.Gold;
            Gizmos.DrawWireCube(arenaBounds.center, arenaBounds.size);
        }
    }
}
