using System.IO;
using UnityEditor;
using UnityEngine;

namespace FunkyMonkey.EditorTools
{
    /// <summary>Creates the move assets and the library that lists them.</summary>
    public static class MoveContentBuilder
    {
        public const string Folder = "Assets/Data/Moves";
        public const string LibraryPath = Folder + "/MoveLibrary.asset";

        /// <summary>Creates what is missing and refreshes the library. Tuning edited in the Inspector is kept.</summary>
        [MenuItem("Funky Monkey/Content/Build Moves")]
        public static void Build() => Build(false);

        [MenuItem("Funky Monkey/Content/Reset Moves To Default Tuning")]
        public static void ResetTuning() => Build(true);

        public static MoveLibrary Build(bool resetTuning)
        {
            Directory.CreateDirectory(Folder);
            AssetDatabase.Refresh();

            var library = LoadOrCreate<MoveLibrary>(LibraryPath, out _);
            library.moves.RemoveAll(m => m == null);
            foreach (string id in System.Linq.Enumerable.Concat(MoveIds.All, MoveIds.Routines))
            {
                string path = $"{Folder}/{id.Replace('.', '_')}.asset";
                var move = LoadOrCreate<MoveDefinition>(path, out bool created);
                if (created || resetTuning) StartingMoves.Fill(move, id);
                if (!move.Validate(out string error)) Debug.LogError(error, move);
                if (!library.moves.Contains(move)) library.moves.Add(move);
                EditorUtility.SetDirty(move);
            }
            EditorUtility.SetDirty(library);
            AssetDatabase.SaveAssets();
            return library;
        }

        private static T LoadOrCreate<T>(string path, out bool created) where T : ScriptableObject
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            created = asset == null;
            if (!created) return asset;
            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }
    }
}
