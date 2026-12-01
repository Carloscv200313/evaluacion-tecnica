using System.ComponentModel.DataAnnotations;

namespace Beneficiarios.Api.DTOs;

public sealed record BeneficiarioRequest
{
    [Required(ErrorMessage = "Los nombres son obligatorios.")]
    [StringLength(100, ErrorMessage = "Los nombres admiten hasta 100 caracteres.")]
    public string Nombres { get; init; } = "";

    [Required(ErrorMessage = "Los apellidos son obligatorios.")]
    [StringLength(100, ErrorMessage = "Los apellidos admiten hasta 100 caracteres.")]
    public string Apellidos { get; init; } = "";

    [Range(1, int.MaxValue, ErrorMessage = "Selecciona un tipo de documento.")]
    public int DocumentoIdentidadId { get; init; }

    [Required(ErrorMessage = "El número de documento es obligatorio.")]
    [StringLength(20, ErrorMessage = "El documento admite hasta 20 caracteres.")]
    public string NumeroDocumento { get; init; } = "";

    [Required(ErrorMessage = "La fecha de nacimiento es obligatoria.")]
    public DateOnly? FechaNacimiento { get; init; }

    [Required(ErrorMessage = "El sexo es obligatorio.")]
    [RegularExpression("^[MF]$", ErrorMessage = "Selecciona Masculino o Femenino.")]
    public string Sexo { get; init; } = "";
}
