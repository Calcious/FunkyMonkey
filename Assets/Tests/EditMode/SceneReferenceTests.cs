using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEditor;

namespace FunkyMonkey.Tests
{
    /// <summary>A component whose class name differs from its file name works until a restart, then silently disappears.</summary>
    public class SceneReferenceTests
    {
        [Test]
        public void EveryComponentInTheBuiltScenesPointsAtAScriptFile()
        {
            foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
            {
                if (!scene.enabled) continue;
                Match broken = Regex.Match(File.ReadAllText(scene.path), @"m_Script: \{fileID: -?\d+\}\s+m_Name:.*\s+m_EditorClassIdentifier: (.*)");
                Assert.IsFalse(broken.Success, $"{scene.path}: {broken.Groups[1].Value} must live in a file with the same name");
            }
        }
    }
}
