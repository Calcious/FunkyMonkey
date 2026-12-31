using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>
    /// Hit flash, invulnerability tint and after-images for one fighter. It draws solid-color copies next to the
    /// fighter's own renderer and never touches that renderer, its color or its material.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    [DefaultExecutionOrder(50)]
    public class FighterFlash : MonoBehaviour
    {
        private const int GhostCount = 8;

        [Tooltip("First, bright color.")] public float flashSeconds = 0.06f;
        [Tooltip("Second color, right after.")] public float afterFlashSeconds = 0.09f;
        [Range(0f, 1f), Tooltip("Strength of a hit that may not flash fully.")] public float softAlpha = 0.45f;
        [Range(0f, 1f)] public float reducedAlpha = 0.3f;
        [Tooltip("Shortest gap between two flashes of any kind.")] public float flashGap = 0.1f;
        [Tooltip("Blinks per second while protected after a hit.")] public float protectedBlinkRate = 3f;
        public float ghostInterval = 0.035f;
        public float ghostLife = 0.3f;

        private SpriteRenderer source;
        private SpriteRenderer overlay;
        private readonly SpriteRenderer[] ghosts = new SpriteRenderer[GhostCount];
        private readonly float[] ghostAge = new float[GhostCount];
        private Transform ghostRoot;
        private int nextGhost;
        private float flashLeft, afterLeft, sinceFlash = 1f;
        private float trailLeft, untilGhost;
        private Color flashColor, afterColor;
        private bool brightFlash;

        /// <summary>Set each frame by PresentationRoot while a Move Tech avoids hits.</summary>
        public bool Evading { get; set; }
        /// <summary>Set each frame by PresentationRoot during the mercy time after a hit.</summary>
        public bool Protected { get; set; }

        /// <summary>Lasting tint; its alpha is the strength. Clear turns it off. Used while a boss cannot be hurt.</summary>
        public Color Steady { get; set; }

        /// <summary>Finds or adds the component on a fighter's main sprite. Null when it has none.</summary>
        public static FighterFlash For(GameObject fighter, SpriteRenderer body = null)
        {
            if (fighter == null) return null;
            var existing = fighter.GetComponentInChildren<FighterFlash>();
            if (existing != null) return existing;
            SpriteRenderer renderer = body != null ? body : fighter.GetComponentInChildren<SpriteRenderer>();
            return renderer != null ? renderer.gameObject.AddComponent<FighterFlash>() : null;
        }

        private void Awake()
        {
            source = GetComponent<SpriteRenderer>();
            VfxLibrary library = VfxLibrary.Load();
            Material solid = library != null ? library.solidMaterial : null;
            if (solid == null) { enabled = false; return; } // without the shader a copy would only double the sprite

            overlay = Copy("Flash", transform, solid);
            ghostRoot = new GameObject(name + " After-images").transform;
            for (int i = 0; i < GhostCount; i++) ghosts[i] = Copy("Ghost " + i, ghostRoot, solid);
        }

        private static SpriteRenderer Copy(string label, Transform parent, Material material)
        {
            var go = new GameObject(label);
            go.transform.SetParent(parent, false);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sharedMaterial = material;
            sr.enabled = false;
            return sr;
        }

        /// <param name="bright">False when FlashBudget refuses a full flash; the sprite is then only tinted.</param>
        public void Flash(Color color, Color after, bool bright)
        {
            if (sinceFlash < flashGap) return;
            sinceFlash = 0f;
            flashColor = color;
            afterColor = after;
            brightFlash = bright;
            flashLeft = flashSeconds;
            afterLeft = afterFlashSeconds;
        }

        /// <summary>Ends a flash at once, before time stands still and keeps it on him.</summary>
        public void Calm() => flashLeft = afterLeft = 0f;

        public void Trail(float seconds)
        {
            trailLeft = seconds;
            untilGhost = 0f;
        }

        private void LateUpdate()
        {
            float real = PixelMath.UnscaledDelta, dt = Time.deltaTime;
            sinceFlash += real;
            if (flashLeft > 0f) flashLeft -= real;
            else if (afterLeft > 0f) afterLeft -= real;

            bool reduced = PresentationSettings.ReducedFlashing;
            Color color = Color.clear;
            if (flashLeft > 0f) color = Palette.Alpha(flashColor, reduced ? reducedAlpha : brightFlash ? 1f : softAlpha);
            else if (afterLeft > 0f) color = Palette.Alpha(afterColor, reduced ? reducedAlpha : 0.7f);
            else if (Steady.a > 0f) color = Steady;
            else if (Evading) color = Palette.Alpha(Palette.BrightTeal, 0.55f);
            else if (Protected && (reduced || Mathf.Repeat(Time.time * protectedBlinkRate, 1f) < 0.5f)) color = Palette.Alpha(Palette.Cream, reduced ? 0.2f : 0.5f);

            bool show = color.a > 0f && source.enabled && source.sprite != null;
            overlay.enabled = show;
            if (show)
            {
                Match(overlay, 1);
                overlay.color = color;
            }
            TickGhosts(dt);
        }

        private void TickGhosts(float dt)
        {
            if (trailLeft > 0f)
            {
                trailLeft -= dt;
                untilGhost -= dt;
                if (untilGhost <= 0f && dt > 0f)
                {
                    untilGhost = ghostInterval;
                    SpriteRenderer ghost = ghosts[nextGhost];
                    Match(ghost, -1);
                    ghost.transform.position = PixelMath.Snap(transform.position);
                    ghost.transform.localScale = transform.lossyScale;
                    ghost.color = nextGhost % 2 == 0 ? Palette.Magenta : Palette.BrightTeal;
                    ghost.enabled = source.enabled;
                    ghostAge[nextGhost] = 0f;
                    nextGhost = (nextGhost + 1) % GhostCount;
                }
            }
            for (int i = 0; i < GhostCount; i++)
            {
                if (!ghosts[i].enabled) continue;
                ghostAge[i] += dt;
                float t = ghostAge[i] / ghostLife;
                if (t >= 1f) { ghosts[i].enabled = false; continue; }
                ghosts[i].color = Palette.Alpha(ghosts[i].color, t < 0.33f ? 0.6f : t < 0.66f ? 0.4f : 0.2f); // stepped, not a smooth fade
            }
        }

        private void Match(SpriteRenderer copy, int orderOffset)
        {
            copy.sprite = source.sprite;
            copy.flipX = source.flipX;
            copy.sortingLayerID = source.sortingLayerID;
            copy.sortingOrder = source.sortingOrder + orderOffset;
        }

        private void OnDisable()
        {
            if (overlay != null) overlay.enabled = false;
            foreach (SpriteRenderer ghost in ghosts) if (ghost != null) ghost.enabled = false;
        }

        private void OnDestroy()
        {
            if (ghostRoot != null) Destroy(ghostRoot.gameObject);
        }
    }
}
