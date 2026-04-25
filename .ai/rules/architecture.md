# Architecture Rules

## Layer Dependencies
- Domain → nothing
- Application → Domain only
- Infrastructure → Application (transitive: Domain)
- UI → Application (transitive: Domain)
- Maui/Web → UI + Application + Infrastructure (composition root)

Enforced by `LayerDependencyTests` (4 tests) and `SupabaseBoundaryTests` (3 tests).

## Forbidden
- Supabase SDK in Domain, Application, or UI (enforced by `SupabaseBoundaryTests`)
- `IMediator` in UI layer — use `ISender` only (enforced by `No_IMediator_In_UI_Project`)
- `ISender` injected directly in Pages — Pages inject ViewModel only (enforced by `Pages_Should_Not_Inject_ISender_Directly`)
- `[Inject]` in `Components/Shared/` — use `[Parameter]` + `EventCallback` only (enforced by `Shared_Components_Should_Not_Inject_Services`)
- DbModels outside Infrastructure (enforced by `DbModelBoundaryTests`, 3 tests)
- Business logic in Razor files — use ViewModels
- AutoMapper — use static mapper classes (enforced by `No_AutoMapper_References_In_Source`)
- `#region` directives (enforced by `No_Region_Directives_In_Source`)
- `// TODO` comments in committed code (enforced by `No_Todo_Comments_In_Committed_Code`)
- Bare catch blocks (enforced by `No_Bare_Catch_Blocks`)

## Required — Application Layer
- Every Command must have a matching `{Name}Handler` in the same slice folder (enforced by `Each_Command_Should_Have_A_Handler`)
- Every Query must have a matching `{Name}Handler` (enforced by `Each_Query_Should_Have_A_Handler`)
- Every Command/Query must be a `record` type (enforced by `Commands_Should_Be_Records`, `Queries_Should_Be_Records`)
- Every handler has a data interface with max 2 methods — `I{Action}{Entity}Data` (enforced by `DataInterfaceConventionTests`, 3 tests)
- Every command with user input has a FluentValidation validator; validator name must match: `CreateOrderValidator` → `CreateOrderCommand` (enforced by `Validators_Should_Match_Command_Names`)
- Handlers have exactly one public method — `Handle` (enforced by `Handlers_Should_Have_Single_Public_Method`)
- Response DTOs must be records (enforced by `Responses_Should_Be_Records`)

## Required — UI Layer
- Every page (`{Feature}Page.razor`) must have a matching `{Feature}ViewModel` (enforced by `Each_Page_Should_Have_A_ViewModel`)
- Every page must `[Inject]` its ViewModel — not `ISender` (enforced by `Each_Page_Should_Inject_Its_ViewModel`)
- ViewModels must be registered in **both** `MauiProgram.cs` and `Program.cs` (enforced by `ViewModelRegistrationTests`, 3 tests)
- Code-behind (`.razor.cs`) on components with logic
- Files under 200 lines (.cs), 150 lines (.razor) (enforced by `FileSizeTests`)
- Enums must have unique int values with no gaps — no duplicate or deleted members (enforced by `Domain_Enums_Should_Have_Unique_Values`, `Enum_Values_Should_Not_Have_Gaps_Larger_Than_One`)

## Slice Folder Structure (Application)
```
Application/{Feature}/{Action}/
  {Action}{Entity}Command.cs      # or Query
  {Action}{Entity}Handler.cs
  {Action}{Entity}Validator.cs    # commands with user input only
  {Action}{Entity}Response.cs
  I{Action}{Entity}Data.cs        # 1-2 methods max
```

## Page Structure (UI)
```
UI/Pages/{Feature}/
  {Feature}Page.razor             # markup + binding only
  {Feature}Page.razor.cs          # [Inject] ViewModel, OnInitializedAsync
  {Feature}ViewModel.cs           # ISender, state, UI logic
```
