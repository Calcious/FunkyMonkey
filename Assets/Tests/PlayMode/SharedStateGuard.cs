using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using NUnit.Framework.Interfaces;
using NUnit.Framework.Internal;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestRunner;

[assembly: TestRunCallback(typeof(FunkyMonkey.Tests.SharedStateGuard))]

namespace FunkyMonkey.Tests
{
    /// <summary>
    /// All tests of a run share one process. After every test, EditMode and PlayMode, this looks whether the test left the shared
    /// state as it found it. If not, that test fails with the names of what it changed, and the state is put back, so that the
    /// tests after it are not blamed. The test runner finds it through the attribute above; tests do not call it.
    /// </summary>
    public sealed class SharedStateGuard : ITestRunCallback
    {
        private SharedState before;
        private static int seed;

        /// <summary>Every test in the compiled assemblies, whatever this run was asked for. Tools/test.sh checks that none is forgotten.</summary>
        public void RunStarted(ITest testsToRun)
        {
            var names = AppDomain.CurrentDomain.GetAssemblies().Where(a => a.GetName().Name.StartsWith("FunkyMonkey.Tests")).SelectMany(a => a.GetTypes())
                .Where(t => !t.IsAbstract).SelectMany(t => t.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static)
                    .Where(m => m.GetCustomAttributes(true).Any(a => a is ITestBuilder || a is ISimpleTestBuilder)).Select(m => t.FullName + "\t" + m.Name));
            Directory.CreateDirectory("Logs");
            File.WriteAllLines("Logs/test-names.txt", names.OrderBy(n => n, StringComparer.Ordinal));
            // The second lane has options of its own, and nobody plays there: a run that was stopped half way must not decide what the next one sees.
            if (Application.productName.EndsWith("Lane 2")) SharedState.ForgetOptions();
        }

        public void RunFinished(ITestResult testResults) { }

        public void TestStarted(ITest test)
        {
            if (test.IsSuite) return;
            before = SharedState.Now();
            FixChance(test);
        }

        /// <summary>
        /// Chance falls the same way in every run: the same numbers for the same test, and for every boss a scene brings along.
        /// A test that sets a seed of its own keeps it. Tests that run only on request play with real chance.
        /// </summary>
        private static void FixChance(ITest test)
        {
            for (ITest t = test; t != null; t = t.Parent) if (t.RunState == RunState.Explicit) { seed = 0; return; }
            seed = 17;
            foreach (char c in test.FullName) seed = (seed * 31 + c) & 0xffffff;
            seed++;
            UnityEngine.Random.InitState(seed);
            SceneManager.sceneLoaded -= SeedBosses;
            SceneManager.sceneLoaded += SeedBosses;
        }

        private static void SeedBosses(Scene scene, LoadSceneMode mode)
        {
            if (seed == 0) return;
            foreach (GameObject root in scene.GetRootGameObjects())
                foreach (BossController boss in root.GetComponentsInChildren<BossController>(true))
                    if (boss.seed == 0) boss.SetSeed(boss.seed = seed);
        }

