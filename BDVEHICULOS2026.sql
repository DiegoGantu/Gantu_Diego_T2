CREATE DATABASE BDVEHICULOS2026;
GO

USE BDVEHICULOS2026;
GO

CREATE TABLE Vehiculos
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Placa VARCHAR(10) NOT NULL,
    Marca VARCHAR(60) NOT NULL,
    Modelo VARCHAR(60) NOT NULL,
    Anio INT NOT NULL,
    Precio DECIMAL(10,2) NOT NULL,
    Estado VARCHAR(20) NOT NULL
);
GO

CREATE PROCEDURE usp_ListarVehiculos
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, Placa, Marca, Modelo, Anio, Precio, Estado
    FROM Vehiculos
    ORDER BY Id DESC;
END;
GO

CREATE PROCEDURE usp_RegistrarVehiculo
    @Placa VARCHAR(10),
    @Marca VARCHAR(60),
    @Modelo VARCHAR(60),
    @Anio INT,
    @Precio DECIMAL(10,2),
    @Estado VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Vehiculos (Placa, Marca, Modelo, Anio, Precio, Estado)
    VALUES (@Placa, @Marca, @Modelo, @Anio, @Precio, @Estado);
    SELECT CAST(SCOPE_IDENTITY() AS INT);
END;
GO

CREATE PROCEDURE usp_ActualizarVehiculo
    @Id INT,
    @Placa VARCHAR(10),
    @Marca VARCHAR(60),
    @Modelo VARCHAR(60),
    @Anio INT,
    @Precio DECIMAL(10,2),
    @Estado VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Vehiculos
    SET Placa = @Placa,
        Marca = @Marca,
        Modelo = @Modelo,
        Anio = @Anio,
        Precio = @Precio,
        Estado = @Estado
    WHERE Id = @Id;
END;
GO

CREATE PROCEDURE usp_EliminarVehiculo
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM Vehiculos
    WHERE Id = @Id;
END;
GO