using Microsoft.EntityFrameworkCore;
using Portal.EV6.Dominio.GestaoOrcamentaria.Entidades;
using Portal.EV6.Infra.GestaoOrcamentaria.EntityConfigurations;

namespace Portal.EV6.Infra.GestaoOrcamentaria
{
    public class PortalEV6ContextGestaoOrcamentaria : DbContext
    {
        public PortalEV6ContextGestaoOrcamentaria(DbContextOptions<PortalEV6ContextGestaoOrcamentaria> options)
            : base(options)
        {
        }

        public DbSet<Atividade> Atividades { get; set; }
        public DbSet<Elemento> Elementos { get; set; }
        public DbSet<Item> Itens { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new AtividadeConfiguration());
            modelBuilder.ApplyConfiguration(new ElementoSubGridConfiguration());
            modelBuilder.ApplyConfiguration(new ItemConfiguration());

            base.OnModelCreating(modelBuilder);
        }
    }
}
