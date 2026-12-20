using FIAP.CloudGames.Application.DTOs.Games;
using FIAP.CloudGames.Application.Services;
using FIAP.CloudGames.Domain.Entities;
using FIAP.CloudGames.Domain.ReadModels;
using FIAP.CloudGames.Domain.Repositories;
using FIAP.CloudGames.Domain.Services;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace FIAP.CloudGames.Application.Tests.Services;

public class GamesServiceTests
{
    private static readonly DateTime Lancamento = new(2024, 5, 10);

    private readonly Mock<IGameRepository> _gameRepository = new();
    private readonly Mock<IPromotionRepository> _promotionRepository = new();
    private readonly GamesService _sut;

    public GamesServiceTests()
    {
        _sut = new GamesService(_gameRepository.Object, _promotionRepository.Object, NullLogger<GamesService>.Instance);
    }

    private static CreateGameDto DtoValido() =>
        new("Hollow Knight", "Metroidvania", 49.90m, Lancamento);

    [Fact]
    public void CreateNewGame_ComDadosValidos_PersisteJogoERetornaId()
    {
        Game? persistido = null;
        _gameRepository.Setup(r => r.CreateGame(It.IsAny<Game>()))
            .Callback<Game>(g => persistido = g);

        Result<Guid> result = _sut.CreateNewGame(DtoValido());

        Assert.True(result.IsSuccess);
        Assert.NotNull(persistido);
        Assert.Equal(persistido!.Id, result.Value);
        _gameRepository.Verify(r => r.CreateGame(It.IsAny<Game>()), Times.Once);
    }

    [Fact]
    public void CreateNewGame_QuandoJogoJaExiste_RetornaFalhaSemPersistir()
    {
        _gameRepository.Setup(r => r.VerifyIfExist("Hollow Knight", Lancamento)).Returns(true);

        var result = _sut.CreateNewGame(DtoValido());

        Assert.False(result.IsSuccess);
        Assert.Equal("Jogo já cadastrado.", result.Message);
        _gameRepository.Verify(r => r.CreateGame(It.IsAny<Game>()), Times.Never);
    }

    [Fact]
    public void CreateNewGame_ComPrecoNegativo_RetornaMensagemDoDominioSemPersistir()
    {
        var dto = new CreateGameDto("Jogo", "desc", -5m, Lancamento);

        var result = _sut.CreateNewGame(dto);

        Assert.False(result.IsSuccess);
        Assert.Equal(Game.NegativePriceMessage, result.Message);
        _gameRepository.Verify(r => r.CreateGame(It.IsAny<Game>()), Times.Never);
    }

    [Fact]
    public void UpdateGame_JogoInexistente_RetornaFalha()
    {
        var id = Guid.NewGuid();
        _gameRepository.Setup(r => r.GetGameById(id)).Returns((Game?)null);

        var result = _sut.UpdateGame(new UpdateGameDto(id, "Novo", null, null, null), id);

        Assert.False(result.IsSuccess);
        Assert.Equal("Jogo não encontrado.", result.Message);
        _gameRepository.Verify(r => r.UpdateGame(It.IsAny<Game>()), Times.Never);
    }

    [Fact]
    public void UpdateGame_ComDadosValidos_AtualizaEPersiste()
    {
        var game = new Game("Original", "desc", 100m, Lancamento);
        _gameRepository.Setup(r => r.GetGameById(game.Id)).Returns(game);

        var result = _sut.UpdateGame(new UpdateGameDto(game.Id, "Novo", null, 30m, null), game.Id);

        Assert.True(result.IsSuccess);
        Assert.Equal("Novo", game.Title);
        Assert.Equal(30m, game.Price);
        _gameRepository.Verify(r => r.UpdateGame(game), Times.Once);
    }

    [Fact]
    public void UpdateGame_ComPrecoNegativo_RetornaFalhaSemPersistir()
    {
        var game = new Game("Original", "desc", 100m, Lancamento);
        _gameRepository.Setup(r => r.GetGameById(game.Id)).Returns(game);

        var result = _sut.UpdateGame(new UpdateGameDto(game.Id, null, null, -1m, null), game.Id);

        Assert.False(result.IsSuccess);
        Assert.Equal(Game.NegativePriceMessage, result.Message);
        Assert.Equal(100m, game.Price);
        _gameRepository.Verify(r => r.UpdateGame(It.IsAny<Game>()), Times.Never);
    }

    [Fact]
    public void DeleteGame_JogoInexistente_RetornaFalha()
    {
        var id = Guid.NewGuid();
        _gameRepository.Setup(r => r.GetGameById(id)).Returns((Game?)null);

        var result = _sut.DeleteGame(id);

        Assert.False(result.IsSuccess);
        Assert.Equal("Jogo não encontrado.", result.Message);
    }

    [Fact]
    public void DeleteGame_JogoExistente_DesativaEPersiste()
    {
        var game = new Game("Jogo", "desc", 10m, Lancamento);
        _gameRepository.Setup(r => r.GetGameById(game.Id)).Returns(game);

        var result = _sut.DeleteGame(game.Id);

        Assert.True(result.IsSuccess);
        Assert.False(game.IsActive);
        _gameRepository.Verify(r => r.UpdateGame(game), Times.Once);
    }

    [Fact]
    public async Task GetAllActivesGamesAsync_SemJogos_RetornaListaVazia()
    {
        _gameRepository.Setup(r => r.GetActiveGamesWithBestDiscountAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<GameListRow>());

        var result = await _sut.GetAllActivesGamesAsync();

        Assert.True(result.IsSuccess);
        Assert.Empty(result.Value);
    }

    [Fact]
    public async Task GetAllActivesGamesAsync_MapeiaPrecoOriginalEPrecoComDesconto()
    {
        var row = new GameListRow
        {
            Id = Guid.NewGuid(),
            Title = "Jogo",
            Description = "desc",
            OriginalPrice = 100m,
            FinalPrice = 80m,
            ReleaseDate = Lancamento
        };
        _gameRepository.Setup(r => r.GetActiveGamesWithBestDiscountAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<GameListRow> { row });

        var result = await _sut.GetAllActivesGamesAsync();

        var dto = Assert.Single(result.Value);
        Assert.Equal(100m, dto.originalPrice);
        Assert.Equal(80m, dto.priceWithDiscount);
        Assert.Equal(row.Id, dto.id);
    }
}