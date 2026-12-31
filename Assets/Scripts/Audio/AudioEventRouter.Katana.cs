using FunkyMonkey.UI;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>The katana wheel in the Shrine: a record he turns by hand, and the light inside the blades. See Docs/Production/26-katanas-and-outfits.md.</summary>
    public partial class AudioEventRouter
    {
        private const float HumAfter = 0.12f;
        private int turnsInRow;
        private float lastTurn = -10f;

        private void ListenToWheel()
        {
            KatanaRack.Turning += OnWheelTurning;
            KatanaRack.Settled += OnWheelSettled;
            KatanaRack.Taken += OnKatanaTaken;
            KatanaRack.Refused += OnKatanaRefused;
            GameEvents.SwordDrawn += OnSwordDrawn;
            GameEvents.SwordSheathed += OnSwordSheathed;
        }

        private void LeaveWheel()
        {
            KatanaRack.Turning -= OnWheelTurning;
            KatanaRack.Settled -= OnWheelSettled;
            KatanaRack.Taken -= OnKatanaTaken;
            KatanaRack.Refused -= OnKatanaRefused;
            GameEvents.SwordDrawn -= OnSwordDrawn;
            GameEvents.SwordSheathed -= OnSwordSheathed;
        }

        /// <summary>The wheel itself answers these presses, so the click of the menu would only be in the way. "Denied" stays for the one he already wears: there the wheel says nothing.</summary>
        private static bool WheelAnswers(string uiSound)
        {
            KatanaRack rack = KatanaRack.Current;
            if (rack == null || !rack.InUse) return false;
            return uiSound == UiSignals.SoundMove || uiSound == UiSignals.SoundConfirm || uiSound == UiSignals.SoundDenied && !KatanaShelf.Current.Owns(rack.Chosen.Id);
        }

        /// <summary>Taking a katana and the arrival of new ones are saved as well, but they have sounds of their own for that moment.</summary>
        private static bool WheelSaves => KatanaRack.Current != null && (KatanaRack.Current.InUse || KatanaRack.Current.Waiting > 0);

        private void OnWheelTurning(int places)
        {
            float now = Time.unscaledTime;
            turnsInRow = now - lastTurn < WheelTouch.RowSeconds ? turnsInRow + 1 : 0;
            lastTurn = now;
            director.FadeOut(AudioRoutes.KatanaTurnPrefix, 0.05f);   // one hand, one scratch
            director.FadeOut(AudioRoutes.KatanaHumPrefix, 0.15f);
            director.PlayOneShot(places < 0 ? AudioRoutes.KatanaTurnBack : AudioRoutes.KatanaTurnForward, 0f, WheelTouch.Gain(turnsInRow), WheelTouch.Pitch(turnsInRow, places));
        }

        /// <summary>The hum belongs to blades that hang there. An empty place, and a wheel that turned home behind his back, only click.</summary>
        private void OnWheelSettled(Katana katana)
        {
            director.PlayOneShot(AudioRoutes.KatanaSettled);
            if (KatanaRack.Current != null && KatanaRack.Current.InUse && KatanaShelf.Current.Owns(katana.Id)) director.PlayOneShot(AudioRoutes.KatanaHum(katana.Art), HumAfter);
        }

        private void OnKatanaTaken(Katana katana)
        {
            director.FadeOut(AudioRoutes.KatanaHumPrefix, 0.08f);
            director.FadeOut(AudioRoutes.KatanaDrawPrefix, 0.08f);
            director.PlayOneShot(AudioRoutes.KatanaDraw(katana.Art));
            director.Duck(0.3f, 0.75f, 0.7f);   // it sounds in the key of its boss, not in that of the Shrine
        }

        private void OnSwordDrawn(GameObject player) => director.PlayOneShot(AudioRoutes.SwordDrawn);

        /// <summary>The steel stops ringing once it is in the wood.</summary>
        private void OnSwordSheathed(GameObject player)
        {
            director.FadeOut(AudioRoutes.SwordDrawn, 0.04f);
            director.PlayOneShot(AudioRoutes.SwordSheathed);
        }

        private void OnKatanaRefused(Katana katana) => director.PlayOneShot(AudioRoutes.KatanaRefused);
    }
}
