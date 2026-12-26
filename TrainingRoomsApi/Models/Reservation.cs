using System.ComponentModel.DataAnnotations;

namespace TrainingRoomsApi.Models;

/// <summary>
/// Model rezerwacji sali (warsztat, konsultacja itp.).
/// Atrybuty Data Annotations walidują dane przychodzące w body JSON.
/// Atrybut [EndTimeAfterStartTime] (własna klasa oparta na
/// ValidatableAttribute) realizuje regułę: EndTime > StartTime.
/// </summary>
[EndTimeAfterStartTime]
public class Reservation
{
    /// <summary>Identyfikator rezerwacji (przydzielany po stronie serwera).</summary>
    public int Id { get; set; }

    /// <summary>Identyfikator rezerwowanej sali.</summary>
    [Required(ErrorMessage = "Identyfikator sali (RoomId) nie może być pusty.")]
    public int RoomId { get; set; }

    /// <summary>Imię i nazwisko organizatora — wymagane, nie może być puste.</summary>
    [Required(ErrorMessage = "Imię i nazwisko organizatora (OrganizerName) nie może być puste.")]
    [StringLength(200, MinimumLength = 1, ErrorMessage = "Organizer (OrganizerName) musi mieć od 1 do 200 znaków.")]
    public string OrganizerName { get; set; } = string.Empty;

    /// <summary>Temat zajęć/rezerwacji — wymagany, nie może być pusty.</summary>
    [Required(ErrorMessage = "Temat (Topic) nie może być pusty.")]
    [StringLength(200, MinimumLength = 1, ErrorMessage = "Temat (Topic) musi mieć od 1 do 200 znaków.")]
    public string Topic { get; set; } = string.Empty;

    /// <summary>Data rezerwacji (rok-miesiąc-dzień).</summary>
    [Required(ErrorMessage = "Data rezerwacji (Date) nie może być pusta.")]
    public DateTime Date { get; set; }

    /// <summary>Godzina rozpoczęcia.</summary>
    public TimeSpan StartTime { get; set; }

    /// <summary>Godzina zakończenia — musi być późniejsza niż StartTime.</summary>
    public TimeSpan EndTime { get; set; }

    /// <summary>Status rezerwacji: planned, confirmed lub cancelled.</summary>
    [Required(ErrorMessage = "Status (Status) nie może być pusty.")]
    public ReservationStatus Status { get; set; }
}

/// <summary>
/// Status rezerwacji. W JSON serializowany jako tekst
/// (np. "confirmed") dzięki JsonStringEnumConverterowi z Program.cs.
/// </summary>
public enum ReservationStatus
{
    /// <summary>Zaplanowana.</summary>
    Planned = 0,

    /// <summary>Potwierdzona.</summary>
    Confirmed = 1,

    /// <summary>Anulowana.</summary>
    Cancelled = 2
}
