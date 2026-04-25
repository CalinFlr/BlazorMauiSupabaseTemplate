# Pull Request Checklist

**Scope:** Mandatory review checklist for all PRs targeting `main`.
**Enforcement:** Items marked 🤖 are enforced by automated tests (`dotnet test`). Items marked 👁️ require manual review.

---

## 1. Architecture Compliance

### 1a. Layer Dependency Rules 🤖

Enforced by `LayerDependencyTests.cs` and `SupabaseBoundaryTests.cs` in `tests/AppName.Architecture.Tests/`.

| Rule | Automated test |
|---|---|
| Domain does not reference Application, Infrastructure, UI, Maui, or Web | `Domain_Should_Not_Reference_Any_Project` |
| Application does not reference Infrastructure, UI, Maui, or Web | `Application_Should_Not_Reference_Infrastructure_Or_UI` |
| UI does not reference Infrastructure, Maui, or Web | `UI_Should_Not_Reference_Infrastructure` |
| Infrastructure does not reference UI, Maui, or Web | `Infrastructure_Should_Not_Reference_UI` |
| Domain, Application, and UI do not reference Supabase or Postgrest | `Domain_Should_Not_Reference_Supabase`, `Application_Should_Not_Reference_Supabase`, `UI_Should_Not_Reference_Supabase` |

**Verify:**
```bash
dotnet test tests/AppName.Architecture.Tests/ --filter "LayerDependency|SupabaseBoundary"
```

### 1b. DbModel Boundary Rules 🤖

Enforced by `DbModelBoundaryTests.cs`.

| Rule | Automated test |
|---|---|
| No `*DbModel` types in Domain | `DbModels_Should_Not_Exist_In_Domain` |
| No `*DbModel` types in Application | `DbModels_Should_Not_Exist_In_Application` |
| No `*DbModel` types in UI | `DbModels_Should_Not_Exist_In_UI` |

### 1c. Source Code Rules 🤖

Enforced by `SourceCodeRuleTests.cs`.

| Rule | Automated test |
|---|---|
| No `#region` directives anywhere in `src/` | `No_Region_Directives_In_Source` |
| No `// TODO` comments in committed code | `No_Todo_Comments_In_Committed_Code` |
| No AutoMapper references | `No_AutoMapper_References_In_Source` |
| No `IMediator` in UI layer (use `ISender`) | `No_IMediator_In_UI_Project` |
| No bare catch blocks | `No_Bare_Catch_Blocks` |

### 1d. Manual Checks 👁️

- [ ] New NuGet packages added only to the correct layer (Domain: none; Application: MediatR/FluentValidation; Infrastructure: Supabase/Polly/HTTP)
- [ ] No new Supabase SDK usage outside Infrastructure
- [ ] No `*DbModel` types leaked into UI, Application, or Domain

---

## 2. MediatR & Application Compliance

### 2a. Convention Tests 🤖

Enforced by `MediatRConventionTests.cs` and `NamingConventionTests.cs`.

| Rule | Automated test |
|---|---|
| Every Command has a matching `{Name}Handler` | `Each_Command_Should_Have_A_Handler` |
| Every Query has a matching `{Name}Handler` | `Each_Query_Should_Have_A_Handler` |
| Commands are record types | `Commands_Should_Be_Records` |
| Queries are record types | `Queries_Should_Be_Records` |
| Handlers have exactly one public method | `Handlers_Should_Have_Single_Public_Method` |
| Response types are records | `Responses_Should_Be_Records` |
| Handlers have descriptive prefixed names | `Handlers_Should_Have_Descriptive_Prefixed_Names` |
| Validators match a Command name | `Validators_Should_Match_Command_Names` |

### 2b. Data Interface Convention 🤖

Enforced by `DataInterfaceConventionTests.cs`.

| Rule | Automated test |
|---|---|
| Data interfaces (`I*Data`) have max 2 methods | `Data_Interfaces_Should_Have_Max_Two_Methods` |
| Every data interface has an Infrastructure implementation | `Data_Interfaces_Should_Have_Implementation_In_Infrastructure` |
| Data interfaces follow `I{Action}{Entity}Data` naming | `Data_Interfaces_Should_Follow_Naming_Convention` |

