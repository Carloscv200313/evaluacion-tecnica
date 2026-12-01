using System.ComponentModel.DataAnnotations;
using Beneficiarios.Api.DTOs;
using Beneficiarios.Api.Exceptions;
using Beneficiarios.Api.Interfaces;

namespace Beneficiarios.Api.Services;

public sealed class BeneficiarioService(
    IBeneficiarioRepository repository,
    IDocumentoIdentidadRepository documentoRepository,
    TimeProvider timeProvider) : IBeneficiarioService
{
    public async Task<IEnumerable<BeneficiarioResponse>> ListarAsync(CancellationToken cancellationToken) =>
        (await repository.ListarAsync(cancellationToken)).Select(BeneficiarioResponse.FromModel);

    public async Task<BeneficiarioResponse> ObtenerPorIdAsync(int id, CancellationToken cancellationToken) =>
        BeneficiarioResponse.FromModel(await repository.ObtenerPorIdAsync(id, cancellationToken) ?? throw new NotFoundException());

    public async Task<BeneficiarioResponse> CrearAsync(BeneficiarioRequest request, CancellationToken cancellationToken)
    {
        await ValidarAsync(request, cancellationToken);
        return BeneficiarioResponse.FromModel(await repository.CrearAsync(Normalizar(request), cancellationToken));
    }

    public async Task<BeneficiarioResponse> ActualizarAsync(int id, BeneficiarioRequest request, CancellationToken cancellationToken)
    {
        _ = await repository.ObtenerPorIdAsync(id, cancellationToken) ?? throw new NotFoundException();
        await ValidarAsync(request, cancellationToken);
        return BeneficiarioResponse.FromModel(await repository.ActualizarAsync(id, Normalizar(request), cancellationToken)
            ?? throw new NotFoundException());
    }

    public async Task EliminarAsync(int id, CancellationToken cancellationToken)
    {
        if (!await repository.EliminarAsync(id, cancellationToken))
            throw new NotFoundException();
    }

    private async Task ValidarAsync(BeneficiarioRequest request, CancellationToken cancellationToken)
    {
        var validationResults = new List<ValidationResult>();
        Validator.TryValidateObject(request, new ValidationContext(request), validationResults, true);
        var errors = validationResults
            .SelectMany(result => result.MemberNames.Select(member => (member, result.ErrorMessage!)))
            .GroupBy(item => item.member)
            .ToDictionary(group => group.Key, group => group.Select(item => item.Item2).ToArray());

        var today = DateOnly.FromDateTime(timeProvider.GetLocalNow().DateTime);
        if (request.FechaNacimiento > today)
            errors[nameof(request.FechaNacimiento)] = ["La fecha de nacimiento no puede ser futura."];

        if (request.DocumentoIdentidadId > 0)
        {
            var documento = await documentoRepository.ObtenerPorIdAsync(request.DocumentoIdentidadId, cancellationToken);
            if (documento is null || !documento.Activo)
                errors[nameof(request.DocumentoIdentidadId)] = ["Selecciona un tipo de documento existente y activo."];
            else if (!string.IsNullOrWhiteSpace(request.NumeroDocumento))
            {
                if (request.NumeroDocumento.Length != documento.Longitud)
                    errors[nameof(request.NumeroDocumento)] = [$"El documento requiere exactamente {documento.Longitud} caracteres."];
                else if (documento.SoloNumeros && request.NumeroDocumento.Any(character => character < '0' || character > '9'))
                    errors[nameof(request.NumeroDocumento)] = ["El documento solo admite dígitos del 0 al 9."];
            }
        }

        if (errors.Count > 0)
            throw new BusinessValidationException(errors);
    }

    private static BeneficiarioRequest Normalizar(BeneficiarioRequest request) => request with
    {
        Nombres = request.Nombres.Trim(),
        Apellidos = request.Apellidos.Trim()
    };
}
