USE BeneficiariosDB;
GO
CREATE OR ALTER PROCEDURE dbo.sp_Beneficiario_Listar

AS
BEGIN
    SET NOCOUNT ON;
    SELECT b.Id, b.Nombres, b.Apellidos, b.DocumentoIdentidadId, b.NumeroDocumento,
        b.FechaNacimiento, b.Sexo, d.Nombre AS DocumentoNombre,
        d.Abreviatura AS DocumentoAbreviatura, d.Pais
    FROM dbo.Beneficiario b
    INNER JOIN dbo.DocumentoIdentidad d ON d.Id = b.DocumentoIdentidadId
    ORDER BY b.Id DESC;
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_Beneficiario_ObtenerPorId
    @Id int
AS
BEGIN
    SET NOCOUNT ON;
    SELECT b.Id, b.Nombres, b.Apellidos, b.DocumentoIdentidadId, b.NumeroDocumento,
        b.FechaNacimiento, b.Sexo, d.Nombre AS DocumentoNombre,
        d.Abreviatura AS DocumentoAbreviatura, d.Pais
    FROM dbo.Beneficiario b
    INNER JOIN dbo.DocumentoIdentidad d ON d.Id = b.DocumentoIdentidadId
    WHERE b.Id = @Id;
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_Beneficiario_Crear
    @Nombres varchar(100),
    @Apellidos varchar(100),
    @DocumentoIdentidadId int,
    @NumeroDocumento varchar(20),
    @FechaNacimiento date,
    @Sexo char(1)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Beneficiario (Nombres, Apellidos, DocumentoIdentidadId, NumeroDocumento, FechaNacimiento, Sexo)
    VALUES (@Nombres, @Apellidos, @DocumentoIdentidadId, @NumeroDocumento, @FechaNacimiento, @Sexo);
    DECLARE @Id int = CONVERT(int, SCOPE_IDENTITY());
    EXEC dbo.sp_Beneficiario_ObtenerPorId @Id;
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_Beneficiario_Actualizar
    @Id int,
    @Nombres varchar(100),
    @Apellidos varchar(100),
    @DocumentoIdentidadId int,
    @NumeroDocumento varchar(20),
    @FechaNacimiento date,
    @Sexo char(1)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Beneficiario
    SET Nombres = @Nombres, Apellidos = @Apellidos, DocumentoIdentidadId = @DocumentoIdentidadId,
        NumeroDocumento = @NumeroDocumento, FechaNacimiento = @FechaNacimiento, Sexo = @Sexo
    WHERE Id = @Id;
    IF @@ROWCOUNT > 0
        EXEC dbo.sp_Beneficiario_ObtenerPorId @Id;
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_Beneficiario_Eliminar
    @Id int
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.Beneficiario WHERE Id = @Id;
    SELECT @@ROWCOUNT;
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_DocumentoIdentidad_ListarActivos

AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, Nombre, Abreviatura, Pais, Longitud, SoloNumeros, Activo
    FROM dbo.DocumentoIdentidad WHERE Activo = 1 ORDER BY Pais, Nombre;
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_DocumentoIdentidad_ObtenerPorId
    @Id int
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, Nombre, Abreviatura, Pais, Longitud, SoloNumeros, Activo
    FROM dbo.DocumentoIdentidad WHERE Id = @Id;
END;
GO
