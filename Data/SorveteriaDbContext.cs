using Microsoft.EntityFrameworkCore;
using SorveteriaApp.Models;

namespace SorveteriaApp.Data
{
    public class SorveteriaDbContext : DbContext
    {
        public SorveteriaDbContext(DbContextOptions<SorveteriaDbContext> options) : base(options) { }

        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Produto> Produtos { get; set; }
        public DbSet<Pedido> Pedidos { get; set; }
        public DbSet<PedidoItem> PedidoItems { get; set; }
    }
}
