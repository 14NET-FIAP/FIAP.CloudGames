using HotChocolate.Resolvers;

namespace FIAP.CloudGames.API.GraphQl.Errors;

public static class GraphQlErrors
{
    public static GraphQLException Business(string? message) =>
        new(ErrorBuilder.New().SetMessage(message ?? string.Empty).Build());

    // O filtro de erros roda antes de o HotChocolate preencher o caminho; sem SetPath, o log sairia sem ele.
    public static GraphQLException AccessDenied(string message, IResolverContext context) =>
        new(ErrorBuilder.New()
            .SetMessage(message)
            .SetCode(ErrorCodes.Authentication.NotAuthorized)
            .SetPath(context.Path)
            .Build());
}
