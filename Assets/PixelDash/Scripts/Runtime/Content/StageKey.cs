using TypedAddressables;
using UnityEngine;

namespace PixelDash
{
    /// <summary>
    /// A stage file, by number. Stage 1 is <c>stage_01.txt</c> with the address <c>stages/01</c>;
    /// <c>GetAddress()</c> is generated from the pattern by the TypedAddressables source generator.
    /// </summary>
    [AssetPath("Assets/PixelDash/Stages/stage_{Number:00}.txt", Address = "stages/{Number}")]
    public readonly partial struct StageKey : IAssetKey<TextAsset>
    {
        public readonly int Number;

        public StageKey(int number)
        {
            Number = number;
        }
    }
}
