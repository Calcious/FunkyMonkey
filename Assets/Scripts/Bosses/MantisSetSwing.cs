using System.Collections;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>The wall of his office was a stage set all along: both halves swing open, and behind them waits the show.</summary>
    public class MantisSetSwing : StagePrelude
    {
        public SpriteRenderer left, right;
        public Sprite backLeft, backRight;
        [Tooltip("Fades while the wall opens, for it spans both halves.")] public SpriteRenderer near;
        [Tooltip("Furniture that swings with one half.")] public SpriteRenderer[] onLeft = new SpriteRenderer[0], onRight = new SpriteRenderer[0];
        [Tooltip("The show behind the wall. Off until the wall opens.")] public SpriteRenderer stage;
        [Tooltip("What was seen through the windows. It is painted on the wall.")] public SpriteRenderer[] windows = new SpriteRenderer[0];
        public float hingeLeft, hingeRight, seconds = 1.3f;
        [Tooltip("Where the halves come to rest: negative shows a strip of their backs.")] public float open = -0.12f;

        public override IEnumerator Open(GameObject old, BossController boss, ArenaCamera view)
        {
            stage.gameObject.SetActive(true);
            foreach (SpriteRenderer window in windows) window.enabled = false;
            if (view != null) view.Rumble(0.35f, seconds);
            GameEvents.SceneryBroken?.Invoke(new Vector2((hingeLeft + hingeRight) * 0.5f, boss.FloorY + 0.3f));
            var pieces = new Piece[2 + onLeft.Length + onRight.Length];
            pieces[0] = new Piece(left, hingeLeft, backLeft, 14f);
            pieces[1] = new Piece(right, hingeRight, backRight, 1f);
            for (int i = 0; i < onLeft.Length; i++) pieces[2 + i] = new Piece(onLeft[i], hingeLeft, null);
            for (int i = 0; i < onRight.Length; i++) pieces[2 + onLeft.Length + i] = new Piece(onRight[i], hingeRight, null);
            for (float t = 0f; t < seconds; t += Time.deltaTime)
            {
                float share = Mathf.SmoothStep(0f, 1f, t / seconds);
                foreach (Piece piece in pieces) piece.Turn(Mathf.Lerp(1f, open, share));
                Fade(1f - share * 2f);
                yield return null;
            }
            foreach (Piece piece in pieces) piece.Turn(open);
            Fade(0f);
        }

        private void Fade(float alpha)
        {
            if (near == null) return;
            Color c = near.color;
            c.a = Mathf.Clamp01(alpha);
            near.color = c;
        }

        private readonly struct Piece
        {
            private readonly SpriteRenderer picture;
            private readonly Sprite back;
            private readonly float hinge, backAt;   // the backs swing towards the viewer, so they lie on the same side of the hinge
            private readonly Vector3 home;

            public Piece(SpriteRenderer picture, float hinge, Sprite back, float backAt = 0f)
            {
                this.picture = picture;
                this.hinge = hinge;
                this.back = back;
                this.backAt = backAt;
                home = picture.transform.position;
            }

            public void Turn(float width)
            {
                if (width < 0f)
                {
                    if (back == null) { picture.enabled = false; return; }
                    picture.sprite = back;
                }
                float x = width < 0f ? backAt * -width : (home.x - hinge) * width;
                picture.transform.position = new Vector3(hinge + x, home.y, home.z);
                picture.transform.localScale = new Vector3(width, 1f, 1f);
            }
        }
    }
}
