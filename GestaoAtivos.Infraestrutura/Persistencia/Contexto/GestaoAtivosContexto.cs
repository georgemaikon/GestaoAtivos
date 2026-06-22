using GestaoAtivos.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;

namespace GestaoAtivos.Infraestrutura.Persistencia.Contexto;

public class GestaoAtivosContexto : DbContext
{
    public GestaoAtivosContexto(DbContextOptions<GestaoAtivosContexto> opcoes) : base(opcoes) { }

    public DbSet<TipoAtivo> TiposAtivo { get; set; }
    public DbSet<Ativo> Ativos { get; set; }
    public DbSet<Operacao> Operacoes { get; set; }
    public DbSet<PosicaoAtivo> PosicoesAtivo { get; set; }
    public DbSet<Dividendo> Dividendos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(GestaoAtivosContexto).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
