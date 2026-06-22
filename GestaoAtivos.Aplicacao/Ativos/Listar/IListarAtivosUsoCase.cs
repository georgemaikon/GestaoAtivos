using GestaoAtivos.Aplicacao.Ativos.Dtos;

namespace GestaoAtivos.Aplicacao.Ativos.Listar;

public interface IListarAtivosUsoCase
{
    Task<IReadOnlyList<AtivoDto>> ExecutarAsync(CancellationToken cancellationToken = default);
}
