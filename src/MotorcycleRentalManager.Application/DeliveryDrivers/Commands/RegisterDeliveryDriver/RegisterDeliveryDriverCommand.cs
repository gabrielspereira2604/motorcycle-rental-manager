using MediatR;
using MotorcycleRentalManager.Domain.Enums;

namespace MotorcycleRentalManager.Application.DeliveryDrivers.Commands.RegisterDeliveryDriver;

public record RegisterDeliveryDriverCommand(
    string Identifier,
    string Name,
    string Cnpj,
    DateOnly BirthDate,
    string DriverLicenseNumber,
    DriverLicenseType DriverLicenseType,
    string? DriverLicenseImageBase64) : IRequest;
