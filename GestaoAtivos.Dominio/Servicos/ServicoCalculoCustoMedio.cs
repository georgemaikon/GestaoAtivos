using GestaoAtivos.Dominio.Excecoes;

namespace GestaoAtivos.Dominio.Servicos;

public class ServicoCalculoCustoMedio : IServicoCalculoCustoMedio
{
    public decimal Calcular(decimal quantidadeAtual, decimal custoMedioAtual, decimal quantidadeNova, decimal precoUnitarioNovo)
    {
        ValidarQuantidade(quantidadeAtual, "quantidade atual");
        ValidarQuantidade(quantidadeNova, "quantidade nova");
        ValidarPreco(custoMedioAtual, "custo médio atual");
        ValidarPreco(precoUnitarioNovo, "preço unitário novo");

        var totalInvestidoAtual = quantidadeAtual * custoMedioAtual;
        var totalNovaCompra = quantidadeNova * precoUnitarioNovo;
        var quantidadeTotal = quantidadeAtual + quantidadeNova;

        return (totalInvestidoAtual + totalNovaCompra) / quantidadeTotal;
    }

    private static void ValidarQuantidade(decimal quantidade, string nomeCampo)
    {
        if (quantidade < 0)
            throw new DominioExcecao($"O campo '{nomeCampo}' não pode ser negativo.");
    }

    private static void ValidarPreco(decimal preco, string nomeCampo)
    {
        if (preco < 0)
            throw new DominioExcecao($"O campo '{nomeCampo}' não pode ser negativo.");
    }
}
