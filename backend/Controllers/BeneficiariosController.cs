using Beneficiarios.Api.DTOs;
using Beneficiarios.Api.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Beneficiarios.Api.Controllers;

[ApiController]
[Route("api/beneficiarios")]
public sealed class BeneficiariosController(IBeneficiarioService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<BeneficiarioResponse>>> Listar(CancellationToken cancellationToken) =>
        Ok(await service.ListarAsync(cancellationToken));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<BeneficiarioResponse>> ObtenerPorId(int id, CancellationToken cancellationToken) =>
        Ok(await service.ObtenerPorIdAsync(id, cancellationToken));

    [HttpPost]
    public async Task<ActionResult<BeneficiarioResponse>> Crear(BeneficiarioRequest request, CancellationToken cancellationToken)
    {
        var beneficiario = await service.CrearAsync(request, cancellationToken);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = beneficiario.Id }, beneficiario);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<BeneficiarioResponse>> Actualizar(int id, BeneficiarioRequest request, CancellationToken cancellationToken) =>
        Ok(await service.ActualizarAsync(id, request, cancellationToken));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id, CancellationToken cancellationToken)
    {
        await service.EliminarAsync(id, cancellationToken);
        return NoContent();
    }
}
