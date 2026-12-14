using System;
using System.IO;

public enum AssetId
{
    Placeholder,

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
            AssetId.Placeholder => Path.Combine("Assets", "placeholder.png"),

            AssetId.Player => Path.Combine("Assets", "player.png"),

            AssetId.Bat => Path.Combine("Assets", "bat.png"),
            AssetId.Cow => Path.Combine("Assets", "cow.png"),
            AssetId.Eagle => Path.Combine("Assets", "placeholder.png"),
            AssetId.Harpy => Path.Combine("Assets", "placeholder.png"),
            AssetId.Slime => Path.Combine("Assets", "slime.png"),
            AssetId.Spider => Path.Combine("Assets", "spider.png"),

            AssetId.Grass => Path.Combine("Assets", "grass.png"),
            AssetId.Stone => Path.Combine("Assets", "stone.png"),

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
