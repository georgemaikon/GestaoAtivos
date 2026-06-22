using GestaoAtivos.Aplicacao.Dividendos.Dtos;

namespace GestaoAtivos.Aplicacao.Dividendos.Listar;

public interface IListarDividendosUsoCase
{
    Task<IReadOnlyList<DividendoDto>> ExecutarAsync(Guid? ativoId = null, DateOnly? dataInicio = null, DateOnly? dataFim = null, CancellationToken cancellationToken = default);
}
