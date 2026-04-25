# Definition of Done

**Scope:** Defines what "done" means for each type of change in this codebase.
**Related:** `docs/PR_CHECKLIST.md` — the PR-level review checklist. `docs/CONSTITUTION.md` — the architectural rules these criteria enforce.

---

## 1. New MediatR Handler (Query or Command)

### Files to create

| File | Location |
|---|---|
| Command or Query record | `Application/{Feature}/{Action}/{Name}Command.cs` or `{Name}Query.cs` |
| Handler | Same folder: `{Name}Handler.cs` |
| Validator (commands with user input) | Same folder: `{Name}Validator.cs` |
| Response DTO (if new return type) | Same folder: `{Name}Response.cs` — `sealed record` |
| Data interface | Same folder: `I{Name}Data.cs` — max 2 methods |
| Handler tests | `tests/AppName.Application.Tests/Handlers/{Feature}HandlerTests.cs` |
| Validator tests (if validator exists) | `tests/AppName.Application.Tests/Validators/{Name}ValidatorTests.cs` |

### Conventions

- Command and Query must be `record` types implementing `IRequest<Result<T>>`
- Response must be a `sealed record` with positional parameters
- Handler is a class with exactly one public method: `Handle`
- Data interface (`I{Name}Data`) has max 2 methods — it is a per-handler interface, not a repository
- Validator uses FluentValidation; free-text fields require max-length + injection pattern checks
- Naming: `{Action}{Entity}Command`, `{Action}{Entity}Handler`, `{Action}{Entity}Validator`, `{Action}{Entity}Response`, `I{Action}{Entity}Data`

### Automated guardrails

| Guardrail | Test |
|---|---|
| Command has matching handler | `Each_Command_Should_Have_A_Handler` |
| Query has matching handler | `Each_Query_Should_Have_A_Handler` |
| Command/Query are records | `Commands_Should_Be_Records`, `Queries_Should_Be_Records` |
| Response is a record | `Responses_Should_Be_Records` |
| Handler has one public method | `Handlers_Should_Have_Single_Public_Method` |
| Validator matches Command name | `Validators_Should_Match_Command_Names` |
| Data interface max 2 methods | `Data_Interfaces_Should_Have_Max_Two_Methods` |
| Data interface has Infrastructure implementation | `Data_Interfaces_Should_Have_Implementation_In_Infrastructure` |
| Application layer has no Supabase references | `Application_Should_Not_Reference_Supabase` |

### Minimum tests

- ≥2 handler tests: success case + not-found/empty/failure case
- ≥3 validator tests (if validator exists): valid + boundary + invalid
- Free-text validators: add injection pattern test cases

### Done when

- [ ] All files created in the slice folder
- [ ] Handler registered automatically (MediatR scans Application assembly — no manual DI needed)
- [ ] Validator registered automatically (FluentValidation scans Application assembly)
- [ ] `dotnet test` passes — 0 failures
- [ ] Build: 0 errors, 0 warnings

---

## 2. New Infrastructure Data Service

### Files to create

| File | Location |
|---|---|
| DbModel (if new table) | `Infrastructure/Supabase/Models/{Entity}DbModel.cs` |
| Mapper (static, per feature) | `Infrastructure/Supabase/DataServices/{Feature}/{Feature}Mappers.cs` |
| Data service | `Infrastructure/Supabase/DataServices/{Feature}/{Name}DataService.cs` |
| DI registration | `Infrastructure/DependencyInjection.cs` — add `AddScoped<I{Name}Data, {Name}DataService>()` |
| Tests | `tests/AppName.Infrastructure.Tests/{Feature}/{Name}DataServiceTests.cs` |

### Conventions

- One class per data interface — `{Action}{Entity}DataService` implements `I{Action}{Entity}Data`
- Target 30–50 lines per data service class
- Static mapper class per feature, shared across data services in the same feature folder
- DbModel: `[Table("table_name")]` class with `[PrimaryKey]` and `[Column]` attributes, inherits `BaseModel`
- DbModels **never** leave Infrastructure — mapping to Response DTO happens inside the data service

### Automated guardrails

| Guardrail | Test |
|---|---|
| DbModels not in Domain/Application/UI | `DbModelBoundaryTests` (3 tests) |
| UI has no Supabase references | `UI_Should_Not_Reference_Supabase` |
| Every IData interface has an implementation | `Data_Interfaces_Should_Have_Implementation_In_Infrastructure` |

