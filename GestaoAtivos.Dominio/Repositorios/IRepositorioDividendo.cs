using GestaoAtivos.Dominio.Entidades;

namespace GestaoAtivos.Dominio.Repositorios;

public interface IRepositorioDividendo : IRepositorioBase<Dividendo>
{
    Task<IReadOnlyList<Dividendo>> ListarPorAtivoAsync(Guid ativoId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Dividendo>> ListarPorPeriodoAsync(DateOnly dataInicio, DateOnly dataFim, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Dividendo>> ListarComAtivosAsync(CancellationToken cancellationToken = default);
    Task<decimal> SomarValorTotalPorAnoAsync(int ano, CancellationToken cancellationToken = default);
}
