using GestaoAtivos.Aplicacao.Dividendos.Dtos;
using GestaoAtivos.Dominio.Repositorios;

namespace GestaoAtivos.Aplicacao.Dividendos.ObterResumo;

public class ObterResumoDividendosUsoCase : IObterResumoDividendosUsoCase
{
    private readonly IRepositorioDividendo _repositorioDividendo;

    public ObterResumoDividendosUsoCase(IRepositorioDividendo repositorioDividendo)
    {
        _repositorioDividendo = repositorioDividendo;
    }

    public async Task<ResumoDividendosDto> ExecutarAsync(int ano, CancellationToken cancellationToken = default)
    {
        var dataInicio = new DateOnly(ano, 1, 1);
        var dataFim = new DateOnly(ano, 12, 31);

        var dividendos = await _repositorioDividendo.ListarPorPeriodoAsync(dataInicio, dataFim, cancellationToken);
        var totalRecebido = dividendos.Sum(d => d.ValorTotal);

        var porAtivo = dividendos
            .GroupBy(d => d.Ativo?.Ticker ?? string.Empty)
            .Select(g => new ResumoDividendosPorAtivoDto(g.Key, g.Sum(d => d.ValorTotal)))
            .OrderByDescending(r => r.TotalRecebido)
            .ToList();

        return new ResumoDividendosDto(ano, totalRecebido, porAtivo);
    }
}
