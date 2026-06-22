using GestaoAtivos.Aplicacao.Operacoes.Dtos;

namespace GestaoAtivos.Aplicacao.Operacoes.ListarPorAtivo;

public interface IListarOperacoesPorAtivoUsoCase
{
    Task<IReadOnlyList<OperacaoDto>> ExecutarAsync(Guid ativoId, CancellationToken cancellationToken = default);
}
