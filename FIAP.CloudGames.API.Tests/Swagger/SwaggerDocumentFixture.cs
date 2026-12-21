using FIAP.CloudGames.API.Config;
using FIAP.CloudGames.API.Controllers;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.Swagger;

namespace FIAP.CloudGames.API.Tests.Swagger;

/// <summary>Gera o documento com a configuração real da API, sem subir servidor, SQL Server nem MongoDB.</summary>
public class SwaggerDocumentFixture
{
    public OpenApiDocument Document { get; }
    public IReadOnlyList<ControllerActionDescriptor> Actions { get; }

    public SwaggerDocumentFixture()
    {
        WebApplicationBuilder builder = WebApplication.CreateBuilder();
        builder.Services.AddControllerConfig(builder.Configuration);
        builder.Services.AddControllers().AddApplicationPart(typeof(GamesController).Assembly);
        builder.Services.AddSwaggerConfig();

        using WebApplication app = builder.Build();

        Document = app.Services.GetRequiredService<ISwaggerProvider>().GetSwagger(SwaggerConfiguration.DocumentName);
        Actions = app.Services.GetRequiredService<IActionDescriptorCollectionProvider>()
            .ActionDescriptors.Items.OfType<ControllerActionDescriptor>().ToList();
    }

    public IEnumerable<(string Name, OpenApiOperation Operation)> Operations =>
        from path in Document.Paths
        from operation in path.Value.Operations
        select ($"{operation.Key.ToString().ToUpperInvariant()} {path.Key}", operation.Value);

    public OpenApiOperation GetOperation(string name) => Operations.Single(o => o.Name == name).Operation;
}
