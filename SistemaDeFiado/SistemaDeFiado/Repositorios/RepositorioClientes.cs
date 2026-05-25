using SistemaDeFiado.Data;
using Microsoft.EntityFrameworkCore;

namespace SistemaDeFiado.Repositorios
{
    public class RepositorioClientes(DirectorioDBContext context) : IRepositorioClientes
    {
        private readonly DirectorioDBContext _context = context;

        public async Task AgregarCliente(Cliente cliente)
        {
            await _context.Clientes.AddAsync(cliente);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Cliente>> ObtenerClientes()
        {
            return await _context.Clientes.ToListAsync();
        }

        public async Task<Cliente?> ObtenerClientePorId(int id)
        {
            return await _context.Clientes.FindAsync(id);
        }

        public async Task ActualizarCliente(Cliente cliente)
        {
            _context.Clientes.Update(cliente);
            await _context.SaveChangesAsync();
        }

        public async Task EliminarCliente(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);

            if (cliente != null)
            {
                _context.Clientes.Remove(cliente);
                await _context.SaveChangesAsync();
            }
        }
    }
}
