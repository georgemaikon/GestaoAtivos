using GestaoAtivos.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestaoAtivos.Infraestrutura.Persistencia.Configuracoes;

public class TipoAtivoConfiguracao : IEntityTypeConfiguration<TipoAtivo>
{
    public void Configure(EntityTypeBuilder<TipoAtivo> builder)
    {
        builder.ToTable("tipos_ativo");
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id).HasColumnName("id");
        builder.Property(t => t.Nome).HasColumnName("nome").HasMaxLength(100).IsRequired();
        builder.Property(t => t.Descricao).HasColumnName("descricao").HasMaxLength(500).IsRequired();
        builder.Property(t => t.CriadoEm).HasColumnName("criado_em").IsRequired();
        builder.Property(t => t.AtualizadoEm).HasColumnName("atualizado_em");
        builder.HasIndex(t => t.Nome).IsUnique();
    }
}
