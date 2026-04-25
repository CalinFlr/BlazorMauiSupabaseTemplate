# CONSTITUTION.md — MAUI Hybrid + Blazor PWA + Supabase

> Sursa unică de adevăr. Orice AI assistant TREBUIE să respecte acest document.
> Citește ÎNTÂI acest document înainte de a scrie cod.

---

## 1. STACK

| Component | Tehnologie |
|---|---|
| Mobile/Desktop | .NET 10 MAUI Blazor Hybrid |
| Web | Blazor WebAssembly PWA |
| Shared UI | Razor Class Library |
| Backend/Data | Supabase (PostgreSQL, Auth, Storage) |
| Serverless | Supabase Edge Functions (Deno) |
| Mediator | MediatR |
| Validation | FluentValidation |
| DI Scanning | Scrutor |
| Logging | Serilog |
| Testing | xUnit v3, FluentAssertions, NSubstitute, NetArchTest |
| Styling | Tailwind CSS |

### Ce NU folosim

- **NU** AutoMapper — mapping manual cu static classes
- **NU** UI orchestration services (StoryService, ChildrenService etc.)
- **NU** Repository pattern — interfață mică per handler, nu per tabel
- **NU** ISender direct în Pages — Pages injectează ViewModel
- **NU** ISender sau [Inject] în shared Components — doar [Parameter]
- **NU** DbModels în afara Infrastructure

---

## 2. STRUCTURA SOLUȚIEI

```
AppName.sln
src/
  AppName.Domain/           # Entități, value objects, enums, business rules
  AppName.Application/      # MediatR handlers, validators, data interfaces
  AppName.Infrastructure/   # Supabase implementation, data services, DbModels
  AppName.UI/               # Blazor pages, viewmodels, components (shared RCL)
  AppName.Maui/             # MAUI host — thin shell
  AppName.Web/              # Blazor WASM host — thin shell
supabase/
  functions/_shared/        # auth.ts, cors.ts, safety.ts
  migrations/
tests/
  AppName.Architecture.Tests/
  AppName.Domain.Tests/
  AppName.Application.Tests/
  AppName.UI.Tests/
docs/
  CONSTITUTION.md           # acest document
  ENFORCEMENT.md            # architecture tests concrete
  TASK_PROTOCOL.md          # self-correction loop post-task
  AI_SAFETY_BASELINE.md     # prompt injection, output safety
```

---

## 3. DEPENDENCY RULES

```
Domain          → nimic
Application     → Domain
Infrastructure  → Application (tranzitiv: Domain)
UI              → Application (tranzitiv: Domain)
Maui/Web        → UI + Application + Infrastructure (composition root)
```

### Interzis

- Domain NU referențiază nimic
- Application NU referențiază Infrastructure sau UI
- UI NU referențiază Infrastructure
- Infrastructure NU referențiază UI sau Maui sau Web
- Supabase SDK NU apare în Domain, Application, sau UI

---

## 4. DOMAIN

```
AppName.Domain/
  Common/
    Entity.cs
    Result.cs
    DomainException.cs
  Users/
    User.cs, Email.cs, UserRole.cs
  Stories/
    Story.cs, StoryStatus.cs, StoryTheme.cs
```

**Reguli:**
- Folder by feature, NU by type (fără Entities/, Enums/, ValueObjects/)
- Zero NuGet packages
- Entități cu behaviour — private setters, factory methods
- Value objects ca records
- Enums cu valori int explicite, nu reordona/șterge

```csharp
public enum StoryStatus
{
    Draft = 0,
    Generating = 1,
    Completed = 2,
    Failed = 3
}
```

---

## 5. APPLICATION

