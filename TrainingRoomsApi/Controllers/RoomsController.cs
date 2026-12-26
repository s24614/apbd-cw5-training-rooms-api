using Microsoft.AspNetCore.Mvc;
using TrainingRoomsApi.Data;
using TrainingRoomsApi.Models;

namespace TrainingRoomsApi.Controllers;

/// <summary>
/// Kontroler sal dydaktycznych: api/rooms.
/// Dane trzymane są w statycznych listach w pamięci (patrz klasa AppData).
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{
    /// <summary>
    /// GET /api/rooms
    /// GET /api/rooms?minCapacity=20&amp;hasProjector=true&amp;activeOnly=true
    ///
    /// Zwraca wszystkie sale, opcjonalnie przefiltrowane parametrami
    /// zapytania (query string). Każdy parametr jest opcjonalny —
    /// gdy żaden nie zostanie podany, zwracana jest pełna lista sal.
    /// </summary>
    [HttpGet]
    public ActionResult<IEnumerable<Room>> GetRooms(
        [FromQuery] int? minCapacity = null,
        [FromQuery] bool? hasProjector = null,
        [FromQuery] bool? activeOnly = null)
    {
        var rooms = AppData.Rooms.AsEnumerable();

        // Filtry z query stringa — stosujemy tylko te, które podał klient.
        if (minCapacity is not null)
        {
            rooms = rooms.Where(r => r.Capacity >= minCapacity.Value);
        }

        if (hasProjector is not null)
        {
            rooms = rooms.Where(r => r.HasProjector == hasProjector.Value);
        }

        if (activeOnly is true)
        {
            rooms = rooms.Where(r => r.IsActive);
        }

        return Ok(rooms);
    }

    /// <summary>
    /// GET /api/rooms/{id}
    ///
    /// Zwraca pojedynczą salę po identyfikatorze.
    /// Parametr id pobierany jest z trasy żądania (route).
    /// </summary>
    [HttpGet("{id:int}")]
    public ActionResult<Room> GetRoom(int id)
    {
        var room = AppData.Rooms.FirstOrDefault(r => r.Id == id);
        if (room is null)
        {
            // Nieistniejąca sala — zwracamy 404, a nie 200 z pustą wartością.
            return NotFound(new { error = $"Sala o identyfikatorze {id} nie istnieje." });
        }

        return Ok(room);
    }

    /// <summary>
    /// GET /api/rooms/building/{buildingCode}
    ///
    /// Zwraca sale z wybranego budynku.
    /// Parametr buildingCode pobierany jest z trasy żądania (route).
    /// Porównanie kodu budynku jest niezależne od wielkości liter.
    /// </summary>
    [HttpGet("building/{buildingCode}")]
    public ActionResult<IEnumerable<Room>> GetRoomsByBuilding(string buildingCode)
    {
        var rooms = AppData.Rooms
            .Where(r => string.Equals(r.BuildingCode, buildingCode, StringComparison.OrdinalIgnoreCase));

        return Ok(rooms);
    }

    /// <summary>
    /// POST /api/rooms
    ///
    /// Dodaje nową salę — dane obiektu przychodzą w ciele żądania (body)
    /// w formacie JSON. Walidację pól (Required, Range, StringLength)
    /// wykonują atrybuty Data Annotations na modelu Room.
    /// Po pomyślnym utworzeniu zwracamy 201 Created z nagłówkiem Location
    /// (CreatedAtAction wskazuje na GET /api/rooms/{id}).
    /// </summary>
    [HttpPost]
    public ActionResult<Room> CreateRoom(Room room)
    {
        // Identyfikator przydzielamy sami, bo nie ma bazy danych.
        room.Id = AppData.NextRoomId++;
        AppData.Rooms.Add(room);

        return CreatedAtAction(nameof(GetRoom), new { id = room.Id }, room);
    }

    /// <summary>
    /// PUT /api/rooms/{id}
    ///
    /// Pełna aktualizacja danych sali — wszystkie pola nadpisujemy
    /// wartościami z ciała żądania (body JSON).
    /// </summary>
    [HttpPut("{id:int}")]
    public ActionResult<Room> UpdateRoom(int id, Room room)
    {
        var existing = AppData.Rooms.FirstOrDefault(r => r.Id == id);
        if (existing is null)
        {
            return NotFound(new { error = $"Sala o identyfikatorze {id} nie istnieje." });
        }

        // Pełna aktualizacja (nie częściowa): nadpisujemy wszystkie pola.
        existing.Name = room.Name;
        existing.BuildingCode = room.BuildingCode;
        existing.Floor = room.Floor;
        existing.Capacity = room.Capacity;
        existing.HasProjector = room.HasProjector;
        existing.IsActive = room.IsActive;

        return Ok(existing);
    }

    /// <summary>
    /// DELETE /api/rooms/{id}
    ///
    /// Usuwa salę. Zgodnie z wybraną regułą biznesową sala, która ma
    /// przyszłe (nieanulowane) rezerwacje, nie może zostać usunięta —
    /// zwracamy wtedy 409 Conflict. Po usunięciu zwracamy 204 No Content.
    /// </summary>
    [HttpDelete("{id:int}")]
    public IActionResult DeleteRoom(int id)
    {
        var room = AppData.Rooms.FirstOrDefault(r => r.Id == id);
        if (room is null)
        {
            return NotFound(new { error = $"Sala o identyfikatorze {id} nie istnieje." });
        }

        // Reguła biznesowa: nie usuwamy sali z przyszłymi rezerwacjami
        // (rezerwacje anulowane nie blokują usuwania).
        var upcomingReservations = AppData.Reservations
            .Where(r => r.RoomId == id
                        && r.Date.Date >= DateTime.Today
                        && r.Status != ReservationStatus.Cancelled)
            .ToList();

        if (upcomingReservations.Count > 0)
        {
            return Conflict(new
            {
                error = "Nie można usunąć sali, ponieważ ma przyszłe rezerwacje.",
                conflictingReservationIds = upcomingReservations.Select(r => r.Id)
            });
        }

        // Razem z salą usuwamy ewentualne (przeszłe) rezerwacje tej sali,
        // żeby nie zostawały osierocone rekordy wskazujące na nieistniejącą salę.
        AppData.Reservations.RemoveAll(r => r.RoomId == id);
        AppData.Rooms.Remove(room);

        return NoContent();
    }
}
