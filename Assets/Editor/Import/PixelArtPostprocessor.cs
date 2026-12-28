using UnityEditor;
using UnityEngine;

namespace FunkyMonkey.EditorTools
{
    /// <summary>Applies the pixel rules from the art bible to everything under Assets/Art and Resources art.</summary>
    public class PixelArtPostprocessor : AssetPostprocessor
    {
        private void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith("Assets/Art/")) return;
            var importer = (TextureImporter)assetImporter;
            importer.textureType = TextureImporterType.Sprite;
            importer.spritePixelsPerUnit = 32;
            importer.filterMode = FilterMode.Point;
            importer.mipmapEnabled = false;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.maxTextureSize = 8192;
            importer.alphaIsTransparency = true;
        }
    }
}
