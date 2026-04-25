# Checklist Review Pentru `AppName.Domain.Tests`

Acest document este un checklist de review pentru testele din `AppName.Domain.Tests`.

Scopul lui este să ajute un reviewer QA, developer sau senior engineer să distingă între:

- teste care protejează reguli reale de business
- teste care doar urmează implementarea curentă
- teste care par bune la prima vedere, dar care nu ar prinde o încălcare reală de domeniu

Documentul trebuie folosit când verifici dacă testele de domain sunt cu adevărat valoroase, stabile și relevante pentru produs.

Acest checklist nu este legat doar de domeniile existente azi. El trebuie folosit și pentru domenii noi, agregate noi, value objects noi și utilitare noi care apar în `src/EchilibRo.Domain`.

## Ce Trebuie Să Valideze Aceste Teste

Testele din zona de domain trebuie să valideze în primul rând comportamentul de business și regulile domeniului, nu detalii tehnice sau de infrastructură.

Ele trebuie să acopere:

- regulile de business pure
- invariants ale entităților și value objects
- validarea inputului de domeniu
- tranzițiile de stare permise și interzise
- erorile de business corecte
- comportamentul independent de infrastructură, UI, DB, API

Cu alte cuvinte, atunci când citești un test de domain, ar trebui să poți răspunde clar la întrebarea:

`ce regulă reală din produs protejează acest test?`

Dacă răspunsul este vag sau pare mai degrabă despre cum e scris codul acum, decât despre ce trebuie să facă produsul, testul este suspect.

## Cum Decizi Ce Merită Testat Într-un Domeniu Nou

Nu orice tip nou din domain are nevoie automat de suită de teste dedicată.

Decizia corectă este:

- testăm entități, agregate, value objects și utilitare care au reguli, invariants, validări sau comportament observabil
- nu adăugăm teste dedicate doar pentru tipuri pasive care sunt simple data carriers fără logică reală
- dacă un tip aparent pasiv conține totuși o logică observabilă, testăm strict acel comportament și nimic mai mult

### Tipuri Care Merită În Mod Normal Teste Dedicat

- entități cu metode de creare, update, rehydrate, activate, deactivate, complete, cancel, approve, reject
- value objects cu validare, normalizare, comparație sau invariants
- utilitare de domeniu care fac parse, normalize, mapări, traduceri de coduri, reguli de catalog
- agregate care coordonează tranziții de stare sau consistența internă

### Tipuri Care De Obicei Nu Merită Teste Dedicat

- record-uri sau clase fără validare și fără logică
- structuri folosite doar pentru transport intern de date
- containere pasive fără invariants și fără comportament observabil

### Excepție Importantă

Dacă un tip aparent simplu are:

- un indexer
- o mapare
- normalizare
- fallback behavior
- logică de căutare
- comportament case-insensitive
- trim, defaulting sau transformare observabilă

atunci acel comportament merită testat, chiar dacă tipul nu este un aggregate mare.

## Checklist De Calitate

La review, verifică fiecare test și suite de teste prin următoarele criterii.

### 1. Limbajul Testelor

Testele sunt scrise în limbaj de business, nu în limbaj de implementare.

Asta înseamnă că numele testelor și scenariile ar trebui să vorbească despre:

- reguli
- comportamente
- stări permise
- stări interzise
- consecințe observabile

Nu ar trebui să vorbească în primul rând despre:

- numele metodei
- pasul intern al implementării
- ramura internă executată
- ordinea exactă a operațiilor interne

Semn bun:

- numele testului explică ce regulă contează pentru business

Semn slab:

- numele testului doar descrie că o metodă a fost apelată

### 2. O Regulă Clară Per Test

Fiecare test verifică o regulă clară de domeniu.

Ideal, un test bun trebuie să aibă un focus clar:

- un comportament permis
- un comportament interzis
- un invariant
- o validare importantă
- o eroare relevantă

Semn bun:

- poți spune într-o propoziție foarte clar ce regulă protejează testul

Semn slab:

- testul verifică prea multe lucruri fără legătură clară
- dacă pică, nu e clar ce regulă a fost încălcată

### 3. Happy Path Și Negative Path

Există happy path și negative path.

Pentru fiecare regulă importantă, trebuie să existe:

- cel puțin un scenariu valid
- cel puțin un scenariu invalid

Nu e suficient să verifici doar că:

- metoda merge în cazul bun

și nici doar că:

- aruncă excepție în cazul rău

Ambele sunt importante.

Un suite sănătos arată atât:

- ce este permis
- cât și ce este interzis

### 4. Edge Case-urile Importante

Sunt acoperite edge case-urile importante.

Reviewerul trebuie să se uite dacă lipsesc cazurile de frontieră sau combinațiile care contează cu adevărat pentru business.

Exemple de edge case-uri relevante:

- valori minime și maxime
- zero, null, empty, whitespace
- valori chiar sub limită și chiar peste limită
- tranziții repetate sau invalide
- combinații de input care încalcă invariantul doar în anumite condiții

