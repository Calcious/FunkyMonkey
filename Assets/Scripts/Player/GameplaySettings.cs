using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>Player choices about how the controls behave.</summary>
    public static class GameplaySettings
    {
        private const string HoldToAttackKey = "controls.holdToAttack";

        /// <summary>Holding attack keeps the combo going. Off by default.</summary>
        public static bool HoldToAttack
        {
            get => PlayerPrefs.GetInt(HoldToAttackKey, 0) != 0;
            set => PlayerPrefs.SetInt(HoldToAttackKey, value ? 1 : 0);
        }
    }
}
