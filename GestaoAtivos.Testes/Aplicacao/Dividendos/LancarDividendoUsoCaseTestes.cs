using FluentAssertions;
using GestaoAtivos.Aplicacao.Dividendos.Lancar;
using GestaoAtivos.Dominio.Entidades;
using GestaoAtivos.Dominio.Enumeradores;
using GestaoAtivos.Dominio.Excecoes;
using GestaoAtivos.Dominio.Repositorios;
using GestaoAtivos.Testes.Fabricas;
using Moq;
using Xunit;

namespace GestaoAtivos.Testes.Aplicacao.Dividendos;

public class LancarDividendoUsoCaseTestes
{
    private readonly Mock<IRepositorioAtivo> _repositorioAtivoMock = new();
    private readonly Mock<IRepositorioDividendo> _repositorioDividendoMock = new();
    private readonly Mock<IRepositorioPosicaoAtivo> _repositorioPosicaoMock = new();
    private readonly LancarDividendoUsoCase _usoCase;

    public LancarDividendoUsoCaseTestes()
    {
        _usoCase = new LancarDividendoUsoCase(
            _repositorioAtivoMock.Object,
            _repositorioDividendoMock.Object,
            _repositorioPosicaoMock.Object);
    }

    [Fact]
    public async Task ExecutarAsync_ComQuantidadeInformada_LancaDividendoCorretamente()
    {
        var ativo = AtivoFabrica.CriarValido();
        var comando = new LancarDividendoComando(ativo.Id, new DateOnly(2024, 5, 10), new DateOnly(2024, 5, 15), TipoProvento.Dividendo, 0.85m, 200);

        _repositorioAtivoMock.Setup(r => r.ObterPorIdAsync(ativo.Id, default)).ReturnsAsync(ativo);

        var resultado = await _usoCase.ExecutarAsync(comando);

        resultado.ValorPorCota.Should().Be(0.85m);
        resultado.QuantidadeNaData.Should().Be(200);
        resultado.ValorTotal.Should().Be(170.00m);
        _repositorioDividendoMock.Verify(r => r.AdicionarAsync(It.IsAny<Dividendo>(), default), Times.Once);
    }

    [Fact]
    public async Task ExecutarAsync_SemQuantidade_UsaQuantidadeDaPosicao()
    {
        var ativo = AtivoFabrica.CriarValido();
        var posicao = PosicaoAtivoFabrica.CriarValida(ativoId: ativo.Id, quantidade: 300);
        var comando = new LancarDividendoComando(ativo.Id, new DateOnly(2024, 5, 10), new DateOnly(2024, 5, 15), TipoProvento.Rendimento, 0.50m, null);

        _repositorioAtivoMock.Setup(r => r.ObterPorIdAsync(ativo.Id, default)).ReturnsAsync(ativo);
        _repositorioPosicaoMock.Setup(r => r.ObterPorAtivoIdAsync(ativo.Id, default)).ReturnsAsync(posicao);

        var resultado = await _usoCase.ExecutarAsync(comando);

        resultado.QuantidadeNaData.Should().Be(300);
        resultado.ValorTotal.Should().Be(150.00m);
    }

    [Fact]
    public async Task ExecutarAsync_SemQuantidadeESemPosicao_LancaOperacaoInvalidaExcecao()
    {
        var ativo = AtivoFabrica.CriarValido();
        var comando = new LancarDividendoComando(ativo.Id, DateOnly.MinValue, DateOnly.MaxValue, TipoProvento.Dividendo, 1m, null);

        _repositorioAtivoMock.Setup(r => r.ObterPorIdAsync(ativo.Id, default)).ReturnsAsync(ativo);
        _repositorioPosicaoMock.Setup(r => r.ObterPorAtivoIdAsync(ativo.Id, default)).ReturnsAsync((PosicaoAtivo?)null);

        var acao = () => _usoCase.ExecutarAsync(comando);
        await acao.Should().ThrowAsync<OperacaoInvalidaExcecao>();
    }

    [Fact]
    public async Task ExecutarAsync_AtivoNaoEncontrado_LancaNaoEncontradoExcecao()
    {
        var comando = new LancarDividendoComando(Guid.NewGuid(), DateOnly.MinValue, DateOnly.MaxValue, TipoProvento.Dividendo, 1m, 100);
        _repositorioAtivoMock.Setup(r => r.ObterPorIdAsync(It.IsAny<Guid>(), default)).ReturnsAsync((Ativo?)null);

        var acao = () => _usoCase.ExecutarAsync(comando);
        await acao.Should().ThrowAsync<NaoEncontradoExcecao>();
    }
}
