using TypedAddressables;
using UnityEngine;

namespace PixelDash
{
    /// <summary>
    /// A stage file, by number. Stage 1 is <c>stage_01.txt</c> with the address <c>stage_01</c>;
    /// <c>GetAddress()</c> is generated from the pattern into StageKey.AssetKeys.g.cs.
    /// </summary>
    [AssetPath("Assets/PixelDash/Stages/stage_{Number:00}.txt", Group = "Stages")]
    public readonly partial struct StageKey : IAssetKey<TextAsset>
    {
        public readonly int Number;

        public StageKey(int number)
        {
            Number = number;
        }
    }
}
