using FluentAssertions;
using GestaoAtivos.Dominio.Entidades;
using GestaoAtivos.Dominio.Excecoes;
using Xunit;

namespace GestaoAtivos.Testes.Dominio.Entidades;

public class AtivoTestes
{
    [Fact]
    public void Criar_DadosValidos_CriaAtivoCorretamente()
    {
        var tipoId = Guid.NewGuid();
        var ativo = new Ativo("petr4", "Petrobras", tipoId, "Energia", "Petróleo");

        ativo.Ticker.Should().Be("PETR4");
        ativo.Nome.Should().Be("Petrobras");
        ativo.TipoAtivoId.Should().Be(tipoId);
        ativo.Setor.Should().Be("Energia");
        ativo.Segmento.Should().Be("Petróleo");
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Criar_TickerVazio_LancaExcecao(string? ticker)
    {
        var acao = () => new Ativo(ticker!, "Petrobras", Guid.NewGuid());
        acao.Should().Throw<DominioExcecao>();
    }

    [Fact]
    public void Criar_TickerMaior10Caracteres_LancaExcecao()
    {
        var acao = () => new Ativo("TICKERMUITO", "Petrobras", Guid.NewGuid());
        acao.Should().Throw<DominioExcecao>();
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Criar_NomeVazio_LancaExcecao(string? nome)
    {
        var acao = () => new Ativo("PETR4", nome!, Guid.NewGuid());
        acao.Should().Throw<DominioExcecao>();
    }

    [Fact]
    public void Criar_TipoAtivoIdVazio_LancaExcecao()
    {
        var acao = () => new Ativo("PETR4", "Petrobras", Guid.Empty);
        acao.Should().Throw<DominioExcecao>();
    }

    [Fact]
    public void Atualizar_DadosValidos_AtualizaCorretamente()
    {
        var ativo = new Ativo("PETR4", "Petrobras", Guid.NewGuid());
        var novoTipoId = Guid.NewGuid();

        ativo.Atualizar("Petrobras SA", novoTipoId, "Energia", "Petróleo");

        ativo.Nome.Should().Be("Petrobras SA");
        ativo.TipoAtivoId.Should().Be(novoTipoId);
        ativo.AtualizadoEm.Should().NotBeNull();
    }
}
