using System;
using System.Threading;
using Raylib_cs;

public enum TextureLoadState
{
    Loading,
    ReadyForUpload,
    Loaded,
    Failed,
}

public sealed class TextureProxy : ITexture
{
    private const int LoadingFlag = 0;
    private const int ReadyFlag = 1;
    private const int FailedFlag = 2;

    public AssetId AssetId { get; }

    public bool IsLoadedSuccessfully => !disposed && State == TextureLoadState.Loaded;

    public TextureLoadState State { get; private set; }

    private readonly Texture2D placeholder;

    private RealTexture? realTexture;
    private Image image;

    private int imageLoaded = LoadingFlag;
    private bool disposed;

    public TextureProxy(TextureLoader loader, AssetId assetId, Texture2D placeholder)
    {
        AssetId = assetId;
        this.placeholder = placeholder;

        State = TextureLoadState.Loading;

        loader.Load(this, AssetRegistry.GetPath(assetId));
    }

    public Texture2D GetTexture()
    {
        ObjectDisposedException.ThrowIf(disposed, this);

        if (realTexture != null)
            return realTexture.GetTexture();

        int status = Volatile.Read(ref imageLoaded);

        if (status == FailedFlag)
        {
            State = TextureLoadState.Failed;
            return placeholder;
        }

        if (status != ReadyFlag)
            return placeholder;

        State = TextureLoadState.ReadyForUpload;

        try
        {
            realTexture = new RealTexture(AssetId, image);
            State = TextureLoadState.Loaded;
        }
        catch
        {
            State = TextureLoadState.Failed;
        }
        finally
        {
            Raylib.UnloadImage(image);
            Volatile.Write(ref imageLoaded, LoadingFlag);
        }

        return realTexture?.GetTexture() ?? placeholder;
    }

    public void SetImage(Image image)
    {
        this.image = image;

        Volatile.Write(ref imageLoaded, ReadyFlag);
    }

    public void SetFailed()
    {
        Volatile.Write(ref imageLoaded, FailedFlag);
    }

    public void Dispose()
    {
        if (disposed)
            return;

        int status = Volatile.Read(ref imageLoaded);

        if (status == ReadyFlag)
        {
            Raylib.UnloadImage(image);
            Volatile.Write(ref imageLoaded, LoadingFlag);
        }

        realTexture?.Dispose();

        disposed = true;
    }
}
