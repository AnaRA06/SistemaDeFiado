using Microsoft.EntityFrameworkCore;
using SistemaDeFiado.Data;

namespace SistemaDeFiado.Repositorios
{
    public class RepositorioVentas(DirectorioDBContext context) : IRepositorioVentas
    {
        private readonly DirectorioDBContext _context = context;

        public async Task AgregarVenta(Venta venta)
        {
            await _context.Ventas.AddAsync(venta);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Venta>> ObtenerVentas()
        {
            return await _context.Ventas.Include(c=>c.Cliente).ToListAsync();
        }

        public async Task<Venta?> ObtenerVentaPorId(int id)
        {
            return await _context.Ventas.FindAsync(id);
        }

        public async Task ActualizarVenta(Venta venta)
        {
            _context.Ventas.Update(venta);
            await _context.SaveChangesAsync();
        }

        public async Task EliminarVenta(int id)
        {
            var venta = await _context.Ventas.FindAsync(id);

            if (venta != null)
            {
                _context.Ventas.Remove(venta);
                await _context.SaveChangesAsync();
            }
        }
    }
}
