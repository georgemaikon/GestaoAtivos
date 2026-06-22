using GestaoAtivos.Dominio.Comum;
using GestaoAtivos.Dominio.Enumeradores;
using GestaoAtivos.Dominio.Excecoes;

namespace GestaoAtivos.Dominio.Entidades;

public class Operacao : EntidadeBase
{
    public Guid AtivoId { get; private set; }
    public Ativo Ativo { get; private set; } = null!;
    public TipoOperacao TipoOperacao { get; private set; }
    public DateOnly Data { get; private set; }
    public decimal Quantidade { get; private set; }
    public decimal PrecoUnitario { get; private set; }
    public decimal ValorTotal => Quantidade * PrecoUnitario;
    public decimal? CustoMedioNaVenda { get; private set; }
    public decimal? LucroPrejuizoRealizado => TipoOperacao == TipoOperacao.Venda && CustoMedioNaVenda.HasValue
        ? (PrecoUnitario - CustoMedioNaVenda.Value) * Quantidade
        : null;

    private Operacao() { }

    public static Operacao CriarCompra(Guid ativoId, DateOnly data, decimal quantidade, decimal precoUnitario)
    {
        ValidarCamposObrigatorios(ativoId, quantidade, precoUnitario);
        return new Operacao
        {
            AtivoId = ativoId,
            TipoOperacao = TipoOperacao.Compra,
            Data = data,
            Quantidade = quantidade,
            PrecoUnitario = precoUnitario
        };
    }

    public static Operacao CriarVenda(Guid ativoId, DateOnly data, decimal quantidade, decimal precoUnitario, decimal custoMedioNaVenda)
    {
        ValidarCamposObrigatorios(ativoId, quantidade, precoUnitario);
        ValidarPreco(custoMedioNaVenda, "custo médio na venda");
        return new Operacao
        {
            AtivoId = ativoId,
            TipoOperacao = TipoOperacao.Venda,
            Data = data,
            Quantidade = quantidade,
            PrecoUnitario = precoUnitario,
            CustoMedioNaVenda = custoMedioNaVenda
        };
    }

    private static void ValidarCamposObrigatorios(Guid ativoId, decimal quantidade, decimal precoUnitario)
    {
        if (ativoId == Guid.Empty)
            throw new DominioExcecao("O ativo deve ser informado para registrar uma operação.");
        ValidarQuantidade(quantidade);
        ValidarPreco(precoUnitario, "preço unitário");
    }

    private static void ValidarQuantidade(decimal quantidade)
    {
        if (quantidade <= 0)
            throw new DominioExcecao("A quantidade deve ser maior que zero.");
    }

    private static void ValidarPreco(decimal preco, string nomeCampo)
    {
        if (preco <= 0)
            throw new DominioExcecao($"O {nomeCampo} deve ser maior que zero.");
    }
}
