INSERT INTO CatProductos(NombreProducto, PrecioUnitario, Ext)
VALUES 
('Laptop Lenovo ThinkPad X1 Carbon', 5200.00, 10),
('Mouse Logitech MX Master 3', 350.00, 50),
('Teclado Mecánico Keychron K2', 420.00, 30),
('Monitor LG UltraWide 34"', 1850.00, 15),
('Silla Ergonómica Herman Miller Aeron', 3800.00, 5),
('Auriculares Sony WH-1000XM5', 1200.00, 20),
('Disco SSD Samsung EVO 1TB', 950.00, 25),
('Base de Carga Inalámbrica Anker', 180.00, 40),
('Webcam Logitech Brio 4K', 760.00, 12),
('Impresora HP LaserJet Pro M404dn', 2100.00, 8);


INSERT INTO CatTipoCliente(TipoCliente)
VALUES
('Persona Natural'),
('Empresa'),
('Gobierno');

INSERT INTO CatTipoCliente(TipoCliente)
VALUES
('Persona Natural'),
('Empresa'),
('Gobierno');

INSERT INTO TblClientes (RazonSocial, IdTipoCliente, FechaCreacion, RFC)
VALUES
('Juan Pérez', 1, GETDATE(), 'JUAP800101XX1'),
('Comercial XYZ S.A.S.', 2, GETDATE(), '900123456-7'),
('Ministerio de Tecnología', 3, GETDATE(), 'MINTEC20250001');


