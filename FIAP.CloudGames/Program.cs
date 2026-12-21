using FIAP.CloudGames.API.Config;
using FIAP.CloudGames.API.Middlewares;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

//Adicionar Configs
builder.Services.AddDependencyInjection();
builder.Services.AddAppConnections(builder.Configuration);
builder.Services.AddAuthenticationJwt(builder.Configuration);
builder.Services.AddControllerConfig(builder.Configuration);
builder.Services.AddSwaggerConfig();
builder.Services.AddMongoDbLogging(builder.Configuration);
builder.Services.AddGraphQlConfigs();



var app = builder.Build();

app.UseApiMiddlewares();

if (app.Environment.IsDevelopment())
{
    app.UseSwaggerConfig();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.MapGraphQL();

app.Run();
