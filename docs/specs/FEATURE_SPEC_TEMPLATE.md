# Feature: {FEATURE_NAME}

**Status:** Draft / In Progress / Complete
**Data:** {DATE}
**Spec autor:** {name}

---

## 1. Scop

Ce face acest feature și pentru cine. 1-3 propoziții maxim.

## 2. User Stories

- Ca [rol], vreau [acțiune], ca să [beneficiu]

## 3. Domain

Entități, value objects, enums noi sau modificate.

| Tip | Nume | Note |
|---|---|---|
| Entity | `FooEntity` | ... |
| Enum | `FooStatus` | Valori: Draft=0, Active=1, ... |
| Value Object | `FooEmail` | ... |

## 4. Application

Commands, Queries, Handlers, Validators, Data interfaces noi.

| Fișier | Folder | Note |
|---|---|---|
| `CreateFooCommand.cs` | `Application/Foo/CreateFoo/` | user input → validator obligatoriu |
| `GetFooQuery.cs` | `Application/Foo/GetFoo/` | ... |
| `ICreateFooData.cs` | Același folder cu handler | max 2 metode |

## 5. Infrastructure

Data services, DbModels, mappers noi.

| Fișier | Note |
|---|---|
| `FooDbModel.cs` | `Infrastructure/Supabase/Models/` |
| `FooMappers.cs` | `Infrastructure/Supabase/DataServices/Foo/` — static |
| `CreateFooDataService.cs` | Implementează `ICreateFooData` |

## 6. UI

Pages, ViewModels, Components noi.

| Fișier | Note |
|---|---|
| `FooPage.razor` | `UI/Pages/Foo/` |
| `FooPage.razor.cs` | Code-behind — `[Inject] FooViewModel` only |
| `FooViewModel.cs` | ISender, state, LoadAsync |

ViewModel înregistrat în: `MauiProgram.cs` ȘI `Program.cs`

## 7. Supabase

### Migrări

| Fișier | Tip |
|---|---|
| `NNN_create_foo.sql` | DDL — RLS enabled, service_role grants, indexes |
| `NNN+1_seed_foo.sql` | Seed data (dacă există) — fișier separat |

### Edge Functions noi (dacă există)

| Funcție | Auth pattern |
|---|---|
| `foo-action` | `verifyJwt` din `_shared/auth.ts` |

## 8. Edge Cases

Ce poate merge prost și cum se tratează.

- **Scenariu 1:** ...
- **Scenariu 2:** ...

## 9. Acceptance Criteria

- [ ] Criteriu funcțional 1
- [ ] Criteriu funcțional 2
- [ ] Architecture tests trec: `dotnet test`
- [ ] Build: 0 errors, 0 warnings
- [ ] ViewModel are unit tests (initial state + success + failure)
- [ ] Migrarea aplicată cu succes

---

*Linked to: `docs/DEFINITION_OF_DONE.md` | `docs/CONSTITUTION.md`*
