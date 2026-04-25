namespace AppName.Application.Common.Interfaces;

/// <summary>
/// Invalidates in-memory cache entries by key or clears all entries.
/// Inject in command handlers after write operations to keep cache consistent.
/// </summary>
public interface ICacheInvalidator
{
    void Invalidate(string key);
    void InvalidateAll();
}
