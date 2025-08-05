using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Portal.EV6.Dominio.GestaoOrcamentaria.Entidades;

namespace Portal.EV6.Infra.GestaoOrcamentaria.EntityConfigurations
{
    public class AtividadeConfiguration : IEntityTypeConfiguration<Atividade>
    {
        public void Configure(EntityTypeBuilder<Atividade> builder)
        {
            builder.ToTable("atividades");

            builder.HasKey(a => a.Id);

            builder.Property(a => a.NomeAtividade).IsRequired().HasMaxLength(255);
            builder.Property(a => a.Descricao).IsRequired();
            builder.Property(a => a.Ficha).IsRequired().HasMaxLength(255);
            builder.Property(a => a.OrcamentoInicial).IsRequired().HasColumnType("decimal(18,2)");
            builder.Property(a => a.OrcamentoAtualizado).IsRequired().HasColumnType("decimal(18,2)");
            builder.Property(a => a.PrevisaoGastosAno).IsRequired().HasColumnType("decimal(18,2)");
            builder.Property(a => a.DiferencaPrevista).IsRequired().HasColumnType("decimal(18,2)");
            builder.Property(a => a.Classificacao).IsRequired().HasMaxLength(50);
            builder.Property(a => a.Historico).IsRequired();
            builder.Property(a => a.Fornecedor).IsRequired().HasMaxLength(255);
            builder.Property(a => a.GastoTotalAno).IsRequired().HasColumnType("decimal(18,2)");
            builder.Property(a => a.DataCriacao).IsRequired();
            builder.Property(a => a.DataAtualizacao);

            builder.HasMany(a => a.Elementos)
                .WithOne(e => e.Atividade)
                .HasForeignKey(e => e.AtividadeId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
