using FIAP.CloudGames.API.Attributes;
using FIAP.CloudGames.Application.DTOs.User;
using FIAP.CloudGames.Application.Interfaces;
using FIAP.CloudGames.Application.Services;
using FIAP.CloudGames.Domain.Services;
using FIAP.CloudGames.Domain.ValueObjects;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FIAP.CloudGames.API.Controllers;

/// <summary>Cadastro e gerenciamento de usuários.</summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IUsersService _usersService;
    public UsersController(IUsersService usersService) => _usersService = usersService;

    /// <summary>Cadastra um usuário</summary>
    /// <remarks>
    /// **Regras**
    /// - O nome é obrigatório.
    /// - O e-mail precisa ter formato válido e ser único, inclusive em relação a usuários desativados.
    /// - A senha precisa ter no mínimo 8 caracteres, com letras, números e caracteres especiais.
    /// - Todo cadastro recebe o perfil **Usuário**.
    /// </remarks>
    /// <param name="userDto">Dados do usuário.</param>
    /// <response code="201">Usuário cadastrado.</response>
    /// <response code="400">Dados inválidos ou e-mail já cadastrado.</response>
    [HttpPost]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesError(StatusCodes.Status400BadRequest,
        ValidationErrors =
        [
            CreateUserDto.NameRequiredMessage,
            EmailValueObject.InvalidFormatMessage,
            PasswordValueObject.WeakPasswordMessage
        ],
        BusinessErrors = [UsersService.UserAlreadyExistsMessage])]
    public IActionResult CreateUser([FromBody] CreateUserDto userDto)
    {
        var result = _usersService.CreateUser(userDto);

        if(!result.IsSuccess)
            return BadRequest(result);

        return Created();
    }

    /// <summary>Lista os usuários ativos</summary>
    /// <remarks>
    /// **Regras**
    /// - Retorna apenas usuários ativos, em ordem alfabética.
    /// </remarks>
    /// <response code="200">Usuários ativos.</response>
    [HttpGet]
    [IsAdmin]
    [ProducesResponseType(typeof(IEnumerable<UserDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllUsers(CancellationToken ct)
    {
        ResultList<UserDto> result = await _usersService.GetAllUsersAsync(ct);

        return result.IsSuccess ? Ok(result.Value) : BadRequest(result);
    }

    /// <summary>Consulta um usuário</summary>
    /// <remarks>
    /// **Regras**
    /// - O usuário só consulta os próprios dados; o administrador consulta os de qualquer um.
    /// - Usuários desativados não são retornados.
    /// </remarks>
    /// <param name="id">Identificador do usuário.</param>
    /// <response code="200">Dados do usuário.</response>
    /// <response code="400">Usuário não encontrado ou desativado.</response>
    [HttpGet("{id:guid}")]
    [IsSelfOrAdmin]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
    [ProducesError(StatusCodes.Status400BadRequest,
        BusinessErrors = [UsersService.UserNotFoundMessage])]
    public IActionResult GetUserById(Guid id)
    {
        FIAP.CloudGames.Domain.Services.Result<UserDto> result = _usersService.GetUserById(id);

        return result.IsSuccess ? Ok(result.Value) : BadRequest(result);
    }

    /// <summary>Atualiza um usuário</summary>
    /// <remarks>
    /// **Regras**
    /// - Atualização parcial: campos omitidos ou nulos mantêm o valor atual.
    /// - Os campos enviados seguem as regras do cadastro.
    /// - O e-mail não pode estar em uso por outro usuário.
    /// - O perfil de acesso não pode ser alterado.
    /// </remarks>
    /// <param name="userDto">Dados a atualizar.</param>
    /// <param name="id">Identificador do usuário.</param>
    /// <response code="204">Usuário atualizado.</response>
    /// <response code="400">Dados inválidos, e-mail em uso ou usuário não encontrado.</response>
    [HttpPut("{id:guid}")]
    [IsSelfOrAdmin]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesError(StatusCodes.Status400BadRequest,
        ValidationErrors =
        [
            UpdateUserDto.EmptyNameMessage,
            EmailValueObject.InvalidFormatMessage,
            PasswordValueObject.WeakPasswordMessage
        ],
        BusinessErrors =
        [
            UsersService.UserNotFoundMessage,
            UsersService.EmailInUseMessage
        ])]
    public IActionResult UpdateUser([FromBody] UpdateUserDto userDto, Guid id)
    {
        Result result = _usersService.UpdateUser(id, userDto);

        return result.IsSuccess ? NoContent() : BadRequest(result);
    }

    /// <summary>Desativa um usuário</summary>
    /// <remarks>
    /// **Regras**
    /// - Exclusão lógica: o registro é mantido, mas o usuário não consegue mais fazer login.
    /// - O e-mail continua reservado e não pode ser usado em um novo cadastro.
    /// </remarks>
    /// <param name="id">Identificador do usuário.</param>
    /// <response code="204">Usuário desativado.</response>
    /// <response code="400">Usuário não encontrado ou já desativado.</response>
    [HttpDelete("{id:guid}")]
    [IsSelfOrAdmin]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesError(StatusCodes.Status400BadRequest,
        BusinessErrors = [UsersService.UserNotFoundMessage])]
    public IActionResult DeactivateUser(Guid id)
    {
        Result result = _usersService.DeactivateUser(id);

        return result.IsSuccess ? NoContent() : BadRequest(result);
    }
}
