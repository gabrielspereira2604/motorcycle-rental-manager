using System.Text.Json.Serialization;

namespace MotorcycleRentalManager.Api.Requests;

public record ReturnMotorcycleRequest(
    [property: JsonPropertyName("data_devolucao")] DateTime DataDevolucao);
