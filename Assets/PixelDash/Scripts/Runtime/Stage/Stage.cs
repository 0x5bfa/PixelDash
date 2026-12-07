using UnityEngine;

namespace PixelDash
{
    /// <summary>A built stage in the scene. Destroying its GameObject removes everything it created.</summary>
    public sealed class Stage : MonoBehaviour
    {
        public StageData Data { get; private set; }

        public Player Player { get; private set; }

        public int CoinTotal { get; private set; }

        internal void Init(StageData data, Player player, int coinTotal)
        {
            Data = data;
            Player = player;
            CoinTotal = coinTotal;
        }
    }
}
