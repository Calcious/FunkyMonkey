using System.IO;
using UnityEditor;
using UnityEngine;

namespace FunkyMonkey.EditorTools
{
    /// <summary>
    /// Creates or refreshes boss data assets in place, so scene references survive.
    /// Building overwrites values edited in the Inspector: change MetalGoatContent to keep them.
    /// </summary>
    public static class BossContentBuilder
    {
        public const string Folder = "Assets/Data/Bosses";
        public const string MetalGoatPath = Folder + "/MetalGoat.asset";

        [MenuItem("Funky Monkey/Content/Build Boss Data")]
        public static void Build()
        {
            if (!AssetDatabase.IsValidFolder(Folder))
            {
                Directory.CreateDirectory(Folder);
                AssetDatabase.Refresh();
            }

            var goat = AssetDatabase.LoadAssetAtPath<BossDefinition>(MetalGoatPath);
            if (goat == null)
            {
                goat = ScriptableObject.CreateInstance<BossDefinition>();
                AssetDatabase.CreateAsset(goat, MetalGoatPath);
            }
            MetalGoatContent.Fill(goat);
            EditorUtility.SetDirty(goat);
            AssetDatabase.SaveAssets();
        }
    }
}
