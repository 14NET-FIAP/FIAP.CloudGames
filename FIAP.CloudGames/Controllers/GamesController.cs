using FIAP.CloudGames.API.Attributes;
using FIAP.CloudGames.Application.DTOs.Games;
using FIAP.CloudGames.Application.Interfaces;
using FIAP.CloudGames.Application.Services;
using FIAP.CloudGames.Domain.Entities;
using FIAP.CloudGames.Domain.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FIAP.CloudGames.API.Controllers;


/// <summary>Catálogo de jogos.</summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class GamesController : ControllerBase
{
    private readonly IGamesService _gamesService;
    public GamesController(IGamesService gamesService) => _gamesService = gamesService;


    /// <summary>Lista os jogos ativos com o preço final</summary>
    /// <remarks>
    /// **Regras**
    /// - Retorna apenas jogos ativos, em ordem alfabética.
    /// - `priceWithDiscount` aplica o maior desconto entre as promoções ativas e vigentes; descontos não se acumulam.
    /// - Sem jogos ativos, retorna uma lista vazia.
    /// </remarks>
    /// <response code="200">Jogos ativos.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<GamesListDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Get(CancellationToken ct)
    {
        ResultList<GamesListDto> result = await _gamesService.GetAllActivesGamesAsync(ct);

        return result.IsSuccess ? Ok(result.Value) : BadRequest(result);
    }

    //[HttpGet("{id}")]
    //public IActionResult GetById(Guid id)
    //{
    //    //Result<GamesDatailDto> result = _gamesService.GetGameById(id);
    //    return Ok($"Game details for ID: {id}");
    //}

    /// <summary>Cadastra um jogo</summary>
    /// <remarks>
    /// **Regras**
    /// - Título e descrição são obrigatórios.
    /// - O preço não pode ser negativo.
    /// - Não pode haver outro jogo com o mesmo título e a mesma data de lançamento.
    /// </remarks>
    /// <param name="gameDto">Dados do jogo.</param>
    /// <response code="201">Jogo cadastrado; o corpo traz o identificador gerado.</response>
    /// <response code="400">Dados inválidos ou jogo já cadastrado.</response>
    [HttpPost]
    [IsAdmin]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesError(StatusCodes.Status400BadRequest,
        ValidationErrors =
        [
            Game.TitleRequiredMessage,
            CreateGameDto.DescriptionRequiredMessage,
            Game.NegativePriceMessage
        ],
        BusinessErrors = [GamesService.GameAlreadyExistsMessage])]
    public IActionResult Create([FromBody] CreateGameDto gameDto)
    {
        Domain.Services.Result<Guid> result = _gamesService.CreateNewGame(gameDto);

        return result.IsSuccess 
        ? Created($"api/games/{result.Value}", result.Value) 
        : BadRequest(result);

    }

    /// <summary>Atualiza um jogo</summary>
    /// <remarks>
    /// **Regras**
    /// - Atualização parcial: campos omitidos, nulos ou em branco mantêm o valor atual.
    /// - O preço não pode ser negativo.
    /// - O `id` do corpo é ignorado; vale o da rota.
    /// </remarks>
    /// <param name="gameDto">Dados a atualizar.</param>
    /// <param name="id">Identificador do jogo.</param>
    /// <response code="204">Jogo atualizado.</response>
    /// <response code="400">Dados inválidos ou jogo não encontrado.</response>
    [HttpPut("{id}")]
    [IsAdmin]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesError(StatusCodes.Status400BadRequest,
        ValidationErrors = [ProducesErrorAttribute.InvalidIdExample],
        BusinessErrors =
        [
            GamesService.GameNotFoundMessage,
            Game.NegativePriceMessage
        ])]
    public IActionResult Update([FromBody] UpdateGameDto gameDto, Guid id)
    {
        Result result = _gamesService.UpdateGame(gameDto, id);
        return result.IsSuccess ? NoContent() : BadRequest(result);
    }

    /// <summary>Desativa um jogo</summary>
    /// <remarks>
    /// **Regras**
    /// - Exclusão lógica: o registro é mantido, mas o jogo sai do catálogo e das bibliotecas e não pode mais ser adquirido.
    /// </remarks>
    /// <param name="id">Identificador do jogo.</param>
    /// <response code="204">Jogo desativado.</response>
    /// <response code="400">Identificador inválido ou jogo não encontrado.</response>
    [HttpDelete("{id}")]
    [IsAdmin]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesError(StatusCodes.Status400BadRequest,
        ValidationErrors = [ProducesErrorAttribute.InvalidIdExample],
        BusinessErrors = [GamesService.GameNotFoundMessage])]
    public IActionResult Delete(Guid id)
    {
        Result result = _gamesService.DeleteGame(id);
        return result.IsSuccess ? NoContent() : BadRequest(result);
    }
}
