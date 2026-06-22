using FluentAssertions;
using GestaoAtivos.Dominio.Excecoes;
using GestaoAtivos.Dominio.Servicos;
using Xunit;

namespace GestaoAtivos.Testes.Dominio.Servicos;

public class ServicoCalculoCustoMedioTestes
{
    private readonly ServicoCalculoCustoMedio _servico = new();

    [Fact]
    public void Calcular_PrimeiraCompra_RetornaPrecoUnitarioComoCustoMedio()
    {
        var resultado = _servico.Calcular(0, 0, 100, 25.00m);
        resultado.Should().Be(25.00m);
    }

    [Fact]
    public void Calcular_SegundaCompraPrecoMaior_RetornaCustoMedioCorreto()
    {
        var resultado = _servico.Calcular(100, 25.00m, 100, 30.00m);
        resultado.Should().Be(27.50m);
    }

    [Fact]
    public void Calcular_SegundaCompraPrecoMenor_RetornaCustoMedioCorreto()
    {
        var resultado = _servico.Calcular(100, 30.00m, 100, 20.00m);
        resultado.Should().Be(25.00m);
    }

    [Fact]
    public void Calcular_QuantidadesAssimetricas_RetornaCustoMedioPonderado()
    {
        var resultado = _servico.Calcular(200, 10.00m, 100, 16.00m);
        resultado.Should().BeApproximately(12.00m, 0.001m);
    }

    [Fact]
    public void Calcular_QuantidadeAtualNegativa_LancaExcecao()
    {
        var acao = () => _servico.Calcular(-1, 25.00m, 100, 30.00m);
        acao.Should().Throw<DominioExcecao>().WithMessage("*quantidade atual*");
    }

    [Fact]
    public void Calcular_QuantidadeNovaNegativa_LancaExcecao()
    {
        var acao = () => _servico.Calcular(100, 25.00m, -1, 30.00m);
        acao.Should().Throw<DominioExcecao>().WithMessage("*quantidade nova*");
    }

    [Fact]
    public void Calcular_CustoMedioAtualNegativo_LancaExcecao()
    {
        var acao = () => _servico.Calcular(100, -1m, 100, 30.00m);
        acao.Should().Throw<DominioExcecao>().WithMessage("*custo médio atual*");
    }

    [Fact]
    public void Calcular_PrecoUnitarioNovoNegativo_LancaExcecao()
    {
        var acao = () => _servico.Calcular(100, 25.00m, 100, -1m);
        acao.Should().Throw<DominioExcecao>().WithMessage("*preço unitário novo*");
    }
}
