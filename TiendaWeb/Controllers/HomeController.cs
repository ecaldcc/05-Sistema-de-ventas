using Microsoft.AspNetCore.Mvc;
using TiendaWeb.Services;

namespace TiendaWeb.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApiService _apiService;
        
        public HomeController(ApiService apiService)
        {
            _apiService = apiService;
        }
        
        public async Task<IActionResult> Index()
        {
            try
            {
                var productos = await _apiService.GetProductosAsync();
                return View(productos);
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error al conectar con la API: " + ex.Message;
                return View(new List<TiendaWeb.Models.Producto>());
            }
        }
    }
}
