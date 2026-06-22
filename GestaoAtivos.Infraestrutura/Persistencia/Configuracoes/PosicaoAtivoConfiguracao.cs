using GestaoAtivos.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestaoAtivos.Infraestrutura.Persistencia.Configuracoes;

public class PosicaoAtivoConfiguracao : IEntityTypeConfiguration<PosicaoAtivo>
{
    public void Configure(EntityTypeBuilder<PosicaoAtivo> builder)
    {
        builder.ToTable("posicoes_ativo");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).HasColumnName("id");
        builder.Property(p => p.AtivoId).HasColumnName("ativo_id").IsRequired();
        builder.Property(p => p.QuantidadeTotal).HasColumnName("quantidade_total").HasPrecision(18, 6).IsRequired();
        builder.Property(p => p.CustoMedio).HasColumnName("custo_medio").HasPrecision(18, 6).IsRequired();
        builder.Property(p => p.CriadoEm).HasColumnName("criado_em").IsRequired();
        builder.Property(p => p.AtualizadoEm).HasColumnName("atualizado_em");
        builder.Ignore(p => p.ValorInvestido);
        builder.HasIndex(p => p.AtivoId).IsUnique();
        builder.HasOne(p => p.Ativo)
            .WithMany()
            .HasForeignKey(p => p.AtivoId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
