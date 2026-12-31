using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;
using FunkyMonkey.UI;

namespace FunkyMonkey.Tests
{
    /// <summary>
    /// Which game signals the audio router hears. It subscribes once, when the game starts, and all tests of a run share that one start:
    /// a test that assigns a signal with = instead of += leaves the router deaf to it for the rest of the run.
    /// </summary>
    public static class RouterEars
    {
        private static IEnumerable<FieldInfo> Signals() => new[] { typeof(GameEvents), typeof(UiSignals) }
            .SelectMany(t => t.GetFields(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)).Where(f => typeof(Delegate).IsAssignableFrom(f.FieldType));

        private static int Count(FieldInfo signal) => ((Delegate)signal.GetValue(null))?.GetInvocationList().Count(d => d.Target is AudioEventRouter r && r != null) ?? 0;

        /// <summary>How often the living router listens to the moments of a finishing screen. Once is right.</summary>
        public static int OnFinish => Count(typeof(UiSignals).GetField(nameof(UiSignals.FinishCued)));

        /// <summary>Every signal the router hears, with how often.</summary>
        public static Dictionary<string, int> All() => Signals().ToDictionary(f => f.DeclaringType.Name + "." + f.Name, Count).Where(p => p.Value > 0).ToDictionary(p => p.Key, p => p.Value);

        /// <summary>Back to how the game starts. Writes down what an earlier test had taken away.</summary>
        public static void AsAtTheStart()
        {
            Dictionary<string, int> before = All();
            var router = AudioDirector.Instance.GetComponent<AudioEventRouter>();
            router.enabled = false;
            router.enabled = true;
            Dictionary<string, int> after = All();
            string[] lost = after.Keys.Where(k => !before.ContainsKey(k)).ToArray();
            Debug.Log($"ROUTER EARS before the test: {before.Count} of {after.Count} signals; lost to an earlier test: {(lost.Length == 0 ? "none" : string.Join(" ", lost))}");
        }
    }
}
