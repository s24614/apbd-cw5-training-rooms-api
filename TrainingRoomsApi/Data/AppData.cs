using TrainingRoomsApi.Models;

namespace TrainingRoomsApi.Data;

/// <summary>
/// Prosta klasa pomocnicza przechowująca dane aplikacji W PAMIĘCI.
/// Zamiast bazy danych używamy statycznych list inicjalizowanych
/// przy starcie programu — dane są dostępne od razu po uruchomieniu.
///
/// UWAGA: dane w pamięci są ulotne — po restarcie aplikacji
/// wracają do stanu startowego (5 sal i 5 rezerwacji).
/// </summary>
public static class AppData
{
    /// <summary>Lista sal — dane startowe (5 sal).</summary>
    public static List<Room> Rooms { get; } =
    [
        new Room { Id = 1, Name = "Sala A1", BuildingCode = "A", Floor = 1, Capacity = 30, HasProjector = true,  IsActive = true },
        new Room { Id = 2, Name = "Sala B2", BuildingCode = "B", Floor = 2, Capacity = 12, HasProjector = false, IsActive = true },
        new Room { Id = 3, Name = "Sala C3", BuildingCode = "C", Floor = 3, Capacity = 50, HasProjector = true,  IsActive = true },
        new Room { Id = 4, Name = "Sala D4", BuildingCode = "A", Floor = 4, Capacity = 8,  HasProjector = false, IsActive = false },
        new Room { Id = 5, Name = "Sala E5", BuildingCode = "C", Floor = 1, Capacity = 20, HasProjector = true,  IsActive = true }
    ];

    /// <summary>Lista rezerwacji — dane startowe (5 rezerwacji).</summary>
    public static List<Reservation> Reservations { get; } =
    [
        new Reservation
        {
            Id = 1, RoomId = 1, OrganizerName = "Anna Kowalska",
            Topic = "Warsztaty z HTTP i REST",
            Date = new DateTime(2026, 12, 28), StartTime = new TimeSpan(10, 0, 0),
            EndTime = new TimeSpan(12, 30, 0), Status = ReservationStatus.Confirmed
        },
        new Reservation
        {
            Id = 2, RoomId = 1, OrganizerName = "Piotr Nowak",
            Topic = "Wstęp do ASP.NET Core",
            Date = new DateTime(2026, 12, 28), StartTime = new TimeSpan(14, 0, 0),
            EndTime = new TimeSpan(16, 0, 0), Status = ReservationStatus.Planned
        },
        new Reservation
        {
            Id = 3, RoomId = 2, OrganizerName = "Maria Wisniewska",
            Topic = "SQL Server — podstawy",
            Date = new DateTime(2026, 12, 27), StartTime = new TimeSpan(9, 0, 0),
            EndTime = new TimeSpan(11, 0, 0), Status = ReservationStatus.Confirmed
        },
        new Reservation
        {
            Id = 4, RoomId = 3, OrganizerName = "Tomasz Zielinski",
            Topic = "Retrospektywa sprintu",
            Date = new DateTime(2026, 12, 20), StartTime = new TimeSpan(13, 0, 0),
            EndTime = new TimeSpan(14, 0, 0), Status = ReservationStatus.Cancelled
        },
        new Reservation
        {
            Id = 5, RoomId = 3, OrganizerName = "Katarzyna Lewandowska",
            Topic = "Architektura aplikacji webowych",
            Date = new DateTime(2026, 12, 29), StartTime = new TimeSpan(9, 30, 0),
            EndTime = new TimeSpan(12, 0, 0), Status = ReservationStatus.Planned
        }
    ];

    /// <summary>Następny wolny identyfikator sali (licznik, bo nie ma bazy danych).</summary>
    public static int NextRoomId { get; set; } = 6;

    /// <summary>Następny wolny identyfikator rezerwacji (licznik, bo nie ma bazy danych).</summary>
    public static int NextReservationId { get; set; } = 6;
}
