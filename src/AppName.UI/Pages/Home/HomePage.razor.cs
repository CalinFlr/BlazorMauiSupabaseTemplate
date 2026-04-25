using Microsoft.AspNetCore.Components;

namespace AppName.UI.Pages.Home;

public partial class HomePage : ComponentBase
{
    [Inject] private HomeViewModel VM { get; set; } = default!;

    protected override async Task OnInitializedAsync()
        => await VM.LoadAsync();
}
