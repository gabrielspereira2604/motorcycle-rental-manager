using System.Text.Json.Serialization;

namespace MotorcycleRentalManager.Api.Responses;

public record MotorcycleResponse(
    [property: JsonPropertyName("identificador")] string Identificador,
    [property: JsonPropertyName("ano")] int Ano,
    [property: JsonPropertyName("modelo")] string Modelo,
    [property: JsonPropertyName("placa")] string Placa);
