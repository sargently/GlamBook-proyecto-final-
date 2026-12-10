-- Crea la base de datos de GlamBook. No modifica objetos que ya existan.
IF DB_ID('GlamBookDB') IS NULL CREATE DATABASE GlamBookDB;
GO
USE GlamBookDB;
GO
IF OBJECT_ID('dbo.Clientas') IS NULL
CREATE TABLE dbo.Clientas (
    ClientaID     INT IDENTITY(1,1) PRIMARY KEY,
    Nombre        NVARCHAR(100) NOT NULL,
    Apellido      NVARCHAR(100) NOT NULL,
    Telefono      NVARCHAR(30)  NOT NULL,
    Correo        NVARCHAR(150) NOT NULL DEFAULT '',
    FechaRegistro DATETIME      NOT NULL DEFAULT GETDATE()
);
GO
IF OBJECT_ID('dbo.sp_ObtenerClientas') IS NULL
EXEC('CREATE PROCEDURE dbo.sp_ObtenerClientas AS
BEGIN
    SELECT ClientaID, Nombre, Apellido, Telefono, Correo, FechaRegistro
    FROM dbo.Clientas ORDER BY ClientaID;
END');
GO
IF OBJECT_ID('dbo.sp_InsertarClienta') IS NULL
EXEC('CREATE PROCEDURE dbo.sp_InsertarClienta
    @Nombre NVARCHAR(100), @Apellido NVARCHAR(100),
    @Telefono NVARCHAR(30), @Correo NVARCHAR(150)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Clientas (Nombre, Apellido, Telefono, Correo)
    VALUES (@Nombre, @Apellido, @Telefono, @Correo);
    SELECT CAST(SCOPE_IDENTITY() AS INT);
END');
GO
IF OBJECT_ID('dbo.sp_EliminarClienta') IS NULL
EXEC('CREATE PROCEDURE dbo.sp_EliminarClienta @ClientaID INT AS
BEGIN
    DELETE FROM dbo.Clientas WHERE ClientaID = @ClientaID;
END');
GO
