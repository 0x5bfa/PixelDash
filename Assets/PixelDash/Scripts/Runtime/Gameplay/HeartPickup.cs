using UnityEngine;

namespace PixelDash
{
    /// <summary>Restores one heart. At full health it stays where it is for later.</summary>
    public sealed class HeartPickup : PlayerTrigger
    {
        private Vector3 _origin;

        private void Start()
        {
            _origin = transform.position;
        }

        private void Update()
        {
            transform.position = _origin + Vector3.up * (Mathf.Sin(Time.time * 3f) * 0.12f);
        }

        protected override void OnPlayerEnter(Player player)
        {
            if (player.Heal())
                Destroy(gameObject);
        }
    }
}
