# TrainingCenterApi

Aplikacja ASP.NET Core Web API do zarządzania salami i rezerwacjami w centrum szkoleniowym. Dane są przechowywane w pamięci aplikacji.

## Zakres zadania

Projekt zawiera:
- `RoomsController` do zarządzania salami,
- `ReservationsController` do zarządzania rezerwacjami,
- routing z użyciem `[ApiController]` i `[Route("api/[controller]")]`,
- model binding z route, query string i body,
- walidację danych przez Data Annotations,
- poprawne kody statusu HTTP,
- statyczne listy z danymi startowymi.

## Struktura projektu

- `Controllers/RoomsController.cs`
- `Controllers/ReservationsController.cs`
- `Models/Room.cs`
- `Models/Reservation.cs`
- `Data/InMemoryStore.cs`
- `Data/SeedData.cs`
- `Program.cs`

## Zaimplementowane reguły biznesowe

- nie można dodać rezerwacji dla nieistniejącej sali,
- nie można dodać rezerwacji dla sali nieaktywnej,
- rezerwacje tej samej sali nie mogą się nakładać czasowo tego samego dnia,
- nie można usunąć sali, jeśli ma powiązane rezerwacje.

## Przykładowe JSON-y

### POST /api/rooms

```json
{
  "name": "Lab 204",
  "buildingCode": "B",
  "floor": 2,
  "capacity": 24,
  "hasProjector": true,
  "isActive": true
}
```

### POST /api/reservations

```json
{
  "roomId": 2,
  "organizerName": "Anna Kowalska",
  "topic": "Warsztaty z HTTP i REST",
  "date": "2026-05-10",
  "startTime": "10:00:00",
  "endTime": "12:30:00",
  "status": "confirmed"
}
```

## Scenariusze do Postmana

1. `GET /api/rooms` – pobranie wszystkich sal.
2. `GET /api/rooms/2` – pobranie jednej sali.
3. `GET /api/rooms/building/B` – pobranie sal z budynku B.
4. `GET /api/rooms?minCapacity=20&hasProjector=true&activeOnly=true` – filtrowanie sal.
5. `POST /api/rooms` – dodanie nowej sali.
6. `PUT /api/rooms/2` – aktualizacja istniejącej sali.
7. `POST /api/reservations` – dodanie poprawnej rezerwacji.
8. `POST /api/reservations` z kolizją czasową – oczekiwany `409 Conflict`.
9. `DELETE /api/reservations/1` – usunięcie rezerwacji.
10. `GET /api/reservations/999` – oczekiwany `404 Not Found`.
11. `POST /api/reservations` dla nieaktywnej sali – oczekiwany `400 Bad Request`.
12. `DELETE /api/rooms/1` – oczekiwany `409 Conflict`, jeśli istnieją powiązane rezerwacje..
