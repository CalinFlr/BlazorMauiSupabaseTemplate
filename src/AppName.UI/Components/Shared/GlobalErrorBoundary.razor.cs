using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.Logging;

namespace AppName.UI.Components.Shared;

public partial class GlobalErrorBoundary : ComponentBase
{
    [Inject] private ILogger<GlobalErrorBoundary> Logger { get; set; } = default!;

    [Parameter] public RenderFragment? ChildContent { get; set; }

    private ErrorBoundary? _errorBoundary;

    public void HandleException(Exception ex)
    {
        Logger.LogError(ex, "Unhandled exception caught by GlobalErrorBoundary");
    }

    public void Recover()
    {
        _errorBoundary?.Recover();
    }
}
