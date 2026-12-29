using System;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>
    /// Fullscreen, on unless the player turned it off. The game applies its own choice at every start:
    /// Unity remembers the last window on this computer and would otherwise reopen in whatever size that was.
    /// </summary>
    public static class DisplaySettings
    {
        private const string FullscreenKey = "display.fullscreen", LaunchOption = "-screen-fullscreen";
        private const int WindowWidth = 1280, WindowHeight = 720;

        public static bool Fullscreen
        {
            get => PlayerPrefs.GetInt(FullscreenKey, 1) != 0;
            set { PlayerPrefs.SetInt(FullscreenKey, value ? 1 : 0); Apply(); }
        }

        /// <summary>Called once at start. A launch option from whoever started the game wins for that run.</summary>
        public static void ApplyAtStart()
        {
            if (Array.IndexOf(Environment.GetCommandLineArgs(), LaunchOption) < 0) Apply();
        }

        private static void Apply()
        {
            if (Application.isEditor || Application.isBatchMode) return;
            if (Fullscreen) Screen.SetResolution(Display.main.systemWidth, Display.main.systemHeight, FullScreenMode.FullScreenWindow);
            else Screen.SetResolution(WindowWidth, WindowHeight, FullScreenMode.Windowed);
        }
    }
}
