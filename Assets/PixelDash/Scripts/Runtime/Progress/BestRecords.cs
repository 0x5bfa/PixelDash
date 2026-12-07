using UnityEngine;

namespace PixelDash
{
    /// <summary>Best coins and time per stage, kept in PlayerPrefs on this device.</summary>
    public static class BestRecords
    {
        public readonly struct Record
        {
            public Record(int coins, float time)
            {
                Coins = coins;
                Time = time;
            }

            public int Coins { get; }

            /// <summary>Seconds, or 0 when the stage has never been cleared.</summary>
            public float Time { get; }

            public bool Exists => Time > 0f;
        }

        public static Record Get(int stageNumber)
        {
            return new Record(PlayerPrefs.GetInt(Key(stageNumber, "coins"), 0), PlayerPrefs.GetFloat(Key(stageNumber, "time"), 0f));
        }

        /// <summary>Stores the result if it beats the record: more coins, or as many coins in less time.</summary>
        /// <returns>True when this is a new record.</returns>
        public static bool Submit(int stageNumber, int coins, float time)
        {
            var best = Get(stageNumber);
            var better = !best.Exists || coins > best.Coins || (coins == best.Coins && time < best.Time);
            if (!better)
                return false;

            PlayerPrefs.SetInt(Key(stageNumber, "coins"), coins);
            PlayerPrefs.SetFloat(Key(stageNumber, "time"), time);
            PlayerPrefs.Save();
            return true;
        }

        private static string Key(int stageNumber, string field) => $"PixelDash.Stage{stageNumber}.{field}";
    }
}
