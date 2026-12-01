using Beneficiarios.Api.Models;

namespace Beneficiarios.Api.DTOs;

public sealed record BeneficiarioResponse(
    int Id, string Nombres, string Apellidos, int DocumentoIdentidadId,
    string NumeroDocumento, DateOnly FechaNacimiento, string Sexo,
    string DocumentoNombre, string DocumentoAbreviatura, string Pais)
{
    public static BeneficiarioResponse FromModel(Beneficiario beneficiario) => new(
        beneficiario.Id, beneficiario.Nombres, beneficiario.Apellidos,
        beneficiario.DocumentoIdentidadId, beneficiario.NumeroDocumento,
        DateOnly.FromDateTime(beneficiario.FechaNacimiento), beneficiario.Sexo,
        beneficiario.DocumentoNombre, beneficiario.DocumentoAbreviatura, beneficiario.Pais);
}
