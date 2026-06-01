using MediatR;
using MotorcycleRentalManager.Domain.Exceptions;
using MotorcycleRentalManager.Domain.Interfaces.Repositories;
using MotorcycleRentalManager.Domain.Interfaces.Services;

namespace MotorcycleRentalManager.Application.DeliveryDrivers.Commands.UpdateDriverLicense;

public class UpdateDriverLicenseCommandHandler(
    IDeliveryDriverRepository driverRepository,
    IStorageService storageService) : IRequestHandler<UpdateDriverLicenseCommand>
{
    private static readonly HashSet<string> AllowedContentTypes = ["image/png", "image/bmp"];

    public async Task Handle(UpdateDriverLicenseCommand request, CancellationToken ct)
    {
        if (!AllowedContentTypes.Contains(request.ContentType.ToLowerInvariant()))
            throw new DomainException("Only PNG and BMP files are allowed.");

        var driver = await driverRepository.GetByIdentifierAsync(request.DriverIdentifier, ct)
            ?? throw new NotFoundException("Delivery driver not found.");

        var imageUrl = await storageService.UploadAsync(request.FileName, request.ImageStream, request.ContentType, ct);

        driver.UpdateDriverLicenseImage(imageUrl);
        await driverRepository.UpdateAsync(driver, ct);
    }
}
