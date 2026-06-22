using FluentAssertions;
using GestaoAtivos.Dominio.Entidades;
using GestaoAtivos.Dominio.Excecoes;
using GestaoAtivos.Testes.Fabricas;
using Xunit;

namespace GestaoAtivos.Testes.Dominio.Entidades;

public class PosicaoAtivoTestes
{
    [Fact]
    public void Criar_DadosValidos_CriaPosicaoCorretamente()
    {
        var ativoId = Guid.NewGuid();
        var posicao = new PosicaoAtivo(ativoId, 100, 25.00m);

        posicao.AtivoId.Should().Be(ativoId);
        posicao.QuantidadeTotal.Should().Be(100);
        posicao.CustoMedio.Should().Be(25.00m);
        posicao.ValorInvestido.Should().Be(2500.00m);
    }

    [Fact]
    public void Criar_AtivoIdVazio_LancaExcecao()
    {
        var acao = () => new PosicaoAtivo(Guid.Empty, 100, 25.00m);
        acao.Should().Throw<DominioExcecao>();
    }

    [Fact]
    public void Criar_QuantidadeZero_LancaExcecao()
    {
        var acao = () => new PosicaoAtivo(Guid.NewGuid(), 0, 25.00m);
        acao.Should().Throw<DominioExcecao>();
    }

    [Fact]
    public void Criar_PrecoZero_LancaExcecao()
    {
        var acao = () => new PosicaoAtivo(Guid.NewGuid(), 100, 0);
        acao.Should().Throw<DominioExcecao>();
    }

    [Fact]
    public void AplicarCompra_NovaPosicao_AtualizaCustoMedioCorretamente()
    {
        var posicao = PosicaoAtivoFabrica.CriarValida(quantidade: 100, custoMedio: 25.00m);
        posicao.AplicarCompra(100, 30.00m);

        posicao.QuantidadeTotal.Should().Be(200);
        posicao.CustoMedio.Should().Be(27.50m);
        posicao.ValorInvestido.Should().Be(5500.00m);
    }

    [Fact]
    public void AplicarCompra_QuantidadeZero_LancaExcecao()
    {
        var posicao = PosicaoAtivoFabrica.CriarValida();
        var acao = () => posicao.AplicarCompra(0, 30.00m);
        acao.Should().Throw<DominioExcecao>();
    }

    [Fact]
    public void AplicarCompra_PrecoZero_LancaExcecao()
    {
        var posicao = PosicaoAtivoFabrica.CriarValida();
        var acao = () => posicao.AplicarCompra(100, 0);
        acao.Should().Throw<DominioExcecao>();
    }

    [Fact]
    public void AplicarVenda_QuantidadeMenorQueTotal_ReducQuantidadeCorretamente()
    {
        var posicao = PosicaoAtivoFabrica.CriarValida(quantidade: 100, custoMedio: 25.00m);
        posicao.AplicarVenda(40);

        posicao.QuantidadeTotal.Should().Be(60);
        posicao.CustoMedio.Should().Be(25.00m);
    }

    [Fact]
    public void AplicarVenda_VendaTodaAPosicao_ZeraQuantidade()
    {
        var posicao = PosicaoAtivoFabrica.CriarValida(quantidade: 100, custoMedio: 25.00m);
        posicao.AplicarVenda(100);
        posicao.QuantidadeTotal.Should().Be(0);
    }

    [Fact]
    public void AplicarVenda_QuantidadeMaiorQueTotal_LancaExcecao()
    {
        var posicao = PosicaoAtivoFabrica.CriarValida(quantidade: 100);
        var acao = () => posicao.AplicarVenda(101);
        acao.Should().Throw<OperacaoInvalidaExcecao>();
    }

    [Fact]
    public void AplicarVenda_QuantidadeZero_LancaExcecao()
    {
        var posicao = PosicaoAtivoFabrica.CriarValida();
        var acao = () => posicao.AplicarVenda(0);
        acao.Should().Throw<DominioExcecao>();
    }

    [Fact]
    public void ValorInvestido_EhCalculadoAutomaticamente()
    {
        var posicao = PosicaoAtivoFabrica.CriarValida(quantidade: 50, custoMedio: 10.00m);
        posicao.ValorInvestido.Should().Be(500.00m);
    }
}