        public void TestFinished(ITestResult result)
        {
            if (result.Test.IsSuite || before == null) return;
            List<string> changes = before.Differences();
            if (changes.Count > 0)
            {
                before.PutBack();
                string message = "This test did not clean up. It left behind:\n- " + string.Join("\n- ", changes);
                if (!string.IsNullOrEmpty(result.Message)) message = result.Message + "\n" + message;
                // A test that failed by itself keeps its own verdict and gets the note as well.
                ResultState verdict = result.ResultState.Status == TestStatus.Failed ? result.ResultState : ResultState.Failure;
                ((TestResult)result).SetResult(verdict, message, result.StackTrace);
            }
            before = null;
        }
    }

    /// <summary>What tests share: static events, time, sound, input, the save and the options.</summary>
    public sealed class SharedState
    {
        private const BindingFlags Static = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
        private static readonly Assembly Game = typeof(GameEvents).Assembly;

        /// <summary>Every static event or callback of the game, whichever class it is in, and every service that can be replaced.</summary>
        private static readonly FieldInfo[] Events = StaticFields(f => typeof(Delegate).IsAssignableFrom(f.FieldType));
        private static readonly FieldInfo[] Services = StaticFields(f => f.FieldType.IsInterface && f.FieldType.Assembly == Game);
        private static readonly string[] Options = OptionKeys();
        private static readonly FieldInfo Store = typeof(GameProgress).GetField("store", Static);
        private static readonly FieldInfo StorePath = typeof(ProgressStore).GetField("path", BindingFlags.Instance | BindingFlags.NonPublic);

        private static readonly Value[] Values =
        {
            new Value("Time.timeScale", () => Time.timeScale, v => Time.timeScale = (float)v),
            new Value("Time.fixedDeltaTime", () => Time.fixedDeltaTime, v => Time.fixedDeltaTime = (float)v),
            new Value("Time.maximumDeltaTime", () => Time.maximumDeltaTime, v => Time.maximumDeltaTime = (float)v),
            new Value("Time.captureDeltaTime", () => Time.captureDeltaTime, v => Time.captureDeltaTime = (float)v),
            new Value("Application.targetFrameRate", () => Application.targetFrameRate, v => Application.targetFrameRate = (int)v),
            new Value("QualitySettings.vSyncCount", () => QualitySettings.vSyncCount, v => QualitySettings.vSyncCount = (int)v),
            new Value("AudioListener.volume", () => AudioListener.volume, v => AudioListener.volume = (float)v),
            new Value("AudioListener.pause", () => AudioListener.pause, v => AudioListener.pause = (bool)v),
            new Value("Physics2D.simulationMode", () => Physics2D.simulationMode, v => Physics2D.simulationMode = (SimulationMode2D)v),
            new Value("Physics2D.gravity", () => Physics2D.gravity, v => Physics2D.gravity = (Vector2)v),
            new Value("InputSystem.settings", () => InputSystem.settings, v => InputSystem.settings = (InputSettings)v),
            new Value("InputSystem.settings.updateMode", () => InputSystem.settings.updateMode, v => InputSystem.settings.updateMode = (InputSettings.UpdateMode)v),
            new Value("InputSystem.settings.backgroundBehavior", () => InputSystem.settings.backgroundBehavior,
                v => InputSystem.settings.backgroundBehavior = (InputSettings.BackgroundBehavior)v),
            new Value("InputSystem.settings.editorInputBehaviorInPlayMode", () => InputSystem.settings.editorInputBehaviorInPlayMode,
                v => InputSystem.settings.editorInputBehaviorInPlayMode = (InputSettings.EditorInputBehaviorInPlayMode)v),
        };

        private readonly Delegate[] handlers = Events.Select(f => (Delegate)f.GetValue(null)).ToArray();
        private readonly object[] services = Services.Select(f => f.GetValue(null)).ToArray();
        private readonly object[] values = Values.Select(v => v.Read()).ToArray();
        private readonly object[] options = Options.Select(ReadOption).ToArray();
        private readonly InputDevice[] devices = SimulatedDevices();
        private readonly object store = Store.GetValue(null);
        private readonly string save = SaveInUse();
        private readonly bool lent = GameProgress.IsSandbox;
        private readonly DateTime realSave = File.GetLastWriteTimeUtc(RealSave);

        private SharedState() { }
        public static SharedState Now() => new SharedState();

        /// <summary>For a TearDown: takes back every handler that tests put on a static event. The game's own handlers stay.</summary>
        public static void DropTestHandlers()
        {
            foreach (FieldInfo field in Events)
            {
                var now = (Delegate)field.GetValue(null);
                Delegate kept = Delegate.Combine(List(now).Where(OfTheGame).ToArray());
                if (List(now).Length != List(kept).Length) field.SetValue(null, kept);
            }
        }

        /// <summary>In plain words, everything that is not as it was when this was taken.</summary>
        public List<string> Differences()
        {
            var found = new List<string>();
            for (int i = 0; i < Events.Length; i++)
            {
                var now = (Delegate)Events[i].GetValue(null);
                foreach (Delegate d in Left(handlers[i], now)) found.Add($"its own handler on {Name(Events[i])} ({Describe(d)})");
            }
            // Whoever empties the events takes dozens of handlers at once: one line for each listener of the game.
            foreach (var lost in Events.SelectMany((f, i) => Lost(handlers[i], (Delegate)f.GetValue(null)).Select(d => (Event: Name(f), Listener: d.Method.DeclaringType.Name))).GroupBy(l => l.Listener))
                found.Add($"the game's {lost.Key} deaf to {lost.Count()} event(s): {string.Join(", ", lost.Select(l => l.Event).Take(6))}{(lost.Count() > 6 ? " and more" : "")}. Take back only your own handlers (-= or SharedState.DropTestHandlers), never all of them");
            for (int i = 0; i < Services.Length; i++)
            {
                object now = Services[i].GetValue(null);
                if (now != null && now != services[i] && now.GetType().Assembly != Game) found.Add($"its own {now.GetType().Name} in {Name(Services[i])}");
            }
            for (int i = 0; i < Values.Length; i++)
                if (!Equals(values[i], Values[i].Read())) found.Add($"{Values[i].Name} = {Values[i].Read()} instead of {values[i]}");
            for (int i = 0; i < Options.Length; i++)
                if (!Equals(options[i], ReadOption(Options[i]))) found.Add($"the option {Options[i]} (PlayerPrefs) = {ReadOption(Options[i]) ?? "not set"} instead of {options[i] ?? "not set"}");
            foreach (InputDevice d in SimulatedDevices().Except(devices)) found.Add("the simulated input device " + d.name);
            foreach (InputDevice d in devices.Except(SimulatedDevices())) found.Add("the input devices without " + d.name);
            if (SaveInUse() != save) found.Add($"the save store at {SaveInUse()} instead of {save}");
            if (!lent && GameProgress.IsSandbox) found.Add("the lent progress of the tutorial in place of the save (GameProgress.EndSandbox)");
            // The game itself may be open and saving; only when it is not can the change come from here.
            if (File.GetLastWriteTimeUtc(RealSave) != realSave && !GameIsOpen()) found.Add("a changed save file of the real game");
            return found;
        }

        /// <summary>Undoes what Differences names, apart from a written save file.</summary>
        public void PutBack()
        {
            for (int i = 0; i < Events.Length; i++)
            {
                var now = (Delegate)Events[i].GetValue(null);
                Delegate[] left = Left(handlers[i], now), lost = Lost(handlers[i], now);
                if (left.Length + lost.Length > 0) Events[i].SetValue(null, Delegate.Combine(List(now).Except(left).Concat(lost).ToArray()));
            }
            for (int i = 0; i < Services.Length; i++)
            {
                object now = Services[i].GetValue(null);
                if (now != null && now != services[i] && now.GetType().Assembly != Game) Services[i].SetValue(null, services[i]);
            }
            for (int i = 0; i < Values.Length; i++) if (!Equals(values[i], Values[i].Read())) Values[i].Write(values[i]);
            for (int i = 0; i < Options.Length; i++) if (!Equals(options[i], ReadOption(Options[i]))) WriteOption(Options[i], options[i]);
            foreach (InputDevice d in SimulatedDevices().Except(devices)) InputSystem.RemoveDevice(d);
            if (SaveInUse() != save) GameProgress.UseStore((ProgressStore)store);
            if (!lent && GameProgress.IsSandbox) GameProgress.EndSandbox();
        }

        private static Delegate[] List(Delegate d) => d == null ? Array.Empty<Delegate>() : d.GetInvocationList();
        private static Delegate[] Left(Delegate old, Delegate now) => List(now).Except(List(old)).Where(d => !OfTheGame(d)).ToArray();
        private static Delegate[] Lost(Delegate old, Delegate now) => StandIn(old, now) ? Array.Empty<Delegate>() : List(old).Except(List(now)).Where(d => OfTheGame(d) && ShouldStillBeThere(d)).ToArray();

        /// <summary>A living object of the game took the place of a default, as the tutorial does with the dice, and gives it back when its scene ends.</summary>
        private static bool StandIn(Delegate old, Delegate now) => old != null && List(old).Length == 1 && old.Target is not Behaviour
            && List(now).Length == 1 && now != old && OfTheGame(now) && now.Target is Behaviour b && b != null;

        /// <summary>A test's handler can also be a method of the system on something of its own, such as list.Add.</summary>
        private static bool OfTheGame(Delegate d) => d.Method.DeclaringType?.Assembly == Game;

        /// <summary>Objects that were destroyed or switched off took their handlers with them, and that is right.</summary>
        private static bool ShouldStillBeThere(Delegate d)
        {
            if (d.Target == null || d.Target.GetType().Name == "<>c") return true;   // static: nothing takes it away but a test
            if (d.Target is Behaviour behaviour) return behaviour != null && behaviour.isActiveAndEnabled;
            return false;
        }

        private static string Describe(Delegate d) => (d.Method.DeclaringType?.FullName + "." + d.Method.Name).Replace("FunkyMonkey.", "");
        private static string Name(FieldInfo f) => f.DeclaringType.Name + "." + f.Name;

        private static FieldInfo[] StaticFields(Func<FieldInfo, bool> wanted) => Game.GetTypes()
            .Where(t => !t.ContainsGenericParameters && !t.FullName.Contains("<"))
            .SelectMany(t => t.GetFields(Static)).Where(f => !f.IsInitOnly && !f.IsLiteral && !f.Name.Contains("<>") && wanted(f)).ToArray();

        /// <summary>The names of all options: the game keeps them in constants that end in Key.</summary>
        private static string[] OptionKeys() => Game.GetTypes().SelectMany(t => t.GetFields(Static))
            .Where(f => f.IsLiteral && f.FieldType == typeof(string) && f.Name.EndsWith("Key", StringComparison.OrdinalIgnoreCase))
            .Select(f => (string)f.GetRawConstantValue()).Concat(new[] { "CurrentLevelName", "SelectedEmblem" }).Distinct().OrderBy(k => k).ToArray();

        /// <summary>For a test that changes options: keep the result, and Dispose of it in the TearDown puts every option back, also "not set".</summary>
        public static IDisposable KeepOptions() => new KeptOptions();

        /// <summary>As on the first start of the game.</summary>
        public static void ForgetOptions()
        {
            foreach (string key in Options) PlayerPrefs.DeleteKey(key);
            PresentationSettings.Refresh();
        }

        private sealed class KeptOptions : IDisposable
        {
            private readonly object[] were = Options.Select(ReadOption).ToArray();
            public void Dispose()
            {
                for (int i = 0; i < Options.Length; i++) if (!Equals(were[i], ReadOption(Options[i]))) WriteOption(Options[i], were[i]);
                PresentationSettings.Refresh();
            }
        }

        private static object ReadOption(string key)
        {
            if (!PlayerPrefs.HasKey(key)) return null;
            string text = PlayerPrefs.GetString(key, "\n");
            if (text != "\n") return text;
            // Only the right type answers with the same value whatever the default is.
            int whole = PlayerPrefs.GetInt(key, int.MinValue);
            return whole != int.MinValue || PlayerPrefs.GetInt(key, 0) == whole ? whole : (object)PlayerPrefs.GetFloat(key, 0f);
        }

        private static void WriteOption(string key, object value)
        {
            if (value == null) PlayerPrefs.DeleteKey(key);
            else if (value is string text) PlayerPrefs.SetString(key, text);
            else if (value is int whole) PlayerPrefs.SetInt(key, whole);
            else PlayerPrefs.SetFloat(key, (float)value);
        }

        private static InputDevice[] SimulatedDevices() => InputSystem.devices.Where(d => !d.native).ToArray();

        private static string RealSave => Path.Combine(Application.persistentDataPath, "progress.json");
        private static string SaveInUse()
        {
            object now = Store.GetValue(null);
            string path = now == null ? RealSave : (string)StorePath.GetValue(now);   // without a store the game opens the real one
            return path == RealSave ? "the real save" : Path.GetFileName(path);
        }

        private static bool GameIsOpen() => System.Diagnostics.Process.GetProcessesByName("FunkyMonkey").Length > 0;

        private sealed class Value
        {
            public readonly string Name;
            public readonly Func<object> Read;
            public readonly Action<object> Write;
            public Value(string name, Func<object> read, Action<object> write) { Name = name; Read = read; Write = write; }
        }
    }
}
