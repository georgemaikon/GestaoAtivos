using GestaoAtivos.Dominio.Entidades;
using GestaoAtivos.Dominio.Repositorios;
using GestaoAtivos.Infraestrutura.Persistencia.Contexto;
using Microsoft.EntityFrameworkCore;

namespace GestaoAtivos.Infraestrutura.Persistencia.Repositorios;

public class RepositorioDividendo : RepositorioBase<Dividendo>, IRepositorioDividendo
{
    public RepositorioDividendo(GestaoAtivosContexto contexto) : base(contexto) { }

    public async Task<IReadOnlyList<Dividendo>> ListarPorAtivoAsync(Guid ativoId, CancellationToken cancellationToken = default)
        => await Contexto.Dividendos.Include(d => d.Ativo).Where(d => d.AtivoId == ativoId).OrderByDescending(d => d.DataEx).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Dividendo>> ListarPorPeriodoAsync(DateOnly dataInicio, DateOnly dataFim, CancellationToken cancellationToken = default)
        => await Contexto.Dividendos.Include(d => d.Ativo).Where(d => d.DataPagamento >= dataInicio && d.DataPagamento <= dataFim).OrderByDescending(d => d.DataPagamento).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Dividendo>> ListarComAtivosAsync(CancellationToken cancellationToken = default)
        => await Contexto.Dividendos.Include(d => d.Ativo).OrderByDescending(d => d.DataEx).ToListAsync(cancellationToken);

    public async Task<decimal> SomarValorTotalPorAnoAsync(int ano, CancellationToken cancellationToken = default)
    {
        var dividendos = await Contexto.Dividendos.Where(d => d.DataPagamento.Year == ano).ToListAsync(cancellationToken);
        return dividendos.Sum(d => d.ValorTotal);
    }
}
