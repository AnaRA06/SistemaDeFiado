using System.ComponentModel.DataAnnotations;
using System.ComponentModel.Design;

namespace SistemaDeFiado.Data
{
    public class Producto
    {
        [Key]
        public int Id_Producto { get; set; }
        [Required(ErrorMessage = "El campo Nombre_Producto es obligatorio.")]
        [StringLength(100, ErrorMessage = "El campo Nombre_Producto no debe exceder de 100 caracteres.")]
        public string Nombre_Producto { get; set; } = string.Empty;
        [Required(ErrorMessage = "Debe seleccionar el campo Categoria.")]
        public CategoriaProducto Categoria { get; set; }
        [Required(ErrorMessage = "El campo Precio es obligatorio.")]
        public decimal? Precio { get; set; }
        [Required(ErrorMessage = "El campo Stock es obligatorio.")]
        public int? Stock { get; set; }
        virtual public List<DetalleVenta>? DetallesVenta { get; set; }
    }
}