```
AppName.Application/
  Stories/
    GenerateStory/
      GenerateStoryCommand.cs         # IRequest<Result<T>>
      GenerateStoryValidator.cs       # FluentValidation
      GenerateStoryHandler.cs         # IRequestHandler
      GenerateStoryResponse.cs        # record DTO
      IGenerateStoryData.cs           # 1-2 metode, implementată în Infrastructure
    GetUserStories/
      GetUserStoriesQuery.cs
      GetUserStoriesHandler.cs
      GetUserStoriesResponse.cs
      IGetUserStoriesData.cs
  Abstractions/
    IDateTimeProvider.cs
    ICurrentUserProvider.cs
    IAuthService.cs                   # platform service interface
    ISecureStorageService.cs          # platform service interface
    IConnectivityService.cs           # platform service interface
  Common/
    Behaviors/
      ValidationBehavior.cs
      LoggingBehavior.cs
      CachingBehavior.cs              # + ICacheableQuery interface
    PagedResult.cs
    ResultExtensions.cs
```

### Reguli

- **Flat slices** — `Stories/GenerateStory/`, NU `Stories/Commands/GenerateStory/`
- **Interfață mică per handler** — `IGenerateStoryData.cs` cu 1-2 metode, NU `IStoryRepository` cu 15
- **Interfața stă în slice folder** lângă handler
- Commands: `IRequest<Result<T>>`
- Queries: `IRequest<Result<T>>` sau `IRequest<PagedResult<T>>`
- Handlers: `IRequestHandler<TRequest, TResponse>`, o clasă, metoda `Handle`
- Validators: un validator per command, FluentValidation
- Response DTOs: records immutable, enums ca int + string
- Pipeline: LoggingBehavior → ValidationBehavior → CachingBehavior (ordinea contează)
- **Fără AutoMapper** — mapping manual cu static classes
- Cross-cutting interfaces în Abstractions/ (IDateTimeProvider, ICurrentUserProvider)
- Platform service interfaces în Abstractions/ (IAuthService — impl diferite pe MAUI/Web)
- **Naming prefixat**: `GenerateStoryHandler.cs` nu `Handler.cs`

---

## 6. INFRASTRUCTURE

```
AppName.Infrastructure/
  Supabase/
    SupabaseOptions.cs
    Models/
      StoryDbModel.cs                   # atribute Postgrest
      StoryFavoriteDbModel.cs
    DataServices/
      Stories/
        StoryMappers.cs                 # static mapping shared
        GenerateStoryDataService.cs     # implementează IGenerateStoryData
        GetUserStoriesDataService.cs    # implementează IGetUserStoriesData
      Children/
        ChildMappers.cs
        GetChildrenDataService.cs
  Services/
    DateTimeProvider.cs
  DependencyInjection.cs
```

### Reguli

- **Clasă separată per handler data interface** — `GetUserStoriesDataService.cs` (30-50 linii)
- **Mappers statici per feature** — `StoryMappers.cs` shared între data services din Stories/
- **DbModels separate** — cu atribute Postgrest, doar în Infrastructure
- **DI cu Scrutor** — assembly scanning pe namespace DataServices
- DbModels NU ies din Infrastructure — mapping se face în data service

```csharp
// DbModel — Infrastructure only
[Table("generated_stories")]
public class StoryDbModel : BaseModel
{
    [PrimaryKey("id")] public Guid Id { get; set; }
    [Column("user_id")] public Guid UserId { get; set; }
    [Column("title")] public string Title { get; set; } = "";
    [Column("status")] public int Status { get; set; }
}

// Data service — o clasă, o interfață
public class GetUserStoriesDataService(Supabase.Client client) : IGetUserStoriesData
{
    public async Task<PagedResult<GetUserStoriesResponse>> GetAsync(
        Guid userId, int page, int pageSize, CancellationToken ct)
    {
        var response = await client.From<StoryDbModel>()
            .Where(s => s.UserId == userId)
            .Order("created_at", Ordering.Descending)
            .Range((page - 1) * pageSize, page * pageSize - 1)
            .Get();

        return new PagedResult<GetUserStoriesResponse>(
            response.Models.Select(StoryMappers.ToResponse).ToList(),
            response.Models.Count, page, pageSize);
    }
}

// Mapper — static, shared
internal static class StoryMappers
{
    public static GetUserStoriesResponse ToResponse(StoryDbModel db) => new(
        Id: db.Id,
        Title: db.Title,
        StatusCode: db.Status,
        StatusName: ((StoryStatus)db.Status).ToString());
}
```

