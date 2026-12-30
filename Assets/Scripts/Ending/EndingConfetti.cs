using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>
    /// Paper over the last concert: cannons at both edges of the stage for the great moments, a light fall from the roof in between.
    /// A fixed number of pieces, reused. The space of the credits stays empty while they roll.
    /// </summary>
    public class EndingConfetti : MonoBehaviour
    {
        public const int Capacity = 260;
        private const float Middle = 12f, Roof = 9.8f, Floor = -2.4f, Reach = 11f;   // stage units
        private const float TextHalf = 6f, TextLow = 4.6f, Edge = 0.5f;
        private const float Gravity = 9f, Drag = 1.1f, Fall = 2.6f, Sway = 0.3f;

        [Tooltip("Small paper, two of three pieces.")] public Sprite[] paper;
        [Tooltip("Notes, stars, bananas: the rest.")] public Sprite[] shapes;

        private struct Piece { public Vector2 at, speed; public float age, phase; public bool live; }

        private readonly Piece[] pieces = new Piece[Capacity];
        private readonly SpriteRenderer[] views = new SpriteRenderer[Capacity];
        private int next;
        private float due;

        /// <summary>Pieces in the air right now.</summary>
        public int Live { get; private set; }
        public IReadOnlyList<SpriteRenderer> Views => views;

        private void Awake()
        {
            for (int i = 0; i < Capacity; i++)
            {
                views[i] = new GameObject("Paper " + i).AddComponent<SpriteRenderer>();
                views[i].transform.SetParent(transform, false);
                views[i].sprite = i % 3 == 2 ? shapes[i / 3 % shapes.Length] : paper[(i + i / 6) % paper.Length];
                // Most of it falls behind both rows, so no face is hidden. Only small paper comes before them.
                views[i].sortingOrder = i % 3 == 2 ? 5 : i % 6 == 0 ? 18 : i % 6 == 1 ? 12 : 5;
                views[i].enabled = false;
            }
        }

        /// <summary>Both cannons at once, up and towards the middle.</summary>
        public void Shoot(int count)
        {
            for (int n = 0; n < count; n++)
            {
                float side = n / 6 % 2 == 0 ? -1f : 1f;   // six at a time, so each side throws every shape
                Throw(new Vector2(Middle + side * 10.5f, -0.5f), new Vector2(-side * Random.Range(1f, 13f), Random.Range(9f, 18f)));
            }
        }

        private void Throw(Vector2 at, Vector2 speed)
        {
            pieces[next] = new Piece { at = at, speed = speed, phase = Random.value * Mathf.PI * 2f, live = true };
            next = (next + 1) % Capacity;
        }

        /// <param name="rate">New pieces a second from the roof.</param>
        /// <param name="text">The credits are rolling: nothing shows where they are.</param>
        public void Tick(float dt, float rate, bool text)
        {
            for (due += rate * dt; due >= 1f; due--) Throw(new Vector2(Middle + Random.Range(-Reach, Reach), Roof), new Vector2(0f, -Fall));
            float slow = Mathf.Exp(-Drag * dt);
            Live = 0;
            for (int i = 0; i < Capacity; i++)
            {
                ref Piece p = ref pieces[i];
                if (p.live)
                {
                    p.age += dt;
                    p.speed.x *= slow;
                    p.speed.y = Mathf.Max(p.speed.y * slow - Gravity * dt, -Fall);
                    p.at += p.speed * dt;
                    p.live = p.at.y > Floor;
                }
                if (views[i].enabled != p.live) views[i].enabled = p.live;
                if (!p.live) continue;
                Live++;
                float x = p.at.x + Mathf.Sin(p.age * 5f + p.phase) * Sway;
                views[i].transform.position = PixelMath.Snap(new Vector3(x, p.at.y, 0f));
                float clear = text ? Mathf.Clamp01(Mathf.Max(Mathf.Abs(x - Middle) - TextHalf, TextLow - p.at.y) / Edge) : 1f;
                views[i].color = new Color(1f, 1f, 1f, clear);
            }
        }
    }
}
