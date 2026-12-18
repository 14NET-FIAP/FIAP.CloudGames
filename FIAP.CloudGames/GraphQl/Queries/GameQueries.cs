using HotChocolate.Authorization;
using FIAP.CloudGames.Domain.ReadModels;
using FIAP.CloudGames.Domain.Repositories;
using FIAP.CloudGames.Application.Interfaces;

namespace FIAP.CloudGames.API.GraphQl.Queries;

public class GameQueries
{
    [Authorize]
    [UseFiltering]
    [UseSorting]
    public IEnumerable<GameCatalogRow> GetGames([Service] IGamesService gameService)
    {
        return gameService.QueryActiveGameCatalog();
    }
}