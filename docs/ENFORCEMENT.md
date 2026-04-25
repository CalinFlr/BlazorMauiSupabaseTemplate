# ENFORCEMENT.md — Supabase Stack

> Teste și validări care impun regulile din CONSTITUTION.md.
> Se implementează din ZIUA 1. Nu sunt opționale.
> Stack: .NET MAUI Hybrid + Blazor PWA + Supabase

---

## 1. ARCHITECTURE TESTS

Toate testele sunt în `tests/AppName.Architecture.Tests/`.

### 1.1 Layer Dependencies

**Regulă:** Dependențele curg doar într-o direcție.

```
Domain          → nimic
Application     → Domain
Infrastructure  → Application
UI              → Application
Maui/Web        → UI + Application + Infrastructure
```

**Test:** `LayerDependencyTests.cs`

- Domain nu referă Application, Infrastructure, UI, Maui, Web
- Application nu referă Infrastructure, UI, Maui, Web
- UI nu referă Infrastructure, Maui, Web
- Infrastructure nu referă UI, Maui, Web

### 1.2 Supabase Boundary

**Regulă:** Supabase SDK (Supabase, Postgrest) apare DOAR în Infrastructure.

**Test:** `SupabaseBoundaryTests.cs`

- Domain nu referă Supabase sau Postgrest
- Application nu referă Supabase sau Postgrest
- UI nu referă Supabase sau Postgrest

### 1.3 ViewModel Convention

**Regulă:** Pages injectează ViewModel, nu ISender. Shared components nu injectează nimic.

**Test:** `ViewModelConventionTests.cs`

- Niciun Page (clasă cu sufixul "Page" care extinde ComponentBase) nu are [Inject] ISender
- Nicio componentă din namespace Components.Shared nu are [Inject] (excepție: NavigationManager, ILogger)

### 1.4 Naming Conventions

**Regulă:** Handlers, Responses, Validators au naming prefixat și tipuri corecte.

**Test:** `NamingConventionTests.cs`

- Handlers au nume descriptiv (>10 caractere, nu doar "Handler")
- Response classes sunt record types (au metoda `<Clone>$`)
- Fiecare Validator are un Command corespondent (ValidatorName.Replace("Validator", "Command") există)

### 1.5 File Size

**Regulă:** .cs sub 200 linii, .razor sub 150 linii.

**Test:** `FileSizeTests.cs`

- Scanează tot src/, exclude obj/, bin/, .g.cs
- Raportează fiecare fișier care depășește limita

### 1.6 Localization (i18n)

**Regulă:** Resurse în `AppName.UI/Localization/`, chei cu naming `Section_Key`, parity între toate fișierele.

**Test:** `LocalizationTests.cs`

| Test | Regulă verificată |
|---|---|
| `Default_Resx_File_Should_Exist` | `AppStrings.resx` există |
| `All_Culture_Resx_Files_Should_Exist` | Fiecare cultură suportată are fișier `.resx` |
| `All_Culture_Resx_Files_Should_Have_All_Keys_From_Default` | Nicio traducere lipsă |
| `All_Culture_Resx_Files_Should_Not_Have_Extra_Keys` | Nicio cheie orfană în fișierele de cultură |
| `All_Resx_Keys_Should_Follow_Section_Key_Naming_Convention` | Format `Section_Key` PascalCase |
| `All_Resx_Keys_Should_Have_Non_Empty_Values_In_All_Files` | Nicio valoare goală |

---

## 2. TESTE DE ADĂUGAT PE MĂSURĂ CE PROIECTUL CREȘTE

Aceste teste nu sunt în template (nu au ce verifica pe un proiect gol), dar TREBUIE adăugate la primul feature:

### 2.1 Data Interface Convention

```csharp
[Fact]
public void Each_Handler_Data_Interface_Should_Have_Max_Two_Methods()
{
    var dataInterfaces = ApplicationAssembly.GetTypes()
        .Where(t => t.IsInterface
            && t.Name.StartsWith("I")
            && t.Name.EndsWith("Data"))
        .ToList();

    foreach (var iface in dataInterfaces)
    {
        var methods = iface.GetMethods();
        methods.Length.Should().BeLessThanOrEqualTo(2,
            $"{iface.Name} should have max 2 methods — it's a per-handler interface, not a repository");
    }
}
```

**Când:** la primul handler cu IData interface.

