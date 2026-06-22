using GestaoAtivos.Dominio.Comum;
using GestaoAtivos.Dominio.Enumeradores;
using GestaoAtivos.Dominio.Excecoes;

namespace GestaoAtivos.Dominio.Entidades;

public class Dividendo : EntidadeBase
{
    public Guid AtivoId { get; private set; }
    public Ativo Ativo { get; private set; } = null!;
    public DateOnly DataEx { get; private set; }
    public DateOnly DataPagamento { get; private set; }
    public TipoProvento TipoProvento { get; private set; }
    public decimal ValorPorCota { get; private set; }
    public decimal QuantidadeNaData { get; private set; }
    public decimal ValorTotal => ValorPorCota * QuantidadeNaData;

    private Dividendo() { }

    public Dividendo(
        Guid ativoId,
        DateOnly dataEx,
        DateOnly dataPagamento,
        TipoProvento tipoProvento,
        decimal valorPorCota,
        decimal quantidadeNaData)
    {
        ValidarAtivoId(ativoId);
        ValidarDatas(dataEx, dataPagamento);
        ValidarValorPorCota(valorPorCota);
        ValidarQuantidade(quantidadeNaData);
        AtivoId = ativoId;
        DataEx = dataEx;
        DataPagamento = dataPagamento;
        TipoProvento = tipoProvento;
        ValorPorCota = valorPorCota;
        QuantidadeNaData = quantidadeNaData;
    }

    public void Atualizar(DateOnly dataEx, DateOnly dataPagamento, TipoProvento tipoProvento, decimal valorPorCota, decimal quantidadeNaData)
    {
        ValidarDatas(dataEx, dataPagamento);
        ValidarValorPorCota(valorPorCota);
        ValidarQuantidade(quantidadeNaData);
        DataEx = dataEx;
        DataPagamento = dataPagamento;
        TipoProvento = tipoProvento;
        ValorPorCota = valorPorCota;
        QuantidadeNaData = quantidadeNaData;
        MarcarComoAtualizado();
    }

    private static void ValidarAtivoId(Guid ativoId)
    {
        if (ativoId == Guid.Empty)
            throw new DominioExcecao("O ativo deve ser informado para registrar um dividendo.");
    }

    private static void ValidarDatas(DateOnly dataEx, DateOnly dataPagamento)
    {
        if (dataPagamento < dataEx)
            throw new DominioExcecao("A data de pagamento não pode ser anterior à data ex-dividendo.");
    }

    private static void ValidarValorPorCota(decimal valorPorCota)
    {
        if (valorPorCota <= 0)
            throw new DominioExcecao("O valor por cota deve ser maior que zero.");
    }

    private static void ValidarQuantidade(decimal quantidade)
    {
        if (quantidade <= 0)
            throw new DominioExcecao("A quantidade na data deve ser maior que zero.");
    }
}
