using GestaoAtivos.Dominio.Comum;

namespace GestaoAtivos.Dominio.Repositorios;

public interface IRepositorioBase<T> where T : EntidadeBase
{
    Task<T?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<T>> ListarTodosAsync(CancellationToken cancellationToken = default);
    Task AdicionarAsync(T entidade, CancellationToken cancellationToken = default);
    Task AtualizarAsync(T entidade, CancellationToken cancellationToken = default);
    Task RemoverAsync(T entidade, CancellationToken cancellationToken = default);
}
