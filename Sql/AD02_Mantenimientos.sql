/*
AD02 - CRUD de mantenimintos de vehículos 
Qué hace este archivo:
1. Crea ua bdd separada para el módulo AD02
2. Crea las tres tablas exigidas por el doc
3.Relaciona Mantenimientos con Vehiculos y TiposMantenimiento 
4.Insertares cinco vehiculos y cinco tipos de mantenimiento de ejemplo

La base es separada porque el proyecto ya tiene una 
tabla vehiculos usada por el avance anterior
*/
USE master;
GO

IF DB_ID(N'AD02_Mantenimientos') IS NULL
BEGIN
    CREATE DATABASE AD02_Mantenimientos;
END;
GO

USE AD02_Mantenimientos;
GO
if DB_ID(N'AD02_Mantenimientos') is null 

begin 
	create table dbo.Vehiculos
	(
	Id int identity(1,1) not null,
	Placa nvarchar(10) not null, 
	Marca nvarchar(60) not null,
	Modelo nvarchar(60) not null,
	Anio smallint not null,
	Kilometraje int not null,

	constraint PK_Vehiculos primary key (Id),
	constraint UQ_Vehiculos_Placa unique (Placa),
	constraint CK_Vehiculos_Anio check (Anio BETWEEN 1900 AND 2100),
	constraint CK_Vehiculos_Kilometraje CHECK(Kilometraje >= 0)
	);

	END;
	GO 

/* Catálogo que alimentara el combox de tipo de servicio */

if OBJECT_ID (N'dbo.TiposMantenimiento',N'U') is null
begin 
	create table dbo.TiposMantenimiento
	(
	id int identity(1,1) not null,
	Nombre nvarchar(80) not null,
	Descripcion nvarchar(250) not null,
	constraint PK_TiposMantenimiento primary key(Id), 
	constraint UQ_TiposMantenimiento_Nombre UNIQUE(Nombre)
	);
END;
go

/*Tabla principal: cada fila es una solicitud de mantenimiento*/
if OBJECT_ID (N'dbo.Mantenimientos',N'U') is null
begin
	CREATE TABLE dbo.Mantenimientos
	(
	id int identity(1,1)not null,
	IdVehiculo int not null,
	IdTipoMantenimiento int not null,
	Fecha date not null,
	Hora Time(0) not null,
	Kilometraje int not null,
	Estado nvarchar(20) NOT NULL
    CONSTRAINT DF_Mantenimientos_Estado DEFAULT N'Pendiente',
Observaciones nvarchar(500) NULL,
	constraint PK_Mantenimientos primary key(Id), 
	constraint FK_Mantenimientos_Vehiculos foreign key
	(IdVehiculo) REFERENCES dbo.Vehiculos(Id),
	constraint FK_Mantenimientos_TiposMantenimiento foreign key
	(IdTipoMantenimiento) REFERENCES dbo.TiposMantenimiento(Id),
	constraint CK_Mantenimientos_Kilometraje CHECK(Kilometraje >=0),
	constraint CK_Mantenimientos_Estado CHECK
	(Estado IN (N'Pendiente',N'En proceso',N'Finalizado',N'Cancelado'))
	);
	END;
	GO 
	
/*Datos de ejemplo. Placas ficticias para practicar el CRUD. */

IF NOT EXISTS (SELECT 1 FROM dbo.Vehiculos WHERE Placa = N'PBA-7628')
	INSERT INTO dbo.Vehiculos (Placa, Marca, Modelo, Anio, Kilometraje)
	VALUES(N'PBA-7628',N'Toyoya',N'Corolla',2018,62000);
IF NOT EXISTS (SELECT 1 FROM dbo.Vehiculos WHERE Placa = N'GTL-7923')
	INSERT INTO dbo.Vehiculos (Placa, Marca, Modelo, Anio, Kilometraje)
	VALUES(N'GTL-7923',N'Chevrolet',N'Onix',2021,385000);
IF NOT EXISTS (SELECT 1 FROM dbo.Vehiculos WHERE Placa = N'ADF-1452')
	INSERT INTO dbo.Vehiculos (Placa, Marca, Modelo, Anio, Kilometraje)
	VALUES(N'ADF-1452',N'Kia',N'Rio',2020,47000);
IF NOT EXISTS (SELECT 1 FROM dbo.Vehiculos WHERE Placa = N'EDV-7662')
	INSERT INTO dbo.Vehiculos (Placa, Marca, Modelo, Anio, Kilometraje)
	VALUES(N'EDV-7662',N'Hyundai',N'Accent',2019,55000);
IF NOT EXISTS (SELECT 1 FROM dbo.Vehiculos WHERE Placa = N'EDV-7662')
	INSERT INTO dbo.Vehiculos (Placa, Marca, Modelo, Anio, Kilometraje)
	VALUES(N'EJG-4210',N'Mazda',N'3',2022,29000);
