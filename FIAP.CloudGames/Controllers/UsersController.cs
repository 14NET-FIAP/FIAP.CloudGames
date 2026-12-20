using FIAP.CloudGames.API.Attributes;
using FIAP.CloudGames.Application.DTOs.User;
using FIAP.CloudGames.Application.Interfaces;
using FIAP.CloudGames.Domain.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FIAP.CloudGames.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IUsersService _usersService;
    public UsersController(IUsersService usersService) => _usersService = usersService;

    /// <summary>Cria um novo usuário.</summary>
    /// <response code="201">Criou.</response>
    /// <response code="400">Falha retornada pelo serviço.</response>
    [HttpPost]
    [AllowAnonymous]
    public IActionResult CreateUser([FromBody] CreateUserDto userDto)
    {
        var result = _usersService.CreateUser(userDto);

        if(!result.IsSuccess)
            return BadRequest(result);

        return Created();
    }

    /// <summary>Retorna todos os usuários existentes.</summary>
    /// <response code="400">Falha retornada pelo serviço.</response>
    /// <response code="401">Não autorizado.</response>
    [HttpGet]
    [IsAdmin]
    public async Task<IActionResult> GetAllUsers(CancellationToken ct)
    {
        ResultList<UserDto> result = await _usersService.GetAllUsersAsync(ct);

        return result.IsSuccess ? Ok(result.Value) : BadRequest(result);
    }

    /// <summary>Retorna o usuário especificado.</summary>
    /// <response code="400">Falha retornada pelo serviço.</response>
    [HttpGet("{id:guid}")]
    [IsSelfOrAdmin]
    public IActionResult GetUserById(Guid id)
    {
        FIAP.CloudGames.Domain.Services.Result<UserDto> result = _usersService.GetUserById(id);

        return result.IsSuccess ? Ok(result.Value) : BadRequest(result);
    }

    /// <summary>Atualiza o usuário especificado.</summary>
    /// <response code="204">No content.</response>
    /// <response code="400">Falha retornada pelo serviço.</response>
    [HttpPut("{id:guid}")]
    [IsSelfOrAdmin]
    public IActionResult UpdateUser([FromBody] UpdateUserDto userDto, Guid id)
    {
        Result result = _usersService.UpdateUser(id, userDto);

        return result.IsSuccess ? NoContent() : BadRequest(result);
    }

    /// <summary>Desativa o usuário especificado.</summary>
    /// <response code="204">No content.</response>
    /// <response code="400">Falha retornada pelo serviço.</response>
    [HttpDelete("{id:guid}")]
    [IsSelfOrAdmin]
    public IActionResult DeactivateUser(Guid id)
    {
        Result result = _usersService.DeactivateUser(id);

        return result.IsSuccess ? NoContent() : BadRequest(result);
    }
}
