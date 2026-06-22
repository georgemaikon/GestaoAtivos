using FluentAssertions;
using GestaoAtivos.Aplicacao.Ativos.Cadastrar;
using GestaoAtivos.Dominio.Entidades;
using GestaoAtivos.Dominio.Excecoes;
using GestaoAtivos.Dominio.Repositorios;
using GestaoAtivos.Testes.Fabricas;
using Moq;
using Xunit;

namespace GestaoAtivos.Testes.Aplicacao.Ativos;

public class CadastrarAtivoUsoCaseTestes
{
    private readonly Mock<IRepositorioAtivo> _repositorioAtivoMock = new();
    private readonly Mock<IRepositorioTipoAtivo> _repositorioTipoAtivoMock = new();
    private readonly CadastrarAtivoUsoCase _usoCase;

    public CadastrarAtivoUsoCaseTestes()
    {
        _usoCase = new CadastrarAtivoUsoCase(_repositorioAtivoMock.Object, _repositorioTipoAtivoMock.Object);
    }

    [Fact]
    public async Task ExecutarAsync_DadosValidos_CadastraERetornaAtivo()
    {
        var tipoAtivo = TipoAtivoFabrica.CriarValido();
        var comando = new CadastrarAtivoComando("PETR4", "Petrobras", tipoAtivo.Id, "Energia", null);

        _repositorioTipoAtivoMock.Setup(r => r.ObterPorIdAsync(tipoAtivo.Id, default)).ReturnsAsync(tipoAtivo);
        _repositorioAtivoMock.Setup(r => r.ExistePorTickerAsync("PETR4", default)).ReturnsAsync(false);

        var resultado = await _usoCase.ExecutarAsync(comando);

        resultado.Ticker.Should().Be("PETR4");
        resultado.TipoAtivoNome.Should().Be(tipoAtivo.Nome);
        _repositorioAtivoMock.Verify(r => r.AdicionarAsync(It.IsAny<Ativo>(), default), Times.Once);
    }

    [Fact]
    public async Task ExecutarAsync_TipoAtivoNaoEncontrado_LancaNaoEncontradoExcecao()
    {
        var comando = new CadastrarAtivoComando("PETR4", "Petrobras", Guid.NewGuid(), null, null);
        _repositorioTipoAtivoMock.Setup(r => r.ObterPorIdAsync(It.IsAny<Guid>(), default)).ReturnsAsync((TipoAtivo?)null);

        var acao = () => _usoCase.ExecutarAsync(comando);
        await acao.Should().ThrowAsync<NaoEncontradoExcecao>();
    }

    [Fact]
    public async Task ExecutarAsync_TickerJaExistente_LancaOperacaoInvalidaExcecao()
    {
        var tipoAtivo = TipoAtivoFabrica.CriarValido();
        var comando = new CadastrarAtivoComando("PETR4", "Petrobras", tipoAtivo.Id, null, null);

        _repositorioTipoAtivoMock.Setup(r => r.ObterPorIdAsync(tipoAtivo.Id, default)).ReturnsAsync(tipoAtivo);
        _repositorioAtivoMock.Setup(r => r.ExistePorTickerAsync("PETR4", default)).ReturnsAsync(true);

        var acao = () => _usoCase.ExecutarAsync(comando);
        await acao.Should().ThrowAsync<OperacaoInvalidaExcecao>();
    }
}
