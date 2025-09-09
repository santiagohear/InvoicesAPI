CREATE OR ALTER PROCEDURE GetProductoById
    @IdProducto INT
AS
BEGIN
    SELECT Id, NombreProducto, ImagenProducto, PrecioUnitario, ext
    FROM CatProductos
    WHERE Id = @IdProducto;
END;