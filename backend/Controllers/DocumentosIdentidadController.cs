using Beneficiarios.Api.Interfaces;
using Beneficiarios.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace Beneficiarios.Api.Controllers;

[ApiController]
[Route("api/documentos-identidad")]
public sealed class DocumentosIdentidadController(IDocumentoIdentidadService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<DocumentoIdentidad>>> ListarActivos(CancellationToken cancellationToken) =>
        Ok(await service.ListarActivosAsync(cancellationToken));
}
