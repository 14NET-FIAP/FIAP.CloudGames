using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace FIAP.CloudGames.API.Swagger.Filters;

/// <summary>Enums trafegam como número no JSON; a descrição passa a informar o significado de cada valor.</summary>
public class EnumSchemaFilter : ISchemaFilter
{
    public void Apply(OpenApiSchema schema, SchemaFilterContext context)
    {
        if (!context.Type.IsEnum)
            return;

        IEnumerable<string> values = Enum.GetValues(context.Type)
            .Cast<Enum>()
            .Select(value => $"`{value:D}` = {value:G}");

        schema.Description = $"{schema.Description} Valores: {string.Join(", ", values)}.".TrimStart();
    }
}
