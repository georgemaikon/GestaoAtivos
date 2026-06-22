using GestaoAtivos.Dominio.Enumeradores;

namespace GestaoAtivos.Aplicacao.Operacoes.Dtos;

public record OperacaoDto(
    Guid Id,
    Guid AtivoId,
    string Ticker,
    TipoOperacao TipoOperacao,
    DateOnly Data,
    decimal Quantidade,
    decimal PrecoUnitario,
    decimal ValorTotal,
    decimal? CustoMedioNaVenda,
    decimal? LucroPrejuizoRealizado,
    DateTime CriadoEm);
