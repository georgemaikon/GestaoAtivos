using GestaoAtivos.Dominio.Enumeradores;

namespace GestaoAtivos.Aplicacao.Dividendos.Dtos;

public record DividendoDto(
    Guid Id,
    Guid AtivoId,
    string Ticker,
    DateOnly DataEx,
    DateOnly DataPagamento,
    TipoProvento TipoProvento,
    decimal ValorPorCota,
    decimal QuantidadeNaData,
    decimal ValorTotal,
    DateTime CriadoEm);

public record ResumoDividendosDto(int Ano, decimal TotalRecebido, IReadOnlyList<ResumoDividendosPorAtivoDto> PorAtivo);

public record ResumoDividendosPorAtivoDto(string Ticker, decimal TotalRecebido);
