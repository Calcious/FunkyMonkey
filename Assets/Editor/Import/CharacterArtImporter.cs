using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.U2D.Sprites;
using UnityEngine;

namespace FunkyMonkey.EditorTools
{
    /// <summary>Slices character strips and builds a SpriteAnimSet from each anims.json manifest.</summary>
    public static class CharacterArtImporter
    {
        [Serializable] private class Manifest { public string id; public int frameWidth, frameHeight, footY; public Clip[] clips; }
        [Serializable] private class Clip { public string name, file; public int frames; public float fps; public bool loop; public int[] order; }

        [MenuItem("Funky Monkey/Import Character Art")]
        public static void ImportAll()
        {
            foreach (string path in Directory.GetFiles("Assets/Art/Characters", "*.anims.json", SearchOption.AllDirectories))
                Import(path.Replace('\\', '/'));
            AssetDatabase.SaveAssets();
        }

        /// <summary>One character only. The folder has the same name.</summary>
        public static void Import(string folder, string id) => Import($"Assets/Art/Characters/{folder}/{id}.anims.json");

        private static void Import(string manifestPath)
        {
            var manifest = JsonUtility.FromJson<Manifest>(File.ReadAllText(manifestPath));
            string folder = Path.GetDirectoryName(manifestPath).Replace('\\', '/');
            string setPath = $"{folder}/{manifest.id}.asset";
            var set = AssetDatabase.LoadAssetAtPath<SpriteAnimSet>(setPath);
            if (set == null) { set = ScriptableObject.CreateInstance<SpriteAnimSet>(); AssetDatabase.CreateAsset(set, setPath); }

            set.clips.Clear();
            var pivot = new Vector2(0.5f, manifest.footY / (float)manifest.frameHeight);
            foreach (Clip clip in manifest.clips)
            {
                // with an order the strip holds every picture once, and a pose that is held shows the same sprite again
                bool ordered = clip.order != null && clip.order.Length > 0;
                Sprite[] strip = SliceStrip($"{folder}/{clip.file}", ordered ? clip.order.Max() + 1 : clip.frames, manifest.frameWidth, manifest.frameHeight, pivot);
                set.clips.Add(new SpriteClip { name = clip.name, fps = clip.fps, loop = clip.loop, frames = ordered ? clip.order.Select(i => strip[i]).ToArray() : strip });
            }
            EditorUtility.SetDirty(set);
        }

        /// <summary>Slices a one-row strip into equal frames and returns them in order.</summary>
        public static Sprite[] SliceStrip(string path, int frames, int width, int height, Vector2 pivot)
        {
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) throw new FileNotFoundException("Missing sprite strip", path);
            importer.spriteImportMode = SpriteImportMode.Multiple;

            var factory = new SpriteDataProviderFactories();
            factory.Init();
            ISpriteEditorDataProvider provider = factory.GetSpriteEditorDataProviderFromObject(importer);
            provider.InitSpriteEditorDataProvider();
            string baseName = Path.GetFileNameWithoutExtension(path);
            SpriteRect[] existing = provider.GetSpriteRects();
            var rects = new SpriteRect[frames];
            for (int i = 0; i < frames; i++)
            {
                string spriteName = $"{baseName}_{i:00}";
                SpriteRect old = existing.FirstOrDefault(r => r.name == spriteName);
                rects[i] = new SpriteRect
                {
                    name = spriteName, rect = new Rect(i * width, 0, width, height), alignment = SpriteAlignment.Custom, pivot = pivot,
                    spriteID = old != null ? old.spriteID : GUID.Generate()   // keep references stable on re-import
                };
            }
            provider.SetSpriteRects(rects);
            var names = provider.GetDataProvider<ISpriteNameFileIdDataProvider>();
            names.SetNameFileIdPairs(rects.Select(r => new SpriteNameFileIdPair(r.name, r.spriteID)));
            provider.Apply();
            importer.SaveAndReimport();
            return AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().OrderBy(s => s.name, StringComparer.Ordinal).ToArray();
        }
    }
}
