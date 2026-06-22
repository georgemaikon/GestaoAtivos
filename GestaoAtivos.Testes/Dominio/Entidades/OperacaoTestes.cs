using FluentAssertions;
using GestaoAtivos.Dominio.Entidades;
using GestaoAtivos.Dominio.Enumeradores;
using GestaoAtivos.Dominio.Excecoes;
using Xunit;

namespace GestaoAtivos.Testes.Dominio.Entidades;

public class OperacaoTestes
{
    [Fact]
    public void CriarCompra_DadosValidos_CriaOperacaoCorretamente()
    {
        var ativoId = Guid.NewGuid();
        var data = new DateOnly(2024, 5, 10);

        var operacao = Operacao.CriarCompra(ativoId, data, 100, 25.00m);

        operacao.AtivoId.Should().Be(ativoId);
        operacao.TipoOperacao.Should().Be(TipoOperacao.Compra);
        operacao.Quantidade.Should().Be(100);
        operacao.PrecoUnitario.Should().Be(25.00m);
        operacao.ValorTotal.Should().Be(2500.00m);
        operacao.CustoMedioNaVenda.Should().BeNull();
        operacao.LucroPrejuizoRealizado.Should().BeNull();
    }

    [Fact]
    public void CriarVenda_DadosValidos_CriaOperacaoComLucro()
    {
        var ativoId = Guid.NewGuid();
        var data = new DateOnly(2024, 6, 10);

        var operacao = Operacao.CriarVenda(ativoId, data, 50, 35.00m, 25.00m);

        operacao.TipoOperacao.Should().Be(TipoOperacao.Venda);
        operacao.CustoMedioNaVenda.Should().Be(25.00m);
        operacao.LucroPrejuizoRealizado.Should().Be(500.00m);
    }

    [Fact]
    public void CriarVenda_ComPrejuizo_CalculaPrejuizoCorreto()
    {
        var operacao = Operacao.CriarVenda(Guid.NewGuid(), DateOnly.MinValue, 100, 15.00m, 25.00m);
        operacao.LucroPrejuizoRealizado.Should().Be(-1000.00m);
    }

    [Fact]
    public void CriarCompra_AtivoIdVazio_LancaExcecao()
    {
        var acao = () => Operacao.CriarCompra(Guid.Empty, DateOnly.MinValue, 100, 25.00m);
        acao.Should().Throw<DominioExcecao>();
    }

    [Fact]
    public void CriarCompra_QuantidadeZero_LancaExcecao()
    {
        var acao = () => Operacao.CriarCompra(Guid.NewGuid(), DateOnly.MinValue, 0, 25.00m);
        acao.Should().Throw<DominioExcecao>();
    }

    [Fact]
    public void CriarCompra_PrecoZero_LancaExcecao()
    {
        var acao = () => Operacao.CriarCompra(Guid.NewGuid(), DateOnly.MinValue, 100, 0);
        acao.Should().Throw<DominioExcecao>();
    }

    [Fact]
    public void CriarVenda_CustoMedioZero_LancaExcecao()
    {
        var acao = () => Operacao.CriarVenda(Guid.NewGuid(), DateOnly.MinValue, 100, 25.00m, 0);
        acao.Should().Throw<DominioExcecao>();
    }
}
