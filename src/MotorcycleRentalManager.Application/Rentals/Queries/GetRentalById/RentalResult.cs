namespace MotorcycleRentalManager.Application.Rentals.Queries.GetRentalById;

public record RentalResult(
    string Identifier,
    decimal DailyRate,
    string DeliveryDriverIdentifier,
    string MotorcycleIdentifier,
    DateOnly StartDate,
    DateOnly EndDate,
    DateOnly ExpectedEndDate,
    DateOnly? ReturnDate);
