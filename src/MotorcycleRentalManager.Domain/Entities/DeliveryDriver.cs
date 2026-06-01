using MotorcycleRentalManager.Domain.Enums;
using MotorcycleRentalManager.Domain.Exceptions;

namespace MotorcycleRentalManager.Domain.Entities;

public class DeliveryDriver
{
    public Guid Id { get; private set; }
    public string Identifier { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string Cnpj { get; private set; } = string.Empty;
    public DateOnly BirthDate { get; private set; }
    public string DriverLicenseNumber { get; private set; } = string.Empty;
    public DriverLicenseType DriverLicenseType { get; private set; }
    public string? DriverLicenseImageUrl { get; private set; }

    private DeliveryDriver() { }

    public static DeliveryDriver Create(
        string identifier,
        string name,
        string cnpj,
        DateOnly birthDate,
        string driverLicenseNumber,
        DriverLicenseType driverLicenseType)
    {
        if (string.IsNullOrWhiteSpace(identifier)) throw new DomainException("Identifier is required.");
        if (string.IsNullOrWhiteSpace(name)) throw new DomainException("Name is required.");
        if (string.IsNullOrWhiteSpace(cnpj)) throw new DomainException("CNPJ is required.");
        if (string.IsNullOrWhiteSpace(driverLicenseNumber)) throw new DomainException("Driver license number is required.");

        return new DeliveryDriver
        {
            Id = Guid.NewGuid(),
            Identifier = identifier,
            Name = name,
            Cnpj = cnpj,
            BirthDate = birthDate,
            DriverLicenseNumber = driverLicenseNumber,
            DriverLicenseType = driverLicenseType
        };
    }

    public bool IsEligibleToRent() =>
        DriverLicenseType == DriverLicenseType.A || DriverLicenseType == DriverLicenseType.AB;

    public void UpdateDriverLicenseImage(string imageUrl)
    {
        if (string.IsNullOrWhiteSpace(imageUrl)) throw new DomainException("Image URL is required.");
        DriverLicenseImageUrl = imageUrl;
    }
}
