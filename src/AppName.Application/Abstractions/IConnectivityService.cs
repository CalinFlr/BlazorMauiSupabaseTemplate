namespace AppName.Application.Abstractions;

/// <summary>
/// Platform service — MAUI uses Connectivity API, Web uses navigator.onLine.
/// </summary>
public interface IConnectivityService
{
    bool IsConnected { get; }
    event Action<bool>? ConnectivityChanged;
}
