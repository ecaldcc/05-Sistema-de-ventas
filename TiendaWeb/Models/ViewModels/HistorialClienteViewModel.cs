namespace TiendaWeb.Models.ViewModels
{
    public class HistorialClienteViewModel
    {
        public ClienteInfo Cliente { get; set; } = new();
        public List<VentaHistorial> Ventas { get; set; } = new();
        public int NumeroCompras { get; set; }
        public decimal TotalCompras { get; set; }
    }
    
    public class ClienteInfo
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }
    
    public class VentaHistorial
    {
        public int VentaId { get; set; }
        public DateTime Fecha { get; set; }
        public List<DetalleHistorial> Detalles { get; set; } = new();
        public decimal Total { get; set; }
    }
    
    public class DetalleHistorial
    {
        public string Producto { get; set; } = string.Empty;
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal { get; set; }
    }
}