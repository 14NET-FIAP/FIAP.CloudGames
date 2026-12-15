using FIAP.CloudGames.Domain.Entities;
using FIAP.CloudGames.Domain.Exceptions;
using Xunit;

namespace FIAP.CloudGames.Domain.Tests.Entities;

public class GameTests
{
    private static readonly DateTime DataLancamento = new(2024, 5, 10);

    [Fact]
    public void Construtor_ComDadosValidos_CriaJogoAtivoComIdGerado()
    {
        var game = new Game("Hollow Knight", "Metroidvania", 49.90m, DataLancamento);

        Assert.NotEqual(Guid.Empty, game.Id);
        Assert.Equal("Hollow Knight", game.Title);
        Assert.Equal(49.90m, game.Price);
        Assert.Equal(DataLancamento, game.ReleaseDate);
        Assert.True(game.IsActive);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Construtor_ComTituloEmBranco_LancaDomainException(string titulo)
    {
        var ex = Assert.Throws<DomainException>(() => new Game(titulo, "desc", 10m, DataLancamento));
        Assert.Equal(Game.TitleRequiredMessage, ex.Message);
    }

    [Fact]
    public void Construtor_ComTituloNulo_LancaDomainException()
    {
        Assert.Throws<DomainException>(() => new Game(null!, "desc", 10m, DataLancamento));
    }

    [Fact]
    public void Construtor_ComPrecoNegativo_LancaDomainException()
    {
        var ex = Assert.Throws<DomainException>(() => new Game("Jogo", "desc", -0.01m, DataLancamento));
        Assert.Equal(Game.NegativePriceMessage, ex.Message);
    }

    [Fact]
    public void Construtor_ComPrecoZero_EhPermitidoParaJogoGratuito()
    {
        var game = new Game("Jogo Gratuito", "desc", 0m, DataLancamento);
        Assert.Equal(0m, game.Price);
    }

    [Fact]
    public void Update_ComValoresNulos_MantemDadosAtuais()
    {
        var game = new Game("Original", "Desc original", 100m, DataLancamento);

        game.Update(null, null, null, null);

        Assert.Equal("Original", game.Title);
        Assert.Equal("Desc original", game.Description);
        Assert.Equal(100m, game.Price);
        Assert.Equal(DataLancamento, game.ReleaseDate);
    }

    [Fact]
    public void Update_ComTituloEmBranco_IgnoraAlteracaoDoTitulo()
    {
        var game = new Game("Original", "desc", 100m, DataLancamento);

        game.Update("   ", null, null, null);

        Assert.Equal("Original", game.Title);
    }

    [Fact]
    public void Update_ComValoresValidos_AtualizaCamposInformados()
    {
        var game = new Game("Original", "desc", 100m, DataLancamento);
        var novaData = new DateTime(2025, 1, 1);

        game.Update("Novo", "Nova desc", 75m, novaData);

        Assert.Equal("Novo", game.Title);
        Assert.Equal("Nova desc", game.Description);
        Assert.Equal(75m, game.Price);
        Assert.Equal(novaData, game.ReleaseDate);
    }

    [Fact]
    public void Update_ComPrecoNegativo_LancaExcecaoEMantemPrecoAnterior()
    {
        var game = new Game("Original", "desc", 100m, DataLancamento);

        Assert.Throws<DomainException>(() => game.Update(null, null, -1m, null));
        Assert.Equal(100m, game.Price);
    }

    [Fact]
    public void Deactivate_MarcaJogoComoInativo()
    {
        var game = new Game("Jogo", "desc", 10m, DataLancamento);

        game.Deactivate();

        Assert.False(game.IsActive);
    }

    [Theory]
    [InlineData(100, 10, 90.00)]
    [InlineData(10.00, 15, 8.50)]
    [InlineData(99.99, 33, 66.99)]
    [InlineData(100, 0, 100.00)]
    [InlineData(100, 100, 0.00)]
    public void CalculatePriceWithDiscount_AplicaDescontoEArredondaEmDuasCasas(double preco, double desconto, double esperado)
    {
        var game = new Game("Jogo", "desc", (decimal)preco, DataLancamento);

        var resultado = game.CalculatePriceWithDiscount((decimal)desconto);

        Assert.Equal((decimal)esperado, resultado);
    }

    [Fact]
    public void CalculatePriceWithDiscount_ArredondaMetadeParaLongeDoZero()
    {
        // 0,05 * 50% = 0,025. Com AwayFromZero o resultado é 0,03 (banker's rounding daria 0,02).
        var game = new Game("Jogo", "desc", 0.05m, DataLancamento);

        Assert.Equal(0.03m, game.CalculatePriceWithDiscount(50m));
    }
}
