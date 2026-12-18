using FIAP.CloudGames.API.GraphQl.Logs;
using FIAP.CloudGames.API.GraphQl.Queries;

namespace FIAP.CloudGames.API.Config;

public static class GraphQLConfig
{
    public static IServiceCollection AddGraphQlConfigs(this IServiceCollection services)
    {
        

        services.AddGraphQLServer()
        .AddAuthorization()
        .AddQueryType<GameQueries>()
        .AddFiltering()
        .AddSorting()
        .AddErrorFilter<GraphQlErrorFilter>();

        return services;
    }
}