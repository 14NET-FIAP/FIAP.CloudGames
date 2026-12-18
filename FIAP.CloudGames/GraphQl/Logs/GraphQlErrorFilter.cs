using FIAP.CloudGames.Domain.Exceptions;

namespace FIAP.CloudGames.API.GraphQl.Logs;

public class GraphQlErrorFilter(ILogger<GraphQlErrorFilter> logger) : IErrorFilter
{
    public IError OnError(IError error)
    {
        if(error.Exception is null) return error;

        logger.LogError(error.Exception, "Erro na execução do GraphQL em {Path}", error.Path);
        
        return error.Exception is DomainException 
        ? error.WithMessage(error.Exception.Message)
        : error.WithMessage("Ocorreu um erro inesperado");
    }
}
