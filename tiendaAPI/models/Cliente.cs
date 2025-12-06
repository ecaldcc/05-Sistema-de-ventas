using System.ComponentModel.DataAnnotations;

namespace tiendaAPI.Models
{
    public class Cliente
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;
        
        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;
        
        // Relacion con Ventas
        public ICollection<Venta>? Ventas { get; set; }
    }
}