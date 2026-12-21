using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FIAP.CloudGames.Application.DTOs.Games;

/// <summary>Jogo ativo do catálogo, com o preço final já calculado.</summary>
/// <param name="id" example="7c9e6679-7425-40de-944b-e07fc1f90ae7">Identificador do jogo.</param>
/// <param name="title" example="Algoritmos Quest">Título do jogo.</param>
/// <param name="description" example="Aprenda algoritmos jogando">Descrição do jogo.</param>
/// <param name="originalPrice" example="59.90">Preço cheio, sem desconto.</param>
/// <param name="priceWithDiscount" example="47.92">Preço com o maior desconto vigente; igual ao preço cheio quando não há promoção.</param>
/// <param name="releaseDate" example="2026-01-15T00:00:00Z">Data de lançamento.</param>
public record GamesListDto(
    Guid id,
    string title,
    string description,
    decimal originalPrice,
    decimal priceWithDiscount,
    DateTime releaseDate
    );
