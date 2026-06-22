using GestaoAtivos.Aplicacao.Posicoes.Dtos;
using GestaoAtivos.Aplicacao.Servicos;
using GestaoAtivos.Dominio.Repositorios;

namespace GestaoAtivos.Aplicacao.Posicoes.ObterCarteira;

public class ObterCarteiraUsoCase : IObterCarteiraUsoCase
{
    private readonly IRepositorioPosicaoAtivo _repositorioPosicao;
    private readonly IServicoCotacao _servicoCotacao;

    public ObterCarteiraUsoCase(IRepositorioPosicaoAtivo repositorioPosicao, IServicoCotacao servicoCotacao)
    {
        _repositorioPosicao = repositorioPosicao;
        _servicoCotacao = servicoCotacao;
    }

    public async Task<IReadOnlyList<PosicaoAtivoDto>> ExecutarAsync(CancellationToken cancellationToken = default)
    {
        var posicoes = await _repositorioPosicao.ListarComAtivosAsync(cancellationToken);
        if (!posicoes.Any())
            return Array.Empty<PosicaoAtivoDto>();

        var tickers = posicoes.Select(p => p.Ativo.Ticker).Distinct();
        var cotacoes = await _servicoCotacao.ObterCotacoesAsync(tickers, cancellationToken);

        var totalInvestido = posicoes.Sum(p => p.ValorInvestido);
        var totalAtual = CalcularTotalAtual(posicoes, cotacoes);

        return posicoes.Select(posicao =>
        {
            cotacoes.TryGetValue(posicao.Ativo.Ticker, out var cotacaoAtual);
            var valorAtual = cotacaoAtual.HasValue ? posicao.QuantidadeTotal * cotacaoAtual.Value : (decimal?)null;
            var ganhoPerda = valorAtual.HasValue ? valorAtual.Value - posicao.ValorInvestido : (decimal?)null;
            var ganhoPerdaPercent = ganhoPerda.HasValue && posicao.ValorInvestido > 0 ? ganhoPerda.Value / posicao.ValorInvestido * 100 : (decimal?)null;
            var percCarteira = totalInvestido > 0 ? posicao.ValorInvestido / totalInvestido * 100 : (decimal?)null;

            return new PosicaoAtivoDto(posicao.Id, posicao.AtivoId, posicao.Ativo.Ticker, posicao.Ativo.Nome, posicao.Ativo.TipoAtivo.Nome, posicao.QuantidadeTotal, posicao.CustoMedio, posicao.ValorInvestido, cotacaoAtual, valorAtual, ganhoPerda, ganhoPerdaPercent, percCarteira);
        }).ToList();
    }

    private static decimal CalcularTotalAtual(IEnumerable<GestaoAtivos.Dominio.Entidades.PosicaoAtivo> posicoes, IDictionary<string, decimal?> cotacoes)
    {
        return posicoes.Sum(p =>
        {
            cotacoes.TryGetValue(p.Ativo.Ticker, out var cotacao);
            return cotacao.HasValue ? p.QuantidadeTotal * cotacao.Value : p.ValorInvestido;
        });
    }
}
