using FIAP.CloudGames.Application.DTOs.Games;
using FIAP.CloudGames.Application.DTOs.Library;
using FIAP.CloudGames.Application.DTOs.Promotion;
using FIAP.CloudGames.Application.DTOs.User;
using FIAP.CloudGames.Domain.Entities;
using FIAP.CloudGames.Domain.ValueObjects;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace FIAP.CloudGames.API.Swagger.Filters;

/// <summary>
/// Publica no schema os limites definidos no domínio. Os DTOs validam com IValidatableObject,
/// que o Swashbuckle não consegue ler; aqui os limites vêm das mesmas constantes usadas na validação.
/// </summary>
public class DomainRulesSchemaFilter : ISchemaFilter
{
    private static readonly Dictionary<(Type Dto, string Property), Action<OpenApiSchema>> Rules = new()
    {
        [(typeof(LoginDto), nameof(LoginDto.Email))] = Email,
        [(typeof(LoginDto), nameof(LoginDto.Password))] = schema => schema.Format = "password",

        [(typeof(CreateUserDto), nameof(CreateUserDto.Name))] = NotEmpty,
        [(typeof(CreateUserDto), nameof(CreateUserDto.Email))] = Email,
        [(typeof(CreateUserDto), nameof(CreateUserDto.Password))] = StrongPassword,

        [(typeof(UpdateUserDto), nameof(UpdateUserDto.Name))] = NotEmpty,
        [(typeof(UpdateUserDto), nameof(UpdateUserDto.Email))] = Email,
        [(typeof(UpdateUserDto), nameof(UpdateUserDto.Password))] = StrongPassword,

        [(typeof(CreateGameDto), nameof(CreateGameDto.title))] = NotEmpty,
        [(typeof(CreateGameDto), nameof(CreateGameDto.description))] = NotEmpty,
        [(typeof(CreateGameDto), nameof(CreateGameDto.price))] = Price,
        [(typeof(UpdateGameDto), nameof(UpdateGameDto.price))] = Price,

        [(typeof(CreatePromotionDto), nameof(CreatePromotionDto.DiscountPercentage))] = Discount,
        [(typeof(UpdatePromotionDto), nameof(UpdatePromotionDto.DiscountPercentage))] = Discount,

        [(typeof(AddGameToLibraryDto), nameof(AddGameToLibraryDto.PricePaid))] = Price,
    };

    public void Apply(OpenApiSchema schema, SchemaFilterContext context)
    {
        if (context.MemberInfo?.DeclaringType is not { } dto)
            return;

        if (Rules.TryGetValue((dto, context.MemberInfo.Name), out Action<OpenApiSchema>? applyRule))
            applyRule(schema);
    }

    private static void NotEmpty(OpenApiSchema schema) => schema.MinLength = 1;

    private static void Email(OpenApiSchema schema) => schema.Format = "email";

    private static void StrongPassword(OpenApiSchema schema)
    {
        schema.Format = "password";
        schema.MinLength = PasswordValueObject.MinLength;
    }

    private static void Price(OpenApiSchema schema) => schema.Minimum = Game.MinPrice;

    private static void Discount(OpenApiSchema schema)
    {
        schema.Minimum = Promotion.MinDiscountPercentage;
        schema.Maximum = Promotion.MaxDiscountPercentage;
    }
}
