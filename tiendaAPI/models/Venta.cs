using System.ComponentModel.DataAnnotations;

namespace tiendaAPI.Models
{
    public class Venta
    {
        public int Id { get; set; }
        
        [Required]
        public DateTime Fecha { get; set; } = DateTime.Now;
        
        [Required]
        public int ClienteId { get; set; }
        
        // Navegación
        public Cliente? Cliente { get; set; }
        public ICollection<DetalleVenta>? DetallesVenta { get; set; }
    }
}