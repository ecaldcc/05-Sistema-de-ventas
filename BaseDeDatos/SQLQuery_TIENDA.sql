CREATE DATABASE Tienda;

USE Tienda;

--tabla productos

CREATE TABLE Productos (
	Id INT IDENTITY (1,1) PRIMARY KEY,
	Nombre VARCHAR(100) NOT NULL,
	precio DECIMAL(10,2) NOT NULL, 
	CHECK (precio >0),
	stock INT NOT NULL
);

--tabla clientes

CREATE TABLE Clientes (
	Id INT IDENTITY (1,1) PRIMARY KEY,
	Nombre VARCHAR(100) NOT NULL,
	Email VARCHAR(100) NOT NULL UNIQUE,
);

-- TABLA VENTAS

CREATE TABLE Ventas (
	Id INT IDENTITY (1,1) PRIMARY KEY,
	Fecha DATETIME DEFAULT GETDATE(),
	ClienteId INT NOT NULL,
	CONSTRAINT FK_Ventas_Clientes FOREIGN
	KEY (ClienteId) REFERENCES Clientes(Id)
);

--Tabla DetalleVenta

CREATE TABLE DetalleVenta (
	Id int identity (1,1) primary key,
	VentaId int not null,
	ProductoId INT NOT NULL,
	Cantidad int not null,
	PrecioUnitario DECIMAL (10,2) NOT NULL,
	CONSTRAINT FK_Detalle_Productos FOREIGN
	KEY (ProductoId) REFERENCES Productos(Id),
	CONSTRAINT FK_Detalle_Ventas FOREIGN
	KEY (VentaId) REFERENCES Ventas(Id),
);

--insertar datos
--Productos

INSERT INTO Productos (Nombre, precio, stock) VALUES 
('Laptop', 13000.00, 10),
('Mouse', 150.00, 15),
('Teclado', 300.00, 12),
('Monitor', 1200.00, 13);

--clientes

INSERT INTO Clientes (Nombre, Email) VALUES
('Edwar Calderon', 'ecalderon@email.com' ),
('Carlos Lopez', 'clopez@gmail.com'),
('Mauricio Valenzuela', 'mvalenzuela@email.com'),
('Ana Maria', 'amaria@email.com');

--Ventas

INSERT INTO Ventas (Fecha,ClienteId) values
('2025-10-01', 1),
('2025-11-01',2),
('2025-10-03',3),
('2025-11-04',1),
('2025-07-03',4);

--insertar DetalleVenta
INSERT INTO DetalleVenta(VentaId,ProductoId,Cantidad, PrecioUnitario) VALUES
(1,1,1,13000.00),
(1,2,1,150.00),

(2,4,2,1200.00),
(3,3,1,300.00);

---Total Vendido por cliente

SELECT c.Nombre As Cliente,
SUM(d.Cantidad * d.PrecioUnitario) AS TotalGastado
FROM Clientes c
INNER JOIN Ventas v ON c.Id = v.ClienteId
INNER JOIN DetalleVenta d ON v.Id = 
d.VentaId
GROUP BY c.Nombre
ORDER BY TotalGastado DESC;

--PRODUCTOS MAS VENDIDOS

SELECT TOP 5
	p.Nombre AS Producto,
	SUM (d.Cantidad) AS UnidadesVendidas
	FROM Productos p
	INNER JOIN DetalleVenta d ON p.Id = 
	d.ProductoId
	GROUP BY p.Nombre
	ORDER BY UnidadesVendidas DESC;

--Stock Actual

SELECT Nombre, stock
FROM Productos

--solo los que tienen  stock
SELECT Nombre, stock
FROM Productos
WHERE stock > 0;