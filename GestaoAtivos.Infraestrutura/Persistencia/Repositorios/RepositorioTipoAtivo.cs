using GestaoAtivos.Dominio.Entidades;
using GestaoAtivos.Dominio.Repositorios;
using GestaoAtivos.Infraestrutura.Persistencia.Contexto;
using Microsoft.EntityFrameworkCore;

namespace GestaoAtivos.Infraestrutura.Persistencia.Repositorios;

public class RepositorioTipoAtivo : RepositorioBase<TipoAtivo>, IRepositorioTipoAtivo
{
    public RepositorioTipoAtivo(GestaoAtivosContexto contexto) : base(contexto) { }

    public async Task<bool> ExistePorNomeAsync(string nome, CancellationToken cancellationToken = default)
        => await Contexto.TiposAtivo.AnyAsync(t => t.Nome.ToLower() == nome.ToLower().Trim(), cancellationToken);

    public async Task<bool> ExistePorNomeExcetoIdAsync(string nome, Guid idIgnorado, CancellationToken cancellationToken = default)
        => await Contexto.TiposAtivo.AnyAsync(t => t.Nome.ToLower() == nome.ToLower().Trim() && t.Id != idIgnorado, cancellationToken);
}
