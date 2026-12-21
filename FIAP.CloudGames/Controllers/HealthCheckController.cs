using FIAP.CloudGames.Application.DTOs.HealthCheck;
using Microsoft.AspNetCore.Mvc;

namespace FIAP.CloudGames.API.Controllers;

/// <summary>Monitoramento da API.</summary>
[ApiController]
public class HealthCheckController : ControllerBase
{
    /// <summary>Verifica se a API está no ar</summary>
    /// <remarks>
    /// Não verifica as conexões com o SQL Server e o MongoDB.
    /// </remarks>
    /// <response code="200">A API está no ar.</response>
    [HttpGet("/health")]
    [ProducesResponseType(typeof(HealthCheckDto), StatusCodes.Status200OK)]
    public IActionResult HealthCheck()
    {
        return Ok(new HealthCheckDto(
            Status: "Healthy",
            Timestamp: DateTime.UtcNow,
            Application: "FIAP CloudGames",
            ApiVersion: "1.0.0"));
    }
}
