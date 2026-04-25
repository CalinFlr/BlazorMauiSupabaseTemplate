namespace AppName.Application.Abstractions;

public interface ICurrentUserProvider
{
    Guid? UserId { get; }
    string? Email { get; }
    bool IsAuthenticated { get; }
}
