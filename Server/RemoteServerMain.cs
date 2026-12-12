using System;
using System.Linq;
using System.Threading;

public static class RemoteServerMain
{
    public static void Main(string[] args)
    {
        Logger.Instance.MinimumLevel = LogLevel.Trace;

        string? logArg = args.FirstOrDefault(a => a.StartsWith("--log=", StringComparison.OrdinalIgnoreCase))?[6..];
        if (logArg != null)
        {
            string[] targets = logArg.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
            if (targets.Contains("append", StringComparer.OrdinalIgnoreCase))
                Logger.Instance.Attach(new AppendFileSink("server.log"));
            if (targets.Contains("file", StringComparer.OrdinalIgnoreCase))
                Logger.Instance.Attach(new FileSink("server.log"));
            if (targets.Contains("console", StringComparer.OrdinalIgnoreCase))
                Logger.Instance.Attach(new ConsoleSink());
            if (targets.Contains("debug", StringComparer.OrdinalIgnoreCase))
                Logger.Instance.Attach(new DebugSink());
        }

        int port = 1234;

        foreach (string arg in args)
        {
            if (arg.StartsWith("--"))
                continue;

            if (!int.TryParse(arg, out port) || port < 1 || port > 65535)
            {
                Logger.Instance.Fatal("Invalid port: " + arg);
                Console.WriteLine("Invalid port: " + arg);
                return;
            }
            break;
        }

        RemoteServer server = new RemoteServer("world.json");

        IGameMediator mediator = new ServerMediator(server);

        using var stopRequested = new ManualResetEventSlim(false);

        var console = new ConsoleUI(new ServerCommandFactory(mediator, () => stopRequested.Set()));
        Logger.Instance.Attach(new ConsoleUISinkAdapter(console));

        Thread consoleThread = new Thread(console.Run) { IsBackground = true };
        consoleThread.Start();

        Logger.Instance.Info("Logger Minimum Level: Trace");

        try
        {
            server.Start(port);

            Logger.Instance.Info($"Server started on port {port}.");
            Logger.Instance.Info("Type 'stop' to shut down the server.");

            stopRequested.Wait();

            Logger.Instance.Info("Stopping server...");
            server.Stop();

            Logger.Instance.Info("Server stopped.");
        }
        finally
        {
            server.Stop();
        }
    }
}