### Minimum tests

- ≥2 tests: correct DTO mapping + error resilience (e.g. Postgrest exception handling)

### Done when

- [ ] DbModel created (if new table) — Infrastructure only
- [ ] Data service implements the Application interface
- [ ] Mapper is static and shared within the feature folder
- [ ] DI registration added to `Infrastructure/DependencyInjection.cs`
- [ ] `dotnet test` passes — 0 failures

---

## 3. New Page + ViewModel

### Files to create

| File | Location |
|---|---|
| Page markup | `UI/Pages/{Feature}/{Feature}Page.razor` |
| Page code-behind | `UI/Pages/{Feature}/{Feature}Page.razor.cs` |
| ViewModel | `UI/Pages/{Feature}/{Feature}ViewModel.cs` |
| ViewModel DI (Maui) | `AppName.Maui/MauiProgram.cs` — `services.AddTransient<{Feature}ViewModel>()` |
| ViewModel DI (Web) | `AppName.Web/Program.cs` — `services.AddTransient<{Feature}ViewModel>()` |
| ViewModel tests | `tests/AppName.UI.Tests/{Feature}ViewModelTests.cs` |

### Pattern — non-negotiable

```csharp
// {Feature}Page.razor.cs
public partial class {Feature}Page : ComponentBase
{
    [Inject] private {Feature}ViewModel VM { get; set; } = default!;

    protected override async Task OnInitializedAsync() => await VM.LoadAsync();
}

// {Feature}ViewModel.cs
public class {Feature}ViewModel(ISender sender)
{
    public bool IsLoading { get; private set; }
    public string? Error { get; private set; }

    public async Task LoadAsync()
    {
        IsLoading = true;
        Error = null;
        var result = await sender.Send(new Get{Feature}Query());
        result.Apply(
            onSuccess: data => ...,
            onError: err => Error = err);
        IsLoading = false;
    }
}
```

- Page markup: only `@page`, bindings, and rendering — zero logic
- Code-behind: only `[Inject] ViewModel` and `OnInitializedAsync` delegation
- ViewModel: `ISender` (not `IMediator`), state properties, `LoadAsync`/action methods
- Shared components in `Components/Shared/`: `[Parameter]` + `EventCallback` only — zero `[Inject]`

### Automated guardrails

| Guardrail | Test |
|---|---|
| Every Page has a matching ViewModel | `Each_Page_Should_Have_A_ViewModel` |
| Every Page injects its ViewModel | `Each_Page_Should_Inject_Its_ViewModel` |
| No Page injects ISender directly | `Pages_Should_Not_Inject_ISender_Directly` |
| ViewModel registered in MauiProgram.cs | `All_ViewModels_Should_Be_Registered_In_MauiProgram` |
| ViewModel registered in Web Program.cs | `All_ViewModels_Should_Be_Registered_In_WebProgram` |
| Registration identical in both hosts | `ViewModel_Registration_Should_Be_Identical_In_Both_Hosts` |

### Minimum ViewModel tests

```csharp
// Initial state
vm.IsLoading.Should().BeFalse();
vm.Error.Should().BeNull();

// Success
sender.Send(...).Returns(Result<T>.Success(data));
await vm.LoadAsync();
vm.Items.Should().NotBeEmpty();
vm.Error.Should().BeNull();

// Failure
sender.Send(...).Returns(Result<T>.Failure("error"));
await vm.LoadAsync();
vm.Error.Should().Be("error");
vm.IsLoading.Should().BeFalse();
```

### Done when

- [ ] All three files created: `.razor` + `.razor.cs` + `ViewModel.cs`
- [ ] ViewModel resolvable in **both** `MauiProgram.cs` and `Program.cs` (explicit `AddTransient` or equivalent assembly scan)
- [ ] ViewModel uses `ISender`, not `IMediator`
- [ ] ViewModel tests cover initial state + success + failure
- [ ] `dotnet test` passes — 0 failures

---

## 4. New Shared Component

### Files to create

| File | Location |
|---|---|
| Component | `UI/Components/Shared/{Name}.razor` |
| Code-behind (if logic) | `UI/Components/Shared/{Name}.razor.cs` |

### Conventions

- `[Parameter]` for all inputs
- `EventCallback` or `EventCallback<T>` for outputs
- Zero `[Inject]` — no service dependencies (enforced by `Shared_Components_Should_Not_Inject_Services`)
- Under 150 lines (enforced by `Razor_Files_Should_Not_Exceed_150_Lines`)
- Extract sub-component when complexity grows

