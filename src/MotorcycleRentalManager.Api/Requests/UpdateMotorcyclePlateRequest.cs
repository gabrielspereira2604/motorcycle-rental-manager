using System.Text.Json.Serialization;

namespace MotorcycleRentalManager.Api.Requests;

public record UpdateMotorcyclePlateRequest(
    [property: JsonPropertyName("placa")] string Placa);
