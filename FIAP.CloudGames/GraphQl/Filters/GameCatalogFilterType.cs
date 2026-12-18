using FIAP.CloudGames.Domain.ReadModels;
using HotChocolate.Data.Filters;

namespace FIAP.CloudGames.API.GraphQl.Filters;

public class GameCatalogFilterType : FilterInputType<GameCatalogRow>
{
    protected override void Configure(IFilterInputTypeDescriptor<GameCatalogRow> descriptor){
        descriptor.BindFieldsExplicitly();
        descriptor.Field(g => g.Id);
        descriptor.Field(g => g.Title);
        descriptor.Field(g => g.Description);
        descriptor.Field(g => g.OriginalPrice);
        descriptor.Field(g => g.DiscountPercentage);
        descriptor.Field(g => g.FinalPrice);
        descriptor.Field(g => g.ReleaseDate);
    }
}