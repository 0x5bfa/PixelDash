using System;
using System.Collections;
using TypedAddressables;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace PixelDash
{
    /// <summary>Loads game content through Addressables with typed keys.</summary>
    public static class Content
    {
        /// <summary>Whether an asset with this key's address and type exists in the loaded catalogs.</summary>
        public static IEnumerator Exists<T>(IAssetKey<T> key, Action<bool> result)
        {
            var handle = Addressables.LoadResourceLocationsAsync(key.GetAddress(), typeof(T));
            yield return handle;

            result(handle.Status == AsyncOperationStatus.Succeeded && handle.Result.Count > 0);
            Addressables.Release(handle);
        }

        /// <summary>Counts stages 1, 2, 3… until one is missing.</summary>
        public static IEnumerator CountStages(Action<int> result)
        {
            var count = 0;
            while (true)
            {
                var exists = false;
                yield return Exists(new StageKey(count + 1), found => exists = found);
                if (!exists)
                    break;
                count++;
            }

            result(count);
        }

        /// <summary>Loads and parses a stage, then releases the text again: only the parsed data is kept.</summary>
        public static IEnumerator LoadStage(StageKey key, Action<StageData> result)
        {
            var handle = key.LoadAssetAsync();
            yield return handle;

            try
            {
                if (handle.Status != AsyncOperationStatus.Succeeded)
                    throw new InvalidOperationException($"Could not load stage {key.Number}.", handle.OperationException);

                result(StageData.Parse(handle.Result.text));
            }
            finally
            {
                Addressables.Release(handle);
            }
        }
    }
}
