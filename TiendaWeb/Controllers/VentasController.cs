using Microsoft.AspNetCore.Mvc;
using TiendaWeb.Models;
using TiendaWeb.Models.ViewModels;
using TiendaWeb.Services;
using Newtonsoft.Json;

namespace TiendaWeb.Controllers
{
    public class VentasController : Controller
    {
        private readonly ApiService _apiService;
        private const string CarritoSessionKey = "Carrito";
        
        public VentasController(ApiService apiService)
        {
            _apiService = apiService;
        }
        
        // GET: Ventas/Crear
        public async Task<IActionResult> Crear()
        {
            ViewBag.Clientes = await _apiService.GetClientesAsync();
            ViewBag.Productos = await _apiService.GetProductosAsync();
            
            var carrito = ObtenerCarrito();
            return View(carrito);
        }
        
        // POST: Agregar al carrito
        [HttpPost]
        public async Task<IActionResult> AgregarAlCarrito(int productoId)
        {
            var producto = await _apiService.GetProductoAsync(productoId);
            
            if (producto == null || producto.Stock == 0)
            {
                TempData["Error"] = "Producto no disponible";
                return RedirectToAction("Crear");
            }
            
            var carrito = ObtenerCarrito();
            var item = carrito.Items.FirstOrDefault(i => i.ProductoId == productoId);
            
            if (item != null)
            {
                if (item.Cantidad < producto.Stock)
                {
                    item.Cantidad++;
                }
                else
                {
                    TempData["Error"] = "No hay más stock disponible";
                }
            }
            else
            {
                carrito.Items.Add(new ItemCarrito
                {
                    ProductoId = producto.Id,
                    Nombre = producto.Nombre,
                    Precio = producto.Precio,
                    Cantidad = 1,
                    StockDisponible = producto.Stock
                });
            }
            
            GuardarCarrito(carrito);
            return RedirectToAction("Crear");
        }
        
        // POST: Actualizar cantidad
        [HttpPost]
        public IActionResult ActualizarCantidad(int productoId, int cantidad)
        {
            var carrito = ObtenerCarrito();
            var item = carrito.Items.FirstOrDefault(i => i.ProductoId == productoId);
            
            if (item != null)
            {
                if (cantidad <= 0)
                {
                    carrito.Items.Remove(item);
                }
                else if (cantidad <= item.StockDisponible)
                {
                    item.Cantidad = cantidad;
                }
                else
                {
                    TempData["Error"] = "Cantidad excede el stock disponible";
                }
            }
            
            GuardarCarrito(carrito);
            return RedirectToAction("Crear");
        }
        
        // POST: Eliminar del carrito
        [HttpPost]
        public IActionResult EliminarDelCarrito(int productoId)
        {
            var carrito = ObtenerCarrito();
            var item = carrito.Items.FirstOrDefault(i => i.ProductoId == productoId);
            
            if (item != null)
            {
                carrito.Items.Remove(item);
            }
            
            GuardarCarrito(carrito);
            return RedirectToAction("Crear");
        }
        
        // POST: Procesar venta
        [HttpPost]
        public async Task<IActionResult> Procesar(int clienteId)
        {
            var carrito = ObtenerCarrito();
            
            if (carrito.Items.Count == 0)
            {
                TempData["Error"] = "El carrito está vacío";
                return RedirectToAction("Crear");
            }
            
            if (clienteId == 0)
            {
                TempData["Error"] = "Debe seleccionar un cliente";
                return RedirectToAction("Crear");
            }
            
            try
            {
                var ventaViewModel = new CrearVentaViewModel
                {
                    ClienteId = clienteId,
                    Detalles = carrito.Items.Select(i => new DetalleVentaDTO
                    {
                        ProductoId = i.ProductoId,
                        Cantidad = i.Cantidad
                    }).ToList()
                };
                
                var resultado = await _apiService.CrearVentaAsync(ventaViewModel);
                
                // Limpiar carrito
                LimpiarCarrito();
                
                TempData["Success"] = $"Venta #{resultado?.Id} registrada exitosamente. Total: Q {resultado?.Total:F2}";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("Crear");
            }
        }
        
        // GET: Ver todas las ventas
        public async Task<IActionResult> Index()
        {
            try
            {
                var ventas = await _apiService.GetVentasAsync();
                return View(ventas);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error al cargar ventas: " + ex.Message;
                return View(new List<Venta>());
            }
        }
        
        // GET: Historial por cliente
        public async Task<IActionResult> Historial(int? clienteId)
        {
            ViewBag.Clientes = await _apiService.GetClientesAsync();
            
            if (clienteId.HasValue && clienteId.Value > 0)
            {
                try
                {
                    var historial = await _apiService.GetHistorialClienteAsync(clienteId.Value);
                    
                    if (historial == null)
                    {
                        TempData["Error"] = "No se encontro informacion del cliente";
                        return View();
                    }
                    
                    return View(historial);
                }
                catch (Exception ex)
                {
                    TempData["Error"] = "Error al cargar historial: " + ex.Message;
                }
            }
            
            return View();
        }
        
        // Metodos auxiliares para el carrito
        private CarritoViewModel ObtenerCarrito()
        {
            var carritoJson = HttpContext.Session.GetString(CarritoSessionKey);
            
            if (string.IsNullOrEmpty(carritoJson))
            {
                return new CarritoViewModel();
            }
            
            return JsonConvert.DeserializeObject<CarritoViewModel>(carritoJson) ?? new CarritoViewModel();
        }
        
        private void GuardarCarrito(CarritoViewModel carrito)
        {
            var carritoJson = JsonConvert.SerializeObject(carrito);
            HttpContext.Session.SetString(CarritoSessionKey, carritoJson);
        }
        
        private void LimpiarCarrito()
        {
            HttpContext.Session.Remove(CarritoSessionKey);
        }
    }
}
