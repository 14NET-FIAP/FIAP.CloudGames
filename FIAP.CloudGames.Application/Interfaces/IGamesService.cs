using FIAP.CloudGames.Application.DTOs.Games;
using FIAP.CloudGames.Domain.Entities;
using FIAP.CloudGames.Domain.Services;
using FIAP.CloudGames.Domain.ReadModels;

namespace FIAP.CloudGames.Application.Interfaces;

public interface IGamesService
{
    Result<Guid> CreateNewGame(CreateGameDto gameDto);
    Result UpdateGame(UpdateGameDto gameDto, Guid id);
    Task<ResultList<GamesListDto>> GetAllActivesGamesAsync(CancellationToken ct = default);
    //ResultList<GamesListDto> GetAllGames();
    Result DeleteGame(Guid id);
    IEnumerable<GameCatalogRow> QueryActiveGameCatalog();
}
