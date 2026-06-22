using GestaoAtivos.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestaoAtivos.Infraestrutura.Persistencia.Configuracoes;

public class AtivoConfiguracao : IEntityTypeConfiguration<Ativo>
{
    public void Configure(EntityTypeBuilder<Ativo> builder)
    {
        builder.ToTable("ativos");
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id).HasColumnName("id");
        builder.Property(a => a.Ticker).HasColumnName("ticker").HasMaxLength(10).IsRequired();
        builder.Property(a => a.Nome).HasColumnName("nome").HasMaxLength(200).IsRequired();
        builder.Property(a => a.TipoAtivoId).HasColumnName("tipo_ativo_id").IsRequired();
        builder.Property(a => a.Setor).HasColumnName("setor").HasMaxLength(100);
        builder.Property(a => a.Segmento).HasColumnName("segmento").HasMaxLength(100);
        builder.Property(a => a.CriadoEm).HasColumnName("criado_em").IsRequired();
        builder.Property(a => a.AtualizadoEm).HasColumnName("atualizado_em");
        builder.HasIndex(a => a.Ticker).IsUnique();
        builder.HasOne(a => a.TipoAtivo)
            .WithMany()
            .HasForeignKey(a => a.TipoAtivoId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
