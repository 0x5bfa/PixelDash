using System;
using System.IO;
using UnityEngine;

namespace PixelDash.Tests
{
    /// <summary>
    /// Saves what the main camera sees, for looking at a test run afterwards.
    /// Only does something when the PIXELDASH_SCREENSHOT_DIR environment variable names a folder.
    /// </summary>
    internal static class Screenshots
    {
        public static void Save(string name)
        {
            var folder = Environment.GetEnvironmentVariable("PIXELDASH_SCREENSHOT_DIR");
            var camera = Camera.main;
            if (string.IsNullOrEmpty(folder) || camera == null)
                return;

            const int width = 1280;
            const int height = 720;
            var target = RenderTexture.GetTemporary(width, height, 24);
            var previous = camera.targetTexture;
            var previousActive = RenderTexture.active;

            try
            {
                camera.targetTexture = target;
                camera.Render();
                RenderTexture.active = target;

                var texture = new Texture2D(width, height, TextureFormat.RGB24, false);
                texture.ReadPixels(new Rect(0, 0, width, height), 0, 0);
                texture.Apply();

                Directory.CreateDirectory(folder);
                File.WriteAllBytes(Path.Combine(folder, name + ".png"), texture.EncodeToPNG());
                UnityEngine.Object.Destroy(texture);
            }
            finally
            {
                camera.targetTexture = previous;
                RenderTexture.active = previousActive;
                RenderTexture.ReleaseTemporary(target);
            }
        }
    }
}
