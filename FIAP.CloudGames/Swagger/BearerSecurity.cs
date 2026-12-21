using Microsoft.OpenApi.Models;

namespace FIAP.CloudGames.API.Swagger;

public static class BearerSecurity
{
    public const string SchemeId = "Bearer";

    public static OpenApiSecurityScheme CreateScheme() => new()
    {
        Description = "Informe apenas o token JWT retornado por `POST /api/Auth/login`, sem o prefixo `Bearer`.",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    };

    public static OpenApiSecurityRequirement CreateRequirement() => new()
    {
        [new OpenApiSecurityScheme
        {
            Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = SchemeId }
        }] = Array.Empty<string>()
    };
}
