# DataServices

Put per-handler data service implementations here.

Each class in this folder is auto-registered by Scrutor (see `DependencyInjection.cs`).

## Convention

- One class per handler: `Get{Entity}DataService.cs`, `Create{Entity}DataService.cs`, etc.
- Implement the corresponding `I{Action}{Entity}Data` interface from Application layer
- Max 2 methods per interface (enforced by `DataInterfaceConventionTests`)
- Use `DbModel` for Supabase mapping, map to Domain entity before returning

## Example

```csharp
// Application/Features/Users/Queries/GetUser/IGetUserData.cs
public interface IGetUserData
{
    Task<UserDto?> GetByIdAsync(Guid id, CancellationToken ct = default);
}

// Infrastructure/Supabase/DataServices/GetUserDataService.cs
internal sealed class GetUserDataService(Supabase.Client client) : IGetUserData
{
    public async Task<UserDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var result = await client.From<UserDbModel>()
            .Where(u => u.Id == id.ToString())
            .Single();
        return result is null ? null : UserDbModel.ToDto(result);
    }
}
```
