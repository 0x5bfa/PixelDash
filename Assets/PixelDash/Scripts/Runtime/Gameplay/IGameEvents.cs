namespace PixelDash
{
    /// <summary>What happens in a stage, reported to whoever runs the game (sound, UI, flow).</summary>
    public interface IGameEvents
    {
        void Jumped();

        void CoinCollected();

        void HeartCollected(int health);

        void EnemyStomped();

        void PlayerHurt(int health);

        /// <summary>The death animation has finished.</summary>
        void PlayerDied();

        void GoalReached();
    }
}
