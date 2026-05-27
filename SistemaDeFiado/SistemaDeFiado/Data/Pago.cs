using System.ComponentModel.DataAnnotations;

namespace SistemaDeFiado.Data
{
    public class Pago
    {
        [Key]
        public int Id_Pago { get; set; }
        [Required(ErrorMessage = "El campo Fecha_Pago es obligatorio.")]
        public DateTime Fecha_Pago { get; set; }
        [Required(ErrorMessage = "El campo Monto_Pago es obligatorio.")]
        public decimal? Monto_Pago { get; set; }
        [Required(ErrorMessage = "El campo Id_Venta es obligatorio.")]
        public int Id_Venta { get; set; }
        virtual public Venta? Venta { get; set; }
    }
}
