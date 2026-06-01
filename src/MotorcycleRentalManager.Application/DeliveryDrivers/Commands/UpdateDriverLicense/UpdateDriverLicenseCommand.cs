using MediatR;

namespace MotorcycleRentalManager.Application.DeliveryDrivers.Commands.UpdateDriverLicense;

public record UpdateDriverLicenseCommand(
    string DriverIdentifier,
    Stream ImageStream,
    string ContentType,
    string FileName) : IRequest;
