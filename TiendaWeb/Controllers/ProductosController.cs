using Microsoft.AspNetCore.Mvc;
using TiendaWeb.Services;

namespace TiendaWeb.Controllers
{
    public class ProductosController : Controller
    {
        private readonly ApiService _apiService;
        
        public ProductosController(ApiService apiService)
        {
            _apiService = apiService;
        }
        
        public async Task<IActionResult> Index(string buscar)
        {
            try
            {
                var productos = await _apiService.GetProductosAsync();
                
                if (!string.IsNullOrEmpty(buscar))
                {
                    productos = productos
                        .Where(p => p.Nombre.Contains(buscar, StringComparison.OrdinalIgnoreCase))
                        .ToList();
                }
                
                ViewBag.Buscar = buscar;
                return View(productos);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error al cargar productos: " + ex.Message;
                return View(new List<TiendaWeb.Models.Producto>());
            }
        }
    }
}