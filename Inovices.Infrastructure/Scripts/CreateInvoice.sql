CREATE OR ALTER PROCEDURE SaveFactura
    @FechaEmisionFactura DATETIME,
    @IdCliente INT,
    @NumeroFactura INT,
    @NumeroTotalArticulos INT,
    @SubTotalFacturas DECIMAL(18,2),
    @TotalImpuestos DECIMAL(18,2),
    @TotalFactura DECIMAL(18,2),
    @Detalles dbo.InvoiceDetailType READONLY
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @NewFacturaId INT;

    -- Insertar factura
    INSERT INTO TblFacturas
    (
        FechaEmisionFactura,
        IdCliente,
        NumeroFactura,
        NumeroTotalArticulos,
        SubTotalFacturas,
        TotalImpuestos,
        TotalFactura
    )
    VALUES
    (
        @FechaEmisionFactura,
        @IdCliente,
        @NumeroFactura,
        @NumeroTotalArticulos,
        @SubTotalFacturas,
        @TotalImpuestos,
        @TotalFactura
    );

    SET @NewFacturaId = SCOPE_IDENTITY();

    -- Insertar detalles
    INSERT INTO TblDetallesFactura
    (
        IdFactura,
        IdProducto,
        CantidadDeProducto,
        PrecioUnitarioProducto,
        SubTotalProducto,
        Notas
    )
    SELECT 
        @NewFacturaId,
        IdProducto,
        CantidadDeProducto,
        PrecioUnitarioProducto,
        SubTotalProducto,
        Notas
    FROM @Detalles;

    SELECT @NewFacturaId AS IdFactura;
END