### 2.2 Data Interface Has Implementation

```csharp
[Fact]
public void All_Data_Interfaces_Should_Have_Infrastructure_Implementation()
{
    var dataInterfaces = ApplicationAssembly.GetTypes()
        .Where(t => t.IsInterface && t.Name.EndsWith("Data"))
        .ToList();

    var infraTypes = InfrastructureAssembly.GetTypes()
        .Where(t => t.IsClass && !t.IsAbstract)
        .ToList();

    foreach (var iface in dataInterfaces)
    {
        infraTypes.Should().Contain(
            impl => iface.IsAssignableFrom(impl),
            $"{iface.Name} should have an implementation in Infrastructure");
    }
}
```

**Când:** la primul handler cu IData interface.

### 2.3 DbModels Stay In Infrastructure

```csharp
[Fact]
public void DbModel_Classes_Should_Only_Exist_In_Infrastructure()
{
    var dbModelsOutsideInfra = new[] { DomainAssembly, ApplicationAssembly, UiAssembly }
        .SelectMany(a => a.GetTypes())
        .Where(t => t.Name.EndsWith("DbModel"))
        .ToList();

    dbModelsOutsideInfra.Should().BeEmpty(
        "DbModel classes should only exist in Infrastructure");
}
```

**Când:** la primul DbModel.

### 2.4 Entity Enums Have Explicit Values

```csharp
[Fact]
public void All_Domain_Enums_Should_Have_Explicit_Int_Values()
{
    var enums = DomainAssembly.GetTypes()
        .Where(t => t.IsEnum)
        .ToList();

    foreach (var enumType in enums)
    {
        var values = Enum.GetValues(enumType);
        var underlyingValues = new HashSet<int>();

        foreach (var value in values)
            underlyingValues.Add(Convert.ToInt32(value));

        // Nu are duplicate (care ar indica valori auto-assigned identice)
        underlyingValues.Count.Should().Be(values.Length,
            $"Enum {enumType.Name} should have unique explicit int values");
    }
}
```

**Când:** la primul enum în Domain.

### 2.5 ViewModel Registration Parity

```csharp
[Fact]
public void All_ViewModels_Should_Be_Registered_In_Both_Hosts()
{
    var viewModelTypes = UiAssembly.GetTypes()
        .Where(t => t.Name.EndsWith("ViewModel") && t.IsClass && !t.IsAbstract)
        .ToList();

    // Acest test verifică structural — citește MauiProgram.cs și Program.cs
    // și verifică că fiecare ViewModel apare în ambele
    var mauiProgramPath = Path.Combine(SrcPath, "AppName.Maui", "MauiProgram.cs");
    var webProgramPath = Path.Combine(SrcPath, "AppName.Web", "Program.cs");

    if (!File.Exists(mauiProgramPath) || !File.Exists(webProgramPath))
        return;

    var mauiContent = File.ReadAllText(mauiProgramPath);
    var webContent = File.ReadAllText(webProgramPath);

    foreach (var vm in viewModelTypes)
    {
        mauiContent.Should().Contain(vm.Name,
            $"ViewModel {vm.Name} should be registered in MauiProgram.cs");
        webContent.Should().Contain(vm.Name,
            $"ViewModel {vm.Name} should be registered in Web Program.cs");
    }
}
```

**Când:** la al doilea ViewModel (HomeViewModel e deja înregistrat).

---

## 3. DI VALIDATION

### 3.1 Toate interfețele din Abstractions au implementare

```csharp
[Fact]
public void All_Abstraction_Interfaces_Should_Have_Implementations()
{
    var abstractions = ApplicationAssembly.GetTypes()
        .Where(t => t.IsInterface
            && t.Namespace != null
            && t.Namespace.Contains("Abstractions"))
        .ToList();

    // Implementations pot fi în Infrastructure, Maui, sau Web
    var allImplementationAssemblies = new[]
    {
        InfrastructureAssembly,
        // MauiAssembly și WebAssembly nu sunt referite din Architecture.Tests
        // dar putem verifica cel puțin Infrastructure
    };

    var allTypes = allImplementationAssemblies
        .SelectMany(a => a.GetTypes())
        .Where(t => t.IsClass && !t.IsAbstract)
        .ToList();

    foreach (var iface in abstractions)
    {
        // Platform services (IAuthService etc.) sunt implementate în Maui/Web
        // care nu sunt referite din teste — skip these
        var isPlatformService = iface.Name is "IAuthService"
            or "ISecureStorageService"
            or "IConnectivityService";

        if (isPlatformService) continue;

        allTypes.Should().Contain(
            impl => iface.IsAssignableFrom(impl),
            $"Interface {iface.Name} should have an implementation in Infrastructure");
    }
}
```