### Supabase DB Best Practices (obligatorii)

- RLS pe orice tabel expus din `public`: `ENABLE ROW LEVEL SECURITY` + `FORCE ROW LEVEL SECURITY`
- Politicile user-scoped folosesc mereu `TO authenticated`
- În expresiile RLS, folosește `(SELECT auth.uid())` în loc de apel direct pentru performanță pe volume mari
- Least privilege grants: revocă acces implicit pentru `public` și `anon`, apoi acordă granular doar ce e necesar
- Coloanele de filtrare/join au index dedicat (`user_id`, `created_at`, etc.)
- Pentru căutări `ILIKE '%term%'`, folosește `pg_trgm` + GIN index

```sql
alter table public.exercises enable row level security;
alter table public.exercises force row level security;

create policy "exercises_select_global_or_own"
  on public.exercises for select to authenticated
  using (user_id is null or user_id = (select auth.uid()));

revoke all on table public.exercises from public;
revoke all on table public.exercises from anon;
grant select, insert, update, delete on table public.exercises to authenticated;

create extension if not exists pg_trgm with schema extensions;
create index if not exists idx_exercises_name_trgm
  on public.exercises using gin (name extensions.gin_trgm_ops);
```

---

## 7. UI (Razor Class Library)

```
AppName.UI/
  Layouts/
    MainLayout.razor(.cs)         # DEFAULT — auth required
    AuthLayout.razor(.cs)         # Login, SignUp — [AllowAnonymous]
    PublicLayout.razor(.cs)       # Terms, Privacy — [AllowAnonymous]
    RedirectToLogin.razor
  Routes.razor                    # AuthorizeRouteView — secure by default
  Pages/
    Home/
      HomePage.razor
      HomePage.razor.cs
      HomeViewModel.cs
    Stories/
      StoriesPage.razor
      StoriesPage.razor.cs
      StoriesViewModel.cs
  Components/
    Shared/
      GlobalErrorBoundary.razor(.cs)
      LoadingSpinner.razor
      ErrorDisplay.razor
      StoryCard.razor
  Services/
    ToastService.cs               # clasă concretă, fără interfață
    ThemeService.cs               # clasă concretă, fără interfață
  Extensions/
    ResultUiExtensions.cs
```

### Pattern FIX — fiecare pagină

Mereu același pattern. Zero excepții. Zero decizie "simplu vs complex":

```
Pages/{Feature}/
  {Feature}Page.razor           ← markup + binding
  {Feature}Page.razor.cs        ← [Inject] ViewModel, OnInitialized
  {Feature}ViewModel.cs         ← ISender, state, logică UI
```

```csharp
// ViewModel — mereu aceeași structură
public class StoriesViewModel(ISender sender)
{
    public bool IsLoading { get; private set; }
    public string? Error { get; private set; }
    public List<StoryDto> Stories { get; private set; } = [];

    public async Task LoadAsync()
    {
        IsLoading = true;
        Error = null;
        var result = await sender.Send(new GetUserStoriesQuery(1, 20));
        result.Apply(
            onSuccess: data => Stories = data.Items.ToList(),
            onError: err => Error = err);
        IsLoading = false;
    }
}

// Page code-behind — mereu la fel
public partial class StoriesPage : ComponentBase
{
    [Inject] private StoriesViewModel VM { get; set; } = default!;

    protected override async Task OnInitializedAsync() => await VM.LoadAsync();
}
```

### Reguli UI

