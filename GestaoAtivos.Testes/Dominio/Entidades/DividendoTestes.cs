using FluentAssertions;
using GestaoAtivos.Dominio.Entidades;
using GestaoAtivos.Dominio.Enumeradores;
using GestaoAtivos.Dominio.Excecoes;
using Xunit;

namespace GestaoAtivos.Testes.Dominio.Entidades;

public class DividendoTestes
{
    [Fact]
    public void Criar_DadosValidos_CriaDividendoCorretamente()
    {
        var ativoId = Guid.NewGuid();
        var dataEx = new DateOnly(2024, 5, 10);
        var dataPagamento = new DateOnly(2024, 5, 15);

        var dividendo = new Dividendo(ativoId, dataEx, dataPagamento, TipoProvento.Dividendo, 0.85m, 200);

        dividendo.AtivoId.Should().Be(ativoId);
        dividendo.ValorPorCota.Should().Be(0.85m);
        dividendo.QuantidadeNaData.Should().Be(200);
        dividendo.ValorTotal.Should().Be(170.00m);
    }

    [Fact]
    public void Criar_AtivoIdVazio_LancaExcecao()
    {
        var acao = () => new Dividendo(Guid.Empty, DateOnly.MinValue, DateOnly.MaxValue, TipoProvento.Dividendo, 1m, 100);
        acao.Should().Throw<DominioExcecao>();
    }

    [Fact]
    public void Criar_DataPagamentoAnteriorDataEx_LancaExcecao()
    {
        var acao = () => new Dividendo(Guid.NewGuid(), new DateOnly(2024, 5, 15), new DateOnly(2024, 5, 10), TipoProvento.Dividendo, 1m, 100);
        acao.Should().Throw<DominioExcecao>();
    }

    [Fact]
    public void Criar_ValorPorCotaZero_LancaExcecao()
    {
        var acao = () => new Dividendo(Guid.NewGuid(), DateOnly.MinValue, DateOnly.MaxValue, TipoProvento.Dividendo, 0, 100);
        acao.Should().Throw<DominioExcecao>();
    }

    [Fact]
    public void Criar_QuantidadeZero_LancaExcecao()
    {
        var acao = () => new Dividendo(Guid.NewGuid(), DateOnly.MinValue, DateOnly.MaxValue, TipoProvento.Dividendo, 1m, 0);
        acao.Should().Throw<DominioExcecao>();
    }

    [Fact]
    public void ValorTotal_EhCalculadoAutomaticamente()
    {
        var dividendo = new Dividendo(Guid.NewGuid(), DateOnly.MinValue, DateOnly.MaxValue, TipoProvento.JCP, 0.50m, 300);
        dividendo.ValorTotal.Should().Be(150.00m);
    }

    [Fact]
    public void Atualizar_DadosValidos_AtualizaCorretamente()
    {
        var dividendo = new Dividendo(Guid.NewGuid(), new DateOnly(2024, 1, 1), new DateOnly(2024, 1, 10), TipoProvento.Dividendo, 0.50m, 100);
        dividendo.Atualizar(new DateOnly(2024, 2, 1), new DateOnly(2024, 2, 10), TipoProvento.JCP, 1.00m, 200);

        dividendo.ValorPorCota.Should().Be(1.00m);
        dividendo.QuantidadeNaData.Should().Be(200);
        dividendo.ValorTotal.Should().Be(200.00m);
        dividendo.AtualizadoEm.Should().NotBeNull();
    }
}
