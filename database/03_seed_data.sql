USE BeneficiariosDB;
GO
INSERT INTO dbo.DocumentoIdentidad (Nombre, Abreviatura, Pais, Longitud, SoloNumeros, Activo)
SELECT datos.Nombre, datos.Abreviatura, datos.Pais, datos.Longitud, datos.SoloNumeros, datos.Activo
FROM (VALUES
    ('Documento Nacional de Identidad', 'DNI', 'Perú', 8, 1, 1),
    ('Cédula de identidad', 'CI', 'Ecuador', 10, 1, 1),
    ('Pasaporte de demostración', 'PAS', 'Perú', 9, 0, 1),
    ('Pasaporte de demostración', 'PAS', 'Ecuador', 9, 0, 1),
    ('Documento histórico de demostración', 'HIST', 'Perú', 8, 1, 0)
) datos(Nombre, Abreviatura, Pais, Longitud, SoloNumeros, Activo)
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.DocumentoIdentidad existente
    WHERE existente.Pais = datos.Pais AND existente.Abreviatura = datos.Abreviatura
);
GO
