using UnityEngine;

namespace PixelDash
{
    /// <summary>One button: tap, click, Space, Up, W or Z. Touches arrive as mouse button 0.</summary>
    public static class GameInput
    {
        public static bool Pressed =>
            Input.GetMouseButtonDown(0) ||
            Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.UpArrow) ||
            Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.Z);

        public static bool Held =>
            Input.GetMouseButton(0) ||
            Input.GetKey(KeyCode.Space) || Input.GetKey(KeyCode.UpArrow) ||
            Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.Z);
    }
}
