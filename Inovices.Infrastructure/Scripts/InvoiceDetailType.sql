CREATE TYPE dbo.InvoiceDetailType AS TABLE
(
    IdProducto INT,
    CantidadDeProducto INT,
    PrecioUnitarioProducto DECIMAL(18,2),
    SubTotalProducto DECIMAL(18,2),
    Notas NVARCHAR(255)
)