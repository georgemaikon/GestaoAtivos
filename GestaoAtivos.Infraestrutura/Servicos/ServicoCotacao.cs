using GestaoAtivos.Aplicacao.Servicos;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace GestaoAtivos.Infraestrutura.Servicos;

public class ServicoCotacao : IServicoCotacao
{
    private readonly HttpClient _httpClient;

    public ServicoCotacao(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<decimal?> ObterCotacaoAsync(string ticker, CancellationToken cancellationToken = default)
    {
        var cotacoes = await ObterCotacoesAsync(new[] { ticker }, cancellationToken);
        cotacoes.TryGetValue(ticker, out var cotacao);
        return cotacao;
    }

    public async Task<IDictionary<string, decimal?>> ObterCotacoesAsync(IEnumerable<string> tickers, CancellationToken cancellationToken = default)
    {
        var resultado = new Dictionary<string, decimal?>();
        var listaTickersUpper = tickers.Select(t => t.ToUpper()).Distinct().ToList();

        if (!listaTickersUpper.Any())
            return resultado;

        try
        {
            var tickersJuntos = string.Join(",", listaTickersUpper);
            var resposta = await _httpClient.GetAsync($"quote/{tickersJuntos}?fundamental=false", cancellationToken);

            if (!resposta.IsSuccessStatusCode)
            {
                foreach (var ticker in listaTickersUpper)
                    resultado[ticker] = null;
                return resultado;
            }

            var conteudo = await resposta.Content.ReadAsStringAsync(cancellationToken);
            var respostaApi = JsonSerializer.Deserialize<RespostaBrapiDto>(conteudo, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            foreach (var ticker in listaTickersUpper)
            {
                var cotacao = respostaApi?.Results?.FirstOrDefault(r => r.Symbol?.ToUpper() == ticker);
                resultado[ticker] = cotacao?.RegularMarketPrice;
            }
        }
        catch
        {
            foreach (var ticker in listaTickersUpper)
                resultado[ticker] = null;
        }

        return resultado;
    }

    private class RespostaBrapiDto
    {
        [JsonPropertyName("results")]
        public List<CotacaoBrapiDto>? Results { get; set; }
    }

    private class CotacaoBrapiDto
    {
        [JsonPropertyName("symbol")]
        public string? Symbol { get; set; }

        [JsonPropertyName("regularMarketPrice")]
        public decimal? RegularMarketPrice { get; set; }
    }
}
