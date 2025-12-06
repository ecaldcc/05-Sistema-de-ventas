using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using tiendaAPI.Data;
using tiendaAPI.Models;

namespace tiendaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientesController : ControllerBase
    {
        private readonly TiendaContext _context;
        
        public ClientesController(TiendaContext context)
        {
            _context = context;
        }
        
        // GET: api/Clientes
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Cliente>>> GetClientes()
        {
            return await _context.Clientes.ToListAsync();
        }
        
        // GET: api/Clientes/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Cliente>> GetCliente(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);
            
            if (cliente == null)
            {
                return NotFound(new { mensaje = "Cliente no encontrado" });
            }
            
            return cliente;
        }
        
        // GET: api/Clientes/5/historial
        [HttpGet("{id}/historial")]
        public async Task<ActionResult> GetHistorial(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);
            
            if (cliente == null)
            {
                return NotFound(new { mensaje = "Cliente no encontrado" });
            }
            
            var ventas = await _context.Ventas
                .Where(v => v.ClienteId == id)
                .Include(v => v.DetallesVenta!)
                    .ThenInclude(d => d.Producto)
                .OrderByDescending(v => v.Fecha)
                .Select(v => new
                {
                    VentaId = v.Id,
                    Fecha = v.Fecha,
                    Detalles = v.DetallesVenta!.Select(d => new
                    {
                        Producto = d.Producto!.Nombre,
                        Cantidad = d.Cantidad,
                        PrecioUnitario = d.PrecioUnitario,
                        Subtotal = d.Cantidad * d.PrecioUnitario
                    }),
                    Total = v.DetallesVenta!.Sum(d => d.Cantidad * d.PrecioUnitario)
                })
                .ToListAsync();
            
            return Ok(new
            {
                Cliente = new 
                { 
                    Id = cliente.Id, 
                    Nombre = cliente.Nombre, 
                    Email = cliente.Email 
                },
                Ventas = ventas,
                TotalCompras = ventas.Sum(v => v.Total),
                NumeroCompras = ventas.Count
            });
        }
    }
}
