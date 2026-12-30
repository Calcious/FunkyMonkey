using System.Collections;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>Something that happens in the old place before BossStages goes on to the next one in its usual way. Lives outside of both places.</summary>
    public abstract class StagePrelude : MonoBehaviour
    {
        public abstract IEnumerator Open(GameObject old, BossController boss, ArenaCamera view);
        /// <summary>Everybody is in the new place.</summary>
        public virtual void Arrived(GameObject now, BossController boss) { }
    }
}
