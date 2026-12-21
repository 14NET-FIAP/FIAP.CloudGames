using FIAP.CloudGames.API.Middlewares;
using System.Text.Json.Serialization;

namespace FIAP.CloudGames.API.Config;

public static class ControllerConfiguration
{
    public static IServiceCollection AddControllerConfig(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddControllers()
            .AddJsonOptions(opt =>
            {
                opt.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
                opt.JsonSerializerOptions.WriteIndented = true;
            })
            .ConfigureApiBehaviorOptions(opt =>
            {
                // Sem corpo ProblemDetails automático: o ExceptionHandlingMiddleware preenche esses status com ErrorResult.
                opt.SuppressMapClientErrors = true;
                opt.InvalidModelStateResponseFactory = InvalidModelStateResponseFactory.Create;
            });

        return services;
    }
}
