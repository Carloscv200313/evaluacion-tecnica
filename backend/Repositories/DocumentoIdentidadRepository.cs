using System.Data;
using Beneficiarios.Api.Data;
using Beneficiarios.Api.Interfaces;
using Beneficiarios.Api.Models;
using Dapper;

namespace Beneficiarios.Api.Repositories;

public sealed class DocumentoIdentidadRepository(SqlConnectionFactory connectionFactory) : IDocumentoIdentidadRepository
{
    public async Task<IEnumerable<DocumentoIdentidad>> ListarActivosAsync(CancellationToken cancellationToken)
    {
        await using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        return await connection.QueryAsync<DocumentoIdentidad>(new CommandDefinition(
            "dbo.sp_DocumentoIdentidad_ListarActivos", commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken));
    }

    public async Task<DocumentoIdentidad?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken)
    {
        await using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        return await connection.QuerySingleOrDefaultAsync<DocumentoIdentidad>(new CommandDefinition(
            "dbo.sp_DocumentoIdentidad_ObtenerPorId", new { Id = id },
            commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken));
    }
}
