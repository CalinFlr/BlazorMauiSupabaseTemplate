using AppName.Application.Abstractions;
using Blazored.LocalStorage;

namespace AppName.Web.Services;

public class WebSecureStorageService(ILocalStorageService localStorage) : ISecureStorageService
{
    public async Task<string?> GetAsync(string key)
        => await localStorage.GetItemAsStringAsync(key);

    public async Task SetAsync(string key, string value)
        => await localStorage.SetItemAsStringAsync(key, value);

    public async Task RemoveAsync(string key)
        => await localStorage.RemoveItemAsync(key);
}
