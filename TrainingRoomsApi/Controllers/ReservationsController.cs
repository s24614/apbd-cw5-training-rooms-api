using Microsoft.AspNetCore.Mvc;
using TrainingRoomsApi.Data;
using TrainingRoomsApi.Models;

namespace TrainingRoomsApi.Controllers;

/// <summary>
/// Kontroler rezerwacji sal: api/reservations.
/// Dane trzymane są w statycznych listach w pamięci (patrz klasa AppData).
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{
    /// <summary>
    /// GET /api/reservations
    /// GET /api/reservations?date=2026-05-10&amp;status=confirmed&amp;roomId=2
    ///
    /// Zwraca wszystkie rezerwacje, opcjonalnie przefiltrowane parametrami
    /// zapytania (query string): datą, statusem i/lub identyfikatorem sali.
    /// Każdy parametr jest opcjonalny.
    /// </summary>
    [HttpGet]
    public ActionResult<IEnumerable<Reservation>> GetReservations(
        [FromQuery] DateTime? date = null,
        [FromQuery] ReservationStatus? status = null,
        [FromQuery] int? roomId = null)
    {
        var reservations = AppData.Reservations.AsEnumerable();

        // Filtry z query stringa — stosujemy tylko te, które podał klient.
        if (date is not null)
        {
            // Porównujemy same daty (bez części godzinowej),
            // więc ?date=2026-05-10 dopasuje rezerwacje z tego dnia.
            reservations = reservations.Where(r => r.Date.Date == date.Value.Date);
        }

        if (status is not null)
        {
            reservations = reservations.Where(r => r.Status == status.Value);
        }

        if (roomId is not null)
        {
            reservations = reservations.Where(r => r.RoomId == roomId.Value);
        }

        return Ok(reservations);
    }

    /// <summary>
    /// GET /api/reservations/{id}
    ///
    /// Zwraca pojedynczą rezerwację po identyfikatorze
    /// (parametr id pobierany z trasy żądania).
    /// </summary>
    [HttpGet("{id:int}")]
    public ActionResult<Reservation> GetReservation(int id)
    {
        var reservation = AppData.Reservations.FirstOrDefault(r => r.Id == id);
        if (reservation is null)
        {
            return NotFound(new { error = $"Rezerwacja o identyfikatorze {id} nie istnieje." });
        }

        return Ok(reservation);
    }

    /// <summary>
    /// POST /api/reservations
    ///
    /// Tworzy nową rezerwację — dane przychodzą w body JSON.
    /// Przed zapisem sprawdzamy reguły biznesowe:
    ///  - sala musi istnieć            (w przeciwnym razie 404),
    ///  - sala musi być aktywna        (w przeciwnym razie 400),
    ///  - nie może kolidować z inną, nieanulowaną rezerwacją tej samej
    ///    sali tego samego dnia        (w przeciwnym razie 409).
    /// </summary>
    [HttpPost]
    public ActionResult<Reservation> CreateReservation(Reservation reservation)
    {
        var businessError = ValidateBusinessRules(reservation, excludeId: null);
        if (businessError is not null)
        {
            return businessError;
        }

        reservation.Id = AppData.NextReservationId++;
        AppData.Reservations.Add(reservation);

        return CreatedAtAction(nameof(GetReservation), new { id = reservation.Id }, reservation);
    }

    /// <summary>
    /// PUT /api/reservations/{id}
    ///
    /// Pełna aktualizacja rezerwacji — wszystkie pola nadpisujemy
    /// wartościami z body JSON. Zaktualizowana rezerwacja przechodzi te
    /// same kontrole biznesowe co przy tworzeniu (przy sprawdzaniu
    /// kolizji wykluczamy samą aktualizowaną rezerwację).
    /// </summary>
    [HttpPut("{id:int}")]
    public ActionResult<Reservation> UpdateReservation(int id, Reservation reservation)
    {
        var existing = AppData.Reservations.FirstOrDefault(r => r.Id == id);
        if (existing is null)
        {
            return NotFound(new { error = $"Rezerwacja o identyfikatorze {id} nie istnieje." });
        }

        var businessError = ValidateBusinessRules(reservation, excludeId: id);
        if (businessError is not null)
        {
            return businessError;
        }

        existing.RoomId = reservation.RoomId;
        existing.OrganizerName = reservation.OrganizerName;
        existing.Topic = reservation.Topic;
        existing.Date = reservation.Date;
        existing.StartTime = reservation.StartTime;
        existing.EndTime = reservation.EndTime;
        existing.Status = reservation.Status;

        return Ok(existing);
    }

    /// <summary>
    /// DELETE /api/reservations/{id}
    ///
    /// Usuwa rezerwację. Po pomyślnym usunięciu zwracamy 204 No Content.
    /// </summary>
    [HttpDelete("{id:int}")]
    public IActionResult DeleteReservation(int id)
    {
        var reservation = AppData.Reservations.FirstOrDefault(r => r.Id == id);
        if (reservation is null)
        {
            return NotFound(new { error = $"Rezerwacja o identyfikatorze {id} nie istnieje." });
        }

        AppData.Reservations.Remove(reservation);

        return NoContent();
    }

    /// <summary>
    /// Sprawdza reguły biznesowe rezerwacji (dla operacji tworzenia i aktualizacji).
    ///
    /// Parametr excludeId podajemy przy aktualizacji, aby rezerwacja
    /// nie "kolidowała" sama ze sobą.
    ///
    /// Zwraca null, gdy rezerwacja jest poprawna biznesowo,
    /// w przeciwnym razie gotową odpowiedź HTTP (404 / 400 / 409).
    /// </summary>
    private static ActionResult? ValidateBusinessRules(Reservation reservation, int? excludeId)
    {
        // 1. Sala musi istnieć.
        var room = AppData.Rooms.FirstOrDefault(r => r.Id == reservation.RoomId);
        if (room is null)
        {
            return new NotFoundObjectResult(new
            {
                error = $"Nie można utworzyć rezerwacji — sala o identyfikatorze {reservation.RoomId} nie istnieje."
            });
        }

        // 2. Sala musi być aktywna (oznaczona jako dostępna do rezerwacji).
        if (!room.IsActive)
        {
            return new BadRequestObjectResult(new
            {
                error = $"Nie można utworzyć rezerwacji — sala '{room.Name}' ({room.BuildingCode}) jest oznaczona jako nieaktywna."
            });
        }

        // 3. Rezerwacja nie może kolidować czasowo z inną, nieanulowaną
        //    rezerwacją tej samej sali w tym samym dniu.
        //    Dwa przedziały godzinowe [start1, end1) i [start2, end2) nakładają się,
        //    gdy start1 < end2 ORAZ start2 < end1 (stykanie się w jednym
        //    momencie, np. 12:00-14:00 i 14:00-16:00, to NIE jest kolizja).
        var conflict = AppData.Reservations.FirstOrDefault(r =>
            r.Id != excludeId
            && r.RoomId == reservation.RoomId
            && r.Date.Date == reservation.Date.Date
            && r.Status != ReservationStatus.Cancelled
            && reservation.StartTime < r.EndTime
            && r.StartTime < reservation.EndTime);

        if (conflict is not null)
        {
            return new ConflictObjectResult(new
            {
                error = "Nie można utworzyć rezerwacji — koliduje z istniejącą rezerwacją tej samej sali w tym samym dniu.",
                conflictingReservationId = conflict.Id
            });
        }

        return null;
    }
}
