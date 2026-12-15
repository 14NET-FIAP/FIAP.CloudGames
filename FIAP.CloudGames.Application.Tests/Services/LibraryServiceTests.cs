using FIAP.CloudGames.Application.DTOs.Library;
using FIAP.CloudGames.Application.Services;
using FIAP.CloudGames.Domain.Entities;
using FIAP.CloudGames.Domain.Exceptions;
using FIAP.CloudGames.Domain.ReadModels;
using FIAP.CloudGames.Domain.Repositories;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace FIAP.CloudGames.Application.Tests.Services;

public class LibraryServiceTests
{
    private static readonly DateTime Lancamento = new(2024, 5, 10);

    private readonly Mock<ILibraryRepository> _libraryRepository = new();
    private readonly Mock<IUserRepository> _userRepository = new();
    private readonly Mock<IGameRepository> _gameRepository = new();
    private readonly Mock<IPromotionRepository> _promotionRepository = new();
    private readonly LibraryService _sut;

    private readonly Guid _userId = Guid.NewGuid();

    public LibraryServiceTests()
    {
        _sut = new LibraryService(
            _libraryRepository.Object,
            _userRepository.Object,
            _gameRepository.Object,
            _promotionRepository.Object,
            NullLogger<LibraryService>.Instance);

        _userRepository.Setup(r => r.GetActiveUserById(_userId))
            .Returns(new User("Ana", "ana@email.com", "hash"));
    }

    private Game JogoAtivo(decimal preco = 100m)
    {
        var game = new Game("Jogo", "desc", preco, Lancamento);
        _gameRepository.Setup(r => r.GetGameById(game.Id)).Returns(game);
        return game;
    }

    // ---------- AddGameToLibraryAsync ----------

    [Fact]
    public async Task AddGameToLibrary_UsuarioInexistente_RetornaFalha()
    {
        var game = JogoAtivo();
        var userId = Guid.NewGuid();
        _userRepository.Setup(r => r.GetActiveUserById(userId)).Returns((User?)null);

        var result = await _sut.AddGameToLibraryAsync(userId, new AddGameToLibraryDto(game.Id));

        Assert.False(result.IsSuccess);
        Assert.Equal("Usuário não encontrado.", result.Message);
    }

    [Fact]
    public async Task AddGameToLibrary_JogoInexistente_RetornaFalha()
    {
        var gameId = Guid.NewGuid();
        _gameRepository.Setup(r => r.GetGameById(gameId)).Returns((Game?)null);

        var result = await _sut.AddGameToLibraryAsync(_userId, new AddGameToLibraryDto(gameId));

        Assert.False(result.IsSuccess);
        Assert.Equal("Jogo não encontrado ou indisponível.", result.Message);
    }

    [Fact]
    public async Task AddGameToLibrary_JogoInativo_RetornaFalha()
    {
        var game = JogoAtivo();
        game.Deactivate();

        var result = await _sut.AddGameToLibraryAsync(_userId, new AddGameToLibraryDto(game.Id));

        Assert.False(result.IsSuccess);
        Assert.Equal("Jogo não encontrado ou indisponível.", result.Message);
    }

    [Fact]
    public async Task AddGameToLibrary_JaNaBiblioteca_RetornaFalha()
    {
        var game = JogoAtivo();
        _libraryRepository.Setup(r => r.VerifyIfExist(_userId, game.Id)).Returns(true);

        var result = await _sut.AddGameToLibraryAsync(_userId, new AddGameToLibraryDto(game.Id));

        Assert.False(result.IsSuccess);
        Assert.Equal("O jogo já está na biblioteca do usuário.", result.Message);
        _libraryRepository.Verify(r => r.AddGameToLibrary(It.IsAny<UserLibrary>()), Times.Never);
    }

