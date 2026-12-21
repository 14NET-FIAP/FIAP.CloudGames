using FIAP.CloudGames.API.Swagger;
using FIAP.CloudGames.API.Swagger.Filters;
using FIAP.CloudGames.API.Swagger.GraphQl;
using FIAP.CloudGames.Application.DTOs.User;
using FIAP.CloudGames.Domain.Enums;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerUI;

namespace FIAP.CloudGames.API.Config;

public static class SwaggerConfiguration
{
    public const string DocumentName = "v1";

    private const string Title = "FIAP Cloud Games API";

    private const string Description = """
        API REST para cadastro de usuários, catálogo de jogos, promoções e biblioteca de jogos adquiridos.

        ### Como se autenticar
        1. Cadastre-se em `POST /api/Users` ou use um usuário existente.
        2. Chame `POST /api/Auth/login` e copie o token retornado em `value`.
        3. Clique em **Authorize** e cole apenas o token, sem o prefixo `Bearer`.

        ### Perfis de acesso
        | Perfil | O que pode fazer |
        |---|---|
        | Público | Cadastrar-se, fazer login e verificar a saúde da API |
        | Usuário | Consultar o catálogo, gerenciar os próprios dados e adicionar jogos à própria biblioteca |
        | Administrador | Tudo acima, além de gerenciar jogos, promoções, usuários e bibliotecas |

        ### Formato dos erros
        Todo erro REST segue o mesmo formato: `isSuccess`, `message` e `traceId`. O `traceId` identifica a requisição nos logs
        e não é enviado nas falhas de regra de negócio.

        | Status | Quando ocorre |
        |---|---|
        | 400 | Dados inválidos, regra de negócio violada ou registro não encontrado |
        | 401 | Credenciais incorretas, ou token ausente, inválido ou expirado |
        | 403 | O perfil do usuário não permite a operação |
        | 404 | A rota não existe ou, em `/api/Users/{id}`, o identificador não é um GUID |
        | 405 | A rota não aceita o método HTTP usado |
        | 415 | O corpo da requisição não é JSON |
        | 500 | Erro inesperado |

        ### Convenções
        - Datas seguem a ISO 8601, e a vigência das promoções é avaliada em UTC.
        - Exclusões de usuários, jogos e promoções são lógicas: o registro é desativado, não apagado.
        """;

    public static IServiceCollection AddSwaggerConfig(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();

        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc(DocumentName, new OpenApiInfo
            {
                Title = Title,
                Version = DocumentName,
                Description = Description,
                Contact = new OpenApiContact
                {
                    Name = "Grupo 19 - Pós Tech FIAP (.NET)",
                    Url = new Uri("https://github.com/14NET-FIAP/FIAP.CloudGames")
                }
            });

            options.AddSecurityDefinition(BearerSecurity.SchemeId, BearerSecurity.CreateScheme());
            options.SupportNonNullableReferenceTypes();

            // Os filtros abaixo complementam os comentários XML, por isso são registrados depois deles.
            options.IncludeXmlComments(typeof(SwaggerConfiguration).Assembly, includeControllerXmlComments: true);
            options.IncludeXmlComments(typeof(UserDto).Assembly);
            options.IncludeXmlComments(typeof(TypeUserEnum).Assembly);

            options.SchemaFilter<EnumSchemaFilter>();
            options.SchemaFilter<DomainRulesSchemaFilter>();
            options.SchemaFilter<RequiredPropertiesSchemaFilter>();
            options.OperationFilter<AccessControlOperationFilter>();
            options.OperationFilter<StandardResponsesOperationFilter>();
            options.DocumentFilter<GraphQlDocumentFilter>();
        });

        return services;
    }

    public static IApplicationBuilder UseSwaggerConfig(this IApplicationBuilder app)
    {
        app.UseSwagger();
        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint($"/swagger/{DocumentName}/swagger.json", $"{Title} {DocumentName}");
            options.DocumentTitle = Title;
            options.DocExpansion(DocExpansion.List);
            options.DisplayRequestDuration();
            options.EnableDeepLinking();
            options.EnableFilter();
            options.EnablePersistAuthorization();
        });

        return app;
    }
}
