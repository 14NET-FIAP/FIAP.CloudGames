using FIAP.CloudGames.Application.DTOs.Promotion;
using FIAP.CloudGames.Application.Services;
using FIAP.CloudGames.Domain.Entities;
using FIAP.CloudGames.Domain.ReadModels;
using FIAP.CloudGames.Domain.Repositories;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace FIAP.CloudGames.Application.Tests.Services;

public class PromotionServiceTests
{
    private static readonly DateTime Inicio = new(2024, 12, 1);
    private static readonly DateTime Fim = new(2024, 12, 31);

    private readonly Mock<IPromotionRepository> _promotionRepository = new();
    private readonly Mock<IGameRepository> _gameRepository = new();
    private readonly PromotionService _sut;

    public PromotionServiceTests()
    {
        _sut = new PromotionService(_promotionRepository.Object, _gameRepository.Object, NullLogger<PromotionService>.Instance);
    }

    // ---------- CreatePromotion ----------

    [Fact]
    public void CreatePromotion_ComDadosValidosEJogoExistente_PersisteEPromocao()
    {
        var gameId = Guid.NewGuid();
        _gameRepository.Setup(r => r.VerifyIfExist(gameId)).Returns(true);

        var result = _sut.CreatePromotion(new CreatePromotionDto(20m, Inicio, Fim, gameId));

        Assert.True(result.IsSuccess);
        _promotionRepository.Verify(r => r.CreatePromotion(It.IsAny<Promotion>()), Times.Once);
    }

    [Fact]
    public void CreatePromotion_ComDescontoInvalido_RetornaFalhaSemPersistir()
    {
        var result = _sut.CreatePromotion(new CreatePromotionDto(150m, Inicio, Fim, Guid.NewGuid()));

        Assert.False(result.IsSuccess);
        Assert.Equal(Promotion.InvalidDiscountMessage, result.Message);
        _promotionRepository.Verify(r => r.CreatePromotion(It.IsAny<Promotion>()), Times.Never);
    }

    [Fact]
    public void CreatePromotion_ComPeriodoInvalido_RetornaFalhaSemPersistir()
    {
        var result = _sut.CreatePromotion(new CreatePromotionDto(10m, Fim, Inicio, Guid.NewGuid()));

        Assert.False(result.IsSuccess);
        Assert.Equal(Promotion.InvalidPeriodMessage, result.Message);
        _promotionRepository.Verify(r => r.CreatePromotion(It.IsAny<Promotion>()), Times.Never);
    }

    // RED: falha hoje. CreatePromotion não verifica se o jogo existe (UpdatePromotion verifica).
    // Hoje a promoção seria gravada e só o banco rejeitaria via FK (erro 500).
    [Fact]
    public void CreatePromotion_ComJogoInexistente_RetornaFalhaSemPersistir()
    {
        var gameId = Guid.NewGuid();
        _gameRepository.Setup(r => r.VerifyIfExist(gameId)).Returns(false);

        var result = _sut.CreatePromotion(new CreatePromotionDto(20m, Inicio, Fim, gameId));

        Assert.False(result.IsSuccess);
        Assert.Equal("Jogo não encontrado.", result.Message);
        _promotionRepository.Verify(r => r.CreatePromotion(It.IsAny<Promotion>()), Times.Never);
    }

    // ---------- UpdatePromotion ----------

    [Fact]
    public void UpdatePromotion_PromocaoInexistente_RetornaFalha()
    {
        var id = Guid.NewGuid();
        _promotionRepository.Setup(r => r.GetPromotionById(id)).Returns((Promotion?)null);

        var result = _sut.UpdatePromotion(id, new UpdatePromotionDto(10m, Inicio, Fim, Guid.NewGuid()));

        Assert.False(result.IsSuccess);
        Assert.Equal("Promoção não encontrada.", result.Message);
    }

