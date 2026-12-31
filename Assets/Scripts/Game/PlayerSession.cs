using System;
using System.Collections.Generic;
using UnityEngine;
using FunkyMonkey.UI;

namespace FunkyMonkey
{
    /// <summary>Gives the player the saved combo and fresh health and flasks, and keeps menu presses out of the fight.</summary>
    [RequireComponent(typeof(PlayerController))]
    public class PlayerSession : MonoBehaviour
    {
        private PlayerController player;

        private void Awake()
        {
            player = GetComponent<PlayerController>();
            player.Input = new GameplayInput(new PlayerControlsInput());
            UiServices.MoveTech = new TechStatus(player);
        }

        private void OnEnable()
        {
            GameServices.LoadoutChanged += ApplyLoadout;
            GameServices.OutfitChanged += ApplyOutfit;
            GameServices.KatanaChanged += ApplyGear;
            GameServices.ControlsChanged += ApplyControls;
            GameEvents.EncounterStateChanged += OnEncounter;
        }

        private void OnDisable()
        {
            GameServices.LoadoutChanged -= ApplyLoadout;
            GameServices.OutfitChanged -= ApplyOutfit;
            GameServices.KatanaChanged -= ApplyGear;
            GameServices.ControlsChanged -= ApplyControls;
            GameEvents.EncounterStateChanged -= OnEncounter;
        }

        private void OnEncounter(string bossId, EncounterState state)
        {
            if (state == EncounterState.Victory) player.SetLockedPose("victory");
        }

        private void Start()
        {
            ApplyLoadout();
            ApplyOutfit();
            ApplyControls();
            player.Vitals.RefillForEncounter();
        }

        /// <summary>What katana and outfit are worth. How they look is somebody else's business.</summary>
        private void ApplyGear() => player.EquipGear(GameProgress.Katana, GameProgress.Outfit);

        private void ApplyOutfit()
        {
            ApplyGear();
            OutfitLibrary outfits = OutfitLibrary.Load();
            if (outfits != null && player.animator != null) player.animator.Swap(outfits.Find(GameProgress.Outfit));
        }

        private void ApplyControls()
        {
            player.HoldToAttack = GameplaySettings.HoldToAttack;
            player.RemixCinematics = GameplaySettings.RemixCinematics;
        }

        private void ApplyLoadout()
        {
            var saved = new ComboLoadout { moveIds = new List<string>(GameProgress.Loadout).ToArray() };
            if (!player.SetLoadout(saved, out string error)) Debug.LogWarning("Saved combo not used: " + error, this);
            player.EquipMoveTech(GameProgress.EquippedMoveTech);
            player.EquipRemixAttack(GameProgress.RemixAttack);
            player.EquipOffHand(GameProgress.OffHand);
            player.ApplyRelics(Relics.Total(GameProgress.EquippedRelics));
        }

        private sealed class TechStatus : IMoveTechStatus
        {
            private readonly PlayerController player;
            public TechStatus(PlayerController player) => this.player = player;
            public float Ready => player != null && player.MoveTech != null ? player.MoveTech.Ready : 1f;
        }

        /// <summary>Passes nothing on while a menu is open, so confirming a button never swings the sword.</summary>
        private sealed class GameplayInput : IPlayerInputSource, IDisposable
        {
            private readonly PlayerControlsInput inner;
            private bool paused, awaitRelease;
            public GameplayInput(PlayerControlsInput inner) => this.inner = inner;
            public void SetActive(bool active) => inner.SetActive(active);
            public PlayerInputFrame Read()
            {
                PlayerInputFrame frame = inner.Read();
                if (Time.timeScale == 0f) paused = true;
                if (!UiScreen.BlocksGameplay)
                {
                    paused = false;
                    // The button that closed the menu must be let go before it can hold a combo.
                    if (!frame.AttackHeld || frame.AttackPressed) awaitRelease = false;
                    if (awaitRelease) frame.AttackHeld = false;
                    return frame;
                }
                awaitRelease = true;
                // After a pause a held jump must still count as held, or the jump is cut short.
                return paused ? new PlayerInputFrame { Move = frame.Move, JumpHeld = frame.JumpHeld } : default;
            }
            public void Dispose() => inner.Dispose();
        }
    }
}
