using GestaoAtivos.Dominio.Entidades;

namespace GestaoAtivos.Dominio.Repositorios;

public interface IRepositorioTipoAtivo : IRepositorioBase<TipoAtivo>
{
    Task<bool> ExistePorNomeAsync(string nome, CancellationToken cancellationToken = default);
    Task<bool> ExistePorNomeExcetoIdAsync(string nome, Guid idIgnorado, CancellationToken cancellationToken = default);
}
