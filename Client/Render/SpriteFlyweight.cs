using System;
using System.Collections.Generic;
using Raylib_cs;

public class SpriteFlyweight : IDisposable
{
    private readonly Dictionary<AssetId, ITexture> textures = new();

    private readonly TextureLoader loader;
    private readonly Texture2D placeholder;

    private bool disposed;

    public SpriteFlyweight()
    {
        loader = new TextureLoader();

        placeholder = Raylib.LoadTexture(AssetRegistry.GetPath(AssetId.Placeholder));

        if (!Raylib.IsTextureValid(placeholder))
        {
            loader.Dispose();
            throw new InvalidOperationException("Failed to load placeholder texture.");
        }
    }

    public ITexture Get(AssetId asset)
    {
        ObjectDisposedException.ThrowIf(disposed, this);

        if (textures.TryGetValue(asset, out ITexture? proxy))
            return proxy;

        proxy = new TextureProxy(loader, asset, placeholder);
        // proxy = new RealTexture(asset, AssetRegistry.GetPath(asset));

        textures.Add(asset, proxy);

        return proxy;
    }

    public void Dispose()
    {
        if (disposed)
            return;

        loader.Dispose();

        foreach (ITexture proxy in textures.Values)
        {
            proxy.Dispose();
        }

        textures.Clear();

        Raylib.UnloadTexture(placeholder);

        disposed = true;
    }
}
