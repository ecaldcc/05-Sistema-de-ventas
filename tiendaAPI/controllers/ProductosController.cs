using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using tiendaAPI.Data;
using tiendaAPI.Models;

namespace tiendaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductosController : ControllerBase
    {
        private readonly TiendaContext _context;
        
        public ProductosController(TiendaContext context)
        {
            _context = context;
        }
        
        // GET: api/Productos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Producto>>> GetProductos()
        {
            return await _context.Productos.ToListAsync();
        }
        
        // GET: api/Productos/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Producto>> GetProducto(int id)
        {
            var producto = await _context.Productos.FindAsync(id);
            
            if (producto == null)
            {
                return NotFound(new { mensaje = "Producto no encontrado" });
            }
            
            return producto;
        }
        
        // GET: api/Productos/stock-bajo?limite=5
        [HttpGet("stock-bajo")]
        public async Task<ActionResult<IEnumerable<Producto>>> GetStockBajo([FromQuery] int limite = 10)
        {
            var productos = await _context.Productos
                .Where(p => p.Stock < limite)
                .OrderBy(p => p.Stock)
                .ToListAsync();
            
            return Ok(productos);
        }
    }
}
