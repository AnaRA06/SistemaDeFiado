using Microsoft.EntityFrameworkCore;
using SistemaDeFiado.Data;

namespace SistemaDeFiado.Repositorios
{
    public class RepositorioDetalleVenta(DirectorioDBContext context) : IRepositorioDetalleVenta
    {
        private readonly DirectorioDBContext _context = context;

        public async Task AgregarDetalle(DetalleVenta detalle)
        {
            await _context.DetalleVenta.AddAsync(detalle);
            await _context.SaveChangesAsync();
        }

        public async Task<List<DetalleVenta>> ObtenerDetalles()
        {
            return await _context.DetalleVenta.Include(p => p.Producto).Include(v => v.Venta).ToListAsync();
        }

        public async Task<DetalleVenta?> ObtenerDetallePorId(int id)
        {
            return await _context.DetalleVenta.FindAsync(id);
        }

        public async Task ActualizarDetalle(DetalleVenta detalle)
        {
            _context.DetalleVenta.Update(detalle);
            await _context.SaveChangesAsync();
        }

        public async Task EliminarDetalle(int id)
        {
            var detalle = await _context.DetalleVenta.FindAsync(id);

            if (detalle != null)
            {
                _context.DetalleVenta.Remove(detalle);
                await _context.SaveChangesAsync();
            }
        }
    }
}
