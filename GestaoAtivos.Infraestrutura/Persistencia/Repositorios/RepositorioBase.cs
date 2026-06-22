using GestaoAtivos.Dominio.Comum;
using GestaoAtivos.Dominio.Repositorios;
using GestaoAtivos.Infraestrutura.Persistencia.Contexto;
using Microsoft.EntityFrameworkCore;

namespace GestaoAtivos.Infraestrutura.Persistencia.Repositorios;

public class RepositorioBase<T> : IRepositorioBase<T> where T : EntidadeBase
{
    protected readonly GestaoAtivosContexto Contexto;

    public RepositorioBase(GestaoAtivosContexto contexto)
    {
        Contexto = contexto;
    }

    public async Task<T?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default)
        => await Contexto.Set<T>().FindAsync(new object[] { id }, cancellationToken);

    public async Task<IReadOnlyList<T>> ListarTodosAsync(CancellationToken cancellationToken = default)
        => await Contexto.Set<T>().ToListAsync(cancellationToken);

    public async Task AdicionarAsync(T entidade, CancellationToken cancellationToken = default)
    {
        await Contexto.Set<T>().AddAsync(entidade, cancellationToken);
        await Contexto.SaveChangesAsync(cancellationToken);
    }

    public async Task AtualizarAsync(T entidade, CancellationToken cancellationToken = default)
    {
        Contexto.Set<T>().Update(entidade);
        await Contexto.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoverAsync(T entidade, CancellationToken cancellationToken = default)
    {
        Contexto.Set<T>().Remove(entidade);
        await Contexto.SaveChangesAsync(cancellationToken);
    }
}
