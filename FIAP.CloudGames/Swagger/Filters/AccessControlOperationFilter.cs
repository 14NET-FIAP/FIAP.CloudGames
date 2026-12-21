using FIAP.CloudGames.API.Attributes;
using FIAP.CloudGames.API.Middlewares;
using FIAP.CloudGames.API.Swagger.Examples;
using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace FIAP.CloudGames.API.Swagger.Filters;

/// <summary>
/// Documenta o controle de acesso (cadeado, perfil exigido, 401 e 403) a partir dos atributos dos endpoints,
/// para que a documentação não divirja da autorização aplicada.
/// </summary>
public class AccessControlOperationFilter : IOperationFilter
{
    private const string PublicAccess = "Público";
    private const string AuthenticatedAccess = "Usuário autenticado";
    private const string SelfOrAdminAccess = "Próprio usuário ou Administrador";
    private const string AdminAccess = "Administrador";

    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        IList<object> metadata = context.ApiDescription.ActionDescriptor.EndpointMetadata;

        bool requiresAuthentication = metadata.OfType<IAuthorizeData>().Any() && !metadata.OfType<IAllowAnonymous>().Any();
        bool isAdminOnly = metadata.OfType<IsAdminAttribute>().Any();
        bool isSelfOrAdminOnly = metadata.OfType<IsSelfOrAdminAttribute>().Any();

        string access = isAdminOnly ? AdminAccess
            : isSelfOrAdminOnly ? SelfOrAdminAccess
            : requiresAuthentication ? AuthenticatedAccess
            : PublicAccess;

        operation.Description = $"**Acesso:** {access}\n\n{operation.Description}".TrimEnd();

        if (access == PublicAccess)
            return;

        operation.Security.Add(BearerSecurity.CreateRequirement());

        if (requiresAuthentication)
            operation.Responses.TryAdd(StatusCodes.Status401Unauthorized.ToString(), ErrorExamples.CreateResponse(
                "Token ausente, inválido ou expirado.", ExceptionHandlingMiddleware.UnauthorizedMessage, context));

        if (isAdminOnly || isSelfOrAdminOnly)
            operation.Responses.TryAdd(StatusCodes.Status403Forbidden.ToString(), ErrorExamples.CreateResponse(
                // Sem [Authorize], o filtro de perfil é o primeiro a barrar a requisição: token ausente também resulta em 403.
                requiresAuthentication ? "O perfil do usuário não permite esta operação." : "Token ausente, inválido ou sem o perfil exigido.",
                isAdminOnly ? IsAdminAttribute.AdminOnlyMessage : IsSelfOrAdminAttribute.SelfOrAdminOnlyMessage,
                context));
    }
}
