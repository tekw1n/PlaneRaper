using UnityEditor;
using UnityEngine;

namespace PlaneRaper.Editor
{
    // GDD 8.1: pixel art must be crisp, lossless and share one PPU. Enforced for every texture under Assets/Art.
    public class PixelArtImporter : AssetPostprocessor
    {
        const int PixelsPerUnit = 32;

        // Bump when the rules below change so Unity reimports existing textures.
        public override uint GetVersion() => 4;

        void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith("Assets/Art/")) return;

            var importer = (TextureImporter)assetImporter;
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = PixelsPerUnit;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;

            if (!assetPath.StartsWith("Assets/Art/Background/")) return;

            // Tiled sprite renderers need a full rectangle, not a mesh that hugs the opaque pixels.
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            importer.SetTextureSettings(settings);
        }
    }
}
