using FIAP.CloudGames.API.Extensions;
using FIAP.CloudGames.API.GraphQl.Logs;
using FIAP.CloudGames.API.GraphQl.Queries;

namespace FIAP.CloudGames.API.Config;

public static class GraphQLConfig
{
    public const string AdminPolicy = "GraphQlAdmin";

    public static IServiceCollection AddGraphQlConfigs(this IServiceCollection services)
    {
        

        services.AddGraphQLServer()
        // [IsAdmin] é um filtro do MVC e não é executado pelo HotChocolate.
        .AddAuthorization(options => options.AddPolicy(AdminPolicy, policy => policy
            .RequireAuthenticatedUser()
            .RequireAssertion(context => context.User.IsAdmin())))
        .AddQueryType<GameQueries>()
        .AddTypeExtension<PromotionQueries>()
        .AddTypeExtension<UserQueries>()
        .AddTypeExtension<LibraryQueries>()
        .AddFiltering()
        .AddSorting()
        .AddErrorFilter<GraphQlErrorFilter>();

        return services;
    }
}