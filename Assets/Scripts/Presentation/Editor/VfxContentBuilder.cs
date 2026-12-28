using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.U2D.Sprites;
using UnityEngine;

namespace FunkyMonkey.EditorTools
{
    /// <summary>Slices the sheets drawn by Tools/VfxForge and builds the VfxLibrary asset. Safe to run again.</summary>
    public static class VfxContentBuilder
    {
        private const string Folder = "Assets/Art/VFX", ManifestPath = Folder + "/vfx.json", ResourceFolder = Folder + "/Resources",
            LibraryPath = ResourceFolder + "/" + VfxLibrary.ResourceName + ".asset";

        [Serializable]
        private class Manifest { public List<Entry> effects = new List<Entry>(); }

        [Serializable]
        private class Entry
        {
            public string name, file;
            public int frames, frameWidth, frameHeight, pivotX, pivotY, reducedStart, border;
            public float fps;
            public bool loop, unscaled;
        }

        [MenuItem("Funky Monkey/Build VFX Content")]
        public static void Build()
        {
            if (!File.Exists(ManifestPath)) throw new FileNotFoundException("Run Tools/VfxForge first.", ManifestPath);
            AssetDatabase.Refresh();
            var manifest = JsonUtility.FromJson<Manifest>(File.ReadAllText(ManifestPath));

            if (!AssetDatabase.IsValidFolder(ResourceFolder)) AssetDatabase.CreateFolder(Folder, "Resources");
            var library = AssetDatabase.LoadAssetAtPath<VfxLibrary>(LibraryPath);
            if (library == null)
            {
                library = ScriptableObject.CreateInstance<VfxLibrary>();
                AssetDatabase.CreateAsset(library, LibraryPath);
            }

            var clips = new List<VfxClip>();
            foreach (Entry e in manifest.effects)
                clips.Add(new VfxClip { name = e.name, frames = Slice(e), fps = e.fps, loop = e.loop, unscaled = e.unscaled, reducedStart = e.reducedStart });

            // Imports above can reload the asset, so fetch it again before writing.
            library = AssetDatabase.LoadAssetAtPath<VfxLibrary>(LibraryPath);
            library.clips = clips;
            library.effectMaterial = MaterialFor("VfxUnlit", "Universal Render Pipeline/2D/Sprite-Unlit-Default");
            library.solidMaterial = MaterialFor("VfxSolid", "FunkyMonkey/SpriteSolid");
            EditorUtility.SetDirty(library);
            AssetDatabase.SaveAssets();
            Debug.Log($"VFX library built: {clips.Count} effects.");
        }

        private static Sprite[] Slice(Entry e)
        {
            string path = Folder + "/" + e.file;
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) throw new FileNotFoundException("Missing effect sheet.", path);

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Multiple;
            importer.spritePixelsPerUnit = PixelMath.PixelsPerUnit;
            importer.filterMode = FilterMode.Point;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.maxTextureSize = 8192;
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect; // needed by the tiled telegraph bands
            settings.spriteGenerateFallbackPhysicsShape = false;
            importer.SetTextureSettings(settings);

            var factory = new SpriteDataProviderFactories();
            factory.Init();
            ISpriteEditorDataProvider provider = factory.GetSpriteEditorDataProviderFromObject(importer);
            provider.InitSpriteEditorDataProvider();

            // Keep ids of existing slices so references survive a rebuild.
            var ids = new Dictionary<string, GUID>();
            foreach (SpriteRect old in provider.GetSpriteRects()) ids[old.name] = old.spriteID;
            var rects = new SpriteRect[e.frames];
            var pairs = new List<SpriteNameFileIdPair>();
            for (int i = 0; i < e.frames; i++)
            {
                string name = $"{e.name}_{i}";
                rects[i] = new SpriteRect
                {
                    name = name,
                    spriteID = ids.TryGetValue(name, out GUID id) ? id : GUID.Generate(),
                    rect = new Rect(i * e.frameWidth, 0, e.frameWidth, e.frameHeight),
                    border = Vector4.one * e.border,
                    alignment = SpriteAlignment.Custom,
                    pivot = new Vector2((float)e.pivotX / e.frameWidth, (float)e.pivotY / e.frameHeight)
                };
                pairs.Add(new SpriteNameFileIdPair(name, rects[i].spriteID));
            }
            provider.SetSpriteRects(rects);
            provider.GetDataProvider<ISpriteNameFileIdDataProvider>()?.SetNameFileIdPairs(pairs);
            provider.Apply();
            importer.SaveAndReimport();

            var sprites = new Sprite[e.frames];
            foreach (UnityEngine.Object asset in AssetDatabase.LoadAllAssetsAtPath(path))
                if (asset is Sprite sprite && int.TryParse(sprite.name.Substring(sprite.name.LastIndexOf('_') + 1), out int index) && index < sprites.Length)
                    sprites[index] = sprite;
            return sprites;
        }

        private static Material MaterialFor(string name, string shaderName)
        {
            Shader shader = Shader.Find(shaderName);
            if (shader == null)
            {
                Debug.LogWarning("Shader not found: " + shaderName);
                return null;
            }
            string path = $"{Folder}/{name}.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(shader);
                AssetDatabase.CreateAsset(material, path);
            }
            else if (material.shader != shader) material.shader = shader;
            return material;
        }
    }
}
