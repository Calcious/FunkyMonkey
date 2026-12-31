using System;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using FunkyMonkey.UI;

namespace FunkyMonkey.Tests
{
    /// <summary>The guard itself: it names every kind of thing a test can leave behind, puts it back, and keeps quiet about a clean test.</summary>
    public class SharedStateGuardTests
    {
        private static int heard;
        private static void GameLike() => heard++;

        [Test]
        public void ACleanTestIsNotBlamed()
        {
            SharedState before = SharedState.Now();
            Action own = () => { };
            UiSignals.GameSaved += own;
            UiSignals.GameSaved -= own;
            Assert.IsEmpty(before.Differences());
        }

        [Test]
        public void EverythingLeftBehindIsNamedAndPutBack()
        {
            SharedState before = SharedState.Now();
            string save = Path.Combine(Application.temporaryCachePath, "guard.json");
            try
            {
                UiSignals.GameSaved += GameLike;
                GameServices.Dice = () => 0.5f;
                Time.timeScale = 0.25f;
                Time.captureDeltaTime = 0.02f;
                AudioListener.pause = !AudioListener.pause;
                PlayerPrefs.SetFloat(PresentationSettings.ScreenShakeKey, 0.123f);
                InputSystem.AddDevice<Keyboard>("ForgottenKeyboard");
                GameProgress.UseStore(new ProgressStore(save, save + ".none"));
                string all = string.Join("\n", before.Differences());
                foreach (string word in new[] { "GameSaved", "Dice", "timeScale", "captureDeltaTime", "AudioListener.pause", "ScreenShake", "ForgottenKeyboard", "guard.json" })
                    StringAssert.Contains(word, all);
            }
            finally { before.PutBack(); }
            Assert.IsEmpty(before.Differences());
        }

        /// <summary>What FinishTourTests once did: "=" on a signal, and the game was silent for the rest of the run.</summary>
        [Test]
        public void AnEmptiedEventIsNoticedWhenTheGameListensToIt()
        {
            if (UiSignals.SoundRequested == null || GameEvents.HitResolved == null) Assert.Ignore("the game does not listen");
            SharedState before = SharedState.Now();
            try
            {
                GameEvents.ResetAll();
                UiSignals.SoundRequested = null;
                string all = string.Join("\n", before.Differences());
                StringAssert.Contains("AudioEventRouter deaf to", all);
            }
            finally { before.PutBack(); }
            Assert.IsEmpty(before.Differences());
            Assert.IsNotNull(GameEvents.HitResolved);
        }
    }
}
