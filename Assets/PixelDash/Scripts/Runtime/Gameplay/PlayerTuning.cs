using UnityEngine;

namespace PixelDash
{
    /// <summary>
    /// Movement numbers for the player, in tiles and seconds. Stage design (and the stage tests) rely on them:
    /// a full jump rises about 3.2 tiles and clears a gap of about 4 tiles at running speed.
    /// </summary>
    public static class PlayerTuning
    {
        public const float RunSpeed = 6f;
        public const float Gravity = 45f;
        public const float JumpVelocity = 17f;

        /// <summary>Upward speed is multiplied by this when the jump button is released early.</summary>
        public const float JumpCutMultiplier = 0.45f;

        /// <summary>Automatic hop over a one-tile step.</summary>
        public const float VaultVelocity = 10.5f;

        public const float StompBounceVelocity = 12f;
        public const float StompBounceHeldVelocity = 16f;
        public const float HurtHopVelocity = 8f;
        public const float MaxFallSpeed = 20f;

        public const float CoyoteTime = 0.1f;
        public const float JumpBufferTime = 0.12f;
        public const float InvincibleTime = 1.5f;
        public const float RespawnPauseTime = 0.6f;

        public const int MaxHealth = 3;

        /// <summary>The highest a full jump goes above the take-off point.</summary>
        public static float MaxJumpHeight => JumpVelocity * JumpVelocity / (2f * Gravity);

        /// <summary>Seconds from take-off until falling back to height <paramref name="dy"/>, or NaN if unreachable.</summary>
        public static float LandingTime(float dy)
        {
            var discriminant = JumpVelocity * JumpVelocity - 2f * Gravity * dy;
            return discriminant < 0f ? float.NaN : (JumpVelocity + Mathf.Sqrt(discriminant)) / Gravity;
        }

        /// <summary>Seconds from take-off until first rising through height <paramref name="dy"/>, or NaN if unreachable.</summary>
        public static float RisingTime(float dy)
        {
            if (dy <= 0f)
                return 0f;

            var discriminant = JumpVelocity * JumpVelocity - 2f * Gravity * dy;
            return discriminant < 0f ? float.NaN : (JumpVelocity - Mathf.Sqrt(discriminant)) / Gravity;
        }
    }
}
