using Microsoft.EntityFrameworkCore;
using SistemaDeFiado.Data;

namespace SistemaDeFiado.Repositorios
{
    public class RepositorioProductos(DirectorioDBContext context) : IRepositorioProductos
    {
        private readonly DirectorioDBContext _context = context;

        public async Task AgregarProducto(Producto producto)
        {
            await _context.Productos.AddAsync(producto);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Producto>> ObtenerProductos()
        {
            return await _context.Productos.ToListAsync();
        }

        public async Task<Producto?> ObtenerProductoPorId(int id)
        {
            return await _context.Productos.FindAsync(id);
        }

        public async Task ActualizarProducto(Producto producto)
        {
            _context.Productos.Update(producto);
            await _context.SaveChangesAsync();
        }

        public async Task EliminarProducto(int id)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto != null)
            {
                _context.Productos.Remove(producto);
                await _context.SaveChangesAsync();
            }
        }
    }
}
