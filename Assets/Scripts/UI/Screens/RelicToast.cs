using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace FunkyMonkey.UI
{
    /// <summary>Tells the player that a challenge was completed. Several relics take turns.</summary>
    public sealed class RelicToast : UiScreen
    {
        private const float Seconds = 4f;
        private readonly Queue<string> waiting = new Queue<string>();
        private Image icon;
        private PixelText relicName;
        private float left;

        protected override int Order => 72;
        protected override bool Modal => false;

        private RectTransform box;
        private bool ending, speaking;

        private void OnEnable() { GameEvents.RelicUnlocked += Show; GameEvents.EncounterStateChanged += OnEncounter; GameEvents.DialogueLine += OnLine; }
        private void OnDisable() { GameEvents.RelicUnlocked -= Show; GameEvents.EncounterStateChanged -= OnEncounter; GameEvents.DialogueLine -= OnLine; }

        /// <summary>The last words follow the last blow, so the note makes room for them from the start instead of moving later.</summary>
        private void OnEncounter(string bossId, EncounterState state) { ending = state == EncounterState.Victory || state == EncounterState.Defeat; MakeRoom(); }
        private void OnLine(string who, string text) { speaking = !string.IsNullOrEmpty(text); MakeRoom(); }
        private void MakeRoom() { if (box != null) UiKit.Place(box, ending || speaking ? UiLayout.RelicNote.Lower : UiLayout.RelicNote.Box); }

        protected override void Build()
        {
            box = UiKit.Group(UiKit.Frame(Root, new Vector2(.5f, 1f)), "Note", UiLayout.RelicNote.Box);
            UiKit.Panel(box, new UiRect(0, 0, UiLayout.RelicNote.Box.W, UiLayout.RelicNote.Box.H));
            icon = UiKit.Icon(box, Relics.All[0].Icon + "_48", UiLayout.RelicNote.Icon);
            UiKit.Label(box, "Relic unlocked", UiLayout.RelicNote.Title, Palette.Gold);
            relicName = UiKit.Label(box, "", UiLayout.RelicNote.Name, Palette.Cream);
            MakeRoom();
        }

        public void Show(string relicId)
        {
            if (Relics.Find(relicId) == null) return;
            waiting.Enqueue(relicId);
            if (left <= 0f) Next();
        }

        private void Next()
        {
            RelicDefinition relic = Relics.Find(waiting.Dequeue());
            Open();
            UiKit.SetIcon(icon, UiTheme.Get(relic.Icon + "_48"), UiLayout.RelicNote.Icon);
            relicName.Text = relic.Name;
            left = Seconds;
            UiSignals.PlaySound(AudioRoutes.RelicUnlocked);
        }

        protected override void Update()
        {
            base.Update();
            if (left <= 0f || (left -= Time.unscaledDeltaTime) > 0f) return;
            if (waiting.Count > 0) Next(); else Close();
        }
    }
}
