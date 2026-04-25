# Testing Rules

## Frameworks
- xUnit — test runner
- FluentAssertions — use `.Should()` assertions, never `Assert.*`
- NSubstitute — mocking interfaces (`Substitute.For<IFoo>()`)
- NetArchTest.Rules — architecture layer tests

## Test Projects
- `tests/AppName.Architecture.Tests/` — architecture enforcement (layer deps, naming, conventions)
- `tests/AppName.Domain.Tests/` — entity creation, value object semantics, business rules
- `tests/AppName.Application.Tests/` — handler success/failure, validator rules, behavior pipeline
- `tests/AppName.UI.Tests/` — ViewModel initial state, load success, load error, UI service events

## Naming
- Test classes: `{ClassUnderTest}Tests`
- Test methods: `{Method}_{Scenario}_{ExpectedResult}`
- Examples: `Handle_ValidCommand_ReturnsSuccess`, `LoadAsync_OnFailure_SetsError`

## Patterns
- Arrange-Act-Assert — always, no exceptions
- One `[Fact]` or `[Theory]` per scenario
- `NullLogger<T>.Instance` for `ILogger<T>` dependencies
- `FakeHttpMessageHandler` for `HttpClient`-based services (stub HTTP without real network)
- Architecture tests use file-system path resolution via `AppContext.BaseDirectory` — see existing tests for pattern

## ViewModel Tests — Required for Every ViewModel
```csharp
[Fact]
public void Initial_State_Should_Be_Clean()
{
    var vm = new FooViewModel(sender);
    vm.IsLoading.Should().BeFalse();
    vm.Error.Should().BeNull();
}

[Fact]
public async Task LoadAsync_Should_Populate_On_Success() { ... }

[Fact]
public async Task LoadAsync_Should_Set_Error_On_Failure() { ... }
```

## Handler Tests — Minimum Coverage
| Change type | Minimum tests |
|---|---|
| Query handler | ≥2: success + not-found/empty |
| Command handler | ≥2: success + failure |
| Validator | ≥3: valid + boundary + invalid; free-text fields add injection pattern cases |
| Infrastructure data service | ≥2: correct mapping + error resilience |

## Rules
- **Never delete or weaken existing tests**
- **Never modify production code from a test file**
- Architecture tests are purely additive — zero production code changes
- Always import FluentAssertions: `using FluentAssertions;`
- Always import NSubstitute when mocking: `using NSubstitute;`

## Run Commands
```bash
# All tests
dotnet test --configuration Release

# Single project
dotnet test tests/AppName.Architecture.Tests/ --configuration Release

# Architecture tests only
dotnet test tests/AppName.Architecture.Tests/ --filter "FullyQualifiedName~Architecture" --configuration Release

# With coverage
dotnet test --collect:"XPlat Code Coverage"
```
