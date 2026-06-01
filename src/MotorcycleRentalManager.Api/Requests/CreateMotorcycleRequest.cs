using System.Text.Json.Serialization;

namespace MotorcycleRentalManager.Api.Requests;

public record CreateMotorcycleRequest(
    [property: JsonPropertyName("identificador")] string Identificador,
    [property: JsonPropertyName("ano")] int Ano,
    [property: JsonPropertyName("modelo")] string Modelo,
    [property: JsonPropertyName("placa")] string Placa);
