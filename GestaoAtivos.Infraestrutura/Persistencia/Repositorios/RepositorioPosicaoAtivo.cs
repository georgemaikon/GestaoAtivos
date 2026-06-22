using GestaoAtivos.Dominio.Entidades;
using GestaoAtivos.Dominio.Repositorios;
using GestaoAtivos.Infraestrutura.Persistencia.Contexto;
using Microsoft.EntityFrameworkCore;

namespace GestaoAtivos.Infraestrutura.Persistencia.Repositorios;

public class RepositorioPosicaoAtivo : RepositorioBase<PosicaoAtivo>, IRepositorioPosicaoAtivo
{
    public RepositorioPosicaoAtivo(GestaoAtivosContexto contexto) : base(contexto) { }

    public async Task<PosicaoAtivo?> ObterPorAtivoIdAsync(Guid ativoId, CancellationToken cancellationToken = default)
        => await Contexto.PosicoesAtivo.Include(p => p.Ativo).ThenInclude(a => a.TipoAtivo).FirstOrDefaultAsync(p => p.AtivoId == ativoId, cancellationToken);

    public async Task<IReadOnlyList<PosicaoAtivo>> ListarComAtivosAsync(CancellationToken cancellationToken = default)
        => await Contexto.PosicoesAtivo.Include(p => p.Ativo).ThenInclude(a => a.TipoAtivo).Where(p => p.QuantidadeTotal > 0).OrderBy(p => p.Ativo.Ticker).ToListAsync(cancellationToken);
}
