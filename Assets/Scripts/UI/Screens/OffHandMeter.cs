using UnityEngine;
using UnityEngine.UI;

namespace FunkyMonkey.UI
{
    /// <summary>
    /// The off-hand on the HUD, beside the Move Tech: its picture, one mark per charge and its button.
    /// The next charge fills from below while moves land. It is part of BattleHud and only draws what it is told.
    /// </summary>
    public sealed class OffHandMeter
    {
        private const float PopTime = .3f, PopHop = 4f, ShakeTime = .25f, ShakeWidth = 2f; // seconds, pixels

        private readonly RectTransform group;
        private readonly Image plate, icon, fill, burst;
        private readonly UiKeyHint hint;
        private Image[] marks = new Image[0];
        private MoveBrand brand = MoveBrand.Funky;
        private string handId;
        private int left, max, techRight, popped = -1;
        private float progress, popAge, shakeLeft;

        /// <summary>What the marks say: throws left, and how many there can be.</summary>
        public int Left => left;
        public int Max => max;
        public bool Popping => popped >= 0;
        public bool Shaking => shakeLeft > 0f;
        public bool Visible => group.gameObject.activeSelf;

        public OffHandMeter(Transform parent)
        {
            group = UiKit.Group(parent, "Off-hand", UiLayout.Hud.HandPlate);
            plate = UiKit.Img(group, "plate_brand", new UiRect(0, 0, 0, UiLayout.Hud.HandPlate.H));
            icon = UiKit.Icon(group, "hand_kunai_16", UiLayout.Hud.HandIcon);
            burst = UiKit.Icon(group, "tech_ring_pop", UiLayout.Hud.HandCharge);
            fill = UiKit.Icon(group, "hand_fill", UiLayout.Hud.HandCharge);
            fill.type = Image.Type.Filled;
            fill.fillMethod = Image.FillMethod.Vertical;
            fill.fillOrigin = (int)Image.OriginVertical.Bottom;
            hint = UiKeyHint.Create(group, PromptAction.OffHand, new UiRect(0, 2, 22, 16));
            burst.enabled = fill.enabled = false;
        }

        /// <summary>Another off-hand starts with every charge until the fight says otherwise.</summary>
        public void Equip(string id)
        {
            OffHand hand = OffHands.Find(id);
            group.gameObject.SetActive(hand != null);
            if (hand == null || id == handId) return;
            handId = id;
            brand = MoveBrand.Of(id);
            icon.sprite = UiTheme.Get(hand.Icon + "_16");
            Set(hand.Charges, hand.Charges, 0f, false);
        }

        /// <param name="celebrate">False for the first report of a fight, which is no charge won back.</param>
        public void Set(int charges, int of, float next, bool celebrate)
        {
            if (celebrate && of == max && charges == left + 1) { popped = left; popAge = 0f; }
            else if (charges < left || of != max) popped = -1;
            left = charges;
            progress = next;
            if (of != max) { max = of; BuildMarks(); }
            Draw();
        }

        public void Deny() => shakeLeft = ShakeTime;

        /// <param name="right">Right edge of the Move Tech plate, which changes with the shown button.</param>
        public void Follow(int right) { techRight = right; Arrange(); }

        private void BuildMarks()
        {
            foreach (Image mark in marks) UiKit.Remove(mark.gameObject);
            marks = new Image[max];
            for (int i = 0; i < max; i++) marks[i] = UiKit.Icon(group, "hand_off", UiLayout.Hud.HandCharge.Column(i, UiLayout.Hud.HandStep));
            fill.transform.SetAsLastSibling();
            burst.transform.SetAsLastSibling();
            Arrange();
        }

        private void Arrange()
        {
            UiRect r = UiLayout.Hud.HandPlateFor(techRight, Mathf.Max(1, max), UiPrompts.GlyphWidth(PromptAction.OffHand));
            UiKit.Place(group, r);
            UiKit.Place(plate, new UiRect(0, 0, r.W, r.H));
            UiKit.Place(hint, new UiRect(UiLayout.Hud.HandKeyX(Mathf.Max(1, max)), 2, 22, 16));
        }

        private void Draw()
        {
            bool calm = UiServices.Settings.ReducedFlashing;
            float share = Mathf.Clamp01(popAge / PopTime);
            int lift = popped >= 0 ? Mathf.RoundToInt((calm ? 1f : PopHop) * Mathf.Sin(Mathf.PI * share)) : 0;
            plate.color = UiTheme.Rgb(brand.Color);
            icon.color = left > 0 ? Color.white : UiTheme.LockedIcon;
            hint.Dimmed = left <= 0;
            for (int i = 0; i < marks.Length; i++)
            {
                bool on = i < left;
                UiRect box = UiLayout.Hud.HandCharge.Column(i, UiLayout.Hud.HandStep);
                UiKit.SetIcon(marks[i], UiTheme.Get(on ? "hand_on" : "hand_off"), i == popped ? new UiRect(box.X, box.Y - lift, box.W, box.H) : box);
                marks[i].color = on ? i == popped && !calm && share < .35f ? Color.white : UiTheme.Rgb(brand.TextColor) : Color.white;
            }
            int rows = left < max ? UiLayout.Hud.HandFill(progress) : 0;
            fill.enabled = rows > 0;
            if (rows > 0)
            {
                UiKit.Place(fill, UiLayout.Hud.HandCharge.Column(left, UiLayout.Hud.HandStep));
                fill.fillAmount = (rows + 1) / (float)UiLayout.Hud.HandCharge.H; // the lowest row is its frame
                fill.color = Color.Lerp(UiTheme.Rgb(brand.Color), Palette.Ink, .5f);
            }
            burst.enabled = popped >= 0 && !calm;
            if (!burst.enabled) return;
            UiKit.Place(burst, UiKit.Centered(burst.sprite, UiLayout.Hud.HandCharge.Column(popped, UiLayout.Hud.HandStep)));
            burst.color = Palette.Alpha(UiTheme.Rgb(brand.TextColor), 1f - share);
        }

        /// <summary>Moves the pop and the shake on. Scaled time, like the rest of the HUD.</summary>
        public void Tick(float delta)
        {
            if (popped >= 0)
            {
                popAge += delta;
                if (popAge >= PopTime) popped = -1;
                Draw();
            }
            if (shakeLeft <= 0f) return;
            shakeLeft = Mathf.Max(0f, shakeLeft - delta);
            float wide = UiServices.Settings.ReducedFlashing ? 1f : ShakeWidth;
            int by = Mathf.RoundToInt(Mathf.Sin(shakeLeft * 60f) * wide * shakeLeft / ShakeTime);
            group.anchoredPosition = new Vector2(techRight + UiLayout.Hud.HandPlate.X + by, group.anchoredPosition.y);
        }
    }
}
