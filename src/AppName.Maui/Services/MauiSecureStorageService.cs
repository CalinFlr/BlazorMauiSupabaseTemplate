using AppName.Application.Abstractions;

namespace AppName.Maui.Services;

public class MauiSecureStorageService : ISecureStorageService
{
    public async Task<string?> GetAsync(string key)
        => await SecureStorage.Default.GetAsync(key);

    public async Task SetAsync(string key, string value)
        => await SecureStorage.Default.SetAsync(key, value);

    public Task RemoveAsync(string key)
    {
        SecureStorage.Default.Remove(key);
        return Task.CompletedTask;
    }
}
