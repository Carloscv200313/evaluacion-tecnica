using Beneficiarios.Api.Models;

namespace Beneficiarios.Api.Interfaces;

public interface IDocumentoIdentidadService
{
    Task<IEnumerable<DocumentoIdentidad>> ListarActivosAsync(CancellationToken cancellationToken);
}
