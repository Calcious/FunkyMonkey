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
        public KatanaScreen Katanas { get; private set; }
        public PauseMenu Pause { get; private set; }
        public AreaTitleCard AreaTitle { get; private set; }
        /// <summary>Only up while Funky stands at the practice dummy.</summary>
        public BattleHud Hud { get; private set; }

        private PracticeDummy dummy;
        private bool practicing;

        private void Awake()
        {
            Loadout = gameObject.AddComponent<LoadoutScreen>();
            Rematch = gameObject.AddComponent<RematchScreen>();
            Jukebox = gameObject.AddComponent<JukeboxScreen>();
            Relics = gameObject.AddComponent<RelicScreen>();
            Closet = gameObject.AddComponent<ClosetScreen>();
            Katanas = gameObject.AddComponent<KatanaScreen>();
            Hud = gameObject.AddComponent<BattleHud>();
            Hud.BossStagger = () => dummy != null ? dummy.StaggerShare : 0f;
            Hud.BossShowsStagger = () => dummy != null;
            Hud.BossDazed = () => dummy != null && dummy.IsStaggered;
            Hud.BossImmunity = () => dummy != null ? dummy.ImmunityShare : 0f;
            gameObject.AddComponent<MoveCallout>();
            gameObject.AddComponent<MoveTechRing>();
            gameObject.AddComponent<RemixCinema>();
            gameObject.AddComponent<StaggerCallout>();
            gameObject.AddComponent<DamageNumbers>();
            Pause = gameObject.AddComponent<PauseMenu>();
            Pause.InShrine = true;
            Pause.Loadout = Loadout;
            AreaTitle = gameObject.AddComponent<AreaTitleCard>();
            gameObject.AddComponent<LocationLabel>();
            gameObject.AddComponent<InteractionPrompt>();
            gameObject.AddComponent<DialogueBox>();
            gameObject.AddComponent<SaveToast>();
        }

        private void Start()
        {
            dummy = FindFirstObjectByType<PracticeDummy>();
            AreaTitle.Show(BossCatalog.Shrine.Name, "Home of style");
            GameEvents.LocationEntered?.Invoke(BossCatalog.Shrine.Name);
        }

        private void Update()
        {
            bool now = dummy != null && dummy.InUse;
            if (now == practicing) return;
            practicing = now;
            Hud.Practice(now);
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

        /// <summary>Call from the Shrine's katana rack.</summary>
        public void OpenKatanas() => Katanas.Open();
    }
}
