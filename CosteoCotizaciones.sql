/* Ejecutar en la base TostaduriaMontecristo.
   No elimina ni modifica las tablas actuales. */
USE [TostaduriaMontecristo];
GO

IF OBJECT_ID(N'dbo.CosteoConfiguracion', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CosteoConfiguracion
    (
        Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_CosteoConfiguracion PRIMARY KEY,
        Nombre nvarchar(120) NOT NULL,
        PorcentajeIndirectos decimal(9,4) NOT NULL CONSTRAINT DF_CosteoIndirectos DEFAULT (0),
        PorcentajeUtilidad decimal(9,4) NOT NULL CONSTRAINT DF_CosteoUtilidad DEFAULT (0),
        PrecioCafePorKg decimal(18,4) NULL,
        FechaPrecio date NULL,
        Activo bit NOT NULL CONSTRAINT DF_CosteoActivo DEFAULT (1),
        FechaRegistro datetime2(0) NOT NULL CONSTRAINT DF_CosteoFecha DEFAULT (SYSDATETIME())
    );
END;
GO

IF OBJECT_ID(N'dbo.CosteoCotizaciones', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CosteoCotizaciones
    (
        Id bigint IDENTITY(1,1) NOT NULL CONSTRAINT PK_CosteoCotizaciones PRIMARY KEY,
        Referencia nvarchar(60) NOT NULL,
        Cliente nvarchar(180) NOT NULL,
        Lote nvarchar(100) NULL,
        LibrasIngresadas decimal(18,4) NULL,
        LibrasTostadas decimal(18,4) NULL,
        PrecioCafePorKg decimal(18,4) NULL,
        PorcentajeIndirectos decimal(9,4) NOT NULL,
        PorcentajeUtilidad decimal(9,4) NOT NULL,
        SubtotalCostos decimal(18,4) NOT NULL,
        TotalIndirectos decimal(18,4) NOT NULL,
        TotalCosto decimal(18,4) NOT NULL,
        TotalUtilidad decimal(18,4) NOT NULL,
        TotalCotizado decimal(18,4) NOT NULL,
        Fecha datetime2(0) NOT NULL CONSTRAINT DF_CosteoCotizacionFecha DEFAULT (SYSDATETIME()),
        Autor nvarchar(120) NULL,
        CONSTRAINT UQ_CosteoCotizaciones_Referencia UNIQUE (Referencia)
    );
END;
GO

IF OBJECT_ID(N'dbo.CosteoCotizacionDetalle', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CosteoCotizacionDetalle
    (
        Id bigint IDENTITY(1,1) NOT NULL CONSTRAINT PK_CosteoCotizacionDetalle PRIMARY KEY,
        CotizacionId bigint NOT NULL,
        Producto nvarchar(180) NOT NULL,
        Presentacion nvarchar(80) NULL,
        OnzasPorBolsa decimal(18,4) NULL,
        Cantidad decimal(18,4) NOT NULL,
        LibrasRequeridas decimal(18,4) NULL,
        CostoCafe decimal(18,4) NOT NULL CONSTRAINT DF_CosteoDetalleCafe DEFAULT (0),
        CostoEmpaque decimal(18,4) NOT NULL CONSTRAINT DF_CosteoDetalleEmpaque DEFAULT (0),
        OtrosCostos decimal(18,4) NOT NULL CONSTRAINT DF_CosteoDetalleOtros DEFAULT (0),
        CostoUnitario decimal(18,4) NOT NULL,
        PrecioUnitario decimal(18,4) NOT NULL,
        Importe decimal(18,4) NOT NULL,
        CONSTRAINT FK_CosteoDetalle_Cotizacion FOREIGN KEY (CotizacionId)
            REFERENCES dbo.CosteoCotizaciones(Id)
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.CosteoConfiguracion WHERE Nombre = N'Configuración inicial')
    INSERT dbo.CosteoConfiguracion (Nombre, PorcentajeIndirectos, PorcentajeUtilidad, Activo)
    VALUES (N'Configuración inicial', 10, 30, 1);
GO
