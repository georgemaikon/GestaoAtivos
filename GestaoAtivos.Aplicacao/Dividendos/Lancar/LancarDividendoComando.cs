using GestaoAtivos.Dominio.Enumeradores;

namespace GestaoAtivos.Aplicacao.Dividendos.Lancar;

public record LancarDividendoComando(
    Guid AtivoId,
    DateOnly DataEx,
    DateOnly DataPagamento,
    TipoProvento TipoProvento,
    decimal ValorPorCota,
    decimal? QuantidadeNaData);
