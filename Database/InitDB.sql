-- =============================================
-- Script de Inicialización de Base de Datos
-- Sistema de Gestión de Empleados (SGE)
-- =============================================

USE master;
GO

-- Crear base de datos si no existe
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'SGE_DB')
BEGIN
    CREATE DATABASE SGE_DB;
    PRINT 'Base de datos SGE_DB creada exitosamente.';
END
ELSE
BEGIN
    PRINT 'Base de datos SGE_DB ya existe.';
END
GO

USE SGE_DB;
GO

-- =============================================
-- Crear tabla Empleados
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Empleados]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Empleados] (
        [Id] INT PRIMARY KEY IDENTITY(1,1),
        [NombreCompleto] NVARCHAR(200) NOT NULL,
        [FechaContratacion] DATE NOT NULL,
        [Cargo] NVARCHAR(100) NOT NULL,
        [Salario] DECIMAL(18,2) NOT NULL,
        [Departamento] NVARCHAR(100) NOT NULL,
        [FechaCreacion] DATETIME DEFAULT GETDATE(),
        [FechaModificacion] DATETIME DEFAULT GETDATE()
    );
    PRINT 'Tabla Empleados creada exitosamente.';
END
ELSE
BEGIN
    PRINT 'Tabla Empleados ya existe.';
END
GO

-- =============================================
-- Crear índices
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Empleados_NombreCompleto' AND object_id = OBJECT_ID('Empleados'))
BEGIN
    CREATE INDEX IX_Empleados_NombreCompleto ON Empleados(NombreCompleto);
    PRINT 'Índice IX_Empleados_NombreCompleto creado exitosamente.';
END
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Empleados_Departamento' AND object_id = OBJECT_ID('Empleados'))
BEGIN
    CREATE INDEX IX_Empleados_Departamento ON Empleados(Departamento);
    PRINT 'Índice IX_Empleados_Departamento creado exitosamente.';
END
GO

-- =============================================
-- Procedimiento: sp_ObtenerTodosEmpleados
-- =============================================
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[sp_ObtenerTodosEmpleados]') AND type in (N'P', N'PC'))
BEGIN
    DROP PROCEDURE [dbo].[sp_ObtenerTodosEmpleados];
END
GO

CREATE PROCEDURE [dbo].[sp_ObtenerTodosEmpleados]
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        Id, 
        NombreCompleto, 
        FechaContratacion, 
        Cargo, 
        Salario, 
        Departamento
    FROM Empleados
    ORDER BY NombreCompleto;
END
GO
PRINT 'Procedimiento sp_ObtenerTodosEmpleados creado exitosamente.';
GO

-- =============================================
-- Procedimiento: sp_ObtenerEmpleadoPorId
-- =============================================
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[sp_ObtenerEmpleadoPorId]') AND type in (N'P', N'PC'))
BEGIN
    DROP PROCEDURE [dbo].[sp_ObtenerEmpleadoPorId];
END
GO

CREATE PROCEDURE [dbo].[sp_ObtenerEmpleadoPorId]
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        Id, 
        NombreCompleto, 
        FechaContratacion, 
        Cargo, 
        Salario, 
        Departamento
    FROM Empleados
    WHERE Id = @Id;
END
GO
PRINT 'Procedimiento sp_ObtenerEmpleadoPorId creado exitosamente.';
GO

-- =============================================
-- Procedimiento: sp_BuscarEmpleados
-- =============================================
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[sp_BuscarEmpleados]') AND type in (N'P', N'PC'))
BEGIN
    DROP PROCEDURE [dbo].[sp_BuscarEmpleados];
END
GO

CREATE PROCEDURE [dbo].[sp_BuscarEmpleados]
    @Criterio NVARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        Id, 
        NombreCompleto, 
        FechaContratacion, 
        Cargo, 
        Salario, 
        Departamento
    FROM Empleados
    WHERE NombreCompleto LIKE '%' + @Criterio + '%'
       OR CAST(Id AS NVARCHAR) = @Criterio
    ORDER BY NombreCompleto;
