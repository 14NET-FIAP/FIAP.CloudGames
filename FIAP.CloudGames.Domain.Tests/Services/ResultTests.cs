using FIAP.CloudGames.Domain.Services;
using Xunit;

namespace FIAP.CloudGames.Domain.Tests.Services;

public class ResultTests
{
    [Fact]
    public void ResultT_Success_CriaSucessoComValor()
    {
        var result = Result<int>.Success(5);

        Assert.True(result.IsSuccess);
        Assert.Equal(5, result.Value);
        Assert.Equal(string.Empty, result.Message);
    }

    [Fact]
    public void ResultT_Failure_CriaFalhaComMensagemEValorPadrao()
    {
        var result = Result<int>.Failure("erro");

        Assert.False(result.IsSuccess);
        Assert.Equal("erro", result.Message);
        Assert.Equal(0, result.Value);
    }

    [Fact]
    public void ResultList_Failure_RetornaListaVazia()
    {
        var result = ResultList<string>.Failure("erro");

        Assert.False(result.IsSuccess);
        Assert.Empty(result.Value);
    }

    [Fact]
    public void ResultList_SuccessSemDados_RetornaListaVazia()
    {
        var result = ResultList<string>.Success();

        Assert.True(result.IsSuccess);
        Assert.Empty(result.Value);
    }

    [Fact]
    public void Result_Failure_NaoPossuiSucesso()
    {
        var result = Result.Failure("erro");

        Assert.False(result.IsSuccess);
        Assert.Equal("erro", result.Message);
    }
}
