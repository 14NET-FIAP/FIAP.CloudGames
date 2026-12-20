using FIAP.CloudGames.Domain.Exceptions;
using FIAP.CloudGames.Domain.ValueObjects;
using Xunit;

namespace FIAP.CloudGames.Domain.Tests.ValueObjects;

public class PasswordValueObjectTests
{
    [Theory]
    [InlineData("Senha@123")]
    [InlineData("abc12345!")]
    [InlineData("Ab1#defgh")]
    public void IsValid_ComSenhaForte_NaoLancaExcecao(string senha)
    {
        var ex = Record.Exception(() => PasswordValueObject.IsValid(senha));

        Assert.Null(ex);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("Ab1!")]          // menos de 8 caracteres
    [InlineData("senhaforte!")]   // sem dígito
    [InlineData("12345678!")]     // sem letra
    [InlineData("Senha1234")]     // sem caractere especial
    public void IsValid_ComSenhaFraca_LancaDomainException(string? senha)
    {
        var ex = Assert.Throws<DomainException>(() => PasswordValueObject.IsValid(senha));

        Assert.Contains("mínimo 8 caracteres", ex.Message);
    }
}
