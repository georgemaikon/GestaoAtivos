using FluentAssertions;
using GestaoAtivos.Aplicacao.Operacoes.RegistrarVenda;
using GestaoAtivos.Dominio.Entidades;
using GestaoAtivos.Dominio.Enumeradores;
using GestaoAtivos.Dominio.Excecoes;
using GestaoAtivos.Dominio.Repositorios;
using GestaoAtivos.Testes.Fabricas;
using Moq;
using Xunit;

namespace GestaoAtivos.Testes.Aplicacao.Operacoes;

public class RegistrarVendaUsoCaseTestes
{
    private readonly Mock<IRepositorioAtivo> _repositorioAtivoMock = new();
    private readonly Mock<IRepositorioOperacao> _repositorioOperacaoMock = new();
    private readonly Mock<IRepositorioPosicaoAtivo> _repositorioPosicaoMock = new();
    private readonly RegistrarVendaUsoCase _usoCase;

    public RegistrarVendaUsoCaseTestes()
    {
        _usoCase = new RegistrarVendaUsoCase(
            _repositorioAtivoMock.Object,
            _repositorioOperacaoMock.Object,
            _repositorioPosicaoMock.Object);
    }

    [Fact]
    public async Task ExecutarAsync_VendaComLucro_RetornaOperacaoComLucroPrejuizo()
    {
        var ativo = AtivoFabrica.CriarValido();
        var posicao = PosicaoAtivoFabrica.CriarValida(ativoId: ativo.Id, quantidade: 100, custoMedio: 25.00m);
        var comando = new RegistrarVendaComando(ativo.Id, new DateOnly(2024, 6, 10), 50, 35.00m);

        _repositorioAtivoMock.Setup(r => r.ObterPorIdAsync(ativo.Id, default)).ReturnsAsync(ativo);
        _repositorioPosicaoMock.Setup(r => r.ObterPorAtivoIdAsync(ativo.Id, default)).ReturnsAsync(posicao);

        var resultado = await _usoCase.ExecutarAsync(comando);

        resultado.TipoOperacao.Should().Be(TipoOperacao.Venda);
        resultado.CustoMedioNaVenda.Should().Be(25.00m);
        resultado.LucroPrejuizoRealizado.Should().Be(500.00m);
        posicao.QuantidadeTotal.Should().Be(50);
        _repositorioPosicaoMock.Verify(r => r.AtualizarAsync(posicao, default), Times.Once);
    }

    [Fact]
    public async Task ExecutarAsync_AtivoSemPosicao_LancaOperacaoInvalidaExcecao()
    {
        var ativo = AtivoFabrica.CriarValido();
        var comando = new RegistrarVendaComando(ativo.Id, DateOnly.MinValue, 50, 35.00m);

        _repositorioAtivoMock.Setup(r => r.ObterPorIdAsync(ativo.Id, default)).ReturnsAsync(ativo);
        _repositorioPosicaoMock.Setup(r => r.ObterPorAtivoIdAsync(ativo.Id, default)).ReturnsAsync((PosicaoAtivo?)null);

        var acao = () => _usoCase.ExecutarAsync(comando);
        await acao.Should().ThrowAsync<OperacaoInvalidaExcecao>();
    }

    [Fact]
    public async Task ExecutarAsync_AtivoNaoEncontrado_LancaNaoEncontradoExcecao()
    {
        var comando = new RegistrarVendaComando(Guid.NewGuid(), DateOnly.MinValue, 50, 35.00m);
        _repositorioAtivoMock.Setup(r => r.ObterPorIdAsync(It.IsAny<Guid>(), default)).ReturnsAsync((Ativo?)null);

        var acao = () => _usoCase.ExecutarAsync(comando);
        await acao.Should().ThrowAsync<NaoEncontradoExcecao>();
    }

    [Fact]
    public async Task ExecutarAsync_VendaMaisQueTemEmCarteira_LancaOperacaoInvalidaExcecao()
    {
        var ativo = AtivoFabrica.CriarValido();
        var posicao = PosicaoAtivoFabrica.CriarValida(ativoId: ativo.Id, quantidade: 10, custoMedio: 25.00m);
        var comando = new RegistrarVendaComando(ativo.Id, DateOnly.MinValue, 50, 35.00m);

        _repositorioAtivoMock.Setup(r => r.ObterPorIdAsync(ativo.Id, default)).ReturnsAsync(ativo);
        _repositorioPosicaoMock.Setup(r => r.ObterPorAtivoIdAsync(ativo.Id, default)).ReturnsAsync(posicao);

        var acao = () => _usoCase.ExecutarAsync(comando);
        await acao.Should().ThrowAsync<OperacaoInvalidaExcecao>();
    }
}
