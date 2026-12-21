using FIAP.CloudGames.API.Attributes;
using FIAP.CloudGames.Application.DTOs.User;
using FIAP.CloudGames.Application.Interfaces;
using FIAP.CloudGames.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FIAP.CloudGames.API.Controllers;

/// <summary>Autenticação com e-mail e senha.</summary>
[ApiController]
[Route("api/[controller]")]
[AllowAnonymous]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    /// <summary>Autentica o usuário e retorna o token JWT</summary>
    /// <remarks>
    /// O token vem no campo `value` e vale pelo período definido em `Jwt:ExpirationInDays` (2 dias por padrão). Use-o no botão **Authorize** para acessar os demais endpoints.
    ///
    /// **Regras**
    /// - O usuário precisa estar ativo.
    /// </remarks>
    /// <param name="login">Credenciais de acesso.</param>
    /// <response code="200">Login realizado; o token JWT vem em `value`.</response>
    /// <response code="400">E-mail ou senha não informados.</response>
    /// <response code="401">E-mail ou senha incorretos, ou usuário desativado.</response>
    [HttpPost("login")]
    [ProducesResponseType(typeof(Domain.Services.Result<string>), StatusCodes.Status200OK)]
    [ProducesError(StatusCodes.Status400BadRequest,
        ValidationErrors = ["The Email field is required.; The Password field is required."])]
    [ProducesError(StatusCodes.Status401Unauthorized,
        BusinessErrors = [AuthService.InvalidCredentialsMessage])]
    public IActionResult Login([FromBody] LoginDto login)
    {
        var result = _authService.Login(login);

        return result.IsSuccess ? Ok(result) : Unauthorized(result);

    }

    //[HttpPost("RefreshToken")]
    //[Authorize]
    //public IActionResult RefreshToken()
    //{
    //     new NotImplementedException();
    //    return Ok();
    //}
}
