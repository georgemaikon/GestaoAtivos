using GestaoAtivos.Dominio.Entidades;

namespace GestaoAtivos.Dominio.Repositorios;

public interface IRepositorioPosicaoAtivo : IRepositorioBase<PosicaoAtivo>
{
    Task<PosicaoAtivo?> ObterPorAtivoIdAsync(Guid ativoId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PosicaoAtivo>> ListarComAtivosAsync(CancellationToken cancellationToken = default);
}
