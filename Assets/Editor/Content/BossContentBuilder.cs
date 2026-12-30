using System.IO;
using UnityEditor;
using UnityEngine;

namespace FunkyMonkey.EditorTools
{
    /// <summary>
    /// Creates or refreshes boss data assets in place, so scene references survive.
    /// Building overwrites values edited in the Inspector: change the content classes to keep them.
    /// </summary>
    public static class BossContentBuilder
    {
        public const string Folder = "Assets/Data/Bosses";
        public const string MetalGoatPath = Folder + "/MetalGoat.asset", SynthHawkPath = Folder + "/SynthHawk.asset", KurtCrowbainPath = Folder + "/KurtCrowbain.asset", BassPeacockPath = Folder + "/BassPeacock.asset", McBambooPath = Folder + "/McBamboo.asset", PunkRatPath = Folder + "/PunkRat.asset", EmoOwlPath = Folder + "/EmoOwl.asset", FlamingoPath = Folder + "/ElectroPopFlamingo.asset", MainstreamMantisPath = Folder + "/MainstreamMantis.asset";

        [MenuItem("Funky Monkey/Content/Build Boss Data")]
        public static void Build()
        {
            if (!AssetDatabase.IsValidFolder(Folder))
            {
                Directory.CreateDirectory(Folder);
                AssetDatabase.Refresh();
            }

            Refresh(MetalGoatPath, MetalGoatContent.Fill);
            Refresh(SynthHawkPath, SynthHawkContent.Fill);
            Refresh(KurtCrowbainPath, KurtCrowbainContent.Fill);
            Refresh(BassPeacockPath, BassPeacockContent.Fill);
            Refresh(McBambooPath, McBambooContent.Fill);
            Refresh(PunkRatPath, PunkRatContent.Fill);
            Refresh(EmoOwlPath, EmoOwlContent.Fill);
            Refresh(FlamingoPath, ElectroPopFlamingoContent.Fill);
            Refresh(MainstreamMantisPath, MainstreamMantisContent.Fill);
            AssetDatabase.SaveAssets();
        }

        /// <summary>Only the final boss.</summary>
        public static void BuildMantis()
        {
            Refresh(MainstreamMantisPath, MainstreamMantisContent.Fill);
            AssetDatabase.SaveAssets();
        }

        private static void Refresh(string path, System.Action<BossDefinition> fill)
        {
            var boss = AssetDatabase.LoadAssetAtPath<BossDefinition>(path);
            if (boss == null)
            {
                boss = ScriptableObject.CreateInstance<BossDefinition>();
                AssetDatabase.CreateAsset(boss, path);
            }
            fill(boss);
            EditorUtility.SetDirty(boss);
        }
    }
}
