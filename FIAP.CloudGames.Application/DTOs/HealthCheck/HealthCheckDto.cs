namespace FIAP.CloudGames.Application.DTOs.HealthCheck;

/// <summary>Situação atual da API.</summary>
/// <param name="Status" example="Healthy">Situação da API.</param>
/// <param name="Timestamp" example="2026-12-20T14:30:00Z">Data e hora da verificação, em UTC.</param>
/// <param name="Application" example="FIAP CloudGames">Nome da aplicação.</param>
/// <param name="ApiVersion" example="1.0.0">Versão da API.</param>
public record HealthCheckDto(
    string Status,
    DateTime Timestamp,
    string Application,
    string ApiVersion);
