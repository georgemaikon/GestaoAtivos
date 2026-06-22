using FluentAssertions;
using GestaoAtivos.Dominio.Entidades;
using GestaoAtivos.Dominio.Excecoes;
using Xunit;

namespace GestaoAtivos.Testes.Dominio.Entidades;

public class TipoAtivoTestes
{
    [Fact]
    public void Criar_DadosValidos_CriaTipoAtivoCorretamente()
    {
        var tipoAtivo = new TipoAtivo("Ação", "Ações listadas na B3");

        tipoAtivo.Nome.Should().Be("Ação");
        tipoAtivo.Descricao.Should().Be("Ações listadas na B3");
        tipoAtivo.Id.Should().NotBe(Guid.Empty);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Criar_NomeVazio_LancaExcecao(string? nome)
    {
        var acao = () => new TipoAtivo(nome!, "Descrição");
        acao.Should().Throw<DominioExcecao>();
    }

    [Fact]
    public void Criar_NomeMaior100Caracteres_LancaExcecao()
    {
        var nomeGrande = new string('A', 101);
        var acao = () => new TipoAtivo(nomeGrande, "Descrição");
        acao.Should().Throw<DominioExcecao>();
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Criar_DescricaoVazia_LancaExcecao(string? descricao)
    {
        var acao = () => new TipoAtivo("Ação", descricao!);
        acao.Should().Throw<DominioExcecao>();
    }

    [Fact]
    public void Atualizar_DadosValidos_AtualizaCorretamente()
    {
        var tipoAtivo = new TipoAtivo("Ação", "Descrição original");
        tipoAtivo.Atualizar("FII", "Fundo de Investimento Imobiliário");

        tipoAtivo.Nome.Should().Be("FII");
        tipoAtivo.Descricao.Should().Be("Fundo de Investimento Imobiliário");
        tipoAtivo.AtualizadoEm.Should().NotBeNull();
    }
}
