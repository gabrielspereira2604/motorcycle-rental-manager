using MediatR;
using Microsoft.AspNetCore.Mvc;
using MotorcycleRentalManager.Api.Requests;
using MotorcycleRentalManager.Api.Responses;
using MotorcycleRentalManager.Application.DeliveryDrivers.Commands.RegisterDeliveryDriver;
using MotorcycleRentalManager.Application.DeliveryDrivers.Commands.UpdateDriverLicense;
using MotorcycleRentalManager.Domain.Enums;
using MotorcycleRentalManager.Domain.Exceptions;

namespace MotorcycleRentalManager.Api.Controllers;

[ApiController]
[Route("entregadores")]
public class DeliveryDriversController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(MessageResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register([FromBody] RegisterDeliveryDriverRequest request, CancellationToken ct)
    {
        var licenseType = ParseLicenseType(request.TipoCnh);

        await mediator.Send(new RegisterDeliveryDriverCommand(
            request.Identificador,
            request.Nome,
            request.Cnpj,
            DateOnly.FromDateTime(request.DataNascimento),
            request.NumeroCnh,
            licenseType,
            request.ImagemCnh), ct);

        return Created();
    }

    [HttpPost("{id}/cnh")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(MessageResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateLicense(string id, [FromBody] UpdateDriverLicenseRequest request, CancellationToken ct)
    {
        var imageBytes = Convert.FromBase64String(request.ImagemCnh);
        var contentType = DetectContentType(imageBytes);
        var extension = contentType == "image/png" ? "png" : "bmp";
        var fileName = $"{id}-cnh.{extension}";

        using var stream = new MemoryStream(imageBytes);

        await mediator.Send(new UpdateDriverLicenseCommand(id, stream, contentType, fileName), ct);

        return Created();
    }

    private static DriverLicenseType ParseLicenseType(string tipoCnh) =>
        tipoCnh?.ToUpperInvariant() switch
        {
            "A"   => DriverLicenseType.A,
            "B"   => DriverLicenseType.B,
            "A+B" => DriverLicenseType.AB,
            _     => throw new DomainException($"Invalid driver license type: '{tipoCnh}'. Valid values: A, B, A+B.")
        };

    private static string DetectContentType(byte[] bytes)
    {
        if (bytes.Length >= 4 &&
            bytes[0] == 0x89 && bytes[1] == 0x50 && bytes[2] == 0x4E && bytes[3] == 0x47)
            return "image/png";

        return "image/bmp";
    }
}
