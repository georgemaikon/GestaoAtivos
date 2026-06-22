namespace GestaoAtivos.Aplicacao.Servicos;

public interface IServicoCotacao
{
    Task<decimal?> ObterCotacaoAsync(string ticker, CancellationToken cancellationToken = default);
    Task<IDictionary<string, decimal?>> ObterCotacoesAsync(IEnumerable<string> tickers, CancellationToken cancellationToken = default);
}
