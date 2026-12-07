using UnityEditor;
using UnityEngine;

namespace PixelDash.Editor
{
    /// <summary>
    /// Imports every texture under the art folder as a crisp pixel-art sprite.
    /// 18 pixels (one Kenney tile) become one world unit, so tiles line up with whole coordinates.
    /// </summary>
    internal sealed class PixelArtImporter : AssetPostprocessor
    {
        public const string ArtFolder = "Assets/PixelDash/Art/";
        public const float PixelsPerUnit = 18f;

        private void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(ArtFolder))
                return;

            var importer = (TextureImporter)assetImporter;
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = PixelsPerUnit;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.wrapMode = TextureWrapMode.Clamp;

            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            settings.spriteExtrude = 0;

            // Characters stand on their feet; everything else is centred on its tile.
            if (assetPath.Contains("/Characters/"))
            {
                settings.spriteAlignment = (int)SpriteAlignment.BottomCenter;
                settings.spritePivot = new Vector2(0.5f, 0f);
            }
            else
            {
                settings.spriteAlignment = (int)SpriteAlignment.Center;
                settings.spritePivot = new Vector2(0.5f, 0.5f);
            }

            importer.SetTextureSettings(settings);
        }
    }
}
