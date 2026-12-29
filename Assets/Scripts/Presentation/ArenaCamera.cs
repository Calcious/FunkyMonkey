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

        [Header("Shake and punch")]
        public float maxShake = 0.4f;
        public float traumaDecay = 1.7f;
        public float shakeFrequency = 22f;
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
        private bool inArena, duel, joined;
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

        private void OnDisable() => EndPunch();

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
            if (strength <= 0f) return;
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

        public void SetEncounterState(EncounterState state)
        {
            duel = state == EncounterState.Intro || state == EncounterState.Fighting || state == EncounterState.PhaseTransition || state == EncounterState.Victory;
            joined = state == EncounterState.GateOpening;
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
            float dt = Time.deltaTime, fxDelta = PixelMath.UnscaledDelta;
            TickPunch(fxDelta);
            var half = new Vector2(cam.orthographicSize * cam.aspect, cam.orthographicSize);

            if (target != null) Follow(dt, half);
            else if (!placed) { position = transform.position; placed = true; }

            Vector2 shake = TickShake(fxDelta);
            transform.position = PixelMath.Snap(new Vector3(position.x + shake.x, position.y + shake.y, transform.position.z));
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
                x = Mathf.Lerp(x, CameraMath.Frame(x, boss.position.x, bossWeight, half.x, playerMargin), Mathf.SmoothStep(0f, 1f, framing));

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
            trauma = Mathf.Max(0f, trauma - traumaDecay * dt);
            rumbleLeft -= dt;
            float level = rumbleLeft > 0f ? Mathf.Max(trauma, rumble) : trauma;
            if (level <= 0f || dt <= 0f) return Vector2.zero;
            float amount = CameraMath.ShakeAmount(level, PresentationSettings.ScreenShake, maxShake);
            float t = Time.unscaledTime * shakeFrequency;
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
