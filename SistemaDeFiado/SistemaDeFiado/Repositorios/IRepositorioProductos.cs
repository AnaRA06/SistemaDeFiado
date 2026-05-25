using SistemaDeFiado.Data;

namespace SistemaDeFiado.Repositorios 
{
    public interface IRepositorioProductos
    {
        Task AgregarProducto(Producto producto);
        Task<List<Producto>> ObtenerProductos();
        Task<Producto?> ObtenerProductoPorId(int id);
        Task ActualizarProducto(Producto producto);
        Task EliminarProducto(int id);
    }
}
