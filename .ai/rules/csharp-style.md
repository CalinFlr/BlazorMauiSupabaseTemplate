# C# Style Rules

## Naming & Structure
- File-scoped namespaces (always)
- Primary constructors for DI
- Prefixed naming: `CreateUserHandler.cs` not `Handler.cs`
- Async suffix on custom methods; `Handle` (no suffix) for MediatR
- CancellationToken propagated everywhere
- No `#region`, no `// TODO` in committed code

## Types
- Records for DTOs, Commands, Queries, Responses, Value Objects
- `Response` types **must** be records (enforced by `Responses_Should_Be_Records` test)
- Commands and Queries **must** be records (enforced by `Commands_Should_Be_Records`, `Queries_Should_Be_Records`)
- Nullable reference types enabled

## MediatR Conventions
- Handlers must have **exactly one** public method — `Handle` (enforced by `Handlers_Should_Have_Single_Public_Method`)
- Use `ISender` in ViewModels — **never** `IMediator` in the UI layer (enforced by `No_IMediator_In_UI_Project`)
- Each Command must have a matching `{Name}Handler` (enforced by `Each_Command_Should_Have_A_Handler`)
- Each Query must have a matching `{Name}Handler` (enforced by `Each_Query_Should_Have_A_Handler`)
- Each Validator name must match a Command: `CreateOrderValidator` → `CreateOrderCommand` (enforced by `Validators_Should_Match_Command_Names`)

## Error Handling
- **Never** use bare catch blocks — always specify exception type (enforced by `No_Bare_Catch_Blocks`)
- Always use typed catches: `catch (HttpRequestException ex)`, `catch (PostgrestException ex)`
- Always log with `ILogger<T>`: `_logger.LogWarning(ex, "Descriptive message")`
- Fire-and-forget methods: log on failure with `LogWarning`, never throw
- Null/empty guards at method entry for critical parameters

## DTO Conventions
- Application DTOs: `sealed record` with positional parameters
- When an Application DTO name collides with a UI model name, use a `using` alias in the consuming file:
  ```csharp
  using AppFooDto = AppName.Application.Feature.FooResponse;
  ```
- **Never** rename Application DTOs to resolve collisions — aliases only
- UI models live in `AppName.UI` — they are separate from Application DTOs

## Caching (UI Services)
- Use `IMemoryCache` in shared UI services, not in repositories or handlers
- Use `SemaphoreSlim` to prevent cache stampede on concurrent first-load
- Cache keys: descriptive pattern, e.g. `feature:entity:p={page}:ps={pageSize}`
- Suggested TTLs: 5 min (user settings), 15 min (medium-frequency reads), 30 min (low-frequency reads)
