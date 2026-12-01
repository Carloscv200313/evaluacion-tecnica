USE BeneficiariosDB;
GO
IF OBJECT_ID(N'dbo.DocumentoIdentidad', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.DocumentoIdentidad (
        Id int IDENTITY(1,1) CONSTRAINT PK_DocumentoIdentidad PRIMARY KEY,
        Nombre varchar(50) NOT NULL,
        Abreviatura varchar(10) NOT NULL,
        Pais varchar(50) NOT NULL,
        Longitud int NOT NULL,
        SoloNumeros bit NOT NULL,
        Activo bit NOT NULL,
        CONSTRAINT UQ_DocumentoIdentidad_Pais_Abreviatura UNIQUE (Pais, Abreviatura),
        CONSTRAINT CK_DocumentoIdentidad_Longitud CHECK (Longitud BETWEEN 1 AND 20),
        CONSTRAINT CK_DocumentoIdentidad_Nombre CHECK (LEN(LTRIM(RTRIM(Nombre))) > 0),
        CONSTRAINT CK_DocumentoIdentidad_Abreviatura CHECK (LEN(LTRIM(RTRIM(Abreviatura))) > 0),
        CONSTRAINT CK_DocumentoIdentidad_Pais CHECK (LEN(LTRIM(RTRIM(Pais))) > 0)
    );
END;
IF OBJECT_ID(N'dbo.Beneficiario', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Beneficiario (
        Id int IDENTITY(1,1) CONSTRAINT PK_Beneficiario PRIMARY KEY,
        Nombres varchar(100) NOT NULL,
        Apellidos varchar(100) NOT NULL,
        DocumentoIdentidadId int NOT NULL,
        NumeroDocumento varchar(20) NOT NULL,
        FechaNacimiento date NOT NULL,
        Sexo char(1) NOT NULL,
        CONSTRAINT FK_Beneficiario_DocumentoIdentidad FOREIGN KEY (DocumentoIdentidadId) REFERENCES dbo.DocumentoIdentidad(Id),
        CONSTRAINT UQ_Beneficiario_Documento UNIQUE (DocumentoIdentidadId, NumeroDocumento),
        CONSTRAINT CK_Beneficiario_Nombres CHECK (LEN(LTRIM(RTRIM(Nombres))) > 0),
        CONSTRAINT CK_Beneficiario_Apellidos CHECK (LEN(LTRIM(RTRIM(Apellidos))) > 0),
        CONSTRAINT CK_Beneficiario_NumeroDocumento CHECK (LEN(LTRIM(RTRIM(NumeroDocumento))) > 0),
        CONSTRAINT CK_Beneficiario_Sexo CHECK (Sexo COLLATE Latin1_General_100_BIN2 IN ('M','F'))
    );
END;
GO
