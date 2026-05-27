using System.ComponentModel.DataAnnotations;
using System.ComponentModel.Design;

namespace SistemaDeFiado.Data
{
    public class Venta
    {
        [Key]
        public int Id_Venta { get; set; }
        [Required(ErrorMessage = "El campo Total es obligatorio.")]
        public decimal? Total { get; set; }
        [Required(ErrorMessage = "El campo Fecha es obligatorio.")]
        public DateTime Fecha { get; set; }
        [Required(ErrorMessage = "Debe seleccionar el campo Estado_Deuda.")]
        public CategoriaDeuda Estado_Deuda { get; set; }
        [Required(ErrorMessage = "El campo Id_Cliente es obligatorio.")]
        public int Id_Cliente { get; set; }
        virtual public Cliente? Cliente { get; set; }
        virtual public List<DetalleVenta>? DetallesVenta { get; set; }
        virtual public List<Pago>? Pagos { get; set; }
    }
}
