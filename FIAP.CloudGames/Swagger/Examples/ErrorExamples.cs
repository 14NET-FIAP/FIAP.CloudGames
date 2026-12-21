using FIAP.CloudGames.API.Middlewares;
using FIAP.CloudGames.Domain.Services;
using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Net.Mime;
using System.Text.Json;

namespace FIAP.CloudGames.API.Swagger.Examples;

/// <summary>Monta as respostas de erro do documento a partir dos tipos que a API realmente devolve.</summary>
public static class ErrorExamples
{
    private const string TraceIdExample = "4bf92f3577b34da6a3ce929d0e0e4736";

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public static OpenApiResponse CreateResponse(string description, string message, OperationFilterContext context) => new()
    {
        Description = description,
        Content =
        {
            [MediaTypeNames.Application.Json] = new OpenApiMediaType
            {
                Schema = context.SchemaGenerator.GenerateSchema(typeof(ErrorResult), context.SchemaRepository),
                Example = WithTraceId(message)
            }
        }
    };

    public static IOpenApiAny WithTraceId(string message) => ToOpenApi(ErrorResult.Failure(message, TraceIdExample));

    public static IOpenApiAny WithoutTraceId(string message) => ToOpenApi(Result.Failure(message));

    private static IOpenApiAny ToOpenApi<T>(T value) =>
        OpenApiAnyFactory.CreateFromJson(JsonSerializer.Serialize(value, JsonOptions));
}
