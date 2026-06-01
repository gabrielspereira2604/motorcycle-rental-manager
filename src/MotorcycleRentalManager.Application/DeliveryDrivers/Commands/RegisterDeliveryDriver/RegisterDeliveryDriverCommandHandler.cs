using MediatR;
using MotorcycleRentalManager.Domain.Entities;
using MotorcycleRentalManager.Domain.Exceptions;
using MotorcycleRentalManager.Domain.Interfaces.Repositories;
using MotorcycleRentalManager.Domain.Interfaces.Services;

namespace MotorcycleRentalManager.Application.DeliveryDrivers.Commands.RegisterDeliveryDriver;

public class RegisterDeliveryDriverCommandHandler(
    IDeliveryDriverRepository driverRepository,
    IStorageService storageService) : IRequestHandler<RegisterDeliveryDriverCommand>
{
    public async Task Handle(RegisterDeliveryDriverCommand request, CancellationToken ct)
    {
        if (await driverRepository.ExistsByCnpjAsync(request.Cnpj, ct))
            throw new DomainException("CNPJ already registered.");

        if (await driverRepository.ExistsByDriverLicenseNumberAsync(request.DriverLicenseNumber, ct))
            throw new DomainException("Driver license number already registered.");

        var driver = DeliveryDriver.Create(
            request.Identifier,
            request.Name,
            request.Cnpj,
            request.BirthDate,
            request.DriverLicenseNumber,
            request.DriverLicenseType);

        if (!string.IsNullOrWhiteSpace(request.DriverLicenseImageBase64))
        {
            var imageUrl = await UploadLicenseImageAsync(request.Identifier, request.DriverLicenseImageBase64, ct);
            driver.UpdateDriverLicenseImage(imageUrl);
        }

        await driverRepository.AddAsync(driver, ct);
    }

    private async Task<string> UploadLicenseImageAsync(string identifier, string base64Image, CancellationToken ct)
    {
        var imageBytes = Convert.FromBase64String(base64Image);
        var contentType = DetectContentType(imageBytes);
        var extension = contentType == "image/png" ? "png" : "bmp";
        var fileName = $"{identifier}-cnh.{extension}";

        using var stream = new MemoryStream(imageBytes);
        return await storageService.UploadAsync(fileName, stream, contentType, ct);
    }

    private static string DetectContentType(byte[] bytes)
    {
        if (bytes.Length >= 8 &&
            bytes[0] == 0x89 && bytes[1] == 0x50 && bytes[2] == 0x4E && bytes[3] == 0x47)
            return "image/png";

        return "image/bmp";
    }
}
