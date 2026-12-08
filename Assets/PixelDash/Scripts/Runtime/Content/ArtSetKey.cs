using TypedAddressables;

namespace PixelDash
{
    /// <summary>An art set by name: <c>artset_main.asset</c> has the address <c>art/main</c>.</summary>
    [AssetPath("Assets/PixelDash/Data/artset_{Name}.asset", Address = "art/{Name}")]
    public readonly partial struct ArtSetKey : IAssetKey<ArtSet>
    {
        public static readonly ArtSetKey Main = new ArtSetKey("main");

        public readonly string Name;

        public ArtSetKey(string name)
        {
            Name = name;
        }
    }
}
