CREATE OR ALTER PROCEDURE GetFacturas
    @IdCliente INT = NULL,
    @NumeroFactura NVARCHAR(50) = NULL
AS
BEGIN
    SELECT 
        f.Id,
        f.FechaEmisionFactura,
        c.Id as IdCliente,
        f.NumeroFactura,
        f.NumeroTotalArticulos,
        f.SubTotalFacturas,
        f.TotalImpuestos,
        f.TotalFactura,
        c.RazonSocial AS Cliente
    FROM TblFacturas f
    INNER JOIN TblClientes c ON f.IdCliente = c.Id
    WHERE (@IdCliente IS NULL OR f.IdCliente = @IdCliente)
      AND (@NumeroFactura IS NULL OR f.NumeroFactura = @NumeroFactura);
END;