using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey.Tests.BossEdit
{
    public class FakePlayer : MonoBehaviour, IDamageable, IControllable
    {
        public bool alive = true;
        public bool controlled = true;
        public HitOutcome answer = HitOutcome.Hit;
        public int struck;
        public Team Team => Team.Player;
        public bool IsAlive => alive;
        public HitOutcome ReceiveHit(in DamageInfo hit) { struck++; return answer; }
        public void SetControlEnabled(bool enabled) => controlled = enabled;
    }

    public class FakeRewards : IEncounterRewards, ISceneExit
    {
        public readonly List<string> Victories = new List<string>();
        public int Exits;
        public int RivalsBeaten;
        public int Rivals(string bossId) => RivalsBeaten;
        public void RecordVictory(string bossId) => Victories.Add(bossId);
        public void ReturnToShrine() => Exits++;
    }

    /// <summary>Metal Goat plus a fake player, stepped by hand. No physics is involved.</summary>
    public class BossTestRig
    {
        public const float Step = 0.02f;
        public readonly BossDefinition Definition;
        public readonly BossArena Arena;
        /// <summary>Whoever is fighting. Boss is the same one as Metal Goat.</summary>
        public readonly BossController Fighter;
        public MetalGoatBoss Boss => (MetalGoatBoss)Fighter;
        public readonly FakePlayer Player;
        private readonly List<Object> owned = new List<Object>();

        public BossTestRig(int seed = 7, System.Action<BossDefinition> fill = null)
        {
            GameEvents.ResetAll();
            Definition = ScriptableObject.CreateInstance<BossDefinition>();
            (fill ?? MetalGoatContent.Fill)(Definition);
            owned.Add(Definition);

            Player = Make("Test Player").AddComponent<FakePlayer>();
            Player.gameObject.tag = "Player";
            Player.transform.position = new Vector3(-3f, 0f);
            Arena = Make("Test Arena").AddComponent<BossArena>();

            GameObject go = Make("Test Goat");
            go.transform.position = new Vector3(3f, 0f);
            Fighter = BossFactory.Configure(go, Definition, null);
            Fighter.arena = Arena;
            Fighter.seed = seed;
            Fighter.Initialize();
            Fighter.SetTarget(Player.gameObject);
        }

        public GameObject Make(string name)
        {
            var go = new GameObject(name);
            owned.Add(go);
            return go;
        }

        public HitOutcome Hit(float amount, float stagger = 0f) =>
            Fighter.ReceiveHit(new DamageInfo { AttackId = "test", Team = Team.Player, Amount = amount, Stagger = stagger });

        public void Run(float seconds)
        {
            for (float t = 0f; t < seconds; t += Step) StepOnce();
        }

        public bool RunUntil(System.Func<bool> done, float limit)
        {
            for (float t = 0f; t < limit; t += Step)
            {
                if (done()) return true;
                StepOnce();
            }
            return done();
        }

        private void StepOnce()
        {
            Fighter.Tick(Step);
            Fighter.hazards.Tick(Step);
        }

        public void Dispose()
        {
            Fighter.ClearHazards();
            GameObject hazards = GameObject.Find("Test Goat Hazards");
            if (hazards != null) Object.DestroyImmediate(hazards);
            foreach (Object o in owned)
                if (o != null) Object.DestroyImmediate(o);
            GameEvents.ResetAll();
        }
    }
}
