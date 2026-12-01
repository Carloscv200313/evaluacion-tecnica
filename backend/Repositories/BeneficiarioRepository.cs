using System.Data;
using Beneficiarios.Api.Data;
using Beneficiarios.Api.DTOs;
using Beneficiarios.Api.Interfaces;
using Beneficiarios.Api.Models;
using Dapper;

namespace Beneficiarios.Api.Repositories;

public sealed class BeneficiarioRepository(SqlConnectionFactory connectionFactory) : IBeneficiarioRepository
{
    public async Task<IEnumerable<Beneficiario>> ListarAsync(CancellationToken cancellationToken)
    {
        await using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        return await connection.QueryAsync<Beneficiario>(Command("dbo.sp_Beneficiario_Listar", null, cancellationToken));
    }

    public async Task<Beneficiario?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken)
    {
        await using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        return await connection.QuerySingleOrDefaultAsync<Beneficiario>(Command(
            "dbo.sp_Beneficiario_ObtenerPorId", new { Id = id }, cancellationToken));
    }

    public async Task<Beneficiario> CrearAsync(BeneficiarioRequest request, CancellationToken cancellationToken)
    {
        await using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        return await connection.QuerySingleAsync<Beneficiario>(Command(
            "dbo.sp_Beneficiario_Crear", Parameters(request), cancellationToken));
    }

    public async Task<Beneficiario?> ActualizarAsync(int id, BeneficiarioRequest request, CancellationToken cancellationToken)
    {
        await using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        var parameters = Parameters(request);
        parameters.Add("Id", id, DbType.Int32);
        return await connection.QuerySingleOrDefaultAsync<Beneficiario>(Command(
            "dbo.sp_Beneficiario_Actualizar", parameters, cancellationToken));
    }

    public async Task<bool> EliminarAsync(int id, CancellationToken cancellationToken)
    {
        await using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        return await connection.QuerySingleAsync<int>(Command(
            "dbo.sp_Beneficiario_Eliminar", new { Id = id }, cancellationToken)) > 0;
    }

    private static CommandDefinition Command(string procedure, object? parameters, CancellationToken cancellationToken) =>
        new(procedure, parameters, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

    private static DynamicParameters Parameters(BeneficiarioRequest request)
    {
        var parameters = new DynamicParameters();
        parameters.Add("Nombres", request.Nombres, DbType.AnsiString, size: 100);
        parameters.Add("Apellidos", request.Apellidos, DbType.AnsiString, size: 100);
        parameters.Add("DocumentoIdentidadId", request.DocumentoIdentidadId, DbType.Int32);
        parameters.Add("NumeroDocumento", request.NumeroDocumento, DbType.AnsiString, size: 20);
        parameters.Add("FechaNacimiento", request.FechaNacimiento!.Value.ToDateTime(TimeOnly.MinValue), DbType.Date);
        parameters.Add("Sexo", request.Sexo, DbType.AnsiStringFixedLength, size: 1);
        return parameters;
    }
}
