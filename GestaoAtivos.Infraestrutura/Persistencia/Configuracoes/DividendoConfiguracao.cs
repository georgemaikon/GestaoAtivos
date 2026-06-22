using GestaoAtivos.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestaoAtivos.Infraestrutura.Persistencia.Configuracoes;

public class DividendoConfiguracao : IEntityTypeConfiguration<Dividendo>
{
    public void Configure(EntityTypeBuilder<Dividendo> builder)
    {
        builder.ToTable("dividendos");
        builder.HasKey(d => d.Id);
        builder.Property(d => d.Id).HasColumnName("id");
        builder.Property(d => d.AtivoId).HasColumnName("ativo_id").IsRequired();
        builder.Property(d => d.DataEx).HasColumnName("data_ex").IsRequired();
        builder.Property(d => d.DataPagamento).HasColumnName("data_pagamento").IsRequired();
        builder.Property(d => d.TipoProvento).HasColumnName("tipo_provento").HasConversion<int>().IsRequired();
        builder.Property(d => d.ValorPorCota).HasColumnName("valor_por_cota").HasPrecision(18, 8).IsRequired();
        builder.Property(d => d.QuantidadeNaData).HasColumnName("quantidade_na_data").HasPrecision(18, 6).IsRequired();
        builder.Property(d => d.CriadoEm).HasColumnName("criado_em").IsRequired();
        builder.Property(d => d.AtualizadoEm).HasColumnName("atualizado_em");
        builder.Ignore(d => d.ValorTotal);
        builder.HasOne(d => d.Ativo)
            .WithMany()
            .HasForeignKey(d => d.AtivoId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
