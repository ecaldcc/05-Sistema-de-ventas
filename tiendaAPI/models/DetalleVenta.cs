using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace tiendaAPI.Models
{
    public class DetalleVenta
    {
        public int Id { get; set; }
        
        [Required]
        public int VentaId { get; set; }
        
        [Required]
        public int ProductoId { get; set; }
        
        [Required]
        [Range(1, int.MaxValue)]
        public int Cantidad { get; set; }
        
        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal PrecioUnitario { get; set; }
        
        // Navegacion
        public Venta? Venta { get; set; }
        public Producto? Producto { get; set; }
    }
}
