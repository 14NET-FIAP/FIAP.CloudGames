using FIAP.CloudGames.Domain.Exceptions;

namespace FIAP.CloudGames.API.GraphQl.Logs;

public class GraphQlErrorFilter(ILogger<GraphQlErrorFilter> logger) : IErrorFilter
{
    public IError OnError(IError error)
    {
        if (IsAccessDenied(error))
            logger.LogWarning("Acesso negado no GraphQL em {Path}: {Reason}", error.Path, error.Message);

        if(error.Exception is null) return error;

        logger.LogError(error.Exception, "Erro na execução do GraphQL em {Path}", error.Path);
        
        return error.Exception is DomainException 
        ? error.WithMessage(error.Exception.Message)
        : error.WithMessage("Ocorreu um erro inesperado");
    }

    private static bool IsAccessDenied(IError error) =>
        error.Code is ErrorCodes.Authentication.NotAuthorized or ErrorCodes.Authentication.NotAuthenticated;
}
