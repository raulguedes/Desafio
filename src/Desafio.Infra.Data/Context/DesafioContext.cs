using Desafio.Infra.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Desafio.Infra.Data.Context
{
    public class DesafioContext : DbContext
    {
        public DesafioContext(DbContextOptions<DesafioContext> options) : base(options) { }

        public DbSet<Pedido> Pedidos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Pedido>()
                        .Property(p => p.Id)
                        .ValueGeneratedOnAdd();

            modelBuilder.Entity<Pedido>()
                .OwnsMany(p => p.Itens, b =>
                {
                    b.WithOwner().HasForeignKey("PedidoId");
                    b.Property<Guid>("Id");
                    b.HasKey("Id");
                });
        }
    }
}
