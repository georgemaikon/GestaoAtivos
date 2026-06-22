using GestaoAtivos.Aplicacao.TiposAtivo.Dtos;

namespace GestaoAtivos.Aplicacao.TiposAtivo.Listar;

public interface IListarTiposAtivoUsoCase
{
    Task<IReadOnlyList<TipoAtivoDto>> ExecutarAsync(CancellationToken cancellationToken = default);
}