---

## 4. UI TESTS

Toate testele pentru ViewModels și UI services sunt în `tests/AppName.UI.Tests/`.

### 4.1 ViewModel Tests

Fiecare ViewModel nou trebuie să aibă teste pentru:

```csharp
[Fact]
public void Initial_State_Should_Be_Clean()
{
    var vm = new SomeViewModel(sender);
    vm.IsLoading.Should().BeFalse();
    vm.Error.Should().BeNull();
}

[Fact]
public async Task LoadAsync_Should_Set_IsLoading_False_After_Completion()
{
    // ...
}

[Fact]
public async Task LoadAsync_Should_Populate_Data_On_Success()
{
    sender.Send(Arg.Any<SomeQuery>(), Arg.Any<CancellationToken>())
        .Returns(Result<SomeResponse>.Success(testData));

    await vm.LoadAsync();

    vm.Items.Should().NotBeEmpty();
}

[Fact]
public async Task LoadAsync_Should_Set_Error_On_Failure()
{
    sender.Send(Arg.Any<SomeQuery>(), Arg.Any<CancellationToken>())
        .Returns(Result<SomeResponse>.Failure("Eroare"));

    await vm.LoadAsync();

    vm.Error.Should().Be("Eroare");
}
```

### 4.2 UI Service Tests

Services concrete din UI (ToastService, ThemeService) trebuie testate:
- Event-urile se ridică corect
- State-ul se schimbă corect
- Funcționează fără subscribers (no throw on null event)

---

## 5. DISCREPANCY REGISTER

Când un task introduce drift care nu poate fi rezolvat imediat:

### Template

```markdown
### ⚠ DISCREPANCY — {DESCRIERE}

**Data:** {DATA}
**Task:** {CE_TASK_A_INTRODUS_DRIFT}
**Regulă încălcată:** CONSTITUTION secțiunea {X}
**Impact:** Low / Medium / High
**De ce nu s-a rezolvat:** {MOTIV}
**Acțiune:** {CE_TREBUIE_FĂCUT}
**Deadline:** {CÂND}
```

### Discrepanțe active

_(niciuna la start de proiect)_

---

## 5. CHECKLIST PROIECT NOU

La inițializarea unui proiect din template:

```
[ ] init.sh rulat cu numele proiectului
[ ] dotnet restore reușit
[ ] dotnet test — toate architecture tests trec
[ ] appsettings.example.json copiat și configurat cu Supabase URL/Key reale
[ ] TASK_PROTOCOL.md citit și înțeles
[ ] CONSTITUTION.md citit și înțeles
[ ] PR_CHECKLIST.md citit și înțeles
[ ] DEFINITION_OF_DONE.md citit și înțeles
[ ] Prima entitate domain adăugată
[ ] Primul handler + IData + DataService + ViewModel adăugat
[ ] Testele de la secțiunea 2 adăugate după primul feature
```

---

## 6. CHECKLIST FEATURE NOU

La fiecare feature — folosește `docs/DEFINITION_OF_DONE.md` pentru checklist-ul complet per tip de schimbare (handler, data service, page, component, edge function, migration).

Sumar rapid:

```
[ ] Architecture tests trec (dotnet test)
[ ] Data interface are max 2 metode
[ ] DataService e clasă separată, sub 50 linii
[ ] Mapper static existent sau creat pentru feature
[ ] DbModel (dacă nou) e doar în Infrastructure/Supabase/Models/
[ ] ViewModel înregistrat în MauiProgram.cs ȘI Web/Program.cs
[ ] ViewModel are unit tests în UI.Tests (initial state, load success, load error)
[ ] Fișiere sub limitele de mărime (200 .cs / 150 .razor)
[ ] PR_CHECKLIST.md parcurs înainte de merge
[ ] TASK_PROTOCOL executat
```

---

*Ultima actualizare: Martie 2026*
*Sincronizat cu CONSTITUTION.md din aceeași dată*
