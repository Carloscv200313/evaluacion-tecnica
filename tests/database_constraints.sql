USE BeneficiariosDB;
GO
SET NOCOUNT ON;
SET XACT_ABORT OFF;
BEGIN TRANSACTION;
BEGIN TRY
    INSERT INTO dbo.DocumentoIdentidad (Nombre, Abreviatura, Pais, Longitud, SoloNumeros, Activo)
    VALUES ('Prueba de restricciones SQL', 'TSQLTEST', 'Pruebas SQL', 8, 1, 1);
    DECLARE @DocumentoId int = CONVERT(int, SCOPE_IDENTITY());
    INSERT INTO dbo.Beneficiario (Nombres, Apellidos, DocumentoIdentidadId, NumeroDocumento, FechaNacimiento, Sexo)
    VALUES ('Prueba', 'Restricciones', @DocumentoId, '00123456', '20000101', 'F');
    DECLARE @BeneficiarioId int = CONVERT(int, SCOPE_IDENTITY());
    BEGIN TRY
        INSERT INTO dbo.Beneficiario (Nombres, Apellidos, DocumentoIdentidadId, NumeroDocumento, FechaNacimiento, Sexo) VALUES ('Prueba', 'Unicidad', @DocumentoId, '00123456', '20000101', 'F');
        THROW 51000, 'Fallo: UNIQUE documento compuesto no rechazo el dato invalido.', 1;
    END TRY
    BEGIN CATCH
        IF ERROR_NUMBER() NOT IN (2601, 2627)
            THROW;
        PRINT 'OK 1: UNIQUE documento compuesto';
    END CATCH;
    BEGIN TRY
        INSERT INTO dbo.Beneficiario (Nombres, Apellidos, DocumentoIdentidadId, NumeroDocumento, FechaNacimiento, Sexo) VALUES ('Prueba', 'FK', 2147483647, '00123457', '20000101', 'F');
        THROW 51000, 'Fallo: FOREIGN KEY documento inexistente no rechazo el dato invalido.', 1;
    END TRY
    BEGIN CATCH
        IF ERROR_NUMBER() NOT IN (547)
            THROW;
        PRINT 'OK 2: FOREIGN KEY documento inexistente';
    END CATCH;
    BEGIN TRY
        UPDATE dbo.Beneficiario SET Sexo = 'X' WHERE Id = @BeneficiarioId;
        THROW 51000, 'Fallo: CHECK sexo X no rechazo el dato invalido.', 1;
    END TRY
    BEGIN CATCH
        IF ERROR_NUMBER() NOT IN (547)
            THROW;
        PRINT 'OK 3: CHECK sexo X';
    END CATCH;
    BEGIN TRY
        UPDATE dbo.Beneficiario SET Sexo = 'm' WHERE Id = @BeneficiarioId;
        THROW 51000, 'Fallo: CHECK sexo minuscula no rechazo el dato invalido.', 1;
    END TRY
    BEGIN CATCH
        IF ERROR_NUMBER() NOT IN (547)
            THROW;
        PRINT 'OK 4: CHECK sexo minuscula';
    END CATCH;
    BEGIN TRY
        UPDATE dbo.Beneficiario SET Nombres = '   ' WHERE Id = @BeneficiarioId;
        THROW 51000, 'Fallo: CHECK nombres espacios no rechazo el dato invalido.', 1;
    END TRY
    BEGIN CATCH
        IF ERROR_NUMBER() NOT IN (547)
            THROW;
        PRINT 'OK 5: CHECK nombres espacios';
    END CATCH;
    BEGIN TRY
        UPDATE dbo.Beneficiario SET Apellidos = '   ' WHERE Id = @BeneficiarioId;
        THROW 51000, 'Fallo: CHECK apellidos espacios no rechazo el dato invalido.', 1;
    END TRY
    BEGIN CATCH
        IF ERROR_NUMBER() NOT IN (547)
            THROW;
        PRINT 'OK 6: CHECK apellidos espacios';
    END CATCH;
    BEGIN TRY
        UPDATE dbo.Beneficiario SET NumeroDocumento = '   ' WHERE Id = @BeneficiarioId;
        THROW 51000, 'Fallo: CHECK numero documento espacios no rechazo el dato invalido.', 1;
    END TRY
    BEGIN CATCH
        IF ERROR_NUMBER() NOT IN (547)
            THROW;
        PRINT 'OK 7: CHECK numero documento espacios';
    END CATCH;
    BEGIN TRY
        UPDATE dbo.DocumentoIdentidad SET Longitud = 0 WHERE Id = @DocumentoId;
        THROW 51000, 'Fallo: CHECK longitud minima no rechazo el dato invalido.', 1;
    END TRY
    BEGIN CATCH
        IF ERROR_NUMBER() NOT IN (547)
            THROW;
        PRINT 'OK 8: CHECK longitud minima';
    END CATCH;
    BEGIN TRY
        UPDATE dbo.DocumentoIdentidad SET Longitud = 21 WHERE Id = @DocumentoId;
        THROW 51000, 'Fallo: CHECK longitud maxima no rechazo el dato invalido.', 1;
    END TRY
    BEGIN CATCH
        IF ERROR_NUMBER() NOT IN (547)
            THROW;
        PRINT 'OK 9: CHECK longitud maxima';
    END CATCH;
    BEGIN TRY
        UPDATE dbo.Beneficiario SET Nombres = NULL WHERE Id = @BeneficiarioId;
        THROW 51000, 'Fallo: NOT NULL nombres no rechazo el dato invalido.', 1;
    END TRY
    BEGIN CATCH
        IF ERROR_NUMBER() NOT IN (515)
            THROW;
        PRINT 'OK 10: NOT NULL nombres';
    END CATCH;
    BEGIN TRY
        UPDATE dbo.Beneficiario SET FechaNacimiento = NULL WHERE Id = @BeneficiarioId;
        THROW 51000, 'Fallo: NOT NULL fecha no rechazo el dato invalido.', 1;
    END TRY
    BEGIN CATCH
        IF ERROR_NUMBER() NOT IN (515)
            THROW;
        PRINT 'OK 11: NOT NULL fecha';
    END CATCH;
    BEGIN TRY
        UPDATE dbo.Beneficiario SET Nombres = REPLICATE('A', 101) WHERE Id = @BeneficiarioId;
        THROW 51000, 'Fallo: Longitud varchar nombres no rechazo el dato invalido.', 1;
    END TRY
    BEGIN CATCH
        IF ERROR_NUMBER() NOT IN (8152, 2628)
            THROW;
        PRINT 'OK 12: Longitud varchar nombres';
    END CATCH;
    BEGIN TRY
        UPDATE dbo.Beneficiario SET NumeroDocumento = REPLICATE('1', 21) WHERE Id = @BeneficiarioId;
        THROW 51000, 'Fallo: Longitud varchar documento no rechazo el dato invalido.', 1;
    END TRY
    BEGIN CATCH
        IF ERROR_NUMBER() NOT IN (8152, 2628)
            THROW;
        PRINT 'OK 13: Longitud varchar documento';
    END CATCH;
    BEGIN TRY
        INSERT INTO dbo.DocumentoIdentidad (Nombre, Abreviatura, Pais, Longitud, SoloNumeros, Activo) VALUES ('Duplicado', 'TSQLTEST', 'Pruebas SQL', 8, 1, 1);
        THROW 51000, 'Fallo: UNIQUE catalogo pais y abreviatura no rechazo el dato invalido.', 1;
    END TRY
    BEGIN CATCH
        IF ERROR_NUMBER() NOT IN (2601, 2627)
            THROW;
        PRINT 'OK 14: UNIQUE catalogo pais y abreviatura';
    END CATCH;
    BEGIN TRY
        UPDATE dbo.DocumentoIdentidad SET Nombre = '   ' WHERE Id = @DocumentoId;
        THROW 51000, 'Fallo: CHECK nombre de tipo vacio no rechazo el dato invalido.', 1;
    END TRY
    BEGIN CATCH
        IF ERROR_NUMBER() NOT IN (547)
            THROW;
        PRINT 'OK 15: CHECK nombre de tipo vacio';
    END CATCH;
    ROLLBACK TRANSACTION;
    PRINT '15 restricciones verificadas; transaccion revertida.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO
