using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FIAP.CloudGames.Domain.ReadModels;

/// <summary>Jogo ativo do catálogo, com o maior desconto vigente já aplicado.</summary>
public sealed class GameCatalogRow
{
    /// <summary>Identificador do jogo.</summary>
    /// <example>7c9e6679-7425-40de-944b-e07fc1f90ae7</example>
    public Guid Id { get; set; }

    /// <summary>Título do jogo.</summary>
    /// <example>Algoritmos Quest</example>
    public string Title {get; set;} = string.Empty;

    /// <summary>Descrição do jogo.</summary>
    /// <example>Aprenda algoritmos jogando</example>
    public string Description {get; set;} = string.Empty;

    /// <summary>Preço cheio, sem desconto.</summary>
    /// <example>59.90</example>
    public decimal OriginalPrice {get; set;}

    /// <summary>Maior desconto vigente, em percentual; 0 quando não há promoção.</summary>
    /// <example>20</example>
    public decimal DiscountPercentage { get; set; }

    /// <summary>Preço com o desconto aplicado, arredondado para 2 casas decimais.</summary>
    /// <example>47.92</example>
    public decimal FinalPrice { get; set;}

    /// <summary>Data de lançamento.</summary>
    /// <example>2026-01-15T00:00:00Z</example>
    public DateTime? ReleaseDate {get; set;}
}
