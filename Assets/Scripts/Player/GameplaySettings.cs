using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>Player choices about how the controls and the fight behave.</summary>
    public static class GameplaySettings
    {
        private const string HoldToAttackKey = "controls.holdToAttack";

        private const string ComboCalloutsKey = "display.comboCallouts";

        /// <summary>Combo names pop up over Funky. On by default.</summary>
        public static bool ComboCallouts
        {
            get => PlayerPrefs.GetInt(ComboCalloutsKey, 1) != 0;
            set => PlayerPrefs.SetInt(ComboCalloutsKey, value ? 1 : 0);
        }

        /// <summary>Holding attack keeps the combo going. Off by default.</summary>
        public static bool HoldToAttack
        {
            get => PlayerPrefs.GetInt(HoldToAttackKey, 0) != 0;
            set => PlayerPrefs.SetInt(HoldToAttackKey, value ? 1 : 0);
        }
    }
}
