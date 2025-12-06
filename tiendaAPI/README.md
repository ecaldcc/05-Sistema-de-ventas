## Descripcion
API REST desarrollada con ASP.NET Core 10.0 para gestion de ventas, productos y clientes con control automatico de inventario.

## Tecnologias
.NET 10.0
ASP.NET Core Web API
Entity Framework Core 10.0
SQL Server
Swagger/OpenAPI

## Configuracion
1. Requisitos Previos

.NET SDK 10.0 o superior
SQL Server 2019 o superior
VS Code

## Conexion a base de datos 
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=TU_SERVIDOR;Database=Tienda;Trusted_Connection=True;TrustServerCertificate=True"
  }
}

## Instalar Dependencias
dotnet restore

## API:
La API estara disponible en: http://localhost:5211
Swagger UI: http://localhost:5211/swagger 

## Ejemplo de uso
POST /api/Ventas
Content-Type: application/json

{
  "clienteId": 1,
  "detalles": [
    {
      "productoId": 1,
      "cantidad": 2
    },
    {
      "productoId": 3,
      "cantidad": 1
    }
  ]
}

## Validaciones 

- Validacion de stock antes de crear venta
-Validacion de email del cliente
-Transacciones atomicas (todo o nada)
-Actualizacion automatica de inventario
-Validacion de cantidades positivas
-Verificacion de existencia de productos y clientes

## Paquetes NuGet Utilizados
Microsoft.EntityFrameworkCore.SqlServer  Version="10.0.0" 
Microsoft.EntityFrameworkCore.Tools     Version="10.0.0" 
Microsoft.EntityFrameworkCore.Design    Version="10.0.0" 
Swashbuckle.AspNetCore                  Version="10.0.1" 