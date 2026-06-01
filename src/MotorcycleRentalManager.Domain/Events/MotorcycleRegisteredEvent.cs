namespace MotorcycleRentalManager.Domain.Events;

public record MotorcycleRegisteredEvent(
    string Identifier,
    int Year,
    string Model,
    string LicensePlate);
