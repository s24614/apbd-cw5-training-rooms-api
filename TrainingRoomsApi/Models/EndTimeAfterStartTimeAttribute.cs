using System.ComponentModel.DataAnnotations;

namespace TrainingRoomsApi.Models;

/// <summary>
/// Walidacja pola krzyżowego (cross-field): EndTime musi być późniejsze
/// niż StartTime w modelu Reservation.
///
/// Standardowe atrybuty (Required, Range itp.) sprawdzają pojedyncze pole,
/// dlatego porównanie dwóch pól realizujemy klasą pochodną
/// ValidationAttribute z własną metodą IsValid(value, context).
/// To wciąż mechanizm Data Annotations — błąd trafia do ModelState,
/// a [ApiController] zwraca 400 Bad Request.
/// </summary>
[AttributeUsage(AttributeTargets.Class)]
public sealed class EndTimeAfterStartTimeAttribute : ValidationAttribute
{
    /// <summary>
    /// Sprawdza spójność godzin na całej rezerwacji:
    /// EndTime musi być późniejsze niż StartTime.
    /// </summary>
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        // Walidacja klasy dostaje w `value` cały walidowany obiekt (Reservation).
        if (value is not Reservation r)
        {
            return ValidationResult.Success;
        }

        if (r.EndTime <= r.StartTime)
        {
            return new ValidationResult(
                FormatErrorMessage(validationContext.DisplayName),
                new[] { nameof(Reservation.EndTime) });
        }

        return ValidationResult.Success;
    }

    /// <summary>
    /// Komunikat o błędzie zapisywany do ModelState (i zwracany klientowi).
    /// </summary>
    public override string FormatErrorMessage(string name) =>
        "Godzina zakończenia (EndTime) musi być późniejsza niż godzina rozpoczęcia (StartTime).";
}
