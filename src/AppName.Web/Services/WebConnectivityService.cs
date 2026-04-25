using AppName.Application.Abstractions;

namespace AppName.Web.Services;

public class WebConnectivityService : IConnectivityService
{
    public bool IsConnected => true;
    public event Action<bool>? ConnectivityChanged;

    protected virtual void OnConnectivityChanged(bool isConnected)
        => ConnectivityChanged?.Invoke(isConnected);
}
