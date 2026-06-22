using GestaoAtivos.Dominio.Entidades;

namespace GestaoAtivos.Dominio.Repositorios;

public interface IRepositorioAtivo : IRepositorioBase<Ativo>
{
    Task<Ativo?> ObterPorTickerAsync(string ticker, CancellationToken cancellationToken = default);
    Task<bool> ExistePorTickerAsync(string ticker, CancellationToken cancellationToken = default);
    Task<bool> ExistePorTickerExcetoIdAsync(string ticker, Guid idIgnorado, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Ativo>> ListarComTipoAsync(CancellationToken cancellationToken = default);
}
