namespace TiendaWeb.Models.ViewModels
{
    public class CarritoViewModel
    {
        public List<ItemCarrito> Items { get; set; } = new();
        public decimal Total => Items.Sum(i => i.Subtotal);
    }
    
    public class ItemCarrito
    {
        public int ProductoId { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public int Cantidad { get; set; }
        public int StockDisponible { get; set; }
        public decimal Subtotal => Precio * Cantidad;
    }
}