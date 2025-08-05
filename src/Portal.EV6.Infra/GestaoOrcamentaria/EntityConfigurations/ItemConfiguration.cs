using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Portal.EV6.Dominio.GestaoOrcamentaria.Entidades;

namespace Portal.EV6.Infra.GestaoOrcamentaria.EntityConfigurations
{
    public class ItemConfiguration : IEntityTypeConfiguration<Item>
    {
        public void Configure(EntityTypeBuilder<Item> builder)
        {
            builder.ToTable("Itens");

            builder.HasKey(i => i.Id);
            builder.Property(i => i.ElementoId).HasColumnName("IdElemento");

            builder.Property(i => i.Descricao).IsRequired();
            builder.Property(i => i.TipoGasto).IsRequired().HasMaxLength(50);
            builder.Property(i => i.Classificacao).IsRequired().HasMaxLength(50);
            builder.Property(i => i.Historico).IsRequired();
            builder.Property(i => i.Fornecedor).IsRequired().HasMaxLength(255);
            builder.Property(i => i.Fonte).IsRequired().HasMaxLength(255);

            builder.OwnsOne(i => i.Valor, valor =>
            {
                valor.Property(v => v.Total).HasColumnName("ValorTotal").HasColumnType("decimal(18,2)");
                valor.Property(v => v.PeriodosAnteriores).HasColumnName("ValorPeriodosAnteriores").HasColumnType("decimal(18,2)");
                valor.Property(v => v.Janeiro).HasColumnName("ValorJaneiro").HasColumnType("decimal(18,2)");
                valor.Property(v => v.Fevereiro).HasColumnName("ValorFevereiro").HasColumnType("decimal(18,2)");
                valor.Property(v => v.Marco).HasColumnName("ValorMarco").HasColumnType("decimal(18,2)");
                valor.Property(v => v.Abril).HasColumnName("ValorAbril").HasColumnType("decimal(18,2)");
                valor.Property(v => v.Maio).HasColumnName("ValorMaio").HasColumnType("decimal(18,2)");
                valor.Property(v => v.Junho).HasColumnName("ValorJunho").HasColumnType("decimal(18,2)");
                valor.Property(v => v.Julho).HasColumnName("ValorJulho").HasColumnType("decimal(18,2)");
                valor.Property(v => v.Agosto).HasColumnName("ValorAgosto").HasColumnType("decimal(18,2)");
                valor.Property(v => v.Setembro).HasColumnName("ValorSetembro").HasColumnType("decimal(18,2)");
                valor.Property(v => v.Outubro).HasColumnName("ValorOutubro").HasColumnType("decimal(18,2)");
                valor.Property(v => v.Novembro).HasColumnName("ValorNovembro").HasColumnType("decimal(18,2)");
                valor.Property(v => v.Dezembro).HasColumnName("ValorDezembro").HasColumnType("decimal(18,2)");
            });

        }
    }
}
