using FIAP.CloudGames.API.Middlewares;
using Microsoft.OpenApi.Models;
using System.Reflection;
using System.Text.Json.Serialization;

namespace FIAP.CloudGames.API.Config;

public static class ControllerConfiguration
{
    public static IServiceCollection AddControllerConfig(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        AddSwaggerConfig(services, configuration);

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

    private static IServiceCollection AddSwaggerConfig(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddEndpointsApiExplorer();
        //services.AddSwaggerGen();

        services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo { Title = "Minha API", Version = "v1" });

            // Define o esquema de segurança (Bearer Token)
            c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Description = "Insira o token JWT neste formato: Bearer {seu_token}",
                Name = "Authorization",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.ApiKey,
                Scheme = "Bearer"
            });

            // Aplica a exigência do token globalmente nas requisições do Swagger
            c.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    Array.Empty<string>()
                }
            });

            // Comentários XML
            string apiXml = System.IO.Path.Combine(AppContext.BaseDirectory, $"{Assembly.GetExecutingAssembly().GetName().Name}.xml");
            c.IncludeXmlComments(apiXml, includeControllerXmlComments: true);

            string applicationXml = System.IO.Path.Combine(AppContext.BaseDirectory, "FIAP.CloudGames.Application.xml");
            if (File.Exists(applicationXml))
                c.IncludeXmlComments(applicationXml);
        });

        return services;
    }
}
