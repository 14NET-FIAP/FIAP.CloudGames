namespace FIAP.CloudGames.Application.DTOs.Promotion;

/// <summary>Promoção cadastrada, ativa ou não.</summary>
/// <param name="Id" example="c56a4180-65aa-42ec-a945-5fd21dec0538">Identificador da promoção.</param>
/// <param name="GameId" example="7c9e6679-7425-40de-944b-e07fc1f90ae7">Identificador do jogo em promoção.</param>
/// <param name="DiscountPercentage" example="20">Percentual de desconto, de 0 a 100.</param>
/// <param name="StartDate" example="2026-12-01T00:00:00Z">Início da vigência, em UTC.</param>
/// <param name="EndDate" example="2026-12-31T23:59:59Z">Fim da vigência, em UTC.</param>
/// <param name="IsActive" example="true">Indica se a promoção está ativa. Uma promoção ativa só gera desconto dentro da vigência.</param>
/// <param name="CreatedAt" example="2026-11-25T10:00:00Z">Data e hora do cadastro, em UTC.</param>
public record PromotionListDto(
    Guid Id,
    Guid GameId,
    decimal DiscountPercentage,
    DateTime StartDate,
    DateTime EndDate,
    bool IsActive,
    DateTime CreatedAt);
