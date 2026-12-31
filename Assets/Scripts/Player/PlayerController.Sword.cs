using System;
using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>
    /// Is the katana in his hand or in its sheath? This is the only place that knows, and the only one that picks the clip with the blade out.
    /// Style only: no time, reach, damage or cancel window looks at it. See Docs/Production/28-the-drawn-sword.md.
    /// </summary>
    public partial class PlayerController
    {
        /// <summary>The clip with the blade in his hand has the name of the usual one with this behind it.</summary>
        public const string DrawnClip = "_drawn";
        public const string SheatheClip = "sheathe", FlourishPrefix = "flourish_";

        private const int ClickPicture = 6;       // of the sheathing, counted from 0: the guard meets the sheath

        private readonly Dictionary<string, string> twins = new Dictionary<string, string>();
        private SpriteAnimSet twinsOf;
        private PressBuffer swordPress;
        private string swordPose;                 // the flourish or the sheathing he is showing, or null
        private float clickIn, homeIn;            // seconds until the sheathing clicks; until the clip in progress puts the blade away

        /// <summary>The blade is in his hand. Every scene starts with it in the sheath.</summary>
        public bool SwordOut { get; private set; }
        /// <summary>He is drawing with a flourish or sheathing. Everything he can do ends it at once.</summary>
        public bool IsFlourishing => swordPose != null;

        /// <summary>The button decides at once, the clip only shows it. So a flourish that is cut short leaves the blade out, and a sheathing leaves it in.</summary>
        private void TrySword()
        {
            if (!swordPress.Pending || !IsGrounded || plunging || throwPose > 0f) return;
            swordPress.Clear();
            if (SwordOut) { PutAway(); return; }
            SwordOut = true;
            EndSwordPose();
            Katana worn = Katanas.Find(katanaId);
            string own = worn != null ? FlourishPrefix + worn.Art : null;
            ShowSword(own != null && HasClip(own) ? own : FlourishPrefix + KatanaFrames.DefaultArt);
        }

        private void PutAway()
        {
            SwordOut = false;
            EndSwordPose();
            if (!ShowSword(SheatheClip)) { GameEvents.SwordSheathed?.Invoke(gameObject); return; }
            SpriteClip shown = animator.set.Find(SheatheClip);
            clickIn = Mathf.Min(ClickPicture, shown.frames.Length - 1) / shown.fps;
        }

        /// <summary>On the move there is no time for it: then the blade is simply out or in.</summary>
        private bool ShowSword(string clip)
        {
            if (Walks || !HasClip(clip)) return false;
            swordPose = clip;
            animator.Play(clip, 0f, true);
            return true;
        }

        private bool Walks => Mathf.Abs(moveInput.x) > 0.1f;

        private void EndSwordPose()
        {
            swordPose = null;
            clickIn = 0f;
        }

        /// <summary>Still showing it? Walking off or its last picture ends it.</summary>
        private bool KeepsSwordPose()
        {
            if (swordPose == null) return false;
            if (!Walks && animator.Current == swordPose && !animator.Finished) return true;
            EndSwordPose();
            return false;
        }

        private void TickSword(float dt)
        {
            if (homeIn > 0f && (homeIn -= dt) <= 0f) SwordOut = false;
            if (clickIn > 0f && (clickIn -= dt) <= 0f) GameEvents.SwordSheathed?.Invoke(gameObject);
        }

        /// <summary>A clip that shows the blade leaves it in his hand, or in the sheath if it ends there, like Execution. A clip without a blade changes nothing.</summary>
        private void FollowClip(string clip, string played, float seconds)
        {
            homeIn = 0f;
            float home = HomeAt(HasPoses(played) ? played : clip);
            if (home < 0f) return;
            SwordOut = true;
            if (home < 1f) homeIn = home * seconds;
        }

        private static bool HasPoses(string clip) => KatanaFrames.Load()?.Poses(clip) != null;

        /// <summary>Share of the clip after which the blade is in the sheath for good. 1: it stays out. Below 0: the clip shows no blade.</summary>
        private static float HomeAt(string clip)
        {
            KatanaPose?[] poses = KatanaFrames.Load()?.Poses(clip);
            if (poses == null) return -1f;
            for (int i = poses.Length - 1; i >= 0; i--) if (poses[i].HasValue && !poses[i].Value.Sheathed) return (i + 1f) / poses.Length;
            return -1f;
        }

        /// <summary>After a Remix Attack he goes on as the last picture of the show left him.</summary>
        private void TakeSwordFromPicture()
        {
            KatanaFrames frames = KatanaFrames.Load();
            if (frames != null && animator != null && spriteRenderer != null && frames.TryFind(animator.set, spriteRenderer.sprite, out KatanaPose shown)) SwordOut = !shown.Sheathed;
        }

        /// <summary>The clip with the blade in his hand while it is out. Without such a clip he shows the usual one.</summary>
        private string Look(string clip)
        {
            if (!SwordOut || animator == null) return clip;
            if (twinsOf != animator.set)
            {
                twinsOf = animator.set;
                twins.Clear();
            }
            if (twins.TryGetValue(clip, out string known)) return known;
            string twin = clip + DrawnClip;
            return twins[clip] = HasClip(twin) ? twin : clip;
        }

        /// <summary>This clip is running, with the blade out or in.</summary>
        private bool Shows(string clip) => IsClipOrTwin(animator.Current, clip);

        public static bool IsClipOrTwin(string playing, string clip) =>
            playing == clip || playing.Length == clip.Length + DrawnClip.Length && playing.StartsWith(clip, StringComparison.Ordinal) && playing.EndsWith(DrawnClip, StringComparison.Ordinal);
    }
}
