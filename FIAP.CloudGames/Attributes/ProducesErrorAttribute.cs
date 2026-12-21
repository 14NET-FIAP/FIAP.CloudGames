using FIAP.CloudGames.API.Middlewares;
using Microsoft.AspNetCore.Mvc;

namespace FIAP.CloudGames.API.Attributes;

/// <summary>
/// Declara uma resposta de erro do endpoint e as mensagens que ele pode devolver.
/// Só alimenta a documentação: cada mensagem vira um exemplo selecionável no Swagger.
/// </summary>
[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
public sealed class ProducesErrorAttribute : ProducesResponseTypeAttribute
{
    /// <summary>Mensagem padrão do ASP.NET Core para um identificador da rota que não é um GUID.</summary>
    public const string InvalidIdExample = "The value 'abc' is not valid.";

    public ProducesErrorAttribute(int statusCode) : base(typeof(ErrorResult), statusCode)
    {
    }

    /// <summary>Falhas detectadas na validação da requisição; a resposta inclui o traceId.</summary>
    public string[] ValidationErrors { get; set; } = [];

    /// <summary>Falhas de regra de negócio devolvidas pelos services (Result.Failure); a resposta não inclui o traceId.</summary>
    public string[] BusinessErrors { get; set; } = [];
}
