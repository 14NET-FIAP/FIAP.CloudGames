using FIAP.CloudGames.Domain.Services;

namespace FIAP.CloudGames.API.Middlewares;

/// <summary>Formato padrão das respostas de erro.</summary>
public class ErrorResult : Result
{
    /// <summary>Identificador da requisição nos logs. Não é enviado nas falhas de regra de negócio.</summary>
    /// <example>4bf92f3577b34da6a3ce929d0e0e4736</example>
    public string TraceId { get; set; } = string.Empty;

    public static ErrorResult Failure(string errorMessage, string traceId) =>
        new ErrorResult { IsSuccess = false, Message = errorMessage, TraceId = traceId };
}
