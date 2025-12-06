using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using tiendaAPI.Data;
using tiendaAPI.Models;

namespace tiendaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VentasController : ControllerBase
    {
        private readonly TiendaContext _context;
        
        public VentasController(TiendaContext context)
        {
            _context = context;
        }
        
        // GET: api/Ventas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<VentaResponseDTO>>> GetVentas()
        {
            var ventas = await _context.Ventas
                .Include(v => v.Cliente)
                .Include(v => v.DetallesVenta!)
                    .ThenInclude(d => d.Producto)
                .OrderByDescending(v => v.Fecha)
                .ToListAsync();
            
            var response = ventas.Select(v => new VentaResponseDTO
            {
                Id = v.Id,
                Fecha = v.Fecha,
                ClienteNombre = v.Cliente!.Nombre,
                ClienteEmail = v.Cliente.Email,
                Detalles = v.DetallesVenta!.Select(d => new DetalleResponseDTO
                {
                    ProductoNombre = d.Producto!.Nombre,
                    Cantidad = d.Cantidad,
                    PrecioUnitario = d.PrecioUnitario,
                    Subtotal = d.Cantidad * d.PrecioUnitario
                }).ToList(),
                Total = v.DetallesVenta!.Sum(d => d.Cantidad * d.PrecioUnitario)
            }).ToList();
            
            return Ok(response);
        }
        
        // POST: api/Ventas
        [HttpPost]
        public async Task<ActionResult<VentaResponseDTO>> PostVenta(CrearVentaDTO ventaDTO)
        {
            // Validar cliente
            var cliente = await _context.Clientes.FindAsync(ventaDTO.ClienteId);
            if (cliente == null)
            {
                return BadRequest(new { mensaje = "El cliente no existe" });
            }
            
            // Validar email
            if (!EsEmailValido(cliente.Email))
            {
                return BadRequest(new { mensaje = "El email del cliente no es válido" });
            }
            
            // Verificar stock
            var errores = new List<string>();
            foreach (var detalle in ventaDTO.Detalles)
            {
                var producto = await _context.Productos.FindAsync(detalle.ProductoId);
                
                if (producto == null)
                {
                    errores.Add($"El producto ID {detalle.ProductoId} no existe");
                    continue;
                }
                
                if (producto.Stock < detalle.Cantidad)
                {
                    errores.Add($"{producto.Nombre}: Stock insuficiente (Disponible: {producto.Stock}, Solicitado: {detalle.Cantidad})");
                }
            }
            
            if (errores.Any())
            {
                return BadRequest(new { mensaje = "Errores de validación", errores });
            }
            
            // Crear venta
            using var transaction = await _context.Database.BeginTransactionAsync();
            
            try
            {
                var venta = new Venta
                {
                    Fecha = DateTime.Now,
                    ClienteId = ventaDTO.ClienteId,
                    DetallesVenta = new List<DetalleVenta>()
                };
                
                foreach (var detalleDTO in ventaDTO.Detalles)
                {
                    var producto = await _context.Productos.FindAsync(detalleDTO.ProductoId);
                    
                    var detalle = new DetalleVenta
                    {
                        ProductoId = detalleDTO.ProductoId,
                        Cantidad = detalleDTO.Cantidad,
                        PrecioUnitario = producto!.Precio
                    };
                    
                    venta.DetallesVenta.Add(detalle);
                    
                    // Actualizar stock
                    producto.Stock -= detalleDTO.Cantidad;
                }
                
                _context.Ventas.Add(venta);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                
                // Cargar datos para respuesta
                await _context.Entry(venta)
                    .Collection(v => v.DetallesVenta!)
                    .Query()
                    .Include(d => d.Producto)
                    .LoadAsync();
                
                await _context.Entry(venta)
                    .Reference(v => v.Cliente)
                    .LoadAsync();
                
                var response = new VentaResponseDTO
                {
                    Id = venta.Id,
                    Fecha = venta.Fecha,
                    ClienteNombre = venta.Cliente!.Nombre,
                    ClienteEmail = venta.Cliente.Email,
                    Detalles = venta.DetallesVenta!.Select(d => new DetalleResponseDTO
                    {
                        ProductoNombre = d.Producto!.Nombre,
                        Cantidad = d.Cantidad,
                        PrecioUnitario = d.PrecioUnitario,
                        Subtotal = d.Cantidad * d.PrecioUnitario
                    }).ToList(),
                    Total = venta.DetallesVenta.Sum(d => d.Cantidad * d.PrecioUnitario)
                };
                
                return CreatedAtAction(nameof(GetVentas), new { id = venta.Id }, response);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new { mensaje = "Error al procesar la venta", error = ex.Message });
            }
        }
        
        private bool EsEmailValido(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
    }
}
