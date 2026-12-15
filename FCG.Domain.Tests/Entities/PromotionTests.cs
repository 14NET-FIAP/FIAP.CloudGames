using FIAP.CloudGames.Domain.Entities;
using FIAP.CloudGames.Domain.Exceptions;
using Xunit;

namespace FIAP.CloudGames.Domain.Tests.Entities;

public class PromotionTests
{
    private static readonly DateTime Inicio = new(2024, 12, 1);
    private static readonly DateTime Fim = new(2024, 12, 31);
    private static readonly Guid JogoId = Guid.NewGuid();

    [Fact]
    public void Construtor_ComDadosValidos_CriaPromocaoAtiva()
    {
        var promo = new Promotion(20m, Inicio, Fim, JogoId);

        Assert.NotEqual(Guid.Empty, promo.Id);
        Assert.Equal(20m, promo.DiscountPercentage);
        Assert.Equal(JogoId, promo.GameId);
        Assert.True(promo.IsActive);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(100.01)]
    public void Construtor_ComDescontoForaDoIntervalo_LancaDomainException(double desconto)
    {
        var ex = Assert.Throws<DomainException>(() => new Promotion((decimal)desconto, Inicio, Fim, JogoId));
        Assert.Equal(Promotion.InvalidDiscountMessage, ex.Message);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(100)]
    public void Construtor_ComDescontoNasBordas_EhAceito(double desconto)
    {
        var promo = new Promotion((decimal)desconto, Inicio, Fim, JogoId);

        Assert.Equal((decimal)desconto, promo.DiscountPercentage);
    }

    [Fact]
    public void Construtor_ComFimAnteriorAoInicio_LancaDomainException()
    {
        var ex = Assert.Throws<DomainException>(() => new Promotion(10m, Fim, Inicio, JogoId));
        Assert.Equal(Promotion.InvalidPeriodMessage, ex.Message);
    }

    [Fact]
    public void Construtor_ComInicioIgualAoFim_EhAceito()
    {
        var promo = new Promotion(10m, Inicio, Inicio, JogoId);

        Assert.True(promo.IsActive);
    }

    [Fact]
    public void Update_ComPeriodoInvalido_LancaEMantemEstadoAnterior()
    {
        var promo = new Promotion(10m, Inicio, Fim, JogoId);

        Assert.Throws<DomainException>(() => promo.Update(15m, Fim, Inicio, JogoId));

        Assert.Equal(10m, promo.DiscountPercentage);
        Assert.Equal(Inicio, promo.StartDate);
        Assert.Equal(Fim, promo.EndDate);
    }

    [Fact]
    public void Update_ComDadosValidos_AtualizaTodosOsCampos()
    {
        var promo = new Promotion(10m, Inicio, Fim, JogoId);
        var outroJogo = Guid.NewGuid();

        promo.Update(35m, Inicio.AddDays(1), Fim.AddDays(1), outroJogo);

        Assert.Equal(35m, promo.DiscountPercentage);
        Assert.Equal(Inicio.AddDays(1), promo.StartDate);
        Assert.Equal(Fim.AddDays(1), promo.EndDate);
        Assert.Equal(outroJogo, promo.GameId);
    }

    [Fact]
    public void Deactivate_MarcaPromocaoComoInativa()
    {
        var promo = new Promotion(10m, Inicio, Fim, JogoId);

        promo.Deactivate();

        Assert.False(promo.IsActive);
    }
}
