using Microsoft.EntityFrameworkCore;
using Portal.EV6.Dominio.Entidades;
using Portal.EV6.Dominio.GestaoInvestimentos.Entidades;

namespace Portal.EV6.Infra.Data
{
    public class PortalEV6Context : DbContext
    {
        public PortalEV6Context(DbContextOptions<PortalEV6Context> options) : base(options)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Investimento> Investimentos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuração de Usuario
            modelBuilder.Entity<Usuario>(entity =>
            {
                entity.HasKey(e => e.Id);
                
                entity.Property(e => e.Nome)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Email)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Senha)
                    .IsRequired()
                    .HasMaxLength(255);

                entity.Property(e => e.Perfil)
                    .IsRequired()
                    .HasMaxLength(20);

                entity.HasIndex(e => e.Email)
                    .IsUnique();
            });

            // Configuração de Categoria
            modelBuilder.Entity<Categoria>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Nome)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Descricao)
                    .IsRequired()
                    .HasMaxLength(500);

                entity.Property(e => e.TipoValor)
                    .IsRequired()
                    .HasConversion<string>();

                entity.HasIndex(e => e.Nome)
                    .IsUnique();

                entity.HasMany(e => e.Investimentos)
                    .WithOne(e => e.Categoria)
                    .HasForeignKey(e => e.CategoriaId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Configuração de Investimento
            modelBuilder.Entity<Investimento>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Valor)
                    .IsRequired()
                    .HasPrecision(18, 2);

                entity.Property(e => e.ValorCorrigido)
                    .HasPrecision(18, 2);

                entity.Property(e => e.Ano)
                    .IsRequired();

                entity.Property(e => e.Descricao)
                    .IsRequired()
                    .HasMaxLength(500);

                entity.HasOne(e => e.Categoria)
                    .WithMany(e => e.Investimentos)
                    .HasForeignKey(e => e.CategoriaId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(e => new { e.CategoriaId, e.Ano });
            });
        }
    }
}
