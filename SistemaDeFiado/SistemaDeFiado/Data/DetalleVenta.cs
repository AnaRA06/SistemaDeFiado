using System.ComponentModel.DataAnnotations;

namespace SistemaDeFiado.Data
{
    public class DetalleVenta
    {
        [Key]
        public int Id_Detalle { get; set; }
        [Required(ErrorMessage = "El campo Cantidad es obligatorio.")]
        public decimal? Cantidad { get; set; }
        [Required(ErrorMessage = "El campo Precio_Unitario es obligatorio.")]
        public decimal? Precio_Unidad { get; set; }
        [Required(ErrorMessage = "El campo Subtotal es obligatorio.")]
        public decimal? Subtotal { get; set; }
        [Required(ErrorMessage = "El campo Id_Producto es obligatorio.")]
        public int Id_Producto { get; set; }
        virtual public Producto? Producto { get; set; }
        [Required(ErrorMessage = "El campo Id_Venta es obligatorio.")]
        public int Id_Venta { get; set; }
        virtual public Venta? Venta { get; set; }
    }
}
