using Beneficiarios.Api.DTOs;

namespace Beneficiarios.Api.Interfaces;

public interface IBeneficiarioService
{
    Task<IEnumerable<BeneficiarioResponse>> ListarAsync(CancellationToken cancellationToken);
    Task<BeneficiarioResponse> ObtenerPorIdAsync(int id, CancellationToken cancellationToken);
    Task<BeneficiarioResponse> CrearAsync(BeneficiarioRequest request, CancellationToken cancellationToken);
    Task<BeneficiarioResponse> ActualizarAsync(int id, BeneficiarioRequest request, CancellationToken cancellationToken);
    Task EliminarAsync(int id, CancellationToken cancellationToken);
}
