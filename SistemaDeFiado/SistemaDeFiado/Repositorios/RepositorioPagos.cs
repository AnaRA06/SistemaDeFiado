using Microsoft.EntityFrameworkCore;
using SistemaDeFiado.Data;

namespace SistemaDeFiado.Repositorios
{
    public class RepositorioPagos(DirectorioDBContext context) : IRepositorioPagos
    {
        private readonly DirectorioDBContext _context = context;

        public async Task AgregarPago(Pago pago)
        {
            await _context.Pagos.AddAsync(pago);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Pago>> ObtenerPagos()
        {
            return await _context.Pagos.Include(v => v.Venta).ToListAsync();
        }

        public async Task<Pago?> ObtenerPagoPorId(int id)
        {
            return await _context.Pagos.FindAsync(id);
        }

        public async Task ActualizarPago(Pago pago)
        {
            _context.Pagos.Update(pago);
            await _context.SaveChangesAsync();
        }

        public async Task EliminarPago(int id)
        {
            var pago = await _context.Pagos.FindAsync(id);

            if (pago != null)
            {
                _context.Pagos.Remove(pago);
                await _context.SaveChangesAsync();
            }
        }
    }
}