using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>Provisional default tuning for Funky's five starting moves. The assets made from it are the tunable copy.</summary>
    public static class StartingMoves
    {
        public static void Fill(MoveDefinition m, string id)
        {
            m.id = id;
            switch (id)
            {
                case MoveIds.QuickDraw:
                    Describe(m, "Quick Draw", "A fast unsheathing slash.", "quick_draw", ComboSlot.Opener);
                    Time(m, 0.07f, 0.08f, 0.17f, 0.12f, 0.5f, 0.4f);
                    m.hits = new List<HitWindow> { Hit(0.07f, 0.08f, 1f, 0.85f, 1.7f, 1f, 8f, 5f, 2f, 0.04f) };
                    break;
                case MoveIds.Rake:
                    Describe(m, "Rake", "Two angled cuts.", "rake", ComboSlot.Groove);
                    Time(m, 0.09f, 0.2f, 0.18f, 0.12f, 0.5f, 0.6f);
                    m.hits = new List<HitWindow>
                    {
                        Hit(0.09f, 0.06f, 1f, 1f, 1.7f, 1.2f, 5f, 4f, 1f, 0.03f),
                        Hit(0.23f, 0.06f, 1.1f, 0.8f, 1.8f, 1.2f, 6f, 5f, 2f, 0.04f)
                    };
                    break;
                case MoveIds.BananaBoogie:
                    Describe(m, "Banana Boogie", "A leaping overhead slash.", "banana_boogie", ComboSlot.Chorus);
                    Time(m, 0.2f, 0.14f, 0.26f, 0.14f, 0.55f, 1.2f);
                    m.leapVelocity = 8f;
                    m.hits = new List<HitWindow> { Hit(0.2f, 0.14f, 0.95f, 0.8f, 1.7f, 2f, 14f, 10f, 3f, 0.06f) };
                    break;
                case MoveIds.FunkyCyclone:
                    Describe(m, "Funky Cyclone", "A spinning slash that hits on both sides.", "cyclone", ComboSlot.Solo);
                    Time(m, 0.12f, 0.36f, 0.24f, 0.14f, 0.6f, 0.8f);
                    m.hits = new List<HitWindow>
                    {
                        Hit(0.12f, 0.06f, 0f, 0.85f, 3.2f, 1.2f, 5f, 4f, 1f, 0.03f),
                        Hit(0.26f, 0.06f, 0f, 0.85f, 3.2f, 1.2f, 5f, 4f, 1f, 0.03f),
                        Hit(0.4f, 0.08f, 0f, 0.85f, 3.4f, 1.2f, 7f, 6f, 3f, 0.05f)
                    };
                    break;
                case MoveIds.Execution:
                    Describe(m, "Execution", "An iaijutsu finisher. The cut lands a moment later.", "execution", ComboSlot.Closer);
                    Time(m, 0.42f, 0.08f, 0.45f, 0.1f, 0f, 1.6f);
                    HitWindow finisher = Hit(0.42f, 0.08f, 1.5f, 0.85f, 3f, 1.3f, 26f, 25f, 6f, 0.12f);
                    finisher.heavy = true;
                    m.hits = new List<HitWindow> { finisher };
                    break;
                default:
                    if (!RemixMoves.Fill(m, id)) Debug.LogWarning("No default tuning for move " + id);
                    break;
            }
        }

        internal static void Describe(MoveDefinition m, string title, string text, string clip, ComboSlot slot)
        {
            m.displayName = title;
            m.description = text;
            m.clip = clip;
            m.eligibleSlots = new List<ComboSlot> { slot };
        }

        internal static void Time(MoveDefinition m, float startup, float active, float recovery, float cancel, float carryOn, float forward)
        {
            m.startup = startup;
            m.active = active;
            m.recovery = recovery;
            m.cancelWindow = cancel;
            m.comboContinueWindow = carryOn;
            m.forwardDistance = forward;
            m.leapVelocity = m.travelSeconds = 0f;
            m.fallGravity = 1f;
            m.returns = m.flies = m.darts = m.leapsInAir = false;
            m.diveTime = m.diveSpeed = m.drift = 0f;
            m.travelFrom = m.turnTime = m.evadeFrom = m.evadeTo = 0f;
            m.vaults = false;
            m.routines = new List<string>();
        }

        internal static HitWindow Hit(float time, float duration, float x, float y, float w, float h, float damage, float stagger, float knockback, float hitstop)
        {
            return new HitWindow
            {
                time = time, duration = duration, offset = new Vector2(x, y), size = new Vector2(w, h),
                damage = damage, stagger = stagger, knockback = knockback, hitstop = hitstop
            };
        }
    }
}
