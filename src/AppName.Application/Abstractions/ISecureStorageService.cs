namespace AppName.Application.Abstractions;

/// <summary>
/// Platform service — MAUI uses SecureStorage, Web uses localStorage/sessionStorage.
/// </summary>
public interface ISecureStorageService
{
    Task<string?> GetAsync(string key);
    Task SetAsync(string key, string value);
    Task RemoveAsync(string key);
}
