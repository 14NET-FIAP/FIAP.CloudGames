using FIAP.CloudGames.API.Attributes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FIAP.CloudGames.Application.DTOs.Library;
using FIAP.CloudGames.Application.Interfaces;
using FIAP.CloudGames.Application.Services;
using FIAP.CloudGames.Domain.Services;
using System.Security.Claims;

namespace FIAP.CloudGames.API.Controllers;

/// <summary>Biblioteca de jogos adquiridos.</summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class LibraryController : ControllerBase
{
    private const string InvalidUserIdMessage = "Identificador de usuário inválido.";

    private readonly ILibraryService _libraryService;
    private readonly ILogger<LibraryController> _logger;
    public LibraryController(ILibraryService libraryService, ILogger<LibraryController> logger)
    {
        _libraryService = libraryService;
        _logger = logger;
    }

    /// <summary>Consulta a própria biblioteca</summary>
    /// <remarks>
    /// **Regras**
    /// - O usuário é identificado pelo token.
    /// - Lista primeiro as aquisições mais recentes.
    /// - Jogos desativados não aparecem.
    /// </remarks>
    /// <response code="200">Jogos da biblioteca.</response>
    /// <response code="400">O token não traz um identificador de usuário válido.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<LibraryListGamesDto>), StatusCodes.Status200OK)]
    [ProducesError(StatusCodes.Status400BadRequest,
        BusinessErrors = [InvalidUserIdMessage])]
    public async Task<IActionResult> GetPersonalLibrary(CancellationToken ct)
    {
        if (!TryGetAuthenticatedUserId(out Guid userId))
            return InvalidUserIdResult();

        ResultList<LibraryListGamesDto> result = await _libraryService.GetLibraryByUserId(userId, ct);

        return result.IsSuccess ? Ok(result.Value) : BadRequest(result);
    }

    /// <summary>Adiciona um jogo à própria biblioteca</summary>
    /// <remarks>
    /// **Regras**
    /// - O usuário é identificado pelo token e precisa estar ativo.
    /// - O jogo precisa estar ativo.
    /// - O mesmo jogo não pode ser adicionado duas vezes.
    /// - Sem `pricePaid`, o preço é calculado com o preço atual e o maior desconto vigente.
    /// - `pricePaid` não pode ser negativo.
    /// </remarks>
    /// <param name="libraryDto">Jogo a adicionar.</param>
    /// <response code="201">Jogo adicionado à biblioteca.</response>
    /// <response code="400">Dados inválidos, jogo indisponível ou já presente na biblioteca.</response>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesError(StatusCodes.Status400BadRequest,
        ValidationErrors =
        [
            AddGameToLibraryDto.GameIdRequiredMessage,
            AddGameToLibraryDto.NegativePricePaidMessage
        ],
        BusinessErrors =
        [
            LibraryService.UserNotFoundMessage,
            LibraryService.GameUnavailableMessage,
            LibraryService.GameAlreadyInLibraryMessage,
            InvalidUserIdMessage
        ])]
    public async Task<IActionResult> AddGameToPersonalLibrary([FromBody] AddGameToLibraryDto libraryDto, CancellationToken ct)
    {
        if (!TryGetAuthenticatedUserId(out Guid userId))
            return InvalidUserIdResult();

        Result result = await _libraryService.AddGameToLibraryAsync(userId, libraryDto, ct);

        return result.IsSuccess ? Created() : BadRequest(result);
    }

    /// <summary>Adiciona um jogo à biblioteca de um usuário</summary>
    /// <remarks>
    /// **Regras**
    /// - O usuário informado precisa estar ativo.
    /// - O jogo precisa estar ativo.
    /// - O mesmo jogo não pode ser adicionado duas vezes.
    /// - Sem `pricePaid`, o preço é calculado com o preço atual e o maior desconto vigente.
    /// - `pricePaid` não pode ser negativo.
    /// </remarks>
    /// <param name="id">Identificador do usuário dono da biblioteca.</param>
    /// <param name="libraryDto">Jogo a adicionar.</param>
    /// <response code="201">Jogo adicionado à biblioteca.</response>
    /// <response code="400">Dados inválidos, usuário não encontrado, ou jogo indisponível ou já presente na biblioteca.</response>
    [HttpPost("{id}")]
    [IsAdmin]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesError(StatusCodes.Status400BadRequest,
        ValidationErrors =
        [
            AddGameToLibraryDto.GameIdRequiredMessage,
            AddGameToLibraryDto.NegativePricePaidMessage,
            ProducesErrorAttribute.InvalidIdExample
        ],
        BusinessErrors =
        [
            LibraryService.UserNotFoundMessage,
            LibraryService.GameUnavailableMessage,
            LibraryService.GameAlreadyInLibraryMessage
        ])]
    public async Task<IActionResult> AddGameToLibrary(Guid id, [FromBody] AddGameToLibraryDto libraryDto, CancellationToken ct)
    {
        Result result = await _libraryService.AddGameToLibraryAsync(id, libraryDto, ct);

        return result.IsSuccess ? Created() : BadRequest(result);
    }

    /// <summary>Remove um jogo da biblioteca de um usuário</summary>
    /// <remarks>
    /// **Regras**
    /// - Exclusão definitiva: a data e o preço da aquisição são perdidos.
    /// - O jogo pode ser adicionado novamente depois.
    /// </remarks>
    /// <param name="gameId">Identificador do jogo.</param>
    /// <param name="userId">Identificador do usuário dono da biblioteca.</param>
    /// <response code="204">Jogo removido da biblioteca.</response>
    /// <response code="400">Identificador inválido ou jogo ausente da biblioteca.</response>
    [HttpDelete("{gameId}/{userId}")]
    [IsAdmin]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesError(StatusCodes.Status400BadRequest,
        ValidationErrors = [ProducesErrorAttribute.InvalidIdExample],
        BusinessErrors = [LibraryService.GameNotInLibraryMessage])]
    public IActionResult RemoveGameFromLibrary(Guid gameId, Guid userId)
    {
        Result result = _libraryService.RemoveGameFromLibrary(userId, gameId);

        return result.IsSuccess ? NoContent() : BadRequest(result);
    }

    /// <summary>Consulta a biblioteca de um usuário</summary>
    /// <remarks>
    /// **Regras**
    /// - Lista primeiro as aquisições mais recentes.
    /// - Jogos desativados não aparecem.
    /// - Para um usuário inexistente, retorna uma lista vazia.
    /// </remarks>
    /// <param name="id">Identificador do usuário dono da biblioteca.</param>
    /// <response code="200">Jogos da biblioteca.</response>
    /// <response code="400">Identificador inválido.</response>
    [HttpGet("{id}")]
    [IsAdmin]
    [ProducesResponseType(typeof(IEnumerable<LibraryListGamesDto>), StatusCodes.Status200OK)]
    [ProducesError(StatusCodes.Status400BadRequest,
        ValidationErrors = [ProducesErrorAttribute.InvalidIdExample])]
    public async Task<IActionResult> GetLibraryByUserId(Guid id, CancellationToken ct)
    {
        ResultList<LibraryListGamesDto> result = await _libraryService.GetLibraryByUserId(id, ct);

        return result.IsSuccess ? Ok(result.Value) : BadRequest(result);
    }

    private bool TryGetAuthenticatedUserId(out Guid userId) =>
        Guid.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out userId);

    private BadRequestObjectResult InvalidUserIdResult()
    {
        // O token é emitido pela própria API; claim ausente/inválida indica token adulterado ou de outra versão.
        _logger.LogWarning("Requisição {Method} {Path} recusada: claim de identificador de usuário ausente ou inválida",
            Request.Method, Request.Path);
        return BadRequest(Result.Failure(InvalidUserIdMessage));
    }
}
