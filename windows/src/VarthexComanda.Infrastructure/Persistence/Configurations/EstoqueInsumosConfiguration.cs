using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VarthexComanda.Infrastructure.Persistence.Estoque;

namespace VarthexComanda.Infrastructure.Persistence.Configurations;

internal sealed class InsumoRegistroConfiguration : IEntityTypeConfiguration<InsumoRegistro>
{
    public void Configure(EntityTypeBuilder<InsumoRegistro> builder)
    {
        builder.ToTable("insumo_estoque");
        builder.Property(i => i.Id).HasColumnName("id");
        builder.Property(i => i.Nome).HasColumnName("nome").HasMaxLength(100).IsRequired();
        builder.Property(i => i.NomeChave).HasColumnName("nome_chave").IsRequired();
        builder.Property(i => i.UnidadeBase).HasColumnName("unidade_base");
        builder.Property(i => i.Saldo).HasColumnName("saldo");
        builder.Property(i => i.CustoMedioCentavos).HasColumnName("custo_medio_centavos");
        builder.HasIndex(i => i.NomeChave).IsUnique().HasDatabaseName("idx_insumo_estoque_nome");
    }
}

internal sealed class CompraInsumoRegistroConfiguration : IEntityTypeConfiguration<CompraInsumoRegistro>
{
    public void Configure(EntityTypeBuilder<CompraInsumoRegistro> builder)
    {
        builder.ToTable("compra_insumo", t => t.HasCheckConstraint("CK_compra_insumo_total", "total_centavos >= 0"));
        builder.Property(c => c.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(c => c.InsumoId).HasColumnName("insumo_id");
        builder.Property(c => c.InsumoSolicitadoId).HasColumnName("insumo_solicitado_id");
        builder.Property(c => c.Nome).HasColumnName("nome").HasMaxLength(100).IsRequired();
        builder.Property(c => c.Quantidade).HasColumnName("quantidade");
        builder.Property(c => c.Unidade).HasColumnName("unidade");
        builder.Property(c => c.TotalCentavos).HasColumnName("total_centavos");
        builder.Property(c => c.RegistradaEm).HasColumnName("registrada_em");
        builder.HasOne(c => c.Insumo).WithMany().HasForeignKey(c => c.InsumoId).OnDelete(DeleteBehavior.Restrict);
    }
}
