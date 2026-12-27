-- Ejecutar en la base TostaduriaMontecristo después de respaldarla.
-- Repetible. No modifica tablas operativas ni cotizaciones.
SET XACT_ABORT ON;
BEGIN TRANSACTION;
IF OBJECT_ID(N'dbo.CosteoPreciosCafe',N'U') IS NULL
CREATE TABLE dbo.CosteoPreciosCafe(
 Id uniqueidentifier NOT NULL PRIMARY KEY,
 Fecha date NOT NULL, EstadoCafe nvarchar(30) NOT NULL,
 PrecioQuintal decimal(18,6) NOT NULL CHECK(PrecioQuintal>0),
 LibrasQuintal decimal(18,6) NOT NULL CHECK(LibrasQuintal>0),
 Origen nvarchar(200) NOT NULL, Autor nvarchar(200) NOT NULL,
 CONSTRAINT UQ_CosteoPrecio_FechaEstado UNIQUE(Fecha,EstadoCafe)
);
IF OBJECT_ID(N'dbo.Costeos',N'U') IS NULL
CREATE TABLE dbo.Costeos(
 Id uniqueidentifier NOT NULL PRIMARY KEY, Fecha date NOT NULL,
 Autor nvarchar(200) NOT NULL, Lote nvarchar(200) NOT NULL,
 TipoCafe nvarchar(20) NOT NULL, Modalidad nvarchar(20) NOT NULL,
 DatosJson nvarchar(max) NOT NULL
);
IF OBJECT_ID(N'dbo.CosteoDetalles',N'U') IS NULL
CREATE TABLE dbo.CosteoDetalles(
 CosteoId uniqueidentifier NOT NULL REFERENCES dbo.Costeos(Id),
 Orden int NOT NULL, Concepto nvarchar(200) NOT NULL,
 Tipo nvarchar(20) NOT NULL CHECK(Tipo IN(N'Directo',N'Indirecto')),
 Monto decimal(28,12) NOT NULL CHECK(Monto>=0),
 Origen nvarchar(30) NOT NULL, Referencia int NULL,
 PRIMARY KEY(CosteoId,Orden)
);
IF OBJECT_ID(N'dbo.CosteoProducciones',N'U') IS NULL
CREATE TABLE dbo.CosteoProducciones(
 CosteoId uniqueidentifier NOT NULL REFERENCES dbo.Costeos(Id),
 Numero int NOT NULL, Oro decimal(18,6) NOT NULL,
 Tostado decimal(18,6) NOT NULL, PRIMARY KEY(CosteoId,Numero)
);
COMMIT TRANSACTION;
