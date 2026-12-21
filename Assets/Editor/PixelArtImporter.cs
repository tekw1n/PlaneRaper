using UnityEditor;
using UnityEngine;

namespace PlaneRaper.Editor
{
    // GDD 8.1: pixel art must be crisp, lossless and share one PPU. Enforced for every texture under Assets/Art.
    public class PixelArtImporter : AssetPostprocessor
    {
        const int PixelsPerUnit = 16;

        // Bump when the rules below change so Unity reimports existing textures.
        public override uint GetVersion() => 2;

        void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith("Assets/Art/")) return;

            var importer = (TextureImporter)assetImporter;
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = PixelsPerUnit;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
        }
    }
}
