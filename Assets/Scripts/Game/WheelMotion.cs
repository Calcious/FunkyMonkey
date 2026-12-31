using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>
    /// How the katana wheel turns, in places. It is drawn to the last choice by a spring, so a second press never waits for
    /// the first one: a far place only makes it faster. It swings a little past its place and settles.
    /// </summary>
    public sealed class WheelMotion
    {
        /// <summary>Provisional: how quickly it answers, and how much of the swing is taken out (1 = no swing).</summary>
        public float Quickness = 13f, Damping = 0.62f;
        private const float Step = 1f / 240f;

        public readonly int Count;
        /// <summary>Not wrapped: 10.5 lies between the first place and the second, one round on.</summary>
        public float Position { get; private set; }
        /// <summary>Places in a second.</summary>
        public float Speed { get; private set; }
        public bool Resting { get; private set; } = true;
        /// <summary>The place it goes to, or stands at.</summary>
        public int Chosen => Wrap(goal);
        private int goal;

        public WheelMotion(int count) { Count = count; }

        private int Wrap(int i) => (i % Count + Count) % Count;

        /// <summary>Stands there at once.</summary>
        public void Set(int place) { Position = goal = Wrap(place); Speed = 0f; Resting = true; }

        /// <summary>Goes there the short way, seen from the last choice. Returns how many places that is; less than 0 is back.</summary>
        public int TurnTo(int place)
        {
            int way = Wrap(place - goal);
            if (way * 2 > Count) way -= Count;
            goal += way;
            if (way != 0) Resting = false;
            return way;
        }

        /// <summary>True in the moment it comes to rest.</summary>
        public bool Tick(float seconds)
        {
            if (Resting) return false;
            for (float left = Mathf.Min(seconds, 0.1f); left > 0f; left -= Step)
            {
                float dt = Mathf.Min(left, Step);
                Speed += ((goal - Position) * Quickness * Quickness - Speed * 2f * Damping * Quickness) * dt;
                Position += Speed * dt;
            }
            if (Mathf.Abs(goal - Position) > 0.012f || Mathf.Abs(Speed) > 0.25f) return false;
            Set(goal);
            return true;
        }
    }
}
