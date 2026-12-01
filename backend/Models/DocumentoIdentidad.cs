namespace Beneficiarios.Api.Models;

public sealed class DocumentoIdentidad
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string Abreviatura { get; set; } = "";
    public string Pais { get; set; } = "";
    public int Longitud { get; set; }
    public bool SoloNumeros { get; set; }
    public bool Activo { get; set; }
}
