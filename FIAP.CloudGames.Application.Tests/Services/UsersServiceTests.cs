using FIAP.CloudGames.Application.DTOs.User;
using FIAP.CloudGames.Application.Services;
using FIAP.CloudGames.Domain.Entities;
using FIAP.CloudGames.Domain.Exceptions;
using FIAP.CloudGames.Domain.Repositories;
using FIAP.CloudGames.Infra.Security;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace FIAP.CloudGames.Application.Tests.Services;

public class UsersServiceTests
{
    private const string Senha = "Senha@123";

    private readonly Mock<IUserRepository> _usersRepository = new();
    private readonly UsersService _sut;

    public UsersServiceTests()
    {
        _sut = new UsersService(_usersRepository.Object, NullLogger<UsersService>.Instance);
    }

    // ---------- CreateUser ----------

    [Fact]
    public void CreateUser_ComDadosValidos_PersisteUsuarioComSenhaHasheada()
    {
        User? persistido = null;
        _usersRepository.Setup(r => r.CreateUser(It.IsAny<User>()))
            .Callback<User>(u => persistido = u);

        var result = _sut.CreateUser(new CreateUserDto("Maria", "maria@email.com", Senha));

        Assert.True(result.IsSuccess);
        Assert.NotNull(persistido);
        Assert.Equal("maria@email.com", persistido!.Email);
        Assert.Equal(SecurityHelper.HashPassword(Senha), persistido.PasswordHash);
        Assert.NotEqual(Senha, persistido.PasswordHash);
    }

