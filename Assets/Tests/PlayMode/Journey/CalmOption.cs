using System;
using UnityEngine;

namespace FunkyMonkey.Tests
{
    /// <summary>The option Reduced flashing, on for as long as a test needs it. What was set before comes back.</summary>
    public sealed class CalmOption : IDisposable
    {
        private readonly bool had = PlayerPrefs.HasKey(PresentationSettings.ReducedFlashingKey);
        private readonly int was = PlayerPrefs.GetInt(PresentationSettings.ReducedFlashingKey, 0);

        public CalmOption()
        {
            PlayerPrefs.SetInt(PresentationSettings.ReducedFlashingKey, 1);
            PresentationSettings.Refresh();
        }

        public void Dispose()
        {
            if (had) PlayerPrefs.SetInt(PresentationSettings.ReducedFlashingKey, was); else PlayerPrefs.DeleteKey(PresentationSettings.ReducedFlashingKey);
            PresentationSettings.Refresh();
        }
    }
}
