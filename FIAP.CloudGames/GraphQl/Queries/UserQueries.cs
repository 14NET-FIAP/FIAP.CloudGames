using FIAP.CloudGames.API.Attributes;
using FIAP.CloudGames.API.Config;
using FIAP.CloudGames.API.Extensions;
using FIAP.CloudGames.API.GraphQl.Errors;
using FIAP.CloudGames.Application.DTOs.User;
using FIAP.CloudGames.Application.Interfaces;
using FIAP.CloudGames.Domain.Services;
using HotChocolate.Authorization;
using HotChocolate.Resolvers;
using System.Security.Claims;

namespace FIAP.CloudGames.API.GraphQl.Queries;

[ExtendObjectType(typeof(GameQueries))]
public class UserQueries
{
    [Authorize(Policy = GraphQLConfig.AdminPolicy)]
    [UseFiltering]
    [UseSorting]
    public async Task<IEnumerable<UserDto>> GetUsers([Service] IUsersService usersService, CancellationToken ct)
    {
        ResultList<UserDto> result = await usersService.GetAllUsersAsync(ct);

        return result.IsSuccess ? result.Value : throw GraphQlErrors.Business(result.Message);
    }

    [Authorize]
    public UserDto? GetUser(
        Guid id,
        ClaimsPrincipal claimsPrincipal,
        IResolverContext context,
        [Service] IUsersService usersService)
    {
        if (!claimsPrincipal.IsAdmin() && !IsSameUser(claimsPrincipal, id))
            throw GraphQlErrors.AccessDenied(IsSelfOrAdminAttribute.SelfOrAdminOnlyMessage, context);

        FIAP.CloudGames.Domain.Services.Result<UserDto> result = usersService.GetUserById(id);

        return result.IsSuccess ? result.Value : throw GraphQlErrors.Business(result.Message);
    }

    private static bool IsSameUser(ClaimsPrincipal claimsPrincipal, Guid requestedUserId) =>
        claimsPrincipal.TryGetUserId(out Guid tokenUserId) && tokenUserId == requestedUserId;
}
