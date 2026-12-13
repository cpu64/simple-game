namespace Client;

using System;
using System.Linq;
using System.Net;
using System.Threading;

public static class Client
{
    public static void Main(string[] args)
    {
        Logger.Instance.MinimumLevel = LogLevel.Trace;

        string? logArg = args.FirstOrDefault(a => a.StartsWith("--log=", StringComparison.OrdinalIgnoreCase))?[6..];
        if (logArg != null)
        {
            string[] targets = logArg.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
            if (targets.Contains("append", StringComparer.OrdinalIgnoreCase))
                Logger.Instance.Attach(new AppendFileSink("client.log"));
            if (targets.Contains("file", StringComparer.OrdinalIgnoreCase))
                Logger.Instance.Attach(new FileSink("client.log"));
            if (targets.Contains("console", StringComparer.OrdinalIgnoreCase))
                Logger.Instance.Attach(new ConsoleSink());
            if (targets.Contains("debug", StringComparer.OrdinalIgnoreCase))
                Logger.Instance.Attach(new DebugSink());
        }

        string serverAddress = null;

        foreach (string arg in args)
        {
            if (arg.StartsWith("--"))
                continue;

            serverAddress = arg;
            break;
        }

        SharedInputState input = new SharedInputState();

        Guid playerId = Guid.NewGuid();

        LocalServer localServer = null;
        RenderWorldUpdater renderWorldUpdater = new RenderWorldUpdater();

        if (string.IsNullOrEmpty(serverAddress))
        {
            localServer = new LocalServer(input, renderWorldUpdater, playerId, "world.json");
        }
        else
        {
            string[] parts = serverAddress.Split(':');

            if (parts.Length != 2)
            {
                Logger.Instance.Fatal("Invalid server address. " + "Expected ip:port.");
                Console.WriteLine("Invalid server address. " + "Expected ip:port.");
                return;
            }

            IPAddress address;

            if (!IPAddress.TryParse(parts[0], out address))
            {
                Logger.Instance.Fatal("Invalid IP address: " + parts[0]);
                Console.WriteLine("Invalid IP address: " + parts[0]);
                return;
            }

            int port;

            if (!int.TryParse(parts[1], out port) || port < 1 || port > 65535)
            {
                Logger.Instance.Fatal("Invalid port: " + parts[1]);
                Console.WriteLine("Invalid port: " + parts[1]);
                return;
            }

            localServer = new LocalServer(input, renderWorldUpdater, playerId, new IPEndPoint(address, port));
        }

        var mediator = new ClientMediator(localServer);
        var console = new ConsoleUI(new ClientCommandFactory(mediator));
        mediator.RegisterConsole(console);
        localServer.SetMediator(mediator);
        Logger.Instance.Attach(new ConsoleUISinkAdapter(console));

        Thread consoleThread = new Thread(console.Run) { IsBackground = true };
        consoleThread.Start();

        Logger.Instance.Info("Player ID: " + playerId);

        Logger.Instance.Info("Logger Minimum Level: Trace");

        localServer.Start();

        GameWindow.Run(mediator, input, renderWorldUpdater);
    }
}
