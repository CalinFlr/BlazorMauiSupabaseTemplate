# Agent: Implementation

**Rol:** Implementează un feature layer cu layer, urmând spec-ul și CONSTITUTION.md.  
**Invocă când:** Spec-ul e confirmat de user (după `feature-planner`).  
**Input:** `docs/specs/{NNN}-{feature-name}.md`

---

## Pași

### 1. Citește spec-ul și documentele de referință

Citește:
1. Spec-ul feature-ului din `docs/specs/`
2. `docs/CONSTITUTION.md` — regulile de arhitectură
3. `docs/DEFINITION_OF_DONE.md` — criteriile de done
4. `.ai/rules/architecture.md`, `.ai/rules/csharp-style.md`, `.ai/rules/i18n.md`

Dacă spec-ul lipsește sau e incomplet, oprește-te și cere user-ului să ruleze `feature-planner` mai întâi.

### 2. Domain layer

Creează în `src/AppName.Domain/`:

**Entități noi:**
- Moștenesc din `Entity` base class dacă există, altfel POCO simplu
- Zero dependențe externe
- Business rules ca metode pe entitate, nu în handlers

**Enums noi:**
- Valori int explicite începând de la 0
- Format: `public enum {Name} { Value1 = 0, Value2 = 1, ... }`

**Value Objects noi:**
- Record cu validare în constructor
- `throw ArgumentException` pentru valori invalide

✅ **Verificare Domain:**
```bash
dotnet build src/AppName.Domain/AppName.Domain.csproj --configuration Release
```
0 errors, 0 warnings înainte de a continua.

---

### 3. Application layer

Pentru fiecare handler din spec, în `src/AppName.Application/{Feature}/{Action}{Entity}/`:

**Request record:**
```csharp
public sealed record {Name}{Query|Command}(/* params */) : IRequest<{ReturnType}>;
```

**Handler:**
```csharp
public sealed class {Name}Handler(I{Name}Data data, ILogger<{Name}Handler> logger)
    : IRequestHandler<{Name}{Query|Command}, {ReturnType}>
{
    public async Task<{ReturnType}> Handle({Name}{Query|Command} request, CancellationToken ct)
    { ... }
}
```
- Typed catches: `PostgrestException`, `HttpRequestException`, `Exception`
- Log la fiecare catch
- CancellationToken propagat

**Data interface** (în același folder):
```csharp
public interface I{Name}Data
{
    Task<{ReturnType}> {MethodName}Async(/* params */, CancellationToken ct = default);
}
```
- Max 2 metode per interfață
- Returnează Application DTOs, niciodată DbModels

**DTO** dacă e nou:
```csharp
public sealed record {Name}Dto(/* params */);
```

**Validator** (obligatoriu pentru Commands cu user input):
```csharp
public sealed class {Name}CommandValidator : AbstractValidator<{Name}Command>
{
    public {Name}CommandValidator() { /* rules */ }
}
```

✅ **Verificare Application:**
```bash
dotnet build src/AppName.Application/AppName.Application.csproj --configuration Release
```

---

### 4. Infrastructure layer

Pentru fiecare interfață de date din Application, în `src/AppName.Infrastructure/Supabase/DataServices/{Feature}/`:

**DbModel** (dacă tabelă nouă) în `Supabase/Models/`:
```csharp
[Table("table_name")]
public class {Entity}DbModel : BaseModel
{
    [Column("column_name")] public string ColumnName { get; set; } = string.Empty;
}
```

**Mappers** (static class în același folder cu DataService):
```csharp
public static class {Entity}Mappers
{
    public static {Entity}Dto ToDto(this {Entity}DbModel model) => new(...);
}
```

**DataService:**
```csharp
public sealed class {Name}DataService(Supabase.Client supabase, ILogger<{Name}DataService> logger)
    : I{Name}Data
{
    public async Task<{ReturnType}> {MethodName}Async(/* params */, CancellationToken ct = default)
    { ... }
}
```

**Înregistrare DI** în `DependencyInjection.cs`:
```csharp
services.AddScoped<I{Name}Data, {Name}DataService>();
```

✅ **Verificare Infrastructure:**
```bash
dotnet build src/AppName.Infrastructure/AppName.Infrastructure.csproj --configuration Release
```

---

### 5. Supabase migration

Dacă spec-ul include tabele sau coloane noi:

