using FIAP.CloudGames.Domain.ValueObjects;

namespace FIAP.CloudGames.Domain.Tests.ValueObjects;

public class EmailValueObjectTest
{
    [Theory]
    [InlineData("test@example.com")]
    [InlineData("test231@gmail.com")]
    [InlineData("test23121@example232.com")]
    public void TesteEmailValueObject_ComEmailValido(string email)
    {
        var result = EmailValueObject.IsValid(email);
        Assert.Equal(email, result.Value);
    }

    [Theory]
    [InlineData("testgmail.com")]
    [InlineData("test@example")]
    [InlineData("test@.com")]
    public void TesteEmailValueObject_ComEmailInvalido(string email)
    {
        var result = Record.Exception(() => EmailValueObject.IsValid(email));
        Assert.NotNull(result);
    }

}
