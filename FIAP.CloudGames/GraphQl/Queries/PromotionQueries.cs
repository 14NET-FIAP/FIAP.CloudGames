using FIAP.CloudGames.API.Config;
using FIAP.CloudGames.API.GraphQl.Errors;
using FIAP.CloudGames.Application.DTOs.Promotion;
using FIAP.CloudGames.Application.Interfaces;
using FIAP.CloudGames.Domain.Services;
using HotChocolate.Authorization;

namespace FIAP.CloudGames.API.GraphQl.Queries;

[ExtendObjectType(typeof(GameQueries))]
public class PromotionQueries
{
    [Authorize(Policy = GraphQLConfig.AdminPolicy)]
    [UseFiltering]
    [UseSorting]
    public async Task<IEnumerable<PromotionListDto>> GetPromotions([Service] IPromotionService promotionService, CancellationToken ct)
    {
        ResultList<PromotionListDto> result = await promotionService.GetAllPromotionsAsync(ct);

        return result.IsSuccess ? result.Value : throw GraphQlErrors.Business(result.Message);
    }
}
