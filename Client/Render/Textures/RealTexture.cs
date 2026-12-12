using System;
using Raylib_cs;

public sealed class RealTexture : ITexture
{
    public AssetId AssetId { get; }

    public bool IsLoadedSuccessfully => !disposed && Raylib.IsTextureValid(texture);

    private Texture2D texture;
    private bool disposed;

    public RealTexture(AssetId assetId, Image image)
    {
        AssetId = assetId;

        texture = Raylib.LoadTextureFromImage(image);

        if (!Raylib.IsTextureValid(texture))
            throw new InvalidOperationException("Failed to load GPU texture.");
    }

    public RealTexture(AssetId assetId, string path)
    {
        AssetId = assetId;

        texture = Raylib.LoadTexture(path);

        if (!Raylib.IsTextureValid(texture))
            throw new InvalidOperationException($"Failed to load texture: {path}");
    }

    public Texture2D GetTexture()
    {
        ObjectDisposedException.ThrowIf(disposed, this);

        return texture;
    }

    public void Dispose()
    {
        if (disposed)
            return;

        Raylib.UnloadTexture(texture);
        disposed = true;
    }
}