    [Fact]
    public async Task AddGameToLibrary_ComPrecoInformado_UsaPrecoInformadoSemConsultarPromocoes()
    {
        var game = JogoAtivo();
        UserLibrary? gravado = null;
        _libraryRepository.Setup(r => r.AddGameToLibrary(It.IsAny<UserLibrary>()))
            .Callback<UserLibrary>(ul => gravado = ul);

        var result = await _sut.AddGameToLibraryAsync(_userId, new AddGameToLibraryDto(game.Id, 42m));

        Assert.True(result.IsSuccess);
        Assert.Equal(42m, gravado!.PricePaid);
        _promotionRepository.Verify(
            r => r.GetActivePromotionsByGameIdsAsync(It.IsAny<IEnumerable<Guid>>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task AddGameToLibrary_SemPreco_UsaMaiorDescontoAtivo()
    {
        var game = JogoAtivo(100m);
        UserLibrary? gravado = null;
        _libraryRepository.Setup(r => r.AddGameToLibrary(It.IsAny<UserLibrary>()))
            .Callback<UserLibrary>(ul => gravado = ul);
        _promotionRepository.Setup(r => r.GetActivePromotionsByGameIdsAsync(It.IsAny<IEnumerable<Guid>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Promotion>
            {
                new(10m, DateTime.UtcNow.AddDays(-1), DateTime.UtcNow.AddDays(1), game.Id),
                new(30m, DateTime.UtcNow.AddDays(-1), DateTime.UtcNow.AddDays(1), game.Id)
            });

        var result = await _sut.AddGameToLibraryAsync(_userId, new AddGameToLibraryDto(game.Id));

        Assert.True(result.IsSuccess);
        Assert.Equal(70m, gravado!.PricePaid); // 100 com 30% de desconto
    }

    [Fact]
    public async Task AddGameToLibrary_SemPromocaoAtiva_UsaPrecoCheio()
    {
        var game = JogoAtivo(100m);
        UserLibrary? gravado = null;
        _libraryRepository.Setup(r => r.AddGameToLibrary(It.IsAny<UserLibrary>()))
            .Callback<UserLibrary>(ul => gravado = ul);
        _promotionRepository.Setup(r => r.GetActivePromotionsByGameIdsAsync(It.IsAny<IEnumerable<Guid>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Promotion>());

        await _sut.AddGameToLibraryAsync(_userId, new AddGameToLibraryDto(game.Id));

        Assert.Equal(100m, gravado!.PricePaid);
    }

    [Fact]
    public async Task AddGameToLibrary_ColisaoConcorrenteNaChavePrimaria_RetornaFalhaAmigavel()
    {
        var game = JogoAtivo();
        _libraryRepository.Setup(r => r.AddGameToLibrary(It.IsAny<UserLibrary>()))
            .Throws(new DuplicateEntityException("duplicado", new Exception("pk")));

        var result = await _sut.AddGameToLibraryAsync(_userId, new AddGameToLibraryDto(game.Id, 10m));

        Assert.False(result.IsSuccess);
        Assert.Equal("O jogo já está na biblioteca do usuário.", result.Message);
    }

    // ---------- RemoveGameFromLibrary / GetLibraryByUserId ----------

    [Fact]
    public void RemoveGameFromLibrary_QuandoNaoEstaNaBiblioteca_RetornaFalha()
    {
        var gameId = Guid.NewGuid();
        _libraryRepository.Setup(r => r.RemoveGameFromLibrary(_userId, gameId)).Returns(false);

        var result = _sut.RemoveGameFromLibrary(_userId, gameId);

        Assert.False(result.IsSuccess);
        Assert.Equal("O jogo não está na biblioteca do usuário.", result.Message);
    }

    [Fact]
    public void RemoveGameFromLibrary_QuandoEstaNaBiblioteca_RetornaSucesso()
    {
        var gameId = Guid.NewGuid();
        _libraryRepository.Setup(r => r.RemoveGameFromLibrary(_userId, gameId)).Returns(true);

        var result = _sut.RemoveGameFromLibrary(_userId, gameId);

        Assert.True(result.IsSuccess);
    }

    [Fact]
    public async Task GetLibraryByUserId_MapeiaItensParaDto()
    {
        var gameId = Guid.NewGuid();
        var rows = new List<UserLibraryItemRow>
        {
            new(gameId, "Jogo", "desc", 70m, Lancamento, Lancamento)
        };
        _libraryRepository.Setup(r => r.GetUserLibraryAsync(_userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(rows);

        var result = await _sut.GetLibraryByUserId(_userId);

        var item = Assert.Single(result.Value);
        Assert.Equal(gameId, item.GameId);
        Assert.Equal(70m, item.PricePaid);
    }
}
