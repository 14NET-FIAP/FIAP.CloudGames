using FIAP.CloudGames.Domain.Exceptions;
using FIAP.CloudGames.Domain.ValueObjects;
using Xunit;

namespace FIAP.CloudGames.Domain.Tests.ValueObjects;

public class EmailValueObjectTests
{
    [Theory]
    [InlineData("usuario@dominio.com")]
    [InlineData("nome.sobrenome+tag@empresa.com.br")]
    public void IsValid_ComEmailValido_RetornaValueObject(string email)
    {
        var resultado = EmailValueObject.IsValid(email);

        Assert.Equal(email, resultado.Value);
    }

    [Fact]
    public void IsValid_ComEspacosEMaiusculas_NormalizaParaMinusculoSemEspacos()
    {
        var resultado = EmailValueObject.IsValid("  USER@Dominio.COM ");

        Assert.Equal("user@dominio.com", resultado.Value);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("sem-arroba.com")]
    [InlineData("a@b")]
    [InlineData("a b@c.com")]
    [InlineData("@dominio.com")]
    public void IsValid_ComEmailInvalido_LancaDomainException(string? email)
    {
        var ex = Assert.Throws<DomainException>(() => EmailValueObject.IsValid(email));

        Assert.Equal("O formato do e-mail é inválido.", ex.Message);
    }
}
