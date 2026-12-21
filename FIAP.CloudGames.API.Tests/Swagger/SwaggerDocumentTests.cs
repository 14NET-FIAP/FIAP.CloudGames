using FIAP.CloudGames.API.Attributes;
using FIAP.CloudGames.Domain.Entities;
using FIAP.CloudGames.Domain.ValueObjects;
using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;

namespace FIAP.CloudGames.API.Tests.Swagger;

public class SwaggerDocumentTests : IClassFixture<SwaggerDocumentFixture>
{
    private const string Json = "application/json";

    private readonly SwaggerDocumentFixture _swagger;

    public SwaggerDocumentTests(SwaggerDocumentFixture swagger) => _swagger = swagger;

    [Fact]
    public void Documento_IncluiTodasAsActionsDosControllersEOGraphQl()
    {
        var actions = _swagger.Actions.Select(action =>
            $"{action.ActionConstraints!.OfType<Microsoft.AspNetCore.Mvc.ActionConstraints.HttpMethodActionConstraint>().Single().HttpMethods.Single()} " +
            $"/{action.AttributeRouteInfo!.Template!.Replace(":guid", string.Empty)}");

        var esperadas = actions.Append("POST /graphql").Append("GET /graphql/schema.graphql").Order();

        Assert.NotEmpty(_swagger.Actions);
        Assert.Equal(esperadas, _swagger.Operations.Select(o => o.Name).Order());
    }

    [Fact]
    public void Operacoes_TemResumoPerfilDeAcessoEParametrosDescritos()
    {
        Assert.All(_swagger.Operations, o =>
        {
            Assert.False(string.IsNullOrWhiteSpace(o.Operation.Summary), $"{o.Name} sem resumo");
            Assert.StartsWith("**Acesso:** ", o.Operation.Description);
            Assert.All(o.Operation.Parameters, p => Assert.False(string.IsNullOrWhiteSpace(p.Description), $"{o.Name}: '{p.Name}' sem descrição"));
        });
    }

    [Fact]
    public void RespostasDeErro_TemCorpoEExemplo()
    {
        var erros = from o in _swagger.Operations
                    from response in o.Operation.Responses
                    where response.Key.StartsWith('4') || response.Key.StartsWith('5')
                    select (Nome: $"{o.Name} {response.Key}", Conteudo: response.Value.Content.Values.SingleOrDefault());

        Assert.All(erros, erro => Assert.True(
            erro.Conteudo is not null && (erro.Conteudo.Example is not null || erro.Conteudo.Examples.Count > 0),
            $"{erro.Nome} sem exemplo"));
    }

    [Fact]
    public void Schemas_TemDescricaoEmTodasAsPropriedades()
    {
        var propriedades = from schema in _swagger.Document.Components.Schemas
                           from property in schema.Value.Properties
                           where property.Value.Reference is null
                           select (Nome: $"{schema.Key}.{property.Key}", property.Value.Description);

        Assert.All(propriedades, p => Assert.False(string.IsNullOrWhiteSpace(p.Description), $"{p.Nome} sem descrição"));
    }

    [Theory]
    [InlineData("POST /api/Auth/login")]
    [InlineData("POST /api/Users")]
    [InlineData("GET /health")]
    [InlineData("GET /graphql/schema.graphql")]
    public void OperacoesPublicas_NaoExigemToken(string name)
    {
        OpenApiOperation operation = _swagger.GetOperation(name);

        Assert.Empty(operation.Security);
        Assert.StartsWith("**Acesso:** Público", operation.Description);
        Assert.DoesNotContain("403", operation.Responses.Keys);
    }

    [Theory]
    [InlineData("GET /api/Games", "Usuário autenticado", "401")]
    [InlineData("POST /api/Games", "Administrador", "401,403")]
    [InlineData("GET /api/Users/{id}", "Próprio usuário ou Administrador", "401,403")]
    // PromotionsController só tem [IsAdmin]: sem token, a API responde 403, nunca 401.
    [InlineData("GET /api/Promotions", "Administrador", "403")]
    public void OperacoesProtegidas_DocumentamPerfilEStatusDeAcesso(string name, string access, string statusCodes)
    {
        OpenApiOperation operation = _swagger.GetOperation(name);

        Assert.Single(operation.Security);
        Assert.StartsWith($"**Acesso:** {access}", operation.Description);
        Assert.Equal(statusCodes.Split(','), operation.Responses.Keys.Where(code => code is "401" or "403"));
    }

    [Fact]
    public void Schemas_PublicamOsLimitesDoDominio()
    {
        IDictionary<string, OpenApiSchema> schemas = _swagger.Document.Components.Schemas;

        Assert.Equal(PasswordValueObject.MinLength, schemas["CreateUserDto"].Properties["password"].MinLength);
        Assert.Equal(Game.MinPrice, schemas["CreateGameDto"].Properties["price"].Minimum);
        Assert.Equal(Promotion.MinDiscountPercentage, schemas["CreatePromotionDto"].Properties["discountPercentage"].Minimum);
        Assert.Equal(Promotion.MaxDiscountPercentage, schemas["CreatePromotionDto"].Properties["discountPercentage"].Maximum);
        Assert.Equal(["gameId"], schemas["AddGameToLibraryDto"].Required);
    }

    [Fact]
    public void ExemplosDeErro_SoIncluemTraceIdNasFalhasDeValidacao()
    {
        ProducesErrorAttribute erros = _swagger.Actions
            .Single(action => action.ControllerName == "Games" && action.ActionName == "Create")
            .MethodInfo.GetCustomAttributes(inherit: true).OfType<ProducesErrorAttribute>().Single();

        var exemplos = _swagger.GetOperation("POST /api/Games").Responses["400"].Content[Json].Examples.Values
            .Select(example => (OpenApiObject)example.Value).ToList();

        Assert.Equal(erros.ValidationErrors, MensagensDosExemplos(exemplos, comTraceId: true));
        Assert.Equal(erros.BusinessErrors, MensagensDosExemplos(exemplos, comTraceId: false));
    }

    private static IEnumerable<string> MensagensDosExemplos(IEnumerable<OpenApiObject> exemplos, bool comTraceId) =>
        exemplos.Where(e => e.ContainsKey("traceId") == comTraceId).Select(e => ((OpenApiString)e["message"]).Value);
}