### 2c. Manual Checks 👁️

- [ ] New handler: Command/Query + Handler + Response + Validator (if user input) + IData interface — all in the same slice folder
- [ ] Data interface has max 2 methods
- [ ] Free-text user input fields have max-length + injection pattern validation in the validator

---

## 3. UI Compliance

### 3a. ViewModel Convention Tests 🤖

Enforced by `PageViewModelPairingTests.cs`, `ViewModelConventionTests.cs`, `ViewModelRegistrationTests.cs`.

| Rule | Automated test |
|---|---|
| Every `*Page` has a matching `*ViewModel` | `Each_Page_Should_Have_A_ViewModel` |
| Every `*Page` injects its ViewModel | `Each_Page_Should_Inject_Its_ViewModel` |
| No `Page` directly injects `ISender` | `Pages_Should_Not_Inject_ISender_Directly` |
| `Components/Shared/` use `[Parameter]` only, not `[Inject]` | `Shared_Components_Should_Not_Inject_Services` |
| All ViewModels registered in `MauiProgram.cs` | `All_ViewModels_Should_Be_Registered_In_MauiProgram` |
| All ViewModels registered in `Web/Program.cs` | `All_ViewModels_Should_Be_Registered_In_WebProgram` |
| ViewModel registration is identical in both hosts | `ViewModel_Registration_Should_Be_Identical_In_Both_Hosts` |

### 3b. Manual Checks 👁️

- [ ] New page follows `{Feature}Page.razor` + `{Feature}Page.razor.cs` + `{Feature}ViewModel.cs` structure
- [ ] ViewModel registered in **both** `MauiProgram.cs` and `Web/Program.cs`
- [ ] ViewModel uses `ISender` (not `IMediator`)
- [ ] Shared components use only `[Parameter]` and `EventCallback` — no `[Inject]`

---

## 4. File Size 🤖

Enforced by `FileSizeTests.cs`.

| Rule | Automated test |
|---|---|
| `.cs` files under 200 lines | `CSharp_Files_Should_Not_Exceed_200_Lines` |
| `.razor` files under 150 lines | `Razor_Files_Should_Not_Exceed_150_Lines` |

---

## 5. Supabase Migration Review 👁️

- [ ] Migration file in `supabase/migrations/` with sequential `NNN_` numbering
- [ ] RLS enabled on all new tables (`ALTER TABLE ... ENABLE ROW LEVEL SECURITY`)
- [ ] RLS policies defined for all access patterns
- [ ] `GRANT` to `service_role` for tables accessed by Edge Functions
- [ ] `CHECK` constraints on enum-like text columns
- [ ] Indexes on `user_id`, `created_at`, and any other filter/join columns
- [ ] DDL and seed data in **separate** migration files
- [ ] No `DROP TABLE` or `DROP COLUMN` without explicit approval

---

## 6. Edge Function Review 👁️

- [ ] New Edge Function imports `_shared/auth.ts` and calls `verifyJwt()` before any logic
- [ ] New Edge Function imports `_shared/cors.ts` and handles `OPTIONS` preflight first
- [ ] Auth runs before any OpenAI/external API call or DB mutation
- [ ] API keys read from `Deno.env`, never hardcoded
- [ ] If the project has `EdgeFunctionSecurityTests.cs`: new function added to `EdgeFunctionDirs` array

---

## 7. Testing Requirements 👁️

- [ ] New handler: ≥2 tests (success + failure)
- [ ] New validator: ≥3 tests (valid + boundary + invalid)
- [ ] New ViewModel: ≥3 tests (initial state + load success + load error)
- [ ] No existing tests deleted or weakened
- [ ] Full suite passes: `dotnet test --configuration Release`
- [ ] Build: 0 errors, 0 warnings

---

## Quick Pre-Merge Verification

```bash
# Architecture tests only
dotnet test tests/AppName.Architecture.Tests/ --configuration Release

# Full test suite
dotnet test --configuration Release

# Build
dotnet build AppName.sln
```

All three must pass with **0 failures, 0 warnings** before merging.

---

*Linked to: `docs/CONSTITUTION.md` | `docs/ENFORCEMENT.md` | `docs/DEFINITION_OF_DONE.md`*
