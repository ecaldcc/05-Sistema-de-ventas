using System.Text;
using System.Text.Json;
using TiendaWeb.Models;
using TiendaWeb.Models.ViewModels;

namespace TiendaWeb.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly string _apiUrl;
        
        public ApiService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _apiUrl = _configuration["ApiSettings:BaseUrl"] ?? "http://localhost:5211/api";
        }
        
        // PRODUCTOS
        public async Task<List<Producto>> GetProductosAsync()
        {
            var response = await _httpClient.GetAsync($"{_apiUrl}/Productos");
            response.EnsureSuccessStatusCode();
            
            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<Producto>>(content, new JsonSerializerOptions 
            { 
                PropertyNameCaseInsensitive = true 
            }) ?? new List<Producto>();
        }
        
        public async Task<Producto?> GetProductoAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_apiUrl}/Productos/{id}");
                response.EnsureSuccessStatusCode();
                
                var content = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<Producto>(content, new JsonSerializerOptions 
                { 
                    PropertyNameCaseInsensitive = true 
                });
            }
            catch
            {
                return null;
            }
        }
        
        // CLIENTES
        public async Task<List<Cliente>> GetClientesAsync()
        {
            var response = await _httpClient.GetAsync($"{_apiUrl}/Clientes");
            response.EnsureSuccessStatusCode();
            
            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<Cliente>>(content, new JsonSerializerOptions 
            { 
                PropertyNameCaseInsensitive = true 
            }) ?? new List<Cliente>();
        }
        
        public async Task<HistorialClienteViewModel?> GetHistorialClienteAsync(int clienteId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_apiUrl}/Clientes/{clienteId}/historial");
                response.EnsureSuccessStatusCode();
                
                var content = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<HistorialClienteViewModel>(content, new JsonSerializerOptions 
                { 
                    PropertyNameCaseInsensitive = true 
                });
            }
            catch
            {
                return null;
            }
        }
                
        // VENTAS
        public async Task<List<Venta>> GetVentasAsync()
        {
            var response = await _httpClient.GetAsync($"{_apiUrl}/Ventas");
            response.EnsureSuccessStatusCode();
            
            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<Venta>>(content, new JsonSerializerOptions 
            { 
                PropertyNameCaseInsensitive = true 
            }) ?? new List<Venta>();
        }
        
        public async Task<Venta?> CrearVentaAsync(CrearVentaViewModel ventaViewModel)
        {
            var json = JsonSerializer.Serialize(ventaViewModel);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            
            var response = await _httpClient.PostAsync($"{_apiUrl}/Ventas", content);
            
            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Error al crear venta: {error}");
            }
            
            var responseContent = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<Venta>(responseContent, new JsonSerializerOptions 
            { 
                PropertyNameCaseInsensitive = true 
            });
        }
    }
}
