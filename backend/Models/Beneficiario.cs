namespace Beneficiarios.Api.Models;

public sealed class Beneficiario
{
    public int Id { get; set; }
    public string Nombres { get; set; } = "";
    public string Apellidos { get; set; } = "";
    public int DocumentoIdentidadId { get; set; }
    public string NumeroDocumento { get; set; } = "";
    public DateTime FechaNacimiento { get; set; }
    public string Sexo { get; set; } = "";
    public string DocumentoNombre { get; set; } = "";
    public string DocumentoAbreviatura { get; set; } = "";
    public string Pais { get; set; } = "";
}
