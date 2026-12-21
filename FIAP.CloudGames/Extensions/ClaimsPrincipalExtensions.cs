using FIAP.CloudGames.Domain.Enums;
using System.Security.Claims;

namespace FIAP.CloudGames.API.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static bool IsAdmin(this ClaimsPrincipal user) =>
        Enum.TryParse<TypeUserEnum>(user.FindFirst(ClaimTypes.Actor)?.Value, out var userType)
        && userType == TypeUserEnum.Admin;

    public static bool TryGetUserId(this ClaimsPrincipal user, out Guid userId) =>
        Guid.TryParse(user.FindFirst(ClaimTypes.NameIdentifier)?.Value, out userId);
}
