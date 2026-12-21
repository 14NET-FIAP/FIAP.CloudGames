using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FIAP.CloudGames.Application.DTOs.Library;

/// <summary>Jogo adquirido, presente na biblioteca do usuário.</summary>
/// <param name="GameId" example="7c9e6679-7425-40de-944b-e07fc1f90ae7">Identificador do jogo.</param>
/// <param name="Title" example="Algoritmos Quest">Título do jogo.</param>
/// <param name="Description" example="Aprenda algoritmos jogando">Descrição do jogo.</param>
/// <param name="PricePaid" example="47.92">Preço registrado na aquisição.</param>
/// <param name="ReleaseDate" example="2026-01-15T00:00:00Z">Data de lançamento.</param>
/// <param name="AcquisitionDate" example="2026-12-20T14:30:00Z">Data e hora da aquisição, em UTC.</param>
public record LibraryListGamesDto(
    Guid GameId,
    string Title,
    string Description,
    decimal PricePaid,
    DateTime? ReleaseDate,
    DateTime AcquisitionDate
);
