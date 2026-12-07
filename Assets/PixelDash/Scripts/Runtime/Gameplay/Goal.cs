namespace PixelDash
{
    public sealed class Goal : PlayerTrigger
    {
        protected override void OnPlayerEnter(Player player) => player.ReachGoal();
    }
}
