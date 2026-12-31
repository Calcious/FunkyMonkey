using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace FunkyMonkey.EditorTools
{
    /// <summary>Makes a Windows build of the finished scenes in Builds/Windows (ignored by git).</summary>
    public static class WindowsBuild
    {
        [MenuItem("Funky Monkey/Build Windows Player")]
        public static void Build()
        {
            BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(),
                locationPathName = "Builds/Windows/FunkyMonkey.exe",
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.CompressWithLz4HC   // lossless: pixel art shrinks a lot, nothing changes on screen
            });
            BuildSummary s = report.summary;
            Debug.Log($"WindowsBuild: {s.result}, {s.totalErrors} errors, {s.totalSize / 1048576} MB, {s.totalTime.TotalSeconds:0}s");
            if (Application.isBatchMode && s.result != BuildResult.Succeeded) EditorApplication.Exit(1);
        }
    }
}
