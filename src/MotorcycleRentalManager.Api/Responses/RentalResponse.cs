using System.Text.Json.Serialization;

namespace MotorcycleRentalManager.Api.Responses;

public record RentalResponse(
    [property: JsonPropertyName("identificador")] string Identificador,
    [property: JsonPropertyName("valor_diaria")] decimal ValorDiaria,
    [property: JsonPropertyName("entregador_id")] string EntregadorId,
    [property: JsonPropertyName("moto_id")] string MotoId,
    [property: JsonPropertyName("data_inicio")] DateOnly DataInicio,
    [property: JsonPropertyName("data_termino")] DateOnly DataTermino,
    [property: JsonPropertyName("data_previsao_termino")] DateOnly DataPrevisaoTermino,
    [property: JsonPropertyName("data_devolucao")] DateOnly? DataDevolucao);
