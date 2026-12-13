using System;

public enum AssetId
{
    Player,

    Bat,
    Cow,
    Eagle,
    Harpy,
    Slime,
    Spider,

    Grass,
    Stone,
}

public static class AssetRegistry
{
    public static string GetPath(AssetId asset)
    {
        return asset switch
        {
            AssetId.Player => "Assets/player.png",

            AssetId.Bat => "Assets/bat.png",
            AssetId.Cow => "Assets/cow.png",
            AssetId.Eagle => "Assets/placeholder.png",
            AssetId.Harpy => "Assets/placeholder.png",
            AssetId.Slime => "Assets/slime.png",
            AssetId.Spider => "Assets/spider.png",

            AssetId.Grass => "Assets/grass.png",
            AssetId.Stone => "Assets/stone.png",

            _ => throw new ArgumentOutOfRangeException(nameof(asset)),
        };
    }

    public static AssetId GetAssetId(Entity entity)
    {
        return entity switch
        {
            Player => AssetId.Player,

            Bat => AssetId.Bat,
            Cow => AssetId.Cow,
            Eagle => AssetId.Eagle,
            Harpy => AssetId.Harpy,
            Slime => AssetId.Slime,
            Spider => AssetId.Spider,

            _ => throw new ArgumentOutOfRangeException(nameof(entity)),
        };
    }
}