- **ViewModel per pagină** — fără excepție
- **Pages NU injectează ISender** — doar ViewModel
- **Components/Shared/ nu injectează nimic** — doar [Parameter] + EventCallback
- **Code-behind obligatoriu** pe components cu logică
- **AuthorizeRouteView** — totul protejat by default, [AllowAnonymous] explicit
- **3 Layouts**: MainLayout (auth), AuthLayout (login/signup), PublicLayout (terms)
- **GlobalErrorBoundary** wrapping @Body în MainLayout
- **Services/ concrete** — ToastService, ThemeService — fără interfață
- **Fișiere sub 150 linii** (.razor), sub 200 linii (.cs)

### Platform services

- Dacă serviciul e **identic** pe MAUI și Web → clasă concretă în UI/Services/
- Dacă serviciul e **diferit** per platformă → interfață în Application/Abstractions/, impl în Maui/Services/ și Web/Services/

| Serviciu | Diferit? | Interfață | Implementare |
|---|---|---|---|
| ToastService | Nu | fără | UI/Services/ |
| ThemeService | Nu | fără | UI/Services/ |
| AuthService | Da | Application/Abstractions/ | Maui + Web |
| SecureStorage | Da | Application/Abstractions/ | Maui + Web |
| Connectivity | Da | Application/Abstractions/ | Maui + Web |

---

## 8. MAUI + WEB (thin shells)

**Zero logică.** Doar DI wiring:

```csharp
// MauiProgram.cs / Program.cs — identic pattern
services.AddApplication();
services.AddInfrastructure(config);

// Platform services
services.AddScoped<IAuthService, MauiAuthService>();           // sau WebAuthService
services.AddScoped<ISecureStorageService, MauiSecureStorage>(); // sau WebSecureStorage

// UI services
services.AddSingleton<ToastService>();
services.AddSingleton<ThemeService>();

// ViewModels
services.AddTransient<HomeViewModel>();
services.AddTransient<StoriesViewModel>();
```

Fiecare ViewModel nou → înregistrare în AMBELE composition roots (MauiProgram.cs ȘI Program.cs).

---

## 9. NAMING CONVENTIONS

| Tip | Pattern | Exemplu |
|---|---|---|
| Command | `{Action}{Entity}Command.cs` | `GenerateStoryCommand.cs` |
| Query | `{Action}{Entity}Query.cs` | `GetUserStoriesQuery.cs` |
| Handler | `{Action}{Entity}Handler.cs` | `GenerateStoryHandler.cs` |
| Validator | `{Action}{Entity}Validator.cs` | `GenerateStoryValidator.cs` |
| Response | `{Action}{Entity}Response.cs` | `GenerateStoryResponse.cs` |
| Data Interface | `I{Action}{Entity}Data.cs` | `IGenerateStoryData.cs` |
| Data Service | `{Action}{Entity}DataService.cs` | `GenerateStoryDataService.cs` |
| Mapper | `{Feature}Mappers.cs` | `StoryMappers.cs` |
| DbModel | `{Entity}DbModel.cs` | `StoryDbModel.cs` |
| ViewModel | `{Feature}ViewModel.cs` | `StoriesViewModel.cs` |
| Page | `{Feature}Page.razor` | `StoriesPage.razor` |
| Component | `{Name}.razor` | `StoryCard.razor` |

**Regula de aur: numele fișierului e suficient să înțelegi ce face, fără cale.**

---

## 10. REGULI DE COD

- **File-scoped namespaces** — mereu
- **Primary constructors** — pentru DI
- **Records** — DTOs, Commands, Queries, Responses, Value Objects
- **Nullable reference types** — enable
- **TreatWarningsAsErrors** — true
- **EnforceCodeStyleInBuild** — true
- **Fișiere sub 200 linii** (.cs), sub 150 linii (.razor)
- **Metode sub 30 linii**
- **Max 3-4 dependențe per constructor**
- **Zero `// TODO` în cod comis**
- **Zero `#region`**
- **CancellationToken** propagat peste tot
- **Enums cu valori int explicite**
- **Central Package Management** — versiuni doar în Directory.Packages.props

---

## 11. ERROR HANDLING

