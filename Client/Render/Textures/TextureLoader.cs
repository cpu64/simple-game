using System;
using System.Collections.Concurrent;
using System.Threading;
using Raylib_cs;

public class TextureLoader : IDisposable
{
    private readonly BlockingCollection<(TextureProxy Proxy, string Path)> requests = new();

    private readonly Thread worker;

    private bool disposed;

    public TextureLoader()
    {
        worker = new Thread(LoadLoop) { IsBackground = true, Name = "TextureLoader" };

        worker.Start();
    }

    public void Load(TextureProxy proxy, string path)
    {
        if (proxy == null)
            throw new ArgumentNullException(nameof(proxy));

        if (string.IsNullOrWhiteSpace(path))
            throw new ArgumentException("Path cannot be empty.", nameof(path));

        if (disposed)
            throw new ObjectDisposedException(nameof(TextureLoader));

        requests.Add((proxy, path));
    }

    private void LoadLoop()
    {
        foreach (var request in requests.GetConsumingEnumerable())
        {
            try
            {
                // Thread.Sleep(1000); //artificial delay (ms)

                Image image = Raylib.LoadImage(request.Path);

                if (!Raylib.IsImageValid(image))
                {
                    request.Proxy.SetFailed();
                    continue;
                }

                request.Proxy.SetImage(image);
            }
            catch
            {
                request.Proxy.SetFailed();
            }
        }
    }

    public void Dispose()
    {
        if (disposed)
            return;

        disposed = true;

        requests.CompleteAdding();

        worker.Join();

        requests.Dispose();
    }
}
