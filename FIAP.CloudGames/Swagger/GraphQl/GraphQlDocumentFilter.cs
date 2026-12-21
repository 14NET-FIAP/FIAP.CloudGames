using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Net.Mime;
using System.Text.Json;

namespace FIAP.CloudGames.API.Swagger.GraphQl;

/// <summary>Inclui o GraphQL no documento: os endpoints do HotChocolate não são controllers e o ApiExplorer não os enxerga.</summary>
public class GraphQlDocumentFilter : IDocumentFilter
{
    public const string EndpointPath = "/graphql";
    public const string SchemaPath = "/graphql/schema.graphql";

    private const string TagName = "GraphQL";
    private const string GraphQlResponseMediaType = "application/graphql-response+json";

    public static readonly IReadOnlyDictionary<string, string> QueryExamples = new Dictionary<string, string>
    {
        ["Catálogo completo"] =
            "{ games { id title description originalPrice discountPercentage finalPrice releaseDate } }",
        ["Filtro: jogos em promoção"] =
            "{ games(where: { discountPercentage: { gt: 0 } }) { title originalPrice discountPercentage finalPrice } }",
        ["Filtro: título e preço máximo"] =
            "{ games(where: { and: [ { title: { contains: \"Quest\" } }, { finalPrice: { lte: 100 } } ] }) { title finalPrice } }",
        ["Ordenação: menor preço primeiro"] =
            "{ games(order: [ { finalPrice: ASC }, { title: ASC } ]) { title finalPrice } }",
        ["Promoções ativas (Administrador)"] =
            "{ promotions(where: { isActive: { eq: true } }) { id gameId discountPercentage startDate endDate } }",
        ["Usuários por nome (Administrador)"] =
            "{ users(order: [ { name: ASC } ]) { id name email typeUser createdAt } }",
        ["Um usuário (próprio usuário ou Administrador)"] =
            "{ user(id: \"9b2d4c1a-5f3e-4a7b-8c6d-1e2f3a4b5c6d\") { id name email } }",
        ["Própria biblioteca"] =
            "{ library(order: [ { acquisitionDate: DESC } ]) { gameId title pricePaid acquisitionDate } }",
        ["Biblioteca de um usuário (Administrador)"] =
            "{ userLibrary(userId: \"9b2d4c1a-5f3e-4a7b-8c6d-1e2f3a4b5c6d\") { gameId title pricePaid acquisitionDate } }",
    };

    public void Apply(OpenApiDocument document, DocumentFilterContext context)
    {
        document.Tags.Add(new OpenApiTag { Name = TagName, Description = "Consulta flexível a jogos, promoções, usuários e bibliotecas." });

        document.Paths.Add(EndpointPath, new OpenApiPathItem
        {
            Operations = { [OperationType.Post] = CreateQueryOperation(context) }
        });
        document.Paths.Add(SchemaPath, new OpenApiPathItem
        {
            Operations = { [OperationType.Get] = CreateSchemaOperation() }
        });
    }