Nu orice edge case merită test separat, dar cele care pot rupe o regulă reală de business trebuie acoperite.

### 5. Assertions Pe Rezultat Observabil

Assertions verifică rezultatul observabil: stare, valoare, excepție, invariant.

Un test bun verifică ce se poate observa din afară:

- starea finală a entității
- valoarea finală
- excepția aruncată
- invariantul păstrat
- eroarea de business corectă

Nu ar trebui să se bazeze pe:

- pași intermediari interni
- detalii de implementare
- ordinea internă a evaluărilor

Întrebarea utilă aici este:

`dacă schimb implementarea internă fără să schimb comportamentul, testul ar trebui să rămână valid?`

Dacă răspunsul este nu, testul este prea cuplat la implementare.

### 6. Date De Test Clare Și Cu Sens De Business

Datele din teste sunt clare și au sens de business.

Valorile folosite în teste trebuie să spună ceva despre scenariu.

Semne bune:

- valorile alese sunt recognoscibile
- explică de ce scenariul contează
- fac testul ușor de citit

Semne slabe:

- date arbitrare fără semnificație
- valori artificiale care nu ajută la înțelegerea regulii
- setup greu de urmărit pentru o regulă simplă

Un cititor ar trebui să înțeleagă rapid:

- cine este actorul
- care este situația
- ce regulă se aplică
- care este rezultatul așteptat

### 7. Rezistență La Refactorizare Internă

Testele rămân valabile dacă refactorizezi intern clasa fără să schimbi comportamentul.

Acesta este unul dintre cele mai importante criterii.

Testele de domain valoroase trebuie să protejeze contractul de business, nu forma internă a codului.

Semn bun:

- poți reorganiza implementarea, extrage metode, redenumi părți interne, schimba ordinea internă și testul tot rămâne valid

Semn slab:

- un refactor intern rupe multe teste, deși comportamentul de business e neschimbat

### 8. Fără Dependențe De Infrastructură

Nu există dependență de infrastructură, config, timp real, IO sau DB.

Testele de domain trebuie să fie pure și rapide.

Ele nu ar trebui să depindă de:

- infrastructură
- baze de date
- fișiere
- rețea
- config extern
- timp real
- ordine de rulare

Dacă un test de domain are nevoie de astfel de lucruri, foarte probabil nu mai este test de domain sau este scris la nivelul greșit.

### 9. Determinism

Testele sunt deterministe și nu depind de ordine de rulare.

Un test bun:

- dă același rezultat la fiecare rulare
- nu se bazează pe side effects din alte teste
- nu depinde de ordinea în care suitele sunt executate

Un test care trece doar uneori sau doar în anumite condiții este un test slab, chiar dacă uneori e “corect”.

## Minimum Obligatory Pentru Un Domeniu Nou

Când apare un domeniu nou, nu este suficient să scrii câteva teste de bază și să mergi mai departe. Mai întâi verifică dacă există cel puțin acest minim:

### Dacă Domeniul Are Entități Sau Agregate

Trebuie să existe, în mod normal:

- cel puțin un happy path pentru creare
- validări pentru input invalid
- teste pentru invariants
- teste pentru fiecare mutație de stare importantă
- teste pentru stări interzise sau tranziții interzise
- dacă există `Rehydrate`, cel puțin un happy path și un set de cazuri inconsistente

### Dacă Domeniul Are Value Objects

Trebuie să existe, în mod normal:

- validare pentru input acceptat
- validare pentru input respins
- frontiere exacte dacă există limite
- teste pentru normalizare sau comparație, dacă există

### Dacă Domeniul Are Utilitare Sau Mappers

Trebuie să existe, în mod normal:

- mapări valide în ambele sensuri, dacă au sens
- comportament la input invalid
- fallback sau default behavior, dacă există
- teste pentru orice transformare observabilă

### Dacă Domeniul Este Aproape Pasiv

Atunci întrebarea corectă este:

`există aici vreo regulă, vreo validare sau vreun comportament observabil care chiar merită protejat?`

Dacă nu, nu forța o suită de teste doar pentru coverage.

## Red Flags Majore

Dacă vezi oricare dintre semnele de mai jos, testele trebuie analizate critic. Acestea sunt semnale puternice că suite-ul nu protejează cu adevărat domeniul.

- testul verifică implementarea internă, nu regula de business
- testul urmărește exact pașii codului, ramură cu ramură
- se verifică apeluri interne sau colaborări care nu sunt parte din contractul de domeniu
- apar mock-uri în exces în teste de domain
- testele au setup greu de citit pentru o regulă simplă
- lipsesc testele pentru cazuri invalide
- testele verifică doar constructorul sau metoda “merge”, fără să verifice invariantul rezultat
- numele testelor spun ce metodă a fost apelată, nu ce regulă a fost validată
- datele de test sunt artificiale și nu explică de ce scenariul contează
- testele trec, dar n-ar prinde o încălcare reală de business

