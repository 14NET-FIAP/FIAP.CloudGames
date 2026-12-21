using FIAP.CloudGames.API.Config;
using FIAP.CloudGames.API.Extensions;
using FIAP.CloudGames.API.GraphQl.Errors;
using FIAP.CloudGames.Application.DTOs.Library;
using FIAP.CloudGames.Application.Interfaces;
using FIAP.CloudGames.Domain.Services;
using HotChocolate.Authorization;
using HotChocolate.Resolvers;
using System.Security.Claims;

namespace FIAP.CloudGames.API.GraphQl.Queries;

[ExtendObjectType(typeof(GameQueries))]
public class LibraryQueries
{
    private const string InvalidUserIdMessage = "Identificador de usuário inválido.";

    [Authorize]
    [UseFiltering]
    [UseSorting]
    public async Task<IEnumerable<LibraryListGamesDto>> GetLibrary(
        ClaimsPrincipal claimsPrincipal,
        IResolverContext context,
        [Service] ILibraryService libraryService,
        CancellationToken ct)
    {
        if (!claimsPrincipal.TryGetUserId(out Guid userId))
            throw GraphQlErrors.AccessDenied(InvalidUserIdMessage, context);

        return await GetLibraryByUserIdAsync(userId, libraryService, ct);
    }

    [Authorize(Policy = GraphQLConfig.AdminPolicy)]
    [UseFiltering]
    [UseSorting]
    public async Task<IEnumerable<LibraryListGamesDto>> GetUserLibrary(
        Guid userId,
        [Service] ILibraryService libraryService,
        CancellationToken ct) => await GetLibraryByUserIdAsync(userId, libraryService, ct);

    private static async Task<IEnumerable<LibraryListGamesDto>> GetLibraryByUserIdAsync(
        Guid userId,
        ILibraryService libraryService,
        CancellationToken ct)
    {
        ResultList<LibraryListGamesDto> result = await libraryService.GetLibraryByUserId(userId, ct);

        return result.IsSuccess ? result.Value : throw GraphQlErrors.Business(result.Message);
    }
}
