using GestaoAtivos.Dominio.Entidades;
using GestaoAtivos.Dominio.Enumeradores;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestaoAtivos.Infraestrutura.Persistencia.Configuracoes;

public class OperacaoConfiguracao : IEntityTypeConfiguration<Operacao>
{
    public void Configure(EntityTypeBuilder<Operacao> builder)
    {
        builder.ToTable("operacoes");
        builder.HasKey(o => o.Id);
        builder.Property(o => o.Id).HasColumnName("id");
        builder.Property(o => o.AtivoId).HasColumnName("ativo_id").IsRequired();
        builder.Property(o => o.TipoOperacao).HasColumnName("tipo_operacao").HasConversion<int>().IsRequired();
        builder.Property(o => o.Data).HasColumnName("data").IsRequired();
        builder.Property(o => o.Quantidade).HasColumnName("quantidade").HasPrecision(18, 6).IsRequired();
        builder.Property(o => o.PrecoUnitario).HasColumnName("preco_unitario").HasPrecision(18, 6).IsRequired();
        builder.Property(o => o.CustoMedioNaVenda).HasColumnName("custo_medio_na_venda").HasPrecision(18, 6);
        builder.Property(o => o.CriadoEm).HasColumnName("criado_em").IsRequired();
        builder.Property(o => o.AtualizadoEm).HasColumnName("atualizado_em");
        builder.Ignore(o => o.ValorTotal);
        builder.Ignore(o => o.LucroPrejuizoRealizado);
        builder.HasOne(o => o.Ativo)
            .WithMany()
            .HasForeignKey(o => o.AtivoId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
