using GestaoAtivos.Aplicacao.Dividendos.Dtos;
using GestaoAtivos.Dominio.Repositorios;

namespace GestaoAtivos.Aplicacao.Dividendos.Listar;

public class ListarDividendosUsoCase : IListarDividendosUsoCase
{
    private readonly IRepositorioDividendo _repositorioDividendo;

    public ListarDividendosUsoCase(IRepositorioDividendo repositorioDividendo)
    {
        _repositorioDividendo = repositorioDividendo;
    }

    public async Task<IReadOnlyList<DividendoDto>> ExecutarAsync(Guid? ativoId = null, DateOnly? dataInicio = null, DateOnly? dataFim = null, CancellationToken cancellationToken = default)
    {
        var dividendos = ativoId.HasValue
            ? await _repositorioDividendo.ListarPorAtivoAsync(ativoId.Value, cancellationToken)
            : dataInicio.HasValue && dataFim.HasValue
                ? await _repositorioDividendo.ListarPorPeriodoAsync(dataInicio.Value, dataFim.Value, cancellationToken)
                : await _repositorioDividendo.ListarComAtivosAsync(cancellationToken);

        return dividendos.Select(d => new DividendoDto(d.Id, d.AtivoId, d.Ativo?.Ticker ?? string.Empty, d.DataEx, d.DataPagamento, d.TipoProvento, d.ValorPorCota, d.QuantidadeNaData, d.ValorTotal, d.CriadoEm)).ToList();
    }
}
