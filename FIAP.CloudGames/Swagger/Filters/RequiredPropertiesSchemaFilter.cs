using FIAP.CloudGames.Application.DTOs.User;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Reflection;

namespace FIAP.CloudGames.API.Swagger.Filters;

/// <summary>Marca como obrigatórias as propriedades não anuláveis dos DTOs, convenção usada em toda a camada de aplicação.</summary>
public class RequiredPropertiesSchemaFilter : ISchemaFilter
{
    private static readonly Assembly DtosAssembly = typeof(UserDto).Assembly;

    public void Apply(OpenApiSchema schema, SchemaFilterContext context)
    {
        if (context.Type.Assembly != DtosAssembly || context.MemberInfo is not null)
            return;

        foreach ((string name, OpenApiSchema property) in schema.Properties)
        {
            if (!property.Nullable)
                schema.Required.Add(name);
        }
    }
}
