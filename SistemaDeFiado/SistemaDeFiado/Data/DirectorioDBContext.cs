using Microsoft.EntityFrameworkCore;

namespace SistemaDeFiado.Data
{
    public class DirectorioDBContext : DbContext
    {
        public DirectorioDBContext(DbContextOptions<DirectorioDBContext> options) : base(options)
        {
        }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Venta> Ventas { get; set; }
        public DbSet<Pago> Pagos { get; set; }
        public DbSet<DetalleVenta> DetalleVenta { get; set; }
    }
}