Aceste red flags nu înseamnă automat că toate testele sunt rele, dar înseamnă că există risc mare ca suite-ul să ofere o falsă senzație de siguranță.

## Semne Că Testele Sunt “Scrise Să Urmeze Codul”

Aceasta este o categorie specială de probleme. Uneori testele par numeroase și “bine acoperite”, dar în realitate sunt construite după implementare, nu după reguli de domeniu.

Uită-te după următoarele semne:

- pentru fiecare `if` din cod există un test aproape identic, dar nu există acoperire orientată pe reguli
- schimbarea structurii interne rupe multe teste fără schimbare de comportament
- assertions sunt pe pași intermediari, nu pe rezultat
- testele par copiate direct din implementare
- se verifică exact ordinea internă a operațiilor fără valoare de business

Când vezi astfel de teste, întrebarea potrivită nu este:

`câte linii sau ramuri acoperă?`

ci:

`dacă stric o regulă reală de business, aceste teste chiar pică?`

Dacă răspunsul este nu sau nu este clar, atunci acoperirea este înșelătoare.

## Întrebări Scurte Pentru QA

Aceste întrebări trebuie folosite rapid, aproape ca un filtru mental, pentru fiecare test sau grup de teste.

- ce regulă de business protejează testul?
- dacă schimb intern implementarea, testul ar trebui să rămână valid?
- dacă stric o regulă reală de business, testul pică?
- testul spune ceva util despre produs sau doar despre codul curent?
- lipsesc cazurile interzise, limitele sau combinațiile importante?

Aceste întrebări sunt scurte, dar foarte puternice. Dacă răspunsurile sunt slabe sau neclare, de obicei și testul este slab.

## Cum Prioritizezi Lipsurile Descoperite

Nu toate lipsurile au aceeași gravitate. Pentru ca documentul să rămână util și când apar domenii noi, folosește următoarea clasificare:

### P0

Lipsuri critice care înseamnă că suite-ul nu protejează reguli reale importante.

Exemple:

- lipsesc tranzițiile interzise pentru un aggregate cu lifecycle
- lipsesc teste pentru validări esențiale
- lipsește complet acoperirea pentru un domeniu cu reguli reale
- testele existente sunt atât de orientate pe implementare încât nu ar prinde regresii reale

### P1

Lipsuri importante, dar care nu fac suite-ul inutil.

Exemple:

- lipsesc unele boundary cases
- există happy path, dar negative path este incomplet
- naming-ul nu este ideal, dar intenția este încă vizibilă
- un utilitar important este doar parțial acoperit

### P2

Îmbunătățiri de claritate, consistență și întreținere.

Exemple:

- redenumiri de teste
- simplificări de setup
- separarea unor teste prea mari
- curățarea unor teste cu semnal mai slab, dar fără risc mare imediat

## Cum Să Folosești Practic Acest Checklist În Review

La review, poți parcurge testele în ordinea de mai jos:

1. identifică entitatea, value object-ul, utilitarul sau regula de business testată
2. decide dacă acel tip chiar merită suită de domain dedicată
3. verifică dacă testele sunt formulate în limbaj de business
4. verifică dacă fiecare test are o regulă clară și un rezultat observabil clar
5. verifică dacă există atât scenarii valide, cât și scenarii invalide
6. caută edge case-urile importante și tranzițiile interzise
7. caută orice semn că testul urmărește implementarea, nu comportamentul
8. verifică dacă testele ar rămâne valide după un refactor intern
9. verifică dacă există dependențe de timp real, infrastructură, IO, config sau ordine de rulare
10. clasifică lipsurile în `P0`, `P1`, `P2`
11. întreabă-te dacă suite-ul ar prinde o încălcare reală de business

## Template Mental Pentru Un Domeniu Nou

Când apare un domeniu nou, poți aplica rapid următorul șablon:

### Pasul 1

Identifică ce există în domeniu:

- entități
- agregate
- value objects
- utilitare
- simple data carriers

### Pasul 2

Întreabă pentru fiecare tip:

- are reguli?
- are validări?
- are invariants?
- are tranziții de stare?
- are logică observabilă?

### Pasul 3

Decide:

- suită completă de domain tests
- câteva teste punctuale pentru comportament observabil
- fără suită dedicată pentru moment

### Pasul 4

Pentru ce decizi să testezi, cere minim:

- happy path
- negative path
- boundaries
- invariants
- invalid transitions dacă există lifecycle

## Scopul Final Al Review-ului

Scopul final nu este doar să spui că:

- testele exist
- testele trec
- testele au acoperire

Scopul final este să poți spune cu încredere că:

- testele protejează reguli reale de business
- testele sunt relevante pentru produs
- testele sunt stabile în timp
- testele ar prinde regresii reale de domeniu
- testele nu sunt legate inutil de implementarea actuală

Un suite de domain tests bun nu doar confirmă că “acum merge”.

Un suite bun protejează comportamentul produsului atunci când codul evoluează.
