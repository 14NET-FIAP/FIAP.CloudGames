using FIAP.CloudGames.Domain.Entities;
using System.ComponentModel.DataAnnotations;

namespace FIAP.CloudGames.Application.DTOs.Games;

/// <summary>Dados para cadastrar um jogo.</summary>
/// <param name="title" example="Algoritmos Quest">Título do jogo. Não pode se repetir para a mesma data de lançamento.</param>
/// <param name="description" example="Aprenda algoritmos jogando">Descrição do jogo.</param>
/// <param name="price" example="59.90">Preço cheio, sem desconto. Não pode ser negativo.</param>
/// <param name="releaseDate" example="2026-01-15T00:00:00Z">Data de lançamento.</param>
public record CreateGameDto(
    string title, 
    string description, 
    decimal price, 
    DateTime releaseDate) : IValidatableObject
{
    public const string DescriptionRequiredMessage = "A descrição é obrigatória";

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (string.IsNullOrWhiteSpace(title))
            yield return new ValidationResult(Game.TitleRequiredMessage, [nameof(title)]);

        if (string.IsNullOrWhiteSpace(description))
            yield return new ValidationResult(DescriptionRequiredMessage, [nameof(description)]);


        if (price < Game.MinPrice)
            yield return new ValidationResult(Game.NegativePriceMessage, [nameof(price)]);
    }
}
