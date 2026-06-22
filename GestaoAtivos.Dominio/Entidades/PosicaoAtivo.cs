using GestaoAtivos.Dominio.Comum;
using GestaoAtivos.Dominio.Excecoes;

namespace GestaoAtivos.Dominio.Entidades;

public class PosicaoAtivo : EntidadeBase
{
    public Guid AtivoId { get; private set; }
    public Ativo Ativo { get; private set; } = null!;
    public decimal QuantidadeTotal { get; private set; }
    public decimal CustoMedio { get; private set; }
    public decimal ValorInvestido => QuantidadeTotal * CustoMedio;

    private PosicaoAtivo() { }

    public PosicaoAtivo(Guid ativoId, decimal quantidade, decimal precoUnitario)
    {
        ValidarAtivoId(ativoId);
        ValidarQuantidade(quantidade);
        ValidarPreco(precoUnitario);
        AtivoId = ativoId;
        QuantidadeTotal = quantidade;
        CustoMedio = precoUnitario;
    }

    public void AplicarCompra(decimal quantidade, decimal precoUnitario)
    {
        ValidarQuantidade(quantidade);
        ValidarPreco(precoUnitario);
        var novaQuantidadeTotal = QuantidadeTotal + quantidade;
        CustoMedio = (QuantidadeTotal * CustoMedio + quantidade * precoUnitario) / novaQuantidadeTotal;
        QuantidadeTotal = novaQuantidadeTotal;
        MarcarComoAtualizado();
    }

    public void AplicarVenda(decimal quantidade)
    {
        ValidarQuantidade(quantidade);
        if (quantidade > QuantidadeTotal)
            throw new OperacaoInvalidaExcecao(
                $"Quantidade vendida ({quantidade}) é maior que a quantidade em carteira ({QuantidadeTotal}).");
        QuantidadeTotal -= quantidade;
        MarcarComoAtualizado();
    }

    private static void ValidarAtivoId(Guid ativoId)
    {
        if (ativoId == Guid.Empty)
            throw new DominioExcecao("O ativo deve ser informado para criar uma posição.");
    }

    private static void ValidarQuantidade(decimal quantidade)
    {
        if (quantidade <= 0)
            throw new DominioExcecao("A quantidade deve ser maior que zero.");
    }

    private static void ValidarPreco(decimal preco)
    {
        if (preco <= 0)
            throw new DominioExcecao("O preço unitário deve ser maior que zero.");
    }
}
