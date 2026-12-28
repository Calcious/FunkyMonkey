#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace FunkyMonkey.UI
{
    /// <summary>Editor only: imports generated UI art as crisp, uncompressed pixels.</summary>
    internal sealed class UiArtImport : AssetPostprocessor
    {
        private void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith("Assets/Art/UI/")) return;
            var importer = (TextureImporter)assetImporter;
            bool cursor = assetPath.Contains("cursor_");
            importer.textureType = cursor ? TextureImporterType.Cursor : TextureImporterType.Sprite;
            if (!cursor) importer.spriteImportMode = SpriteImportMode.Single;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.isReadable = cursor; // the system cursor is built from CPU pixels
            importer.mipmapEnabled = false;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.alphaIsTransparency = true;
            importer.maxTextureSize = 2048;
        }
    }
}
#endif
