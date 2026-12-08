IF DB_ID(N'ProductosDB') IS NULL
    CREATE DATABASE ProductosDB;
GO

USE ProductosDB;
GO

IF OBJECT_ID(N'dbo.Productos', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Productos (
        Id            INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Nombre        NVARCHAR(100)  NOT NULL,
        Descripcion   NVARCHAR(200)  NULL,
        Precio        DECIMAL(10,2)  NOT NULL,
        Stock         INT            NOT NULL DEFAULT 0,
        FechaRegistro DATETIME2      NOT NULL DEFAULT SYSDATETIME(),
        CONSTRAINT CK_Productos_Precio CHECK (Precio > 0),
        CONSTRAINT CK_Productos_Stock CHECK (Stock >= 0)
    );
    CREATE UNIQUE INDEX IX_Productos_Nombre ON dbo.Productos (Nombre);
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Productos)
    INSERT INTO dbo.Productos (Nombre, Descripcion, Precio, Stock) VALUES
        (N'Mouse inalámbrico', N'Mouse óptico 2.4 GHz', 85000, 25),
        (N'Teclado mecánico', N'Teclado con switches rojos', 320000, 10),
        (N'Monitor 24"', N'Monitor Full HD 75 Hz', 950000, 5);
GO