IF NOT EXISTS (SELECT 1 FROM dbo.Vehiculos WHERE Placa = N'HGS-5261')
	INSERT INTO dbo.Vehiculos (Placa, Marca, Modelo, Anio, Kilometraje)
	VALUES(N'HGS-5261',N'Subaru',N'Impreza',2024,623000);
Go

/* Cinco servicios de ejemplo para el segundo combobox. */

IF NOT EXISTS (SELECT 1 FROM dbo.TiposMantenimiento WHERE Nombre = N'Cambio de aceite')
	INSERT INTO dbo.TiposMantenimiento(Nombre,Descripcion)
	VALUES (N'Cambio de aceite',N'Reemplazo de aceite y revisión básica del motor');
IF NOT EXISTS (SELECT 1 FROM dbo.TiposMantenimiento WHERE Nombre = N'Revisión de frenos')
    INSERT INTO dbo.TiposMantenimiento (Nombre, Descripcion)
    VALUES (N'Revisión de frenos', N'Inspección de pastillas, discos y líquido de frenos');
IF NOT EXISTS (SELECT 1 FROM dbo.TiposMantenimiento WHERE Nombre = N'Alineación y balanceo')
    INSERT INTO dbo.TiposMantenimiento (Nombre, Descripcion)
    VALUES (N'Alineación y balanceo', N'Ajuste de dirección y balanceo de ruedas');
IF NOT EXISTS (SELECT 1 FROM dbo.TiposMantenimiento WHERE Nombre = N'Revisión de motor')
    INSERT INTO dbo.TiposMantenimiento (Nombre, Descripcion)
    VALUES (N'Revisión de motor', N'Diagnóstico general del motor');
IF NOT EXISTS (SELECT 1 FROM dbo.TiposMantenimiento WHERE Nombre = N'Cambio de batería')
	INSERT INTO dbo.TiposMantenimiento (Nombre, Descripcion)
	VALUES(N'Cambio de batería', N'Prueba del sitema eléctrico y reemplazo de batería');
	go

/* Consultas de comprobación para ver las tablas y catálogos creados. */

SELECT Id, Placa,Marca,Modelo,Anio,Kilometraje FROM dbo.Vehiculos;
SELECT Id, Nombre, Descripcion FROM dbo.TiposMantenimiento;
SELECT Id, IdVehiculo, IdTipoMantenimiento, Fecha, Hora, Kilometraje, Estado, Observaciones
FROM dbo.Mantenimientos;

/*VERIFICACIÓN XD*/

-- 1. Verificar la cantidad de vehículos y tipos de mantenimiento
SELECT
    (SELECT COUNT(*) FROM dbo.Vehiculos) AS TotalVehiculos,
    (SELECT COUNT(*) FROM dbo.TiposMantenimiento) AS TotalTipos,
    CASE
        WHEN (SELECT COUNT(*) FROM dbo.Vehiculos) >= 5
         AND (SELECT COUNT(*) FROM dbo.TiposMantenimiento) >= 5
        THEN N'OK: hay al menos cinco de cada uno'
        ELSE N'Revisar: falta algún dato inicial'
    END AS VerificacionCatalogos;

-- 2. Si aún no hay mantenimientos, crear uno de prueba
IF NOT EXISTS (
    SELECT 1
    FROM dbo.Mantenimientos
    WHERE Observaciones = N'DEMO - prueba de relacion entre tablas'
)
BEGIN
    INSERT INTO dbo.Mantenimientos
        (IdVehiculo, IdTipoMantenimiento, Fecha, Hora, Kilometraje, Estado, Observaciones)
    SELECT TOP (1)
        v.Id,
        t.Id,
        CAST(GETDATE() AS date),
        CAST('09:30' AS time),
        v.Kilometraje,
        N'Pendiente',
        N'DEMO - prueba de relacion entre tablas'
    FROM dbo.Vehiculos AS v
    CROSS JOIN dbo.TiposMantenimiento AS t
    ORDER BY v.Id, t.Id;
END;

-- 3. Ver el mantenimiento junto con los datos relacionados
SELECT
    m.Id,
    v.Placa,
    v.Marca,
    v.Modelo,
    t.Nombre AS TipoMantenimiento,
    m.Fecha,
    m.Hora,
    m.Kilometraje,
    m.Estado,
    m.Observaciones
FROM dbo.Mantenimientos AS m
INNER JOIN dbo.Vehiculos AS v
    ON m.IdVehiculo = v.Id
INNER JOIN dbo.TiposMantenimiento AS t
    ON m.IdTipoMantenimiento = t.Id;
