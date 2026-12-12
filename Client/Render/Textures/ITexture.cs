using System;
using Raylib_cs;

public interface ITexture : IDisposable
{
    AssetId AssetId { get; }

    bool IsLoadedSuccessfully { get; }

    Texture2D GetTexture();
}
