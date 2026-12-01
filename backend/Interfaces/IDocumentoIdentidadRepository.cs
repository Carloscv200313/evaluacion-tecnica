using Beneficiarios.Api.Models;

namespace Beneficiarios.Api.Interfaces;

public interface IDocumentoIdentidadRepository
{
    Task<IEnumerable<DocumentoIdentidad>> ListarActivosAsync(CancellationToken cancellationToken);
    Task<DocumentoIdentidad?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken);
}
