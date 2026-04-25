namespace AppName.UI.Pages.Home;

public class HomeViewModel(ISender sender)
{
    private readonly ISender _sender = sender;

    public bool IsLoading { get; private set; }
    public string? Error { get; private set; }

    public async Task LoadAsync()
    {
        IsLoading = true;
        Error = null;

        // Pattern: send a query, apply result to state.
        // Replace with your actual query:
        //
        //   var result = await _sender.Send(new GetSomethingQuery(...));
        //   result.Apply(
        //       onSuccess: data => Items = data.Items.ToList(),
        //       onError:   err  => Error = err);

        await Task.CompletedTask;
        IsLoading = false;
    }
}
