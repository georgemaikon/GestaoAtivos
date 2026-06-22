namespace GestaoAtivos.Aplicacao.Posicoes.Dtos;

public record PosicaoAtivoDto(
    Guid Id,
    Guid AtivoId,
    string Ticker,
    string NomeAtivo,
    string TipoAtivo,
    decimal QuantidadeTotal,
    decimal CustoMedio,
    decimal ValorInvestido,
    decimal? CotacaoAtual,
    decimal? ValorAtual,
    decimal? GanhoPerda,
    decimal? GanhoPerdaPercent,
    decimal? PercCarteira);
