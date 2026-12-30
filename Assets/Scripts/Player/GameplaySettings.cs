using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>Player choices about how the controls and the fight behave.</summary>
    public static class GameplaySettings
    {
        private const string HoldToAttackKey = "controls.holdToAttack";

        private const string ComboCalloutsKey = "display.comboCallouts";
        private const string RemixCinematicsKey = "display.remixCinematics";

        /// <summary>Remix Attacks play their scene. On unless the player turns it off.</summary>
        public static bool RemixCinematics
        {
            get => PlayerPrefs.GetInt(RemixCinematicsKey, 1) != 0;
            set => PlayerPrefs.SetInt(RemixCinematicsKey, value ? 1 : 0);
        }

        private const string DamageNumbersKey = "display.damageNumbers", RematchIntrosKey = "display.rematchIntros";
        private const string SuggestedShuffleKey = "loadout.suggestedShuffle";

        /// <summary>The dice look for moves that work together instead of rolling anything. Off by default.</summary>
        public static bool SuggestedShuffle
        {
            get => PlayerPrefs.GetInt(SuggestedShuffleKey, 0) != 0;
            set => PlayerPrefs.SetInt(SuggestedShuffleKey, value ? 1 : 0);
        }

        /// <summary>Numbers over whoever is hurt. On by default.</summary>
        public static bool DamageNumbers
        {
            get => PlayerPrefs.GetInt(DamageNumbersKey, 1) != 0;
            set => PlayerPrefs.SetInt(DamageNumbersKey, value ? 1 : 0);
        }

        /// <summary>A boss is introduced before a rematch too. On by default; Venture never asks.</summary>
        public static bool RematchIntros
        {
            get => PlayerPrefs.GetInt(RematchIntrosKey, 1) != 0;
            set => PlayerPrefs.SetInt(RematchIntrosKey, value ? 1 : 0);
        }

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
