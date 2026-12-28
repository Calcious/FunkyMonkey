using UnityEngine;

namespace FunkyMonkey.UI
{
    /// <summary>Everything the Shrine needs. Add to one empty object in the Hub scene.</summary>
    public sealed class ShrineUi : MonoBehaviour
    {
        public LoadoutScreen Loadout { get; private set; }
        public PauseMenu Pause { get; private set; }
        public AreaTitleCard AreaTitle { get; private set; }

        private void Awake()
        {
            Loadout = gameObject.AddComponent<LoadoutScreen>();
            Pause = gameObject.AddComponent<PauseMenu>();
            Pause.InShrine = true;
            Pause.Loadout = Loadout;
            AreaTitle = gameObject.AddComponent<AreaTitleCard>();
            gameObject.AddComponent<LocationLabel>();
            gameObject.AddComponent<InteractionPrompt>();
            gameObject.AddComponent<SaveToast>();
        }

        private void Start()
        {
            AreaTitle.Show(BossCatalog.Shrine.Name, "Home of style");
            GameEvents.LocationEntered?.Invoke(BossCatalog.Shrine.Name);
        }

        /// <summary>Call from the Shrine's loadout spot.</summary>
        public void OpenLoadout() => Loadout.Show(false);
    }
}
