using FluentAssertions;
using GestaoAtivos.Aplicacao.Operacoes.RegistrarCompra;
using GestaoAtivos.Dominio.Entidades;
using GestaoAtivos.Dominio.Enumeradores;
using GestaoAtivos.Dominio.Excecoes;
using GestaoAtivos.Dominio.Repositorios;
using GestaoAtivos.Testes.Fabricas;
using Moq;
using Xunit;

namespace GestaoAtivos.Testes.Aplicacao.Operacoes;

public class RegistrarCompraUsoCaseTestes
{
    private readonly Mock<IRepositorioAtivo> _repositorioAtivoMock = new();
    private readonly Mock<IRepositorioOperacao> _repositorioOperacaoMock = new();
    private readonly Mock<IRepositorioPosicaoAtivo> _repositorioPosicaoMock = new();
    private readonly RegistrarCompraUsoCase _usoCase;

    public RegistrarCompraUsoCaseTestes()
    {
        _usoCase = new RegistrarCompraUsoCase(
            _repositorioAtivoMock.Object,
            _repositorioOperacaoMock.Object,
            _repositorioPosicaoMock.Object);
    }

    [Fact]
    public async Task ExecutarAsync_PrimeiraCompraDoAtivo_CriaNovaPosicao()
    {
        var ativo = AtivoFabrica.CriarValido();
        var comando = new RegistrarCompraComando(ativo.Id, new DateOnly(2024, 5, 10), 100, 25.00m);

        _repositorioAtivoMock.Setup(r => r.ObterPorIdAsync(ativo.Id, default)).ReturnsAsync(ativo);
        _repositorioPosicaoMock.Setup(r => r.ObterPorAtivoIdAsync(ativo.Id, default)).ReturnsAsync((PosicaoAtivo?)null);

        var resultado = await _usoCase.ExecutarAsync(comando);

        resultado.TipoOperacao.Should().Be(TipoOperacao.Compra);
        resultado.Quantidade.Should().Be(100);
        resultado.PrecoUnitario.Should().Be(25.00m);
        _repositorioPosicaoMock.Verify(r => r.AdicionarAsync(It.IsAny<PosicaoAtivo>(), default), Times.Once);
    }

    [Fact]
    public async Task ExecutarAsync_CompraSubsequente_AtualizaPosicaoExistente()
    {
        var ativo = AtivoFabrica.CriarValido();
        var posicaoExistente = PosicaoAtivoFabrica.CriarValida(ativoId: ativo.Id, quantidade: 100, custoMedio: 25.00m);
        var comando = new RegistrarCompraComando(ativo.Id, new DateOnly(2024, 6, 10), 100, 30.00m);

        _repositorioAtivoMock.Setup(r => r.ObterPorIdAsync(ativo.Id, default)).ReturnsAsync(ativo);
        _repositorioPosicaoMock.Setup(r => r.ObterPorAtivoIdAsync(ativo.Id, default)).ReturnsAsync(posicaoExistente);

        var resultado = await _usoCase.ExecutarAsync(comando);

        _repositorioPosicaoMock.Verify(r => r.AtualizarAsync(posicaoExistente, default), Times.Once);
        posicaoExistente.CustoMedio.Should().Be(27.50m);
    }

    [Fact]
    public async Task ExecutarAsync_AtivoNaoEncontrado_LancaNaoEncontradoExcecao()
    {
        var comando = new RegistrarCompraComando(Guid.NewGuid(), DateOnly.MinValue, 100, 25.00m);
        _repositorioAtivoMock.Setup(r => r.ObterPorIdAsync(It.IsAny<Guid>(), default)).ReturnsAsync((Ativo?)null);

        var acao = () => _usoCase.ExecutarAsync(comando);
        await acao.Should().ThrowAsync<NaoEncontradoExcecao>();
    }
}
