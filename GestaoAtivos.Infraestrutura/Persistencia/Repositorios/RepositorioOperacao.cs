using GestaoAtivos.Dominio.Entidades;
using GestaoAtivos.Dominio.Repositorios;
using GestaoAtivos.Infraestrutura.Persistencia.Contexto;
using Microsoft.EntityFrameworkCore;

namespace GestaoAtivos.Infraestrutura.Persistencia.Repositorios;

public class RepositorioOperacao : RepositorioBase<Operacao>, IRepositorioOperacao
{
    public RepositorioOperacao(GestaoAtivosContexto contexto) : base(contexto) { }

    public async Task<IReadOnlyList<Operacao>> ListarPorAtivoAsync(Guid ativoId, CancellationToken cancellationToken = default)
        => await Contexto.Operacoes.Where(o => o.AtivoId == ativoId).OrderByDescending(o => o.Data).ToListAsync(cancellationToken);
}