    [Fact]
    public void UpdatePromotion_JogoInexistente_RetornaFalhaSemAtualizar()
    {
        var promo = new Promotion(10m, Inicio, Fim, Guid.NewGuid());
        var novoJogo = Guid.NewGuid();
        _promotionRepository.Setup(r => r.GetPromotionById(It.IsAny<Guid>())).Returns(promo);
        _gameRepository.Setup(r => r.VerifyIfExist(novoJogo)).Returns(false);

        var result = _sut.UpdatePromotion(Guid.NewGuid(), new UpdatePromotionDto(10m, Inicio, Fim, novoJogo));

        Assert.False(result.IsSuccess);
        Assert.Equal("Jogo não encontrado.", result.Message);
        _promotionRepository.Verify(r => r.UpdatePromotion(It.IsAny<Promotion>()), Times.Never);
    }

    [Fact]
    public void UpdatePromotion_ComDadosValidos_AtualizaEPersiste()
    {
        var promo = new Promotion(10m, Inicio, Fim, Guid.NewGuid());
        var gameId = Guid.NewGuid();
        _promotionRepository.Setup(r => r.GetPromotionById(It.IsAny<Guid>())).Returns(promo);
        _gameRepository.Setup(r => r.VerifyIfExist(gameId)).Returns(true);

        var result = _sut.UpdatePromotion(Guid.NewGuid(), new UpdatePromotionDto(35m, Inicio, Fim, gameId));

        Assert.True(result.IsSuccess);
        Assert.Equal(35m, promo.DiscountPercentage);
        _promotionRepository.Verify(r => r.UpdatePromotion(promo), Times.Once);
    }

    [Fact]
    public void UpdatePromotion_ComPeriodoInvalido_RetornaFalhaSemPersistir()
    {
        var promo = new Promotion(10m, Inicio, Fim, Guid.NewGuid());
        var gameId = Guid.NewGuid();
        _promotionRepository.Setup(r => r.GetPromotionById(It.IsAny<Guid>())).Returns(promo);
        _gameRepository.Setup(r => r.VerifyIfExist(gameId)).Returns(true);

        var result = _sut.UpdatePromotion(Guid.NewGuid(), new UpdatePromotionDto(10m, Fim, Inicio, gameId));

        Assert.False(result.IsSuccess);
        Assert.Equal(Promotion.InvalidPeriodMessage, result.Message);
        _promotionRepository.Verify(r => r.UpdatePromotion(It.IsAny<Promotion>()), Times.Never);
    }

    // ---------- DesactivePromotion ----------

    [Fact]
    public void DesactivePromotion_PromocaoInexistente_RetornaFalhaComIdNaMensagem()
    {
        var id = Guid.NewGuid();
        _promotionRepository.Setup(r => r.GetPromotionById(id)).Returns((Promotion?)null);

        var result = _sut.DesactivePromotion(id);

        Assert.False(result.IsSuccess);
        Assert.Equal($"Promoção com ID {id} não encontrada.", result.Message);
    }

    [Fact]
    public void DesactivePromotion_PromocaoExistente_DesativaEPersiste()
    {
        var promo = new Promotion(10m, Inicio, Fim, Guid.NewGuid());
        _promotionRepository.Setup(r => r.GetPromotionById(It.IsAny<Guid>())).Returns(promo);

        var result = _sut.DesactivePromotion(Guid.NewGuid());

        Assert.True(result.IsSuccess);
        Assert.False(promo.IsActive);
        _promotionRepository.Verify(r => r.UpdatePromotion(promo), Times.Once);
    }

    // ---------- GetAllPromotionsAsync ----------

    [Fact]
    public async Task GetAllPromotionsAsync_MapeiaLinhasParaDto()
    {
        var row = new PromotionListRow
        {
            Id = Guid.NewGuid(),
            GameId = Guid.NewGuid(),
            DiscountPercentage = 25m,
            StartDate = Inicio,
            EndDate = Fim,
            IsActive = true,
            CreatedAt = Inicio
        };
        _promotionRepository.Setup(r => r.GetAllPromotionsAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<PromotionListRow> { row });

        var result = await _sut.GetAllPromotionsAsync();

        var dto = Assert.Single(result.Value);
        Assert.Equal(row.Id, dto.Id);
        Assert.Equal(25m, dto.DiscountPercentage);
        Assert.True(dto.IsActive);
    }
}
