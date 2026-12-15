using FIAP.CloudGames.Application.DTOs.User;
using FIAP.CloudGames.Application.Services;
using FIAP.CloudGames.Domain.Entities;
using FIAP.CloudGames.Domain.Repositories;
using FIAP.CloudGames.Infra.Security;
using Microsoft.Extensions.Configuration;
using Moq;
using System.IdentityModel.Tokens.Jwt;
using Xunit;

namespace FIAP.CloudGames.Application.Tests.Services;

public class AuthServiceTests
{
    private const string Email = "ana@email.com";
    private const string Senha = "Senha@123";

    private readonly Mock<IUserRepository> _userRepository = new();
    private readonly AuthService _sut;

    public AuthServiceTests()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:SecretKey"] = "chave-secreta-de-teste-com-mais-de-32-caracteres",
                ["Jwt:Issuer"] = "FIAP.CloudGames",
                ["Jwt:Audience"] = "FIAP.CloudGames.Clients",
                ["Jwt:ExpirationInDays"] = "1"
            })
            .Build();

        _sut = new AuthService(_userRepository.Object, configuration);
    }

    [Fact]
    public void Login_ComCredenciaisInvalidas_RetornaFalha()
    {
        _userRepository.Setup(r => r.FindLogin(Email, It.IsAny<string>())).Returns((User?)null);

        var result = _sut.Login(new LoginDto(Email, Senha));

        Assert.False(result.IsSuccess);
        Assert.Equal("Usuário ou senha incorretos", result.Message);
    }

    [Fact]
    public void Login_ComCredenciaisValidas_RetornaJwtComIssuerAudienceEIdentificacaoDoUsuario()
    {
        var user = new User("Ana", Email, SecurityHelper.HashPassword(Senha));
        _userRepository.Setup(r => r.FindLogin(Email, SecurityHelper.HashPassword(Senha))).Returns(user);

        var result = _sut.Login(new LoginDto(Email, Senha));

        Assert.True(result.IsSuccess);
        var token = new JwtSecurityTokenHandler().ReadJwtToken(result.Value);
        Assert.Equal("FIAP.CloudGames", token.Issuer);
        Assert.Contains("FIAP.CloudGames.Clients", token.Audiences);
        Assert.Contains(token.Claims, c => c.Value == user.Id.ToString());
        Assert.Contains(token.Claims, c => c.Value == "User");
    }

    [Fact]
    public void Login_EnviaAoRepositorioSenhaHasheadaNuncaTextoPlano()
    {
        _userRepository.Setup(r => r.FindLogin(It.IsAny<string>(), It.IsAny<string>())).Returns((User?)null);

        _sut.Login(new LoginDto(Email, Senha));

        _userRepository.Verify(r => r.FindLogin(Email, It.Is<string>(h => h != Senha)), Times.Once);
    }
}
