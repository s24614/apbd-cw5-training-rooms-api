# TESTY — TrainingRoomsApi

Wyniki weryfikacji API (serwer: `http://localhost:5199`, uruchomiony
`dotnet run --no-launch-profile --urls http://localhost:5199`).
Testy wykonano za pomocą `curl.exe` (skrypt PowerShell) — dla każdego
scenariusza sprawdzono **kod statusu HTTP** oraz treść odpowiedzi.

Data testów: 2026-12-26. **Wynik końcowy: 26/26 PASS.**

## Tabela wyników

| # | Metoda | URL | Status oczekiwany | Status otrzymany | Wynik |
|---|--------|-----|:-----------------:|:----------------:|:-----:|
| 1 | GET | /api/rooms | 200 | 200 | PASS |
| 2 | GET | /api/rooms/1 | 200 | 200 | PASS |
| 3 | GET | /api/rooms/999 | 404 | 404 | PASS |
| 4 | GET | /api/rooms/building/A | 200 | 200 | PASS |
| 5 | GET | /api/rooms?minCapacity=20&hasProjector=true&activeOnly=true | 200 | 200 | PASS |
| 6 | POST | /api/rooms | 201 | 201 | PASS |
| 7 | GET | /api/rooms/6 | 200 | 200 | PASS |
| 8 | POST | /api/rooms | 400 | 400 | PASS |
| 9 | PUT | /api/rooms/6 | 200 | 200 | PASS |
| 10 | PUT | /api/rooms/999 | 404 | 404 | PASS |
| 11 | GET | /api/reservations | 200 | 200 | PASS |
| 12 | GET | /api/reservations/1 | 200 | 200 | PASS |
| 13 | GET | /api/reservations/999 | 404 | 404 | PASS |
| 14 | GET | /api/reservations?date=2026-12-28&status=confirmed&roomId=1 | 200 | 200 | PASS |
| 15 | POST | /api/reservations | 201 | 201 | PASS |
| 16 | POST | /api/reservations | 409 | 409 | PASS |
| 17 | POST | /api/reservations | 404 | 404 | PASS |
| 18 | POST | /api/reservations | 400 | 400 | PASS |
| 19 | POST | /api/reservations | 400 | 400 | PASS |
| 20 | PUT | /api/reservations/6 | 200 | 200 | PASS |
| 21 | DELETE | /api/reservations/6 | 204 | 204 | PASS |
| 22 | GET | /api/reservations/6 | 404 | 404 | PASS |
| 23 | DELETE | /api/reservations/999 | 404 | 404 | PASS |
| 24 | DELETE | /api/rooms/1 | 409 | 409 | PASS |
| 25 | DELETE | /api/rooms/5 | 204 | 204 | PASS |
| 26 | GET | /api/rooms/5 | 404 | 404 | PASS |

## Szczegóły scenariuszy

| # | Scenariusz | Body (skróconie) | Co sprawdziło test |
|---|-----------|------------------|-------------------|
| 1 | Pobranie wszystkich sal | — | lista 5 sal startowych, 200 OK |
| 2 | Sala po identyfikatorze (route) | — | `id` z trasy, 200 OK |
| 3 | Nieistniejąca sala | — | 404 (nie 200 z pustą wartością) |
| 4 | Sale budynku `A` (route) | — | `buildingCode` z trasy; zwrócone sale 1 i 4 |
| 5 | Filtry query string | `minCapacity=20&hasProjector=true&activeOnly=true` | łącznie spełnione kryteria: pojemność ≥ 20, projektor, aktywna |
| 6 | Dodanie sali (przykład z treści zadania) | `{"name":"Lab 204","buildingCode":"B","floor":2,"capacity":24,"hasProjector":true,"isActive":true}` | 201 Created + nagłówek `Location: /api/rooms/6` (CreatedAtAction), id nadane przez serwer |
| 7 | Pobranie nowo dodanej sali | — | zapis w pamięci działa |
| 8 | Walidacja POST sali | `name=""`, `capacity=0` | 400 — Required/Range z Data Annotations w treści odpowiedzi |
| 9 | Pełna aktualizacja sali (PUT) | `{"id":6,"name":"Lab 205",...}` | 200 OK, wszystkie pola nadpisane |
| 10 | PUT nieistniejącej sali | — | 404 |
| 11 | Pobranie wszystkich rezerwacji | — | lista 5 rezerwacji startowych |
| 12 | Rezerwacja po identyfikatorze | — | 200 OK |
| 13 | Nieistniejąca rezerwacja | — | 404 |
| 14 | Filtry query string | `date=2026-12-28&status=confirmed&roomId=1` | tylko rezerwacja id=1 (pozostałe z 28.12 nie są `confirmed` albo inna sala) |
| 15 | Dodanie poprawnej rezerwacji (przykład z treści zadania) | `{"roomId":2,"organizerName":"Anna Kowalska","topic":"Warsztaty z HTTP i REST","date":"2026-05-10","startTime":"10:00:00","endTime":"12:30:00","status":"confirmed"}` | 201 Created + `Location: /api/reservations/6` |
| 16 | Rezerwacja kolidująca | sala 1, 2026-12-28, 11:00–13:00 (istnieje 10:00–12:30) | 409 Conflict + `conflictingReservationId: 1` |
| 17 | Rezerwacja dla nieistniejącej sali | `roomId=99` | 404 |
| 18 | Rezerwacja dla nieaktywnej sali | `roomId=4` (Sala D4, `isActive=false`) | 400 Bad Request |
| 19 | Walidacja godzin | `startTime=12:00:00`, `endTime=10:00:00` | 400 — walidacja krzyżowa EndTime > StartTime |
| 20 | Pełna aktualizacja rezerwacji (PUT) | przeniesienie rezerwacji 6 do sali 5, 13:00–14:30 | 200 OK (kontrole biznesowe też dla PUT) |
| 21 | Usunięcie rezerwacji | — | 204 No Content |
| 22 | Odczyt usuniętej rezerwacji | — | 404 |
| 23 | Usunięcie nieistniejącej rezerwacji | — | 404 |
| 24 | Usunięcie sali z przyszłymi rezerwacjami | sala 1 (rezerwacje 1 i 2 na 2026-12-28) | 409 Conflict + lista konfliktujących id |
| 25 | Usunięcie sali bez rezerwacji | sala 5 | 204 No Content |
| 26 | Odczyt usuniętej sali | — | 404 |

## Uwagi

* Testy odczytów (1–5, 11–14) wykonano na świeżo uruchomionej aplikacji,
  więc dane startowe były nietknięte.
* Testy mutacyjne (6–10, 15–26) zmieniają stan aplikacji **w pamięci**
  (sala 5 została usunięta w teście 25, sala 6 i rezerwacja 6 utworzone
  wcześniej w teście). Po restarcie aplikacji stan wraca do wartości
  startowych.
* Walidacja 400 (testy 8, 19) korzysta z domyślnego mechanizmu
  `[ApiController]` — w treści odpowiedzi jest lista pól z błędami
  (np. `"errors":{"Name":[...],"Capacity":[...]}` / `"errors":{"EndTime":[...]}`).
* Rezerwacje stykające się godzinami (np. 10:00–12:00 i 12:00–14:00)
  **nie** są kolizją — kolizją jest tylko prawdziwe nachodzenie przedziałów.
