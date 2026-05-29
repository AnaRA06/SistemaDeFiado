using System.ComponentModel.DataAnnotations;
using System.ComponentModel.Design;

namespace SistemaDeFiado.Data
{
    public class Cliente
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "El campo nombre es obligatorio.")]
        [StringLength(100, ErrorMessage = "El campo Nombre no puede exceder de 100 caracteres")]
        public string Nombre { get; set; } = string.Empty;
        [Required(ErrorMessage = "El campo Telefono es obligatorio.")]
        [StringLength(15, ErrorMessage = "El campo Teléfono no debe exceder de 15 caracteres")]
        public string Telefono { get; set; } = string.Empty;
        [Required(ErrorMessage = "El campo Direccion es obligatorio.")]
        public string Direccion { get; set; } = string.Empty;
        [Required(ErrorMessage = "El campo Fecha_Registro es obligatorio.")]
        public DateTime Fecha_Registro {get; set;}
        [Required(ErrorMessage = "Debe seleccionar Tipo_Cliente.")]
        public string Tipo_Cliente { get; set; } = string.Empty;
        public ICollection<Venta>? Ventas { get; set; }
    }
}
