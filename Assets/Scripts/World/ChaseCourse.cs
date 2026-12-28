using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>
    /// The hallway of a chase. Distances run from 0 at the start to length at the exit, whichever way the run goes.
    /// The chasing boss ticks it, so it freezes with him.
    /// </summary>
    public class ChaseCourse : MonoBehaviour
    {
        [Tooltip("-1: the run goes left. 1: right.")] public int direction = -1;
        public float startX;
        public float length = 170f;
        public float floorY;
        public List<ChaseObstacle> obstacles = new List<ChaseObstacle>();
        [Tooltip("Distances at which burning skulls start to fall ahead of the player.")] public List<float> skullDrops = new List<float>();
        [Tooltip("Distances at which a skull rolls in from ahead.")] public List<float> skullRolls = new List<float>();
        [Tooltip("Solid body that travels behind the goat, so nobody slips past him.")] public Rigidbody2D backstop;

        public float Along(float worldX) => (worldX - startX) * direction;
        public float WorldX(float distance) => startX + distance * direction;

        /// <param name="reach">How far the goat has come, including his horns.</param>
        public void Tick(float dt, float reach, GameObject source)
        {
            foreach (ChaseObstacle o in obstacles)
            {
                o.Tick(dt, source, direction);
                if (!o.Broken && reach >= o.distance - o.halfWidth) o.Smash();
            }
        }

        public void PlaceBackstop(float distance)
        {
            if (backstop == null) return;
            var at = new Vector2(WorldX(distance), floorY);
            if (Application.isPlaying) backstop.MovePosition(at); else backstop.transform.position = at;
        }
    }
}