    private static OpenApiOperation CreateQueryOperation(DocumentFilterContext context) => new()
    {
        Tags = [CreateTagReference()],
        Summary = "Consulta jogos, promoções, usuários e bibliotecas com GraphQL",
        Description = """
            **Acesso:** Usuário autenticado; algumas consultas exigem outro perfil, conforme a tabela

            | Consulta | Acesso | Retorno |
            |---|---|---|
            | `games` | Usuário autenticado | Jogos ativos, com o maior desconto vigente já aplicado |
            | `promotions` | Administrador | Promoções ativas e desativadas |
            | `users` | Administrador | Usuários ativos |
            | `user(id)` | Próprio usuário ou Administrador | Um usuário ativo |
            | `library` | Usuário autenticado | Biblioteca do usuário do token |
            | `userLibrary(userId)` | Administrador | Biblioteca do usuário informado |

            O cliente escolhe os campos e, nas consultas que retornam listas, pode combinar:

            - **`where`**: filtra por qualquer campo e agrupa condições com `and` e `or`. Operadores: `eq`, `neq` e `in`; para textos, `contains`, `startsWith` e `endsWith`; para números e datas, `gt`, `gte`, `lt` e `lte`.
            - **`order`**: ordena por qualquer campo, com `ASC` ou `DESC`.

            **Atenção:** falhas de autenticação, de permissão e de execução também respondem **200**, com o motivo em `errors`. Consultas inválidas respondem 200 com `Accept: application/json` e 400 nos demais casos.

            A consulta também pode ser enviada por GET, no parâmetro `query`. Para explorar o schema de forma interativa, abra [/graphql](/graphql) no navegador.
            """,
        Security = [BearerSecurity.CreateRequirement()],
        RequestBody = new OpenApiRequestBody
        {
            Required = true,
            Content =
            {
                [MediaTypeNames.Application.Json] = new OpenApiMediaType
                {
                    Schema = context.SchemaGenerator.GenerateSchema(typeof(GraphQlRequest), context.SchemaRepository),
                    Examples = QueryExamples
                        .Select((example, index) => (Key: $"consulta{index + 1}", Summary: example.Key, Value: new { query = example.Value }))
                        .ToDictionary(example => example.Key, example => CreateExample(example.Summary, example.Value))
                }
            }
        },
        Responses = new OpenApiResponses
        {
            [StatusCodes.Status200OK.ToString()] = new OpenApiResponse
            {
                Description = "Consulta processada. Verifique `errors` para saber se houve falha.",
                Content =
                {
                    [MediaTypeNames.Application.Json] = new OpenApiMediaType
                    {
                        Schema = context.SchemaGenerator.GenerateSchema(typeof(GraphQlResponse), context.SchemaRepository),
                        Examples = CreateResponseExamples()
                    }
                }
            },
            [StatusCodes.Status400BadRequest.ToString()] = new OpenApiResponse
            {
                Description = "Consulta inválida, quando a requisição não pede `application/json` no cabeçalho `Accept`.",
                Content =
                {
                    [GraphQlResponseMediaType] = new OpenApiMediaType
                    {
                        Schema = context.SchemaGenerator.GenerateSchema(typeof(GraphQlResponse), context.SchemaRepository),
                        Example = OpenApiAnyFactory.CreateFromJson(JsonSerializer.Serialize(new
                        {
                            errors = new[]
                            {
                                new
                                {
                                    message = "The field `preco` does not exist on the type `GameCatalogRow`.",
                                    path = new[] { "games" }
                                }
                            }
                        }))
                    }
                }
            }
        }
    };

    private static OpenApiOperation CreateSchemaOperation() => new()
    {
        Tags = [CreateTagReference()],
        Summary = "Baixa o schema GraphQL",
        Description = "**Acesso:** Público\n\nRetorna em SDL todos os tipos, filtros e ordenações disponíveis. Serve para gerar clientes tipados.",
        Responses = new OpenApiResponses
        {
            [StatusCodes.Status200OK.ToString()] = new OpenApiResponse
            {
                Description = "Schema em SDL.",
                Content =
                {
                    ["application/graphql"] = new OpenApiMediaType { Schema = new OpenApiSchema { Type = "string" } }
                }
            }
        }
    };

    private static Dictionary<string, OpenApiExample> CreateResponseExamples() => new()
    {
        ["sucesso"] = CreateExample("Sucesso", new
        {
            data = new { games = new[] { new { title = "Algoritmos Quest", originalPrice = 59.90, discountPercentage = 20, finalPrice = 47.92 } } }
        }),
        ["naoAutenticado"] = CreateExample("Erro: token ausente, inválido ou expirado", new
        {
            errors = new[]
            {
                new
                {
                    message = "The current user is not authorized to access this resource.",
                    path = new[] { "games" },
                    extensions = new { code = "AUTH_NOT_AUTHENTICATED" }
                }
            },
            data = (object?)null
        }),
        ["semPermissao"] = CreateExample("Erro: perfil sem permissão", new
        {
            errors = new[]
            {
                new
                {
                    message = "The current user is not authorized to access this resource.",
                    path = new[] { "promotions" },
                    extensions = new { code = "AUTH_NOT_AUTHORIZED" }
                }
            },
            data = (object?)null
        }),
        ["erroInesperado"] = CreateExample("Erro: falha inesperada", new
        {
            errors = new[] { new { message = "Ocorreu um erro inesperado", path = new[] { "games" } } },
            data = (object?)null
        }),
    };

    private static OpenApiExample CreateExample(string summary, object value) => new()
    {
        Summary = summary,
        Value = OpenApiAnyFactory.CreateFromJson(JsonSerializer.Serialize(value))
    };

    private static OpenApiTag CreateTagReference() =>
        new() { Reference = new OpenApiReference { Type = ReferenceType.Tag, Id = TagName }, Name = TagName };
}
