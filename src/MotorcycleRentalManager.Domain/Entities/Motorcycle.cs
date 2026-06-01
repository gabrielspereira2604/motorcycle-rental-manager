using MotorcycleRentalManager.Domain.Exceptions;

namespace MotorcycleRentalManager.Domain.Entities;

public class Motorcycle
{
    public Guid Id { get; private set; }
    public string Identifier { get; private set; } = string.Empty;
    public int Year { get; private set; }
    public string Model { get; private set; } = string.Empty;
    public string LicensePlate { get; private set; } = string.Empty;

    private Motorcycle() { }

    public static Motorcycle Create(string identifier, int year, string model, string licensePlate)
    {
        if (string.IsNullOrWhiteSpace(identifier)) throw new DomainException("Identifier is required.");
        if (year <= 0) throw new DomainException("Year must be a positive number.");
        if (string.IsNullOrWhiteSpace(model)) throw new DomainException("Model is required.");
        if (string.IsNullOrWhiteSpace(licensePlate)) throw new DomainException("License plate is required.");

        return new Motorcycle
        {
            Id = Guid.NewGuid(),
            Identifier = identifier,
            Year = year,
            Model = model,
            LicensePlate = licensePlate.ToUpperInvariant()
        };
    }

    public void UpdateLicensePlate(string licensePlate)
    {
        if (string.IsNullOrWhiteSpace(licensePlate)) throw new DomainException("License plate is required.");
        LicensePlate = licensePlate.ToUpperInvariant();
    }
}
