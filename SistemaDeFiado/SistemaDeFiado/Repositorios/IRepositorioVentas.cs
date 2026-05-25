using SistemaDeFiado.Data;

namespace SistemaDeFiado.Repositorios
{
    public interface IRepositorioVentas
    {
        Task AgregarVenta(Venta venta);
        Task<List<Venta>> ObtenerVentas();
        Task<Venta?> ObtenerVentaPorId(int id);
        Task ActualizarVenta(Venta venta);
        Task EliminarVenta(int id);
    }
}
