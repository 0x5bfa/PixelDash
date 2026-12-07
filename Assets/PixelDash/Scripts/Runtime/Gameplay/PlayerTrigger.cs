using UnityEngine;

namespace PixelDash
{
    /// <summary>Base for things the player touches: coins, hearts, spikes and the goal.</summary>
    public abstract class PlayerTrigger : MonoBehaviour
    {
        protected IGameEvents Events { get; private set; }

        public void Init(IGameEvents events)
        {
            Events = events;
        }

        protected abstract void OnPlayerEnter(Player player);

        protected virtual void OnPlayerStay(Player player)
        {
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            var player = other.GetComponent<Player>();
            if (player != null && player.IsAlive)
                OnPlayerEnter(player);
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            var player = other.GetComponent<Player>();
            if (player != null && player.IsAlive)
                OnPlayerStay(player);
        }
    }
}
