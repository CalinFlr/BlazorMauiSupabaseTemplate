namespace AppName.Application.Common;

public static class ResultExtensions
{
    /// <summary>
    /// Apply success/error callbacks on a Result. Useful in ViewModels.
    /// </summary>
    public static void Apply<T>(
        this Result<T> result,
        Action<T> onSuccess,
        Action<string>? onError = null)
    {
        if (result.IsSuccess)
        {
            onSuccess(result.Value!);
        }
        else
        {
            onError?.Invoke(result.Error ?? "Unknown error");
        }
    }
}
