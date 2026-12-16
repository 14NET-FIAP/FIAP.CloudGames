using FIAP.CloudGames.Application.DTOs.User;
using FIAP.CloudGames.Application.Services;
using FIAP.CloudGames.Domain.Entities;
using FIAP.CloudGames.Domain.Repositories;
using System.ComponentModel.DataAnnotations;
using FIAP.CloudGames.Infra.Security;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestPlatform.ObjectModel;

namespace FIAP.CloudGames.Application.Tests.Services;

public class UsersServiceTest
{
    private readonly Mock<IUserRepository> _userRepositoryMock = new();
    private readonly UsersService _sut;

    public UsersServiceTest()
    {
        _sut = new UsersService(_userRepositoryMock.Object, NullLogger<UsersService>.Instance);
    }

    [Fact] // Fato deve ser seguido da forma logica descrita, ou resulta em erro
    public void CriarUsuario_ComDadosValidos_PersistenteUsuarioComSenhaHash()
    {
        User? user = null;
        _userRepositoryMock.Setup(x => x.CreateUser(It.IsAny<User>()))
            .Callback<User>(u => user = u);

        var result = _sut.CreateUser(new CreateUserDto("Joao Fernando", "joao.Bobs@gmail.com.br","MeuNomeÉ1@"));
        Assert.True(result.IsSuccess);
        Assert.NotNull(user);
        Assert.Equal("Joao Fernando", user.Name);
        Assert.Equal("joao.Bobs@gmail.com.br", user.Email);
        Assert.Equal(SecurityHelper.HashPassword("MeuNomeÉ1@"), user.PasswordHash);


    }

    [Fact] // Sempre ter um fato antes de teste unitario, porque isso resulta na unidade

    public void CriarUsuario_ComDadosInvalidos_PersistenteUsuarioComSenhaHash()
    {
        var Dto = new CreateUserDto(" ", "joao.Bobs", "joao123");
        var result = _sut.CreateUser(Dto);
        var erro = Dto.Validate(new ValidationContext(Dto)).ToList();
        Assert.Contains(erro, e => e.ErrorMessage.Contains("O nome é obrigatório"));
        Assert.Contains(erro, e => e.MemberNames.Contains(nameof(CreateUserDto.Email)));
    }

}
