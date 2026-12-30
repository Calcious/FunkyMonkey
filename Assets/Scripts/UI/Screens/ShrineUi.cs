using UnityEngine;

namespace FunkyMonkey.UI
{
    /// <summary>Everything the Shrine needs. Add to one empty object in the Hub scene.</summary>
    public sealed class ShrineUi : MonoBehaviour
    {
        public LoadoutScreen Loadout { get; private set; }
        public RematchScreen Rematch { get; private set; }
        public JukeboxScreen Jukebox { get; private set; }
        public RelicScreen Relics { get; private set; }
        public ClosetScreen Closet { get; private set; }
        public PauseMenu Pause { get; private set; }
        public AreaTitleCard AreaTitle { get; private set; }

        private void Awake()
        {
            Loadout = gameObject.AddComponent<LoadoutScreen>();
            Rematch = gameObject.AddComponent<RematchScreen>();
            Jukebox = gameObject.AddComponent<JukeboxScreen>();
            Relics = gameObject.AddComponent<RelicScreen>();
            Closet = gameObject.AddComponent<ClosetScreen>();
            gameObject.AddComponent<MoveCallout>();
            gameObject.AddComponent<MoveTechRing>();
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

        /// <summary>Call from the Shrine's arcade cabinet.</summary>
        public void OpenRematches() => Rematch.Open();

        /// <summary>Call from the Shrine's jukebox.</summary>
        public void OpenMusic() => Jukebox.Open();

        /// <summary>Call from the Shrine's relic shelf.</summary>
        public void OpenRelics() => Relics.Show(false);

        /// <summary>Call from the Shrine's closet.</summary>
        public void OpenCloset() => Closet.Open();
    }
}
