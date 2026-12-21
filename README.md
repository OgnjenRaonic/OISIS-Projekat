# Sajam knjiga – OISISI projekat 2025/2026

Informacioni sistem uprave sajma knjiga – desktop aplikacija za referenta sajma (C#, WPF, MVC).

## Struktura rešenja

- `Core` – modeli, DAO sloj (čuvanje u datoteke), servisi
- `ConsoleClient` – konzolna aplikacija (domaći zadatak 1)
- `WpfClient` – WPF aplikacija
- `Podaci` – JSON datoteke sa stanjem sistema (pravi se automatski pri prvom pokretanju, u korenu rešenja)

## Raspodela posla

### Student 1 – (Ognjen Raonić, RA204-2022)

Domaći zadatak 1:

- model podataka: `Posetilac` (+ `StatusPosetioca`), `Kupovina`, `Izdavac`
- serijalizacija i deserijalizacija u JSON datoteke (`Core/Utils/Serijalizacija.cs`, `PosetilacDao`, `KupovinaDao`, `IzdavacDao`)
- servisi: `PosetilacService`, `KupovinaService`, `IzdavacService`
- 8.1–8.4: dodavanje, izmena, brisanje i prikaz posetilaca, kupovina i izdavača u konzoli (`ConsoleClient`)

Domaći zadatak 2 (kod je u `WpfClient/Views/MainWindowPosetioci.cs` – deo klase `MainWindow`):

- `#prikaz_posetilaca` – tabela posetilaca na tabu Posetioci (broj članske karte, ime, prezime, adresa, status), paginacija 16 po strani
- `#dodavanje_posetioca` – modalni dijalog `DodajPosetiocaWindow`, dugme Potvrdi je aktivno tek kad su svi podaci ispravni (provera u `PosetilacService.ProveriPodatke`)
- `#izmena_posetioca` – dijalog `IzmeniPosetiocaWindow` sa tabovima Informacije, Kupljene (prosečna ocena i ukupna potrošnja) i Želje; otvara se i dvoklikom na red
- `#brisanje_posetioca` – brisanje uz potvrdu Da/Ne, brišu se i sve kupovine posetioca
- `#menu_bar` – ikonice na svim stavkama menija, File → Open → Izdavači otvara `IzdavaciWindow`, Help → About (verzija, opis, biografije autora)
- `#dodavanje_knjige`, `#izmena_knjige` – izbor izdavača u dijalozima za knjigu, broj strana u izmeni knjige (`IzdavacService.PostaviIzdavacaKnjige`)
- povezani servisi posetilaca, kupovina i izdavača sa WPF aplikacijom (`MainController`, `Program.cs`), File → Save čuva i njihove datoteke

MVC, Observer i DTO (po uzoru na `MVCExample` sa vežbi), za posetioce, kupovine i izdavače:

- **Observer** – `Core/Observer/IObserver.cs` i `Subject.cs`; `PosetilacDao`, `KupovinaDao` i `IzdavacDao` imaju svoj `Subject` i posle svakog dodavanja, izmene i brisanja pozivaju `NotifyObservers()`; glavni prozor je posmatrač (`MainWindow : IObserver`) i u `Update()` sam osveži tabelu posetilaca
- **Controller** – `WpfClient/Controllers/PosetilacController`, `KupovinaController`, `IzdavacController`; prozori rade samo preko kontrolera (View → Controller → Service → DAO)
- **DTO** – `WpfClient/DTO/PosetilacDTO` (`INotifyPropertyChanged`, `Binding` u dijalozima, `ToPosetilac()`), `KupovinaDTO` (tab Kupljene), `IzdavacDTO` (prozor Izdavači); tabela posetilaca je vezana na `ObservableCollection<PosetilacDTO>`

### Student 2 – (Jelena Jokšić, RA20-2022)

Domaći zadatak 2:

- model podataka: `Autor`, `Knjiga`, `Adresa` (`Models`)
- prikazi: `DodajAutora`, `DodajKnjigu`, ,`IzmeniAutora`, `IzmeniKnjigu` (`Views`)
- update: `LocalizationManager` (`Utils`)
- servisi: `AdresaService`, `AutorService`, `KnjigaService` (`Services`)
- liste: `AdresaDAO`, `AutorDAO`, `KnjigaDAO` (`DAO`)
- implementacija i poziv svih elemenata u `MainWindow` (`WpfClient`)
