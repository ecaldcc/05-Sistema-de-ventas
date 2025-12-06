namespace TiendaWeb.Models.ViewModels
{
    public class CrearVentaViewModel
    {
        public int ClienteId { get; set; }
        public List<DetalleVentaDTO> Detalles { get; set; } = new();
    }
    
    public class DetalleVentaDTO
    {
        public int ProductoId { get; set; }
        public int Cantidad { get; set; }
    }
}