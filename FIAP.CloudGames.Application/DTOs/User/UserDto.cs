using FIAP.CloudGames.Domain.Enums;

namespace FIAP.CloudGames.Application.DTOs.User;

/// <summary>Usuário ativo. A senha nunca é retornada.</summary>
/// <param name="Id" example="9b2d4c1a-5f3e-4a7b-8c6d-1e2f3a4b5c6d">Identificador do usuário.</param>
/// <param name="Name" example="Maria Silva">Nome do usuário.</param>
/// <param name="Email" example="maria@email.com">E-mail de acesso.</param>
/// <param name="TypeUser">Perfil de acesso.</param>
/// <param name="CreatedAt" example="2026-12-01T10:00:00Z">Data e hora do cadastro, em UTC.</param>
public record UserDto(
    Guid Id,
    string Name,
    string Email,
    TypeUserEnum TypeUser,
    DateTime CreatedAt);