1. Listează fișierele din `supabase/migrations/` — găsește cel mai mare număr
2. Creează `supabase/migrations/{NNN}_{descriere}.sql`:
   - `CREATE TABLE` cu `gen_random_uuid()` pentru PK, `TIMESTAMPTZ DEFAULT now()` pentru timestamps
   - `ALTER TABLE ... ENABLE ROW LEVEL SECURITY;`
   - RLS policies pentru SELECT/INSERT/UPDATE/DELETE
   - `GRANT ALL ON TABLE ... TO service_role;`
   - Indexes pe coloane frecvent interogate
3. Aplică migrarea via Supabase MCP
4. Verifică că tabela există cu structura corectă

---

### 6. Edge Functions (dacă spec-ul le include)

Citește `.ai/rules/edge-functions.md` înainte de orice.

În `supabase/functions/{function-name}/index.ts`:
- Import `_shared/cors.ts` și `_shared/auth.ts` obligatoriu
- Import `_shared/safety.ts` dacă procesează conținut AI
- Pattern auth: `verifyJwt(req)` la început
- Nu expune stack traces sau API keys în response
- Returnează `corsHeaders` în toate responses

---

### 7. UI layer

Pentru fiecare pagină din spec, în `src/AppName.UI/Pages/{Feature}/`:

**ViewModel:**
```csharp
public class {Feature}ViewModel(ISender sender)
{
    public bool IsLoading { get; private set; }
    public string? Error { get; private set; }
    public {ReturnType}? Data { get; private set; }

    public async Task LoadAsync(CancellationToken ct = default)
    {
        IsLoading = true;
        Error = null;
        try
        {
            Data = await sender.Send(new Get{Feature}Query(), ct);
        }
        catch (Exception ex)
        {
            Error = ex.Message;
        }
        finally
        {
            IsLoading = false;
        }
    }
}
```

**Page code-behind:**
```csharp
public partial class {Feature}Page
{
    [Inject] private {Feature}ViewModel ViewModel { get; set; } = default!;
}
```

**Razor page:**
- Folosește `@L["Section_Key"]` pentru orice string user-facing — niciodată hardcodat
- Folosește `<LoadingSpinner IsVisible="ViewModel.IsLoading" />`
- Folosește `<ErrorDisplay Message="ViewModel.Error" OnRetry="ViewModel.LoadAsync" />` la erori

**String-uri noi:** adaugă în `AppStrings.resx` (en) ȘI în toate fișierele `AppStrings.{culture}.resx`

**Înregistrare ViewModel** — în AMBELE composition roots:
- `src/AppName.Maui/MauiProgram.cs`: `builder.Services.AddTransient<{Feature}ViewModel>();`
- `src/AppName.Web/Program.cs`: `builder.Services.AddTransient<{Feature}ViewModel>();`

**Rută** în `Routes.razor` dacă e pagină nouă.

✅ **Verificare UI:**
```bash
dotnet build AppName.sln --configuration Release
```

---

### 8. Teste

**Application handler tests** în `tests/AppName.Application.Tests/Handlers/`:
```
{Feature}{Name}Tests.cs
```
- Minimum: success path + failure/empty path
- NSubstitute pentru mock-uri
- `NullLogger<T>.Instance` pentru ILogger
- FluentAssertions

**ViewModel tests** în `tests/AppName.UI.Tests/`:
```
{Feature}ViewModelTests.cs
```
- State inițial corect
- LoadAsync — success path
- LoadAsync — handler aruncă excepție → Error setat, IsLoading = false

✅ **Verificare finală — toate testele:**
```bash
dotnet test --configuration Release
```
Toate testele trec, 0 errors, 0 warnings.

---

### 9. Checklist final înainte de a raporta done

- [ ] Domain compilează independent (0 dependențe externe)
- [ ] Application nu referențiază Infrastructure sau UI
- [ ] Infrastructure nu referențiază UI sau Presentation
- [ ] Niciun `Supabase.Client` în UI layer
- [ ] Niciun `DbModel` în UI sau Presentation
- [ ] Toate interfețele de date înregistrate în `DependencyInjection.cs`
- [ ] ViewModel înregistrat în ambele composition roots
- [ ] String-uri UI prin `@L["key"]`, nu hardcodate
- [ ] Cheile noi adăugate în **toate** fișierele `.resx`
- [ ] `dotnet test` — 100% pass

Dacă oricare punct eșuează — **nu raporta done**. Fixează mai întâi.

---

## Reguli stricte

- Implementează **layer cu layer** în ordinea: Domain → Application → Infrastructure → Supabase → UI → Teste
- **Verifică build-ul după fiecare layer** — nu continua cu erori
- **Nu sări pași** din spec — dacă ceva pare inutil, întreabă user-ul
- **Nu adăuga funcționalitate extra** față de spec
- La final, invocă agentul `reviewer` pentru validare pre-PR
