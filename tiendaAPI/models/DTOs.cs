using System.ComponentModel.DataAnnotations;

namespace tiendaAPI.Models
{
    // DTO para crear una venta
    public class CrearVentaDTO
    {
        [Required]
        public int ClienteId { get; set; }
        
        [Required]
        [MinLength(1, ErrorMessage = "Debe incluir al menos un producto")]
        public List<DetalleVentaDTO> Detalles { get; set; } = new();
    }
    
    // DTO para los detalles de la venta
    public class DetalleVentaDTO
    {
        [Required]
        public int ProductoId { get; set; }
        
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor a 0")]
        public int Cantidad { get; set; }
    }
    
    // DTO para respuesta de venta
    public class VentaResponseDTO
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public string ClienteNombre { get; set; } = string.Empty;
        public string ClienteEmail { get; set; } = string.Empty;
        public List<DetalleResponseDTO> Detalles { get; set; } = new();
        public decimal Total { get; set; }
    }
    
    // DTO para detalle en la respuesta
    public class DetalleResponseDTO
    {
        public string ProductoNombre { get; set; } = string.Empty;
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal { get; set; }
    }
}
