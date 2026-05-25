using SistemaDeFiado.Data;

namespace SistemaDeFiado.Repositorios
{
    public interface IRepositorioPagos
    {
        Task AgregarPago(Pago pago);
        Task<List<Pago>> ObtenerPagos();
        Task<Pago?> ObtenerPagoPorId(int id);
        Task ActualizarPago(Pago pago);
        Task EliminarPago(int id);
    }
}
