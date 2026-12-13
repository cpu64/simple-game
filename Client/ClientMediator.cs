using System.Collections.Generic;

public sealed class ClientMediator : IGameMediator
{
    private readonly LocalServer _localServer;
    private volatile IHudTarget? _hud;
    private volatile ConsoleUI? _console;

    public ClientMediator(LocalServer localServer)
    {
        _localServer = localServer;
    }

    public void RegisterConsole(ConsoleUI console) => _console = console;

    public void RegisterHud(IHudTarget hud) => _hud = hud;

    public CommandResult RemoveEntities(EntityFilter filter)
    {
        if (_localServer.RemotePlay)
        {
            return CommandResult.Fail("Removing entities is not supported when connected to a remote server.");
        }

        return _localServer.RemoveEntities(filter);
    }

    public IReadOnlyList<Entity> GetEntities(EntityFilter filter)
    {
        return _localServer.GetEntities(filter);
    }

    public Player? GetLocalPlayer() => _localServer.GetLocalPlayer();

    public Result<bool, string> ShowHUD()
    {
        IHudTarget? hud = _hud;
        if (hud == null)
            return Result<bool, string>.Fail("HUD is not initialized yet.");

        Result<bool, string> result = Result<bool, string>.Ok(hud.IsVisible);
        hud.IsVisible = true;
        return result;
    }

    public Result<bool, string> HideHUD()
    {
        IHudTarget? hud = _hud;
        if (hud == null)
            return Result<bool, string>.Fail("HUD is not initialized yet.");

        Result<bool, string> result = Result<bool, string>.Ok(hud.IsVisible);
        hud.IsVisible = false;
        return result;
    }

    public void NotifyRendererChanged(string rendererName) => _console?.WriteLine($"UI renderer switched to {rendererName}.");

    public void NotifyHudElementToggled(string elementName, bool isVisible) => _console?.WriteLine($"{elementName} {(isVisible ? "shown" : "hidden")}.");

    public void NotifyPlayerDamaged(int health, int maxHealth)
    {
        IHudTarget? hud = _hud;
        bool hudAutoShown = false;

        if (hud != null && !hud.IsVisible)
        {
            hud.IsVisible = true;
            hudAutoShown = true;
        }

        string status = health <= 0 ? $"Player died (HP: 0/{maxHealth})." : $"Player took damage (HP: {health}/{maxHealth}).";

        if (hudAutoShown)
        {
            status += " HUD restored automatically.";
        }

        _console?.WriteLine(status);
    }

    public void Stop() => _localServer.Stop();

    public CommandResult SaveWorldState()
    {
        if (_localServer.RemotePlay)
        {
            return CommandResult.Fail("Saving world state is not supported when connected to a remote server.");
        }

        return _localServer.SaveWorldState();
    }

    public CommandResult RestoreWorldState()
    {
        if (_localServer.RemotePlay)
        {
            return CommandResult.Fail("Restoring world state is not supported when connected to a remote server.");
        }

        return _localServer.RestoreWorldState();
    }
}
