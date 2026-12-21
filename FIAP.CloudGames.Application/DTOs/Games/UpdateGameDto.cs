namespace FIAP.CloudGames.Application.DTOs.Games;

/// <summary>Dados para atualizar um jogo. Campos omitidos, nulos ou em branco mantêm o valor atual.</summary>
/// <param name="id" example="7c9e6679-7425-40de-944b-e07fc1f90ae7">Ignorado: o jogo atualizado é sempre o informado na rota.</param>
/// <param name="title" example="Algoritmos Quest II">Novo título.</param>
/// <param name="description" example="Aprenda estruturas de dados jogando">Nova descrição.</param>
/// <param name="price" example="79.90">Novo preço cheio. Não pode ser negativo.</param>
/// <param name="releaseDate" example="2026-06-01T00:00:00Z">Nova data de lançamento.</param>
public record UpdateGameDto(
    Guid? id,
    string? title,
    string? description,
    decimal? price,
    DateTime? releaseDate);
