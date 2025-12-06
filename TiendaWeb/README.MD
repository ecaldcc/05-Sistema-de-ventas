## Descripcin
Aplicacion web ASP.NET Core MVC para gestión de ventas con interfaz moderna, carrito de compras y consumo de API REST.


## Tecnologias
.NET 10.0
ASP.NET Core MVC
Bootstrap 5.3.2
Font Awesome 6.4.0
Razor Pages
Newtonsoft.Json

## Configuracion
1. Requisitos Previos

.NET SDK 10.0 o superior
Backend API ejecutandose (tiendaAPI)
Navegador web  (Chrome, Firefox, Edge)

2. Configurar URL de la API
Modificar appsettings.json:
json{
  "ApiSettings": {
    "BaseUrl": "http://localhost:5211/api"
  }
}

3. Instalar dependencias
    dotnet run

## La aplicacion estara disponible en:

HTTP: http://localhost:5005

## Paginas de la Aplicacion

# Dashboard Principal

- Vista general del sistema
- Contador de productos disponibles
- Accesos rapidos a todas las funcionalidades
- Productos destacados 
- Cards con iconos y animaciones

# Catalogo de Productos

- Listado completo de productos
- Barra de busqueda por nombre
- Indicador visual de stock (badge verde/rojo)
- Boton de agregar al carrito
- Grid responsivo (4 columnas en desktop)

# Sistema de Carrito de Compras
Panel Izquierdo - Carrito:

- Lista de productos agregados
- Control de cantidad (+/-)
- Boton eliminar por producto
- Subtotal por producto
- Total general

Panel Derecho:

- Selector de cliente 
- Lista de productos disponibles
- Indicador de stock por producto
- Boton agregar al carrito
- Resumen de compra con total
- Boton procesar venta

Caracteristicas del Carrito:

- Almacenamiento en sesion del servidor
- Control de stock en tiempo real
- Validacion de cantidades
- Calculo automatico de totales

# Historial por Cliente

- seleccionar cliente
- Información del cliente seleccionado
- Lista de todas sus compras

Detalles de cada compra:

- Productos comprados
- Cantidades y precios
- Subtotales


Estadisticas:

- Numero total de compras
- Total gastado acumulado
