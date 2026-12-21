using FIAP.CloudGames.Domain.Entities;
using FIAP.CloudGames.Domain.Services;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;

namespace FIAP.CloudGames.Application.DTOs.Promotion;

/// <summary>Dados para atualizar uma promoção. Todos os campos são substituídos.</summary>
/// <param name="DiscountPercentage" example="20">Percentual de desconto, de 0 a 100.</param>
/// <param name="StartDate" example="2026-12-01T00:00:00Z">Início da vigência, em UTC.</param>
/// <param name="EndDate" example="2026-12-31T23:59:59Z">Fim da vigência, em UTC. Não pode ser anterior ao início. Sem horário, a promoção termina à meia-noite do dia informado.</param>
/// <param name="GameId" example="7c9e6679-7425-40de-944b-e07fc1f90ae7">Identificador do jogo em promoção. Ele precisa estar cadastrado.</param>
public record UpdatePromotionDto(
    decimal DiscountPercentage,
    DateTime StartDate,
    DateTime EndDate,
    Guid GameId
) :  IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!Domain.Entities.Promotion.IsValidPeriod(StartDate, EndDate))
            yield return new ValidationResult(Domain.Entities.Promotion.InvalidPeriodMessage, [nameof(EndDate)]);

        if (!Domain.Entities.Promotion.IsValidDiscount(DiscountPercentage))
            yield return new ValidationResult(Domain.Entities.Promotion.InvalidDiscountMessage, [nameof(DiscountPercentage)]);
    }
}

