using Beneficiarios.Api.Interfaces;
using Beneficiarios.Api.Models;

namespace Beneficiarios.Api.Services;

public sealed class DocumentoIdentidadService(IDocumentoIdentidadRepository repository) : IDocumentoIdentidadService
{
    public Task<IEnumerable<DocumentoIdentidad>> ListarActivosAsync(CancellationToken cancellationToken) =>
        repository.ListarActivosAsync(cancellationToken);
}
