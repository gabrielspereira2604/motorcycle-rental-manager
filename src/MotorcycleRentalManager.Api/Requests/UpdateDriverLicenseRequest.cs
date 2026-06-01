using System.Text.Json.Serialization;

namespace MotorcycleRentalManager.Api.Requests;

public record UpdateDriverLicenseRequest(
    [property: JsonPropertyName("imagem_cnh")] string ImagemCnh);
