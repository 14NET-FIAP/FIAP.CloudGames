using FIAP.CloudGames.Application.DTOs.Library;
using FIAP.CloudGames.Application.DTOs.Promotion;
using FIAP.CloudGames.Application.DTOs.User;
using FIAP.CloudGames.Domain.ReadModels;
using System.ComponentModel.DataAnnotations;

namespace FIAP.CloudGames.API.Swagger.GraphQl;

// Contratos usados só para descrever o /graphql no Swagger: quem processa a requisição é o HotChocolate.

/// <summary>Requisição GraphQL.</summary>
/// <param name="Query">Consulta GraphQL.</param>
/// <param name="OperationName">Nome da operação a executar, quando a consulta declara mais de uma.</param>
/// <param name="Variables">Valores das variáveis declaradas na consulta.</param>
public record GraphQlRequest(
    [property: Required] string Query,
    string? OperationName,
    Dictionary<string, object>? Variables);

/// <summary>Resposta GraphQL. Em caso de falha, `errors` é preenchido e `data` vem nulo ou ausente.</summary>
/// <param name="Data">Dados retornados, apenas com os campos pedidos na consulta.</param>
/// <param name="Errors">Erros ocorridos; ausente quando a consulta é concluída com sucesso.</param>
public record GraphQlResponse(GraphQlData? Data, IReadOnlyList<GraphQlError>? Errors);

/// <summary>Resultado das consultas; traz apenas as que foram pedidas.</summary>
/// <param name="Games">Jogos ativos que atendem ao filtro.</param>
/// <param name="Promotions">Promoções, ativas ou não, que atendem ao filtro.</param>
/// <param name="Users">Usuários ativos que atendem ao filtro.</param>
/// <param name="User">Usuário consultado.</param>
/// <param name="Library">Jogos da biblioteca do usuário autenticado.</param>
/// <param name="UserLibrary">Jogos da biblioteca do usuário informado.</param>
public record GraphQlData(
    IReadOnlyList<GameCatalogRow>? Games,
    IReadOnlyList<PromotionListDto>? Promotions,
    IReadOnlyList<UserDto>? Users,
    UserDto? User,
    IReadOnlyList<LibraryListGamesDto>? Library,
    IReadOnlyList<LibraryListGamesDto>? UserLibrary);

/// <summary>Erro devolvido pelo GraphQL.</summary>
/// <param name="Message">Motivo da falha.</param>
/// <param name="Path">Caminho do campo que falhou.</param>
/// <param name="Extensions">Dados adicionais, como o código do erro em `code`.</param>
public record GraphQlError(string Message, IReadOnlyList<string>? Path, Dictionary<string, object>? Extensions);
