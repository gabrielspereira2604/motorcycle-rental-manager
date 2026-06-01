namespace MotorcycleRentalManager.Application.Motorcycles.Queries.GetMotorcycles;

public record MotorcycleResult(
    string Identifier,
    int Year,
    string Model,
    string LicensePlate);
