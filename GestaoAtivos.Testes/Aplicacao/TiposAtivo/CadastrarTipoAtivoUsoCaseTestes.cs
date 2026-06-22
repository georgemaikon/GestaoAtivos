using FluentAssertions;
using GestaoAtivos.Aplicacao.TiposAtivo.Cadastrar;
using GestaoAtivos.Dominio.Entidades;
using GestaoAtivos.Dominio.Excecoes;
using GestaoAtivos.Dominio.Repositorios;
using Moq;
using Xunit;

namespace GestaoAtivos.Testes.Aplicacao.TiposAtivo;

public class CadastrarTipoAtivoUsoCaseTestes
{
    private readonly Mock<IRepositorioTipoAtivo> _repositorioMock = new();
    private readonly CadastrarTipoAtivoUsoCase _usoCase;

    public CadastrarTipoAtivoUsoCaseTestes()
    {
        _usoCase = new CadastrarTipoAtivoUsoCase(_repositorioMock.Object);
    }

    [Fact]
    public async Task ExecutarAsync_DadosValidos_CadastraERetornaTipoAtivo()
    {
        var comando = new CadastrarTipoAtivoComando("ETF", "Exchange Traded Fund");
        _repositorioMock.Setup(r => r.ExistePorNomeAsync("ETF", default)).ReturnsAsync(false);

        var resultado = await _usoCase.ExecutarAsync(comando);

        resultado.Nome.Should().Be("ETF");
        resultado.Descricao.Should().Be("Exchange Traded Fund");
        _repositorioMock.Verify(r => r.AdicionarAsync(It.IsAny<TipoAtivo>(), default), Times.Once);
    }

    [Fact]
    public async Task ExecutarAsync_NomeJaExistente_LancaOperacaoInvalidaExcecao()
    {
        var comando = new CadastrarTipoAtivoComando("Ação", "Descrição");
        _repositorioMock.Setup(r => r.ExistePorNomeAsync("Ação", default)).ReturnsAsync(true);

        var acao = () => _usoCase.ExecutarAsync(comando);
        await acao.Should().ThrowAsync<OperacaoInvalidaExcecao>();
        _repositorioMock.Verify(r => r.AdicionarAsync(It.IsAny<TipoAtivo>(), default), Times.Never);
    }
}
