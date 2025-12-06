using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace tiendaAPI.Models
{
    public class Producto
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;
        
        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Precio { get; set; }
        
        [Required]
        public int Stock { get; set; }
        
        // Relacion con DetalleVenta
        public ICollection<DetalleVenta>? DetallesVenta { get; set; }
    }
}
