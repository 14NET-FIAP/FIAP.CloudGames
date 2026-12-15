using FIAP.CloudGames.Domain.Entities;
using FIAP.CloudGames.Domain.Enums;
using Xunit;

namespace FIAP.CloudGames.Domain.Tests.Entities;

public class UserTests
{
    [Fact]
    public void Construtor_ComDadosValidos_CriaUsuarioComPerfilUserEAtivo()
    {
        var antes = DateTime.UtcNow;

        var user = new User("Ana", "ana@email.com", "hash");

        Assert.NotEqual(Guid.Empty, user.Id);
        Assert.Equal(TypeUserEnum.User, user.TypeUser);
        Assert.True(user.IsActive);
        Assert.True(user.CreatedAt >= antes);
    }

    [Fact]
    public void Update_ComValoresNulos_MantemDadosAtuais()
    {
        var user = new User("Ana", "ana@email.com", "hash");

        user.Update(null, null, null);

        Assert.Equal("Ana", user.Name);
        Assert.Equal("ana@email.com", user.Email);
        Assert.Equal("hash", user.PasswordHash);
    }

    [Fact]
    public void Update_ComValoresEmBranco_IgnoraAlteracoes()
    {
        var user = new User("Ana", "ana@email.com", "hash");

        user.Update("   ", "", null);

        Assert.Equal("Ana", user.Name);
        Assert.Equal("ana@email.com", user.Email);
    }

    [Fact]
    public void Update_ComValoresValidos_AtualizaCampos()
    {
        var user = new User("Ana", "ana@email.com", "hash");

        user.Update("Ana Silva", "ana.silva@email.com", "novo-hash");

        Assert.Equal("Ana Silva", user.Name);
        Assert.Equal("ana.silva@email.com", user.Email);
        Assert.Equal("novo-hash", user.PasswordHash);
    }

    [Fact]
    public void Deactivate_MarcaUsuarioComoInativo()
    {
        var user = new User("Ana", "ana@email.com", "hash");

        user.Deactivate();

        Assert.False(user.IsActive);
    }
}
