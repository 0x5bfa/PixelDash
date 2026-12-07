using UnityEngine;

namespace PixelDash
{
    /// <summary>
    /// A strip of hills behind the stage that scrolls slower than the camera.
    /// The sky above it is the camera's background colour.
    /// </summary>
    public sealed class ParallaxBackground : MonoBehaviour
    {
        private const float Factor = 0.5f;
        private const float VerticalFactor = 0.6f;
        private const float Scale = 2f;
        private const float HillsBottom = -2.4f;
        private const int FillRows = 6;
        private const float ScreenMargin = 24f;

        public static ParallaxBackground Create(Transform parent, StageTheme theme, int stageWidth)
        {
            var go = new GameObject("Background");
            go.transform.SetParent(parent, false);
            var background = go.AddComponent<ParallaxBackground>();

            var tileWidth = theme.backgroundFill.bounds.size.x * Scale;
            var tileHeight = theme.backgroundFill.bounds.size.y * Scale;

            // Wide enough for the camera's whole journey at the slower scroll speed.
            var columns = Mathf.CeilToInt((stageWidth * (1f - Factor) + 2f * ScreenMargin) / tileWidth);

            for (var i = 0; i < columns; i++)
            {
                var x = i * tileWidth - ScreenMargin;
                var hill = theme.hills[i % theme.hills.Length];
                AddTile(go.transform, hill, new Vector3(x, HillsBottom + tileHeight * 0.5f, 0f), -90);

                for (var row = 1; row <= FillRows; row++)
                    AddTile(go.transform, theme.backgroundFill, new Vector3(x, HillsBottom - tileHeight * (row - 0.5f), 0f), -90);
            }

            return background;
        }

        private static void AddTile(Transform parent, Sprite sprite, Vector3 localPosition, int order)
        {
            var go = new GameObject("Tile");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPosition;
            go.transform.localScale = new Vector3(Scale, Scale, 1f);

            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = order;
        }

        private void LateUpdate()
        {
            var camera = Camera.main;
            if (camera == null)
                return;

            var position = camera.transform.position;
            transform.position = new Vector3(position.x * Factor, position.y * VerticalFactor, 0f);
        }
    }
}
