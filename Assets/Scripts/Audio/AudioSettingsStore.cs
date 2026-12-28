using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>Saved volume sliders, 0 to 1. "MasterVolume" is the key the original options menu already writes.</summary>
    public static class AudioSettingsStore
    {
        public const string MasterKey = "MasterVolume", MusicKey = "MusicVolume", SfxKey = "SfxVolume";

        public static string Key(AudioBus bus) => bus == AudioBus.Music ? MusicKey : bus == AudioBus.Sfx ? SfxKey : MasterKey;
        public static float Get(AudioBus bus) => Mathf.Clamp01(PlayerPrefs.GetFloat(Key(bus), 1f));
        public static void Set(AudioBus bus, float value) => PlayerPrefs.SetFloat(Key(bus), Mathf.Clamp01(value));
    }
}