    [Fact]
    public void CreateUser_EmailJaCadastrado_RetornaFalhaSemPersistir()
    {
        _usersRepository.Setup(r => r.VerifyIfExist("maria@email.com")).Returns(true);

        var result = _sut.CreateUser(new CreateUserDto("Maria", "maria@email.com", Senha));

        Assert.False(result.IsSuccess);
        Assert.Equal("Usuário já cadastrado no sistema", result.Message);
        _usersRepository.Verify(r => r.CreateUser(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public void CreateUser_ColisaoConcorrenteNoIndiceUnico_RetornaFalhaAmigavel()
    {
        _usersRepository.Setup(r => r.CreateUser(It.IsAny<User>()))
            .Throws(new DuplicateEntityException("duplicado", new Exception("unique index")));

        var result = _sut.CreateUser(new CreateUserDto("Maria", "maria@email.com", Senha));

        Assert.False(result.IsSuccess);
        Assert.Equal("Usuário já cadastrado no sistema", result.Message);
    }

    // RED: falha hoje. O e-mail é gravado sem normalização (o EmailValueObject só normaliza na validação).
    // Resultado: "Maria@Email.COM" e "maria@email.com" viram contas distintas.
    [Fact]
    public void CreateUser_ComEmailComMaiusculasEEspacos_ArmazenaEmailNormalizado()
    {
        User? persistido = null;
        _usersRepository.Setup(r => r.CreateUser(It.IsAny<User>()))
            .Callback<User>(u => persistido = u);

        _sut.CreateUser(new CreateUserDto("Maria", "  Maria@Email.COM ", Senha));

        Assert.NotNull(persistido);
        Assert.Equal("maria@email.com", persistido!.Email);
    }

    // ---------- UpdateUser ----------

    [Fact]
    public void UpdateUser_UsuarioInexistente_RetornaFalha()
    {
        var id = Guid.NewGuid();
        _usersRepository.Setup(r => r.GetActiveUserById(id)).Returns((User?)null);

        var result = _sut.UpdateUser(id, new UpdateUserDto("Novo", null, null));

        Assert.False(result.IsSuccess);
        Assert.Equal("Usuário não encontrado.", result.Message);
    }

    [Fact]
    public void UpdateUser_EmailEmUsoPorOutroUsuario_RetornaFalhaSemAtualizar()
    {
        var user = new User("Maria", "maria@email.com", "hash");
        _usersRepository.Setup(r => r.GetActiveUserById(user.Id)).Returns(user);
        _usersRepository.Setup(r => r.VerifyIfExist("outro@email.com", user.Id)).Returns(true);

        var result = _sut.UpdateUser(user.Id, new UpdateUserDto(null, "outro@email.com", null));

        Assert.False(result.IsSuccess);
        Assert.Equal("O e-mail informado já está em uso por outro usuário.", result.Message);
        _usersRepository.Verify(r => r.UpdateUser(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public void UpdateUser_SemEmail_NaoVerificaDuplicidadeDeEmail()
    {
        var user = new User("Maria", "maria@email.com", "hash");
        _usersRepository.Setup(r => r.GetActiveUserById(user.Id)).Returns(user);

        var result = _sut.UpdateUser(user.Id, new UpdateUserDto("Maria Silva", null, null));

        Assert.True(result.IsSuccess);
        Assert.Equal("Maria Silva", user.Name);
        _usersRepository.Verify(r => r.VerifyIfExist(It.IsAny<string>(), It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public void UpdateUser_ComNovaSenha_ArmazenaHashDaNovaSenha()
    {
        var user = new User("Maria", "maria@email.com", "hash-antigo");
        _usersRepository.Setup(r => r.GetActiveUserById(user.Id)).Returns(user);

        _sut.UpdateUser(user.Id, new UpdateUserDto(null, null, "NovaSenha@1"));

        Assert.Equal(SecurityHelper.HashPassword("NovaSenha@1"), user.PasswordHash);
        _usersRepository.Verify(r => r.UpdateUser(user), Times.Once);
    }

    [Fact]
    public void UpdateUser_ColisaoConcorrenteNoIndiceUnico_RetornaFalhaAmigavel()
    {
        var user = new User("Maria", "maria@email.com", "hash");
        _usersRepository.Setup(r => r.GetActiveUserById(user.Id)).Returns(user);
        _usersRepository.Setup(r => r.UpdateUser(It.IsAny<User>()))
            .Throws(new DuplicateEntityException("duplicado", new Exception("unique index")));

        var result = _sut.UpdateUser(user.Id, new UpdateUserDto(null, null, null));

        Assert.False(result.IsSuccess);
        Assert.Equal("O e-mail informado já está em uso por outro usuário.", result.Message);
    }

    // ---------- DeactivateUser / consultas ----------

    [Fact]
    public void DeactivateUser_UsuarioInexistente_RetornaFalha()
    {
        var id = Guid.NewGuid();
        _usersRepository.Setup(r => r.GetActiveUserById(id)).Returns((User?)null);

        var result = _sut.DeactivateUser(id);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public void DeactivateUser_UsuarioExistente_DesativaEPersiste()
    {
        var user = new User("Maria", "maria@email.com", "hash");
        _usersRepository.Setup(r => r.GetActiveUserById(user.Id)).Returns(user);

        var result = _sut.DeactivateUser(user.Id);

        Assert.True(result.IsSuccess);
        Assert.False(user.IsActive);
        _usersRepository.Verify(r => r.UpdateUser(user), Times.Once);
    }

    [Fact]
    public void GetUserById_UsuarioInexistente_RetornaFalha()
    {
        var id = Guid.NewGuid();
        _usersRepository.Setup(r => r.GetActiveUserById(id)).Returns((User?)null);

        var result = _sut.GetUserById(id);

        Assert.False(result.IsSuccess);
        Assert.Equal("Usuário não encontrado.", result.Message);
    }

    [Fact]
    public void GetUserById_UsuarioExistente_MapeiaParaDtoSemExporSenha()
    {
        var user = new User("Maria", "maria@email.com", "hash-secreto");
        _usersRepository.Setup(r => r.GetActiveUserById(user.Id)).Returns(user);

        var result = _sut.GetUserById(user.Id);

        Assert.True(result.IsSuccess);
        Assert.Equal(user.Id, result.Value.Id);
        Assert.Equal("maria@email.com", result.Value.Email);
        // UserDto não possui campo de senha: garantia estrutural de que o hash não é exposto.
        Assert.DoesNotContain(typeof(UserDto).GetProperties(), p => p.Name == nameof(User.PasswordHash));
    }
}
