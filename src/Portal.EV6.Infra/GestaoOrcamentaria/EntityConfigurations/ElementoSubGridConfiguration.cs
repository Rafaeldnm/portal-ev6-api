using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Portal.EV6.Dominio.GestaoOrcamentaria.Entidades;

namespace Portal.EV6.Infra.GestaoOrcamentaria.EntityConfigurations
{
    public class ElementoSubGridConfiguration : IEntityTypeConfiguration<Elemento>
    {
        public void Configure(EntityTypeBuilder<Elemento> builder)
        {
            builder.ToTable("Elementos");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Titulo).IsRequired().HasMaxLength(255);
            builder.Property(e => e.Descricao).IsRequired();
            builder.Property(e => e.Ficha).IsRequired().HasMaxLength(255);
            builder.Property(e => e.Recurso).IsRequired().HasMaxLength(255);
            builder.Property(e => e.OrcamentoInicial).IsRequired().HasColumnType("decimal(18,2)");
            builder.Property(e => e.OrcamentoAtualizado).IsRequired().HasColumnType("decimal(18,2)");
            builder.Property(e => e.PrevisaoGastosAno).IsRequired().HasColumnType("decimal(18,2)");
            builder.Property(e => e.DiferencaPrevistaAno).IsRequired().HasColumnType("decimal(18,2)");

            builder.HasMany(a => a.Itens)
                .WithOne(e => e.Elemento)
                .HasForeignKey(e => e.ElementoId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