END
GO
PRINT 'Procedimiento sp_BuscarEmpleados creado exitosamente.';
GO

-- =============================================
-- Procedimiento: sp_InsertarEmpleado
-- =============================================
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[sp_InsertarEmpleado]') AND type in (N'P', N'PC'))
BEGIN
    DROP PROCEDURE [dbo].[sp_InsertarEmpleado];
END
GO

CREATE PROCEDURE [dbo].[sp_InsertarEmpleado]
    @NombreCompleto NVARCHAR(200),
    @FechaContratacion DATE,
    @Cargo NVARCHAR(100),
    @Salario DECIMAL(18,2),
    @Departamento NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    
    INSERT INTO Empleados (NombreCompleto, FechaContratacion, Cargo, Salario, Departamento)
    VALUES (@NombreCompleto, @FechaContratacion, @Cargo, @Salario, @Departamento);
    
    SELECT SCOPE_IDENTITY() AS NuevoId;
END
GO
PRINT 'Procedimiento sp_InsertarEmpleado creado exitosamente.';
GO

-- =============================================
-- Procedimiento: sp_ActualizarEmpleado
-- =============================================
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[sp_ActualizarEmpleado]') AND type in (N'P', N'PC'))
BEGIN
    DROP PROCEDURE [dbo].[sp_ActualizarEmpleado];
END
GO

CREATE PROCEDURE [dbo].[sp_ActualizarEmpleado]
    @Id INT,
    @NombreCompleto NVARCHAR(200),
    @FechaContratacion DATE,
    @Cargo NVARCHAR(100),
    @Salario DECIMAL(18,2),
    @Departamento NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    
    UPDATE Empleados
    SET NombreCompleto = @NombreCompleto,
        FechaContratacion = @FechaContratacion,
        Cargo = @Cargo,
        Salario = @Salario,
        Departamento = @Departamento,
        FechaModificacion = GETDATE()
    WHERE Id = @Id;
    
    SELECT @@ROWCOUNT AS FilasActualizadas;
END
GO
PRINT 'Procedimiento sp_ActualizarEmpleado creado exitosamente.';
GO

-- =============================================
-- Procedimiento: sp_EliminarEmpleado
-- =============================================
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[sp_EliminarEmpleado]') AND type in (N'P', N'PC'))
BEGIN
    DROP PROCEDURE [dbo].[sp_EliminarEmpleado];
END
GO

CREATE PROCEDURE [dbo].[sp_EliminarEmpleado]
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    
    DELETE FROM Empleados 
    WHERE Id = @Id;
    
    SELECT @@ROWCOUNT AS FilasEliminadas;
END
GO
PRINT 'Procedimiento sp_EliminarEmpleado creado exitosamente.';
GO

-- =============================================
-- Datos de prueba (opcional)
-- =============================================
PRINT '';
PRINT 'Insertando datos de prueba...';

IF NOT EXISTS (SELECT * FROM Empleados)
BEGIN
    INSERT INTO Empleados (NombreCompleto, FechaContratacion, Cargo, Salario, Departamento)
    VALUES 
        ('Juan Pérez García', '2020-01-15', 'Desarrollador Senior', 45000.00, 'Tecnología'),
        ('María López Rodríguez', '2019-03-20', 'Gerente de Recursos Humanos', 55000.00, 'Recursos Humanos'),
        ('Carlos Martínez Sánchez', '2021-06-10', 'Analista de Datos', 38000.00, 'Tecnología'),
        ('Ana Fernández Torres', '2018-11-05', 'Contadora', 42000.00, 'Finanzas'),
        ('Luis González Ramírez', '2022-02-28', 'Desarrollador Junior', 32000.00, 'Tecnología');
    
    PRINT 'Datos de prueba insertados exitosamente.';
END
ELSE
BEGIN
    PRINT 'La tabla ya contiene datos. No se insertaron datos de prueba.';
END
GO

PRINT '';
PRINT '=============================================';
PRINT 'Inicialización completada exitosamente.';
PRINT 'Base de datos: SGE_DB';
PRINT '=============================================';
GO
