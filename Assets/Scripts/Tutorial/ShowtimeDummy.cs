using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>
    /// The end of the tutorial: the dummy with a straw hat and a bandana, in a small duel of three acts. Each of its five
    /// attacks asks for one thing the tape has taught. It never chains them, and after its big spin it is dizzy.
    /// </summary>
    [DisallowMultipleComponent]
    public class ShowtimeDummy : BossController
    {
        public const string Id = "tutorial_samurai", DisplayName = "Dummy Samurai";
        public const string Bonk = "bonk", Sweep = "sweep", Express = "straw_express", Pogo = "pogo", Encore = "straw_encore";
        public const float DizzySeconds = 4f, PogoFlight = 0.75f, PogoHeight = 4f;

        private Vector2 from;

        // The room's own names for the pictures are shorter.
        private static string Clip(string attackId) => attackId == Express ? "express" : attackId == Encore ? "encore" : attackId;

        public static void Fill(BossDefinition d)
        {
            d.id = Id;
            d.displayName = DisplayName;
            d.maxHealth = 1300f;
            d.targetSeconds = 100f;
            d.actThresholds = new List<float> { 0.68f, 0.36f, 0f };
            d.actTuning = new List<BossActTuning> { new BossActTuning(), new BossActTuning(), new BossActTuning { idleScale = 0.9f } };
            d.transitionSeconds = 1.1f;
            d.staggerMax = 150f;
            d.staggerSeconds = 3f;
            d.bodySize = new Vector2(1.2f, 2.6f);
            d.moveSpeed = 2.4f;
            d.stopDistance = 1.9f;
            d.idleSeconds = 0.9f;
            d.maxComboLength = 1;
            d.contact.enabled = false;
            d.attacks.Clear();
            d.attacks.Add(new BossAttackDefinition
            {
                id = Bonk, telegraph = 1f, active = 0.42f, recovery = 1.1f, cooldown = 0.5f, maxRange = 2.8f, damage = 10f, heavy = true,
                windows = { new BossHitWindow { start = 0f, end = 0.12f, offset = new Vector2(1.3f, 1f), size = new Vector2(2.6f, 2f) } }
            });
            // Low and to both sides: jump.
            d.attacks.Add(new BossAttackDefinition
            {
                id = Sweep, telegraph = 1f, active = 0.43f, recovery = 1f, cooldown = 2f, maxRange = 3f, damage = 9f,
                windows = { new BossHitWindow { start = 0f, end = 0.35f, offset = new Vector2(0f, 0.42f), size = new Vector2(5.6f, 0.84f) } }
            });
            // Straight ahead: dash through or jump over.
            d.attacks.Add(new BossAttackDefinition
            {
                id = Express, telegraph = 1f, active = 0.8f, recovery = 1.2f, cooldown = 3f, minRange = 3f, maxRange = 12f, damage = 11f, moveSpeed = 10f,
                acts = new List<int> { 2, 3 }, weight = 2f,
                windows = { new BossHitWindow { start = 0f, end = 0.8f, offset = new Vector2(1.3f, 1f), size = new Vector2(2.6f, 1.2f) } }
            });
            // Comes down where Funky stood: leave.
            d.attacks.Add(new BossAttackDefinition
            {
                id = Pogo, telegraph = 0.8f, active = 1.15f, recovery = 1f, cooldown = 3f, maxRange = 12f, damage = 12f, heavy = true, acts = new List<int> { 2, 3 }, weight = 1.5f,
                windows = { new BossHitWindow { start = PogoFlight, end = PogoFlight + 0.12f, offset = new Vector2(0f, 0.8f), size = new Vector2(2.4f, 1.6f) } }
            });
            // Keep away until it is dizzy.
            var spin = new BossAttackDefinition
            {
                id = Encore, telegraph = 1.2f, active = 2f, recovery = 0.6f, cooldown = 9f, maxRange = 12f, damage = 8f, moveSpeed = 3.4f, acts = new List<int> { 3 }, weight = 5f
            };
            for (int i = 0; i < 4; i++) spin.windows.Add(new BossHitWindow { start = i * 0.5f, end = i * 0.5f + 0.4f, offset = new Vector2(0f, 1f), size = new Vector2(4.4f, 2f) });
            d.attacks.Add(spin);
        }

        /// <summary>He lost. It starts over at the beginning of the act they had reached.</summary>
        public void Restart()
        {
            ClearHazards();
            Mend(definition.maxHealth);
            EnterIdle(1.2f);
        }

        protected override void OnAttackStarted(BossAttackDefinition attack) => from = Position;

        protected override bool OnAttackTick(BossAttackDefinition attack, float time, float dt)
        {
            if (attack.id == Express)
            {
                Position += new Vector2(Facing * attack.moveSpeed * dt, 0f);
                return Facing > 0 ? Position.x >= MaxX : Position.x <= MinX;
            }
            if (attack.id == Pogo)
            {
                float goal = Mathf.Clamp(CommittedTarget.x, MinX, MaxX);
                Position = time < PogoFlight ? Arc(new Vector2(from.x, FloorY), new Vector2(goal, FloorY), PogoHeight, time / PogoFlight) : new Vector2(goal, FloorY);
            }
            if (attack.id == Encore && DistanceToTarget > 0.3f)
            {
                float side = Mathf.Sign(TargetPosition.x - Position.x);
                Position += new Vector2(side * attack.moveSpeed * dt, 0f);
            }
            return false;
        }

        protected override void OnHitWindowOpened(BossAttackDefinition attack, int index)
        {
            if (attack.id == Pogo) Play("land_pogo");
        }

        protected override bool OnAttackEnded(BossAttackDefinition attack)
        {
            if (attack.id != Encore) return false;
            EnterStagger(DizzySeconds);
            return true;
        }

        protected override bool LoopsWhileActive(BossAttackDefinition attack) => attack.id == Express || attack.id == Pogo || attack.id == Encore;

        protected override void OnStruck(in DamageInfo hit)
        {
            if (State == BossState.Idle || State == BossState.Recovering) base.Play(hit.Heavy || hit.Critical || hit.Remix ? "spin" : "hit");
        }

        protected override void Play(string clip, float duration = 0f)
        {
            if (clip == "telegraph_" + CurrentAttackId) clip = "telegraph_" + Clip(CurrentAttackId);
            else if (clip == "attack_" + CurrentAttackId) clip = "attack_" + Clip(CurrentAttackId);
            base.Play(clip, duration);
        }
    }
}
