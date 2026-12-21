using System.ComponentModel.DataAnnotations;

namespace FIAP.CloudGames.Application.DTOs.Library;

/// <summary>Dados para adicionar um jogo a uma biblioteca.</summary>
/// <param name="GameId" example="7c9e6679-7425-40de-944b-e07fc1f90ae7">Identificador do jogo. Ele precisa estar ativo.</param>
/// <param name="PricePaid" example="47.92">Preço pago. Opcional: quando omitido, é calculado com o preço atual e o maior desconto vigente. Não pode ser negativo.</param>
public record AddGameToLibraryDto(Guid GameId, decimal? PricePaid = null) : IValidatableObject
{
    public const string GameIdRequiredMessage = "O identificador do jogo é obrigatório.";
    public const string NegativePricePaidMessage = "O preço pago não pode ser negativo.";

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (GameId == Guid.Empty)
            yield return new ValidationResult(GameIdRequiredMessage, [nameof(GameId)]);

        if (PricePaid < 0)
            yield return new ValidationResult(NegativePricePaidMessage, [nameof(PricePaid)]);
    }
}
