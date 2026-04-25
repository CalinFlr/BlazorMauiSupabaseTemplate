# ADR 002 (Example): Error Handling Pattern — `Result<T>`

Status: Example (template) — replace, accept, or mark Superseded when your project decides.
Date: <set when adopting>

> This ADR is a starter pattern shipped with the template. It documents
> a recommended default; rewrite it for your real decision and update Status.

## Context

Two error-handling styles tend to coexist in an Application layer that
grew organically:

| Pattern | Typical signature |
|---------|-------------------|
| `Result<T>` | `Task<Result<TResponse>> Handle(...)` |
| Exceptions | `throw` on business errors, `try/catch` then re-throw |

Exception-based handlers usually log and re-throw, which duplicates the
logging already provided by a `LoggingBehavior` MediatR pipeline and creates
an inconsistent API surface for the UI layer (some calls return a result
object, others bubble up an exception).

## Decision

**`Result<T>` is the single, standard error-handling pattern for all
Application layer handlers.**

### Rules

1. Every `IRequest<TResponse>` must declare `TResponse` as
   `Result<TResponse>` (commands and queries alike).
2. Every handler returns one of the `Result<T>` factory methods:
   `Success`, `Failure`, `NotFound`, `Conflict`, `Forbidden`.
3. Handlers **must not throw** to signal business or infrastructure
   errors. Exceptions are only acceptable for truly unexpected failures
   (e.g. `NullReferenceException`), which will be caught by global
   middleware.
4. Each slice folder contains its own `{Action}{Entity}Response.cs` record.
5. Data interfaces (`I{Action}{Entity}Data`) return
   `Result<{Action}{Entity}Response>`.
6. The `LoggingBehavior` in the MediatR pipeline handles cross-cutting
   logging; handlers should not duplicate it.

### `Result<T>` API

```csharp
Result<T>.Success(value)
Result<T>.Failure(error)       // ResultErrorType.Validation
Result<T>.NotFound(error)      // ResultErrorType.NotFound
Result<T>.Conflict(error)      // ResultErrorType.Conflict
Result<T>.Forbidden(error)     // ResultErrorType.Forbidden
```

Located at `src/AppName.Domain/Common/Result.cs`.

## Consequences

- The `catch (Exception ex) { … throw; }` boilerplate disappears, reducing
  handler size meaningfully.
- ViewModels and API controllers consume a uniform `Result<T>` surface,
  simplifying UI error-mapping code.
- The `No_Bare_Catch_Blocks` architecture test stays valid; conformant
  handlers have zero `catch` blocks.
- Slices that were exception-based must be refactored before they conform
  — list them explicitly when adopting this ADR in a real project.

## Source files referenced (port in Faza 2)

- `src/AppName.Domain/Common/Result.cs`
- `src/AppName.Domain/Common/ResultErrorType.cs`
- `src/AppName.Application/Behaviors/LoggingBehavior.cs`
- `tests/AppName.Architecture.Tests/NoBareCatchBlocksTests.cs` (or equivalent)
