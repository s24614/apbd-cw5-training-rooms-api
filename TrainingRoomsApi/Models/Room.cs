using System.ComponentModel.DataAnnotations;

namespace TrainingRoomsApi.Models;

/// <summary>
/// Model sali dydaktycznej w centrum szkoleniowym.
/// Atrybuty Data Annotations służą do walidacji danych
/// przychodzących w ciele żądania (body JSON).
/// </summary>
public class Room
{
    /// <summary>Identyfikator sali (przydzielany po stronie serwera).</summary>
    public int Id { get; set; }

    /// <summary>Nazwa sali — wymagana, nie może być pusta.</summary>
    [Required(ErrorMessage = "Nazwa sali (Name) nie może być pusta.")]
    [StringLength(100, MinimumLength = 1, ErrorMessage = "Nazwa sali (Name) musi mieć od 1 do 100 znaków.")]
    public string Name { get; set; } = string.Empty;

    /// <summary>Kod budynku, np. "A" — wymagany, nie może być pusty.</summary>
    [Required(ErrorMessage = "Kod budynku (BuildingCode) nie może być pusty.")]
    [StringLength(10, MinimumLength = 1, ErrorMessage = "Kod budynku (BuildingCode) musi mieć od 1 do 10 znaków.")]
    public string BuildingCode { get; set; } = string.Empty;

    /// <summary>Numer piętra, na którym znajduje się sala.</summary>
    [Range(0, 20, ErrorMessage = "Numer piętra (Floor) musi mieścić się w zakresie od 0 do 20.")]
    public int Floor { get; set; }

    /// <summary>Maksymalna liczba uczestników — musi być większa od zera.</summary>
    [Range(1, int.MaxValue, ErrorMessage = "Pojemność (Capacity) musi być większa od zera.")]
    public int Capacity { get; set; }

    /// <summary>Informuje, czy sala jest wyposażona w projektor.</summary>
    public bool HasProjector { get; set; }

    /// <summary>Informuje, czy sala jest aktywna (dostępna do rezerwacji).</summary>
    public bool IsActive { get; set; }
}
