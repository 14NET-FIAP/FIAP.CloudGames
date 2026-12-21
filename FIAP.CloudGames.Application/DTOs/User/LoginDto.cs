using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FIAP.CloudGames.Application.DTOs.User;

/// <summary>Credenciais de acesso.</summary>
/// <param name="Email" example="maria@email.com">E-mail cadastrado.</param>
/// <param name="Password" example="Senha@123">Senha do usuário.</param>
public record LoginDto(
    string Email,
    string Password
);
