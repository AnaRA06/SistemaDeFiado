using SistemaDeFiado.Data;

namespace SistemaDeFiado.Repositorios
{
    public interface IRepositorioDetalleVenta
    {
        Task AgregarDetalle(DetalleVenta detalle);
        Task<List<DetalleVenta>> ObtenerDetalles();
        Task<DetalleVenta?> ObtenerDetallePorId(int id);
        Task ActualizarDetalle(DetalleVenta detalle);
        Task EliminarDetalle(int id);
    }
}
