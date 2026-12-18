using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FIAP.CloudGames.Domain.ReadModels;

public sealed class GameCatalogRow
{
    public Guid Id { get; set; }
    public string Title {get; set;} = string.Empty;
    public string Description {get; set;} = string.Empty;
    public decimal OriginalPrice {get; set;}
    public decimal DiscountPercentage { get; set; }
    public decimal FinalPrice { get; set;}
    public DateTime? ReleaseDate {get; set;}
}
