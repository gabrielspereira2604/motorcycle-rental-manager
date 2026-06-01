using System.Text.Json.Serialization;

namespace MotorcycleRentalManager.Api.Responses;

public record MessageResponse(
    [property: JsonPropertyName("mensagem")] string Mensagem);
