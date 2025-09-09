CREATE OR ALTER PROCEDURE GetAllProductos
AS
BEGIN
    SELECT Id, NombreProducto, ImagenProducto, PrecioUnitario, ext
    FROM CatProductos;
END;
