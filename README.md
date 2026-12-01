# MagazynApp

Rozproszona aplikacja klient–serwer w języku C# (.NET 10) symulująca system zarządzania zasobami w firmie (magazyn materiałów i zamówienia dostaw). Projekt został zrealizowany jako ćwiczenie z pracy zespołowej w systemie Git i na platformie GitHub.

## Architektura projektu

| Projekt | Rola | Technologia |
|---|---|---|
| `Magazyn.Server` | Serwer REST API + trwała baza danych | ASP.NET Core Minimal API, EF Core, SQLite, Swagger |
| `Magazyn.Client` | Aplikacja kliencka w konsoli | .NET Console App, `HttpClient`, `System.Text.Json` |
| `Magazyn.Tests` | Testy integracyjne API i logiki biznesowej | xUnit, `WebApplicationFactory<Program>` |

## Funkcje aplikacji

- Zarządzanie materiałami (CRUD: lista, dodawanie, edycja, usuwanie).
- Walidacja danych wejściowych (pusta nazwa, ujemne ilości → HTTP `400`).
- Obsługa zamówień dostaw (`Nowe`, `Zrealizowane`, `Anulowane`).
- Jednorazowe zwiększanie stanu magazynowego po realizacji zamówienia (`Material.Quantity += Order.Quantity`; ponowna realizacja lub zmiana anulowanego zamówienia → HTTP `409`).
- Ochrona przed usunięciem materiału powiązanego z zamówieniami (HTTP `409`).
- Raport niskich stanów magazynowych (`Quantity < MinQuantity`) przez `GET /api/materials/low`.

## Endpointy REST API

| Metoda | Ścieżka | Opis |
|---|---|---|
| `GET` | `/` | Status działania serwera |
| `GET` | `/api/materials` | Lista wszystkich materiałów |
| `GET` | `/api/materials/{id}` | Szczegóły materiału |
| `GET` | `/api/materials/low` | Materiały poniżej stanu minimalnego |
| `POST` | `/api/materials` | Dodanie materiału |
| `PUT` | `/api/materials/{id}` | Aktualizacja materiału |
| `DELETE` | `/api/materials/{id}` | Usunięcie materiału |
| `GET` | `/api/orders` | Lista zamówień |
| `GET` | `/api/orders/{id}` | Szczegóły zamówienia |
| `POST` | `/api/orders` | Utworzenie zamówienia (`Nowe`) |
| `PUT` | `/api/orders/{id}/status` | Zmiana statusu (`Zrealizowane` / `Anulowane`) |
| `DELETE` | `/api/orders/{id}` | Usunięcie zamówienia |

## Uruchamianie

Wymagany jest [.NET 10 SDK](https://dotnet.microsoft.com/download).

### 1. Klonowanie i budowanie
```bash
git clone https://github.com/xyp9r/MagazynApp.git
cd MagazynApp
dotnet build MagazynApp.sln
```

### 2. Uruchomienie serwera (terminal 1)
```bash
dotnet run --project Magazyn.Server
```
Serwer nasłuchuje pod adresem `http://localhost:5085`, a dokumentacja Swagger dostępna jest pod `http://localhost:5085/swagger`.

### 3. Uruchomienie klienta (terminal 2)
```bash
dotnet run --project Magazyn.Client
```
Opcjonalnie można podać inny adres serwera jako argument lub w zmiennej środowiskowej `MAGAZYN_API_URL`.

### 4. Testy integracyjne
```bash
dotnet test MagazynApp.sln
```

## Zasady współpracy w zespole (Git / GitHub)

1. Gałąź `main` zawiera działającą i przetestowaną wersję projektu — nie commitujemy do niej bezpośrednio.
2. Każda funkcjonalność, poprawka czy aktualizacja dokumentacji powstaje w osobnej gałęzi (`feature/...`, `ci/...`, `docs/...`).
3. Zmiany są zgłaszane przez Pull Request do `main`, automatycznie sprawdzane przez GitHub Actions (`dotnet build` + `dotnet test`), a następnie recenzowane (Code Review) i scalane po zatwierdzeniu.
4. Nowe zadania i błędy rejestrowane są jako GitHub Issues i zamykane przez powiązane Pull Requesty (`Closes #numer`).
5. Ewentualne konflikty przy scalaniu rozwiązywane są lokalnie przez pobranie zmian z `main` (`git merge origin/main`), ręczne uzgodnienie kodu i ponowny commit.

## Podział gałęzi

| Gałąź | Zakres | PR |
|---|---|---|
| `feature/server-db` | Modele `Material`/`Order`, `AppDbContext`, SQLite, Swagger | #1 |
| `feature/api-materials` | Endpointy CRUD `/api/materials` i walidacja | #2 |
| `feature/client-http` | Warstwa `ApiClient` (`HttpClient`), DTO i menu główne | #3 |
| `feature/api-orders` | Endpointy `/api/orders` i logika stanu magazynu | #4 |
| `feature/client-materials` | Podmenu materiałów w kliencie konsolowym | #5 |
| `feature/client-orders` | Podmenu zamówień w kliencie konsolowym | #6 |
| `feature/tests` | Testy integracyjne xUnit + `WebApplicationFactory` | #7 |
| `ci/github-actions` | Pipeline CI (build + test) na GitHub Actions | #8 |
| `feature/low-stock-report` | Raport niskich stanów w kliencie (zamyka issue #9) | #10 |
| `feature/banner-version` | Wersja v1.0 w banerze klienta | #11 |
| `feature/banner-author` | Rozszerzenie banera i rozwiązanie konfliktu w `Program.cs` | #12 |
| `docs/readme` | Dokumentacja `README.md` | #13 |
