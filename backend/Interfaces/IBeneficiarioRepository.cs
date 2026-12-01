using Beneficiarios.Api.DTOs;
using Beneficiarios.Api.Models;

namespace Beneficiarios.Api.Interfaces;

public interface IBeneficiarioRepository
{
    Task<IEnumerable<Beneficiario>> ListarAsync(CancellationToken cancellationToken);
    Task<Beneficiario?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken);
    Task<Beneficiario> CrearAsync(BeneficiarioRequest request, CancellationToken cancellationToken);
    Task<Beneficiario?> ActualizarAsync(int id, BeneficiarioRequest request, CancellationToken cancellationToken);
    Task<bool> EliminarAsync(int id, CancellationToken cancellationToken);
}
