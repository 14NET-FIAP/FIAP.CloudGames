using FIAP.CloudGames.API.Attributes;
using FIAP.CloudGames.API.Middlewares;
using FIAP.CloudGames.API.Swagger.Examples;
using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Net.Mime;

namespace FIAP.CloudGames.API.Swagger.Filters;

/// <summary>
/// Padroniza as respostas de todos os endpoints: só JSON, 415 e 500 comuns a toda a API
/// e um exemplo para cada mensagem declarada em <see cref="ProducesErrorAttribute"/>.
/// </summary>
public class StandardResponsesOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        KeepOnlyJson(operation.RequestBody?.Content);
        foreach (OpenApiResponse response in operation.Responses.Values)
            KeepOnlyJson(response.Content);

        foreach (ProducesErrorAttribute error in context.MethodInfo.GetCustomAttributes(inherit: true).OfType<ProducesErrorAttribute>())
            AddErrorExamples(operation.Responses[error.StatusCode.ToString()], error);

        if (operation.RequestBody is not null)
        {
            // O Swashbuckle só marca o corpo como obrigatório com [Required]; o MVC já rejeita corpo vazio com 400.
            operation.RequestBody.Required = true;
            operation.Responses.TryAdd(StatusCodes.Status415UnsupportedMediaType.ToString(), ErrorExamples.CreateResponse(
                "O corpo da requisição não foi enviado como JSON.", ExceptionHandlingMiddleware.UnsupportedMediaTypeMessage, context));
        }

        operation.Responses.TryAdd(StatusCodes.Status500InternalServerError.ToString(), ErrorExamples.CreateResponse(
            "Erro inesperado. Os detalhes ficam apenas nos logs, localizáveis pelo `traceId`.",
            ExceptionHandlingMiddleware.UnexpectedErrorMessage, context));
    }

    private static void KeepOnlyJson(IDictionary<string, OpenApiMediaType>? content)
    {
        if (content is null || !content.TryGetValue(MediaTypeNames.Application.Json, out OpenApiMediaType? json))
            return;

        content.Clear();
        content[MediaTypeNames.Application.Json] = json;
    }

    private static void AddErrorExamples(OpenApiResponse response, ProducesErrorAttribute error)
    {
        IDictionary<string, OpenApiExample> examples = response.Content[MediaTypeNames.Application.Json].Examples;

        foreach (string message in error.ValidationErrors)
            AddExample(examples, "Validação", message, ErrorExamples.WithTraceId(message));

        foreach (string message in error.BusinessErrors)
            AddExample(examples, "Regra de negócio", message, ErrorExamples.WithoutTraceId(message));
    }

    private static void AddExample(IDictionary<string, OpenApiExample> examples, string category, string message, IOpenApiAny value) =>
        examples[$"erro{examples.Count + 1}"] = new OpenApiExample { Summary = $"{category}: {message}", Value = value };
}
