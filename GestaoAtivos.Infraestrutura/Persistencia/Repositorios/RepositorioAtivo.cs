using GestaoAtivos.Dominio.Entidades;
using GestaoAtivos.Dominio.Repositorios;
using GestaoAtivos.Infraestrutura.Persistencia.Contexto;
using Microsoft.EntityFrameworkCore;

namespace GestaoAtivos.Infraestrutura.Persistencia.Repositorios;

public class RepositorioAtivo : RepositorioBase<Ativo>, IRepositorioAtivo
{
    public RepositorioAtivo(GestaoAtivosContexto contexto) : base(contexto) { }

    public async Task<Ativo?> ObterPorTickerAsync(string ticker, CancellationToken cancellationToken = default)
        => await Contexto.Ativos.Include(a => a.TipoAtivo).FirstOrDefaultAsync(a => a.Ticker == ticker.ToUpper(), cancellationToken);

    public async Task<bool> ExistePorTickerAsync(string ticker, CancellationToken cancellationToken = default)
        => await Contexto.Ativos.AnyAsync(a => a.Ticker == ticker.ToUpper().Trim(), cancellationToken);

    public async Task<bool> ExistePorTickerExcetoIdAsync(string ticker, Guid idIgnorado, CancellationToken cancellationToken = default)
        => await Contexto.Ativos.AnyAsync(a => a.Ticker == ticker.ToUpper().Trim() && a.Id != idIgnorado, cancellationToken);

    public async Task<IReadOnlyList<Ativo>> ListarComTipoAsync(CancellationToken cancellationToken = default)
        => await Contexto.Ativos.Include(a => a.TipoAtivo).OrderBy(a => a.Ticker).ToListAsync(cancellationToken);
}
