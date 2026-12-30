using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>Which picture belongs to what an off-hand does on its way, and to a boss who has been practicing.</summary>
    public static class OffHandFx
    {
        public const int FireLevels = 3;

        /// <summary>It went off, pulsed or struck a second time. Null: nothing to see.</summary>
        public static string Burst(string id) => id == OffHands.GuitarPick ? Vfx.PickBurst : id == OffHands.MirrorBall ? Vfx.MirrorPulse : id == OffHands.CherryBomb ? Vfx.CherryBlast : id == OffHands.RavenQuill ? Vfx.QuillTurn : id == OffHands.GlowSticks ? Vfx.GlowPop : id == OffHands.GoldRecord ? Vfx.RecordRing : OffHands.Find(id) != null ? Vfx.HandHit : null;

        /// <summary>It met a wall or the floor. The bomb only drops there; the rest gives a spark.</summary>
        public static string Bounce(string id) => id == OffHands.CherryBomb ? Vfx.DustStep : id == OffHands.GlowSticks ? Vfx.GlowPop : id == OffHands.GoldRecord ? Vfx.RecordRing : OffHands.Find(id) != null ? Vfx.HandHit : null;

        /// <summary>It hit somebody.</summary>
        public static string Hit(string id) => id == OffHands.GlowSticks ? Vfx.GlowPop : id == OffHands.GoldRecord ? Vfx.RecordRing : Vfx.HandHit;

        /// <summary>It leaves his hand.</summary>
        public static string Throw(string id) => id == OffHands.GlowSticks ? Vfx.GlowFan : id == OffHands.GoldRecord ? Vfx.RecordThrow : Vfx.HandFlash;

        /// <summary>Hardly any shake: only the two heavy things are felt at all.</summary>
        public static float HitShake(string id) => id == OffHands.Cowbell ? 0.14f : id == OffHands.CherryBomb ? 0.1f : 0f;

        public static string Fire(int level) => level <= 0 ? null : Vfx.GrownFire + Mathf.Min(level, FireLevels);
    }
}