- **Result<T>** din handlers — nu excepții pentru flow control
- **ValidationBehavior** aruncă ValidationException — catch în GlobalErrorBoundary sau middleware
- **ViewModels** verifică `result.IsSuccess` și setează Error property
- **GlobalErrorBoundary** în MainLayout — catch-all pentru uncaught exceptions
- **Edge Functions** — nu expun stack traces, prompt-uri, sau API keys

---

## 12. INTERNAȚIONALIZARE (i18n)

- **Resurse în UI layer** — `AppName.UI/Localization/AppStrings.resx` (en default) + `AppStrings.{culture}.resx` per limbă
- **Niciodată hardcodat** — orice string user-facing în `.razor` folosește `@L["Section_Key"]`
- **Naming cheie:** `{Section}_{Key}` — ambele segmente PascalCase (ex: `Common_Retry`, `Auth_SignIn`)
- **Cultura per user** — salvată via `ISecureStorageService`, restaurată la startup prin `LocalizationService.InitializeAsync()`
- **Cultures suportate** — definite în `LocalizationService.SupportedCultures`; pentru o limbă nouă adaugă fișier `.resx` + cultura în array
- **Parity enforced** — `LocalizationTests.cs` verifică că toate cheile din default există și în fiecare fișier de cultură

```razor
@inject IStringLocalizer<AppStrings> L

<p>@L["Common_Loading"]</p>
<button>@L["Common_Retry"]</button>
```

---

## 13. FLOW COMPLET

```
Blazor Page
    ↓ [Inject] ViewModel
ViewModel
    ↓ ISender.Send(Query/Command)
MediatR Pipeline
    ↓ LoggingBehavior → ValidationBehavior → CachingBehavior
Handler (Application)
    ↓ injectează IGetUserStoriesData (1 metodă)
DataService (Infrastructure)
    ↓ Supabase.Client → StoryDbModel
    ↓ StoryMappers.ToResponse()
Response DTO → ViewModel → Page renderează
```

---

## 13. INSTRUCȚIUNI PENTRU AI ASSISTANTS

1. **Citește ÎNTÂI acest document**
2. **Fiecare pagină nouă**: Razor + CodeBehind + ViewModel — mereu toate 3
3. **Fiecare handler nou**: Command/Query + Handler + Response + Validator (commands) + IData interface — toate în slice folder
4. **Fiecare data service**: clasă separată per interface, mapper static per feature
5. **ViewModel-ul înregistrat** în AMBELE composition roots
6. **Nu adăuga proiecte sau NuGet** fără aprobare
7. **Sub 200 linii per fișier** — sparge dacă depășește
8. **Rulează TASK_PROTOCOL** la final

---

## 14. CHECKLIST FEATURE NOU

- [ ] Domain: entity/enum cu valori explicite?
- [ ] Application: Command/Query + Handler + Validator + Response + IData?
- [ ] Infrastructure: DataService + Mapper + DbModel (dacă nou)?
- [ ] UI: Page + CodeBehind + ViewModel?
- [ ] ViewModel unit tests în UI.Tests (initial state, load, error)?
- [ ] ViewModel înregistrat în MauiProgram.cs ȘI Program.cs?
- [ ] Component cu [Parameter] only, fără [Inject]?
- [ ] Fișiere sub 200 linii?
- [ ] Architecture tests trec?

---

## 15. DOCUMENTE ASOCIATE

- **ENFORCEMENT.md** — teste care impun regulile de aici
- **TASK_PROTOCOL.md** — self-correction loop post-task
- **AI_SAFETY_BASELINE.md** — reguli AI safety
- **PR_CHECKLIST.md** — checklist obligatoriu pre-merge
- **DEFINITION_OF_DONE.md** — criterii de "done" per tip de schimbare
- **adr/000-adr-template.md** — template pentru Architecture Decision Records
- **specs/FEATURE_SPEC_TEMPLATE.md** — template pentru specificații feature noi

Prompt standard:
> [task description]
> Follow CONSTITUTION.md. After completing, run TASK_PROTOCOL and report drift.

---

*Ultima actualizare: Martie 2026*