### Done when

- [ ] Component uses only `[Parameter]` and `EventCallback` — no `[Inject]`
- [ ] Under 150 lines
- [ ] Architecture tests pass

---

## 5. New Edge Function

### Files to create

| File | Location |
|---|---|
| Function entry point | `supabase/functions/{function-name}/index.ts` |
| Update security tests (if file exists) | `tests/AppName.Architecture.Tests/EdgeFunctionSecurityTests.cs` — add to `EdgeFunctionDirs` array |

### Required structure

```typescript
import "jsr:@supabase/functions-js/edge-runtime.d.ts";
import { getCorsHeaders, handlePreflight } from "../_shared/cors.ts";
import { verifyJwt } from "../_shared/auth.ts";

Deno.serve(async (req: Request) => {
  const corsHeaders = getCorsHeaders(req);
  if (req.method === "OPTIONS") return handlePreflight(req);

  const authResult = await verifyJwt(req, corsHeaders);
  if (authResult instanceof Response) return authResult;
  const userId = authResult.userId;

  // business logic...

  return new Response(JSON.stringify(result), {
    headers: { ...corsHeaders, "Content-Type": "application/json" },
  });
});
```

### Done when

- [ ] `index.ts` created with CORS preflight → auth → logic order
- [ ] Imports `_shared/auth.ts` and `_shared/cors.ts`
- [ ] Auth runs before any external API call or DB mutation
- [ ] If project has `EdgeFunctionSecurityTests.cs`: added to `EdgeFunctionDirs` array
- [ ] Deployed and manually smoke-tested
- [ ] Architecture tests pass

---

## 6. New DB Migration

### Files to create

| File | Location |
|---|---|
| DDL migration | `supabase/migrations/{NNN}_{descriptive_name}.sql` |
| Seed data (if any) | `supabase/migrations/{NNN+1}_{descriptive_name}_seed.sql` — separate file |

### Required SQL patterns

```sql
-- Enable RLS
ALTER TABLE {table_name} ENABLE ROW LEVEL SECURITY;
ALTER TABLE {table_name} FORCE ROW LEVEL SECURITY;

-- User-scoped RLS policy
CREATE POLICY "{table_name}_select_own"
  ON {table_name} FOR SELECT TO authenticated
  USING (user_id = (SELECT auth.uid()));

-- Edge Function access
GRANT SELECT, INSERT, UPDATE ON {table_name} TO service_role;

-- Indexes
CREATE INDEX idx_{table_name}_user_id ON {table_name}(user_id);
CREATE INDEX idx_{table_name}_created_at ON {table_name}(created_at);

-- ILIKE search optimization
CREATE EXTENSION IF NOT EXISTS pg_trgm WITH SCHEMA extensions;
CREATE INDEX idx_{table_name}_name_trgm ON {table_name} USING gin (name extensions.gin_trgm_ops);
```

### If the migration introduces a table that C# accesses

| File | Action |
|---|---|
| `Infrastructure/Supabase/Models/{Entity}DbModel.cs` | Create with `[Table]`, `[PrimaryKey]`, `[Column]` attributes |
| `Application/{Feature}/I{Name}Data.cs` | Create data interface (max 2 methods) |
| `Infrastructure/Supabase/DataServices/{Feature}/{Name}DataService.cs` | Implement the interface |
| `Infrastructure/DependencyInjection.cs` | Register `AddScoped<I{Name}Data, {Name}DataService>()` |

### Done when

- [ ] Sequential `NNN_` numbering (check current highest first)
- [ ] RLS enabled on all new tables
- [ ] RLS policies cover all access patterns
- [ ] `service_role` grants for Edge Function access
- [ ] Indexes on `user_id`, `created_at`, and filter/join columns
- [ ] DDL and seed data in separate files
- [ ] Migration applied successfully

---

## Running All Guardrails

```bash
# Architecture tests only
dotnet test tests/AppName.Architecture.Tests/ --configuration Release

# Full test suite
dotnet test --configuration Release

# Build
dotnet build AppName.sln
```

All three must pass with **0 errors, 0 failures** for any change to be considered done.

---

*Linked to: `docs/CONSTITUTION.md` | `docs/ENFORCEMENT.md` | `docs/PR_CHECKLIST.md`*
