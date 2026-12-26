# Ćwiczenie 5 — TrainingRoomsApi (ASP.NET Core Web API)

Aplikacja ASP.NET Core Web API (kontrolery, C#) do zarządzania salami
szkoleniowymi i ich rezerwacjami dla centrum szkoleniowego.
Dane przechowywane są **wyłącznie w pamięci procesu** — w statycznych
listach inicjalizowanych przy starcie (5 sal i 5 rezerwacji).
Brak bazy danych i EF Core — zgodnie z treścią zadania.

Projekt: `TrainingRoomsApi/` (net10.0, .NET SDK 10).

## Jak uruchomić

Wymagany: .NET SDK 8 lub 10 (projekt targetuje `net10.0`; przy SDK 8
zmień `TargetFramework` w `TrainingRoomsApi.csproj` na `net8.0`).

```powershell
cd C:\Users\qsn\Documents\apbd\cw5\TrainingRoomsApi

# budowa
dotnet build

# uruchomienie na porcie 5199 (HTTP, bez launch profile)
dotnet run --no-launch-profile --urls http://localhost:5199
```

Alternatywnie: `dotnet run` z profilem `http` (port 5154, patrz
`Properties/launchSettings.json`).

Po starcie:

* API: `http://localhost:5199/api/rooms`, `http://localhost:5199/api/reservations`
* dokument OpenAPI: `http://localhost:5199/openapi/v1.json`
  (tylko w środowisku Development)
* plik `TrainingRoomsApi.http` — gotowe zapytania do edytora/Postmana
  (zmień adres, jeśli używasz innego portu).

> Dane w pamięci są ulotne — po restarcie aplikacji wracają do stanu
> startowego.

## Sposoby przekazywania danych (wymóg zadania)

| Sposób | Przykład |
|--------|----------|
| parametr z **trasy** (route) | `GET /api/rooms/3` (`id`), `GET /api/rooms/building/A` (`buildingCode`) |
| filtry z **query string** | `GET /api/rooms?minCapacity=20&hasProjector=true&activeOnly=true`, `GET /api/reservations?date=2026-12-28&status=confirmed&roomId=1` |
| dane obiektu z **body JSON** | `POST /api/rooms`, `POST /api/reservations`, `PUT /api/rooms/{id}`, `PUT /api/reservations/{id}` |

## Tabela endpointów

### Kontroler sal — `RoomsController` (`api/rooms`)

| Metoda | Endpoint | Opis | Statusy |
|--------|----------|------|---------|
| GET | `/api/rooms` | wszystkie sale; opcjonalne filtry query: `minCapacity` (int), `hasProjector` (bool), `activeOnly` (bool) | 200 |
| GET | `/api/rooms/{id}` | jedna sala po identyfikatorze (z trasy) | 200, 404 |
| GET | `/api/rooms/building/{buildingCode}` | sale budynku (kod z trasy, porównanie bez różnicy wielkości liter) | 200 |
| POST | `/api/rooms` | dodanie sali (body JSON) | 201, 400 |
| PUT | `/api/rooms/{id}` | pełna aktualizacja sali (body JSON) | 200, 404, 400 |
| DELETE | `/api/rooms/{id}` | usunięcie sali | 204, 404, 409 |

### Kontroler rezerwacji — `ReservationsController` (`api/reservations`)

| Metoda | Endpoint | Opis | Statusy |
|--------|----------|------|---------|
| GET | `/api/reservations` | wszystkie rezerwacje; opcjonalne filtry query: `date` (yyyy-MM-dd), `status` (planned/confirmed/cancelled), `roomId` (int) | 200 |
| GET | `/api/reservations/{id}` | jedna rezerwacja po identyfikatorze (z trasy) | 200, 404 |
| POST | `/api/reservations` | nowa rezerwacja (body JSON) | 201, 404, 400, 409 |
| PUT | `/api/reservations/{id}` | pełna aktualizacja rezerwacji (body JSON) | 200, 404, 400, 409 |
| DELETE | `/api/reservations/{id}` | usunięcie rezerwacji | 204, 404 |

## Statusy HTTP — co zwraca API

| Status | Kiedy |
|--------|-------|
| 200 OK | poprawny odczyt (GET) i aktualizacja (PUT) |
| 201 Created | poprawne utworzenie zasobu (POST), z nagłówkiem `Location` (metoda `CreatedAtAction`) |
| 204 No Content | poprawne usunięcie (DELETE) |
| 400 Bad Request | błędne dane wejściowe (walidacja Data Annotations) **lub** rezerwacja dla nieaktywnej sali |
| 404 Not Found | nieistniejący zasób (sala/rezerwacja po id) **lub** rezerwacja dla nieistniejącej sali. Nigdy nie zwracamy 200 z pustą wartością. |
| 409 Conflict | rezerwacja kolidująca z inną (nieanulowaną) rezerwacją tej samej sali w tym samym dniu; usunięcie sali z przyszłymi rezerwacjami |

## Modele danych

`Models/Room.cs` — `Room { Id, Name, BuildingCode, Floor, Capacity, HasProjector, IsActive }`
`Models/Reservation.cs` — `Reservation { Id, RoomId, OrganizerName, Topic, Date, StartTime, EndTime, Status }`
`Status` to enum `ReservationStatus { Planned, Confirmed, Cancelled }`,
serializowany do JSON jako tekst (np. `"confirmed"`) dzięki
`JsonStringEnumConverter` skonfigurowanemu w `Program.cs`.

## Walidacja (Data Annotations)

Atrybuty na modelach, sprawdzane automatycznie przez `[ApiController]`
(przy błędach zwraca 400 z listą pól i komunikatów):

* `Name`, `BuildingCode` (Room) oraz `OrganizerName`, `Topic` (Reservation) —
  `[Required]` + `[StringLength]` (nie mogą być puste);
* `Capacity` — `[Range(1, int.MaxValue)]` (większe od zera);
* `EndTime > StartTime` — standardowe atrybuty nie porównują dwóch pól,
  dlatego regułę realizuje własny atrybut
  `Models/EndTimeAfterStartTimeAttribute` (pochodny `ValidationAttribute`,
  klasa oznaczona na `Reservation`). Błąd trafia do ModelState pod kluczem
  `EndTime`, więc w odpowiedzi 400 jest wskazane właściwe pole.

## Reguły biznesowe (gdzie i jak są weryfikowane)

1. **Rezerwacja tylko dla istniejącej sali** —
   `ReservationsController.ValidateBusinessRules` szuka sali po `RoomId`;
   brak → **404**. (Kontrola dla POST i PUT.)
2. **Rezerwacja tylko dla aktywnej sali** —
   `Room.IsActive == false` → **400 Bad Request** z komunikatem.
3. **Brak nakładania się rezerwacji tej samej sali w tym samym dniu** —
   wykrywanie kolizji (metoda `ValidateBusinessRules`):
   dwa przedziały `[start, end)` nakładają się, gdy
   `start1 < end2 && start2 < end1`. Porównywane są rezerwacje tej samej
   sali i tej samej daty, **pomijając anulowane** (`Cancelled`) — anulowana
   rezerwacja nie blokuje kalendarza. Przy aktualizacji (PUT) wykluczamy
   aktualizowany rekord (`excludeId`), aby nie "kolidował" sam ze sobą.
   Kolizja → **409 Conflict** z polem `conflictingReservationId`.
   Uwaga: stykanie się godzin (10:00–12:00 i 12:00–14:00) to **nie** kolizja.
4. **Usunięcie sali z przyszłymi rezerwacjami** — wybraliśmy wariant
   **409 Conflict** (pierwsza opcja z treści zadania): `DELETE /api/rooms/{id}`
   sprawdza, czy dla sali istnieją rezerwacje z datą >= dziś i statusem
   innym niż `Cancelled`; jeśli tak — 409 z listą konfliktujących id
   (`conflictingReservationIds`). Jeśli sala ma tylko rezerwacje przeszłe,
   jest usuwana razem z nimi (żaden rekord nie zostaje "osierocony").
   `DELETE` sali/rezerwacji, która nie istnieje → **404**.

## Organizacja projektu

```
cw5/
├── README.md                  — ten plik
├── TESTY.md                   — tabela wyników testów (metoda/URL/status)
├── tresc_zadania.md           — treść zadania
└── TrainingRoomsApi/
    ├── Program.cs             — AddControllers() + MapControllers(), JsonStringEnumConverter, OpenAPI
    ├── TrainingRoomsApi.http  — przykładowe zapytania (http client)
    ├── Controllers/
    │   ├── RoomsController.cs
    │   └── ReservationsController.cs
    ├── Data/
    │   └── AppData.cs         — statyczne listy (5 sal, 5 rezerwacji) + liczniki id
    └── Models/
        ├── Room.cs
        ├── Reservation.cs     — + enum ReservationStatus
        └── EndTimeAfterStartTimeAttribute.cs
```

## Uwagi implementacyjne

* `Program.cs` konfiguruje kontrolery przez `AddControllers()` i mapuje je
  przez `app.MapControllers()` — zgodnie z wymogiem.
* Kontrolery mają atrybuty `[ApiController]` i `[Route("api/[controller]")]`;
  każdy endpoint ma swój atrybut `[HttpGet]/[HttpPost]/[HttpPut]/[HttpDelete]`.
  Parametry z trasy mają dodatkowo constraint `{id:int}`.
* Identyfikatory nowych zasobów nadaje serwer (statyczne liczniki w
  `AppData`), bo nie ma bazy danych; w body klienci nie muszą podawać `id`.
* PUT to **pełna** aktualizacja — wszystkie pola nadpisujemy wartościami
  z body (nie ma częściowego PATCH).
* Walidacja Data Annotations + reguły biznesowe to dwa osobne etapy:
  najpierw ModelState (400 z listą błędów), potem reguły (404/400/409
  z komunikatem opisującym powód).
* Odpowiedzi błędów to proste obiekty JSON `{"error": "..."}` — wystarczające
  na tym etapie ćwiczenia.
