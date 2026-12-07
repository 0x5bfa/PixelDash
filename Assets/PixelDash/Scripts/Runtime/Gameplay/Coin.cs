namespace PixelDash
{
    public sealed class Coin : PlayerTrigger
    {
        protected override void OnPlayerEnter(Player player)
        {
            Events.CoinCollected();
            Destroy(gameObject);
        }
    }
}
