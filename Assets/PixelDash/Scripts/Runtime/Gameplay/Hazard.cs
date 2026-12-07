namespace PixelDash
{
    /// <summary>Hurts the player on touch, and again while they stay once their invincibility ends.</summary>
    public sealed class Hazard : PlayerTrigger
    {
        protected override void OnPlayerEnter(Player player) => player.Hurt();

        protected override void OnPlayerStay(Player player) => player.Hurt();
    }
}
