using System.Data;
using Dapper;

namespace SmartParking.TerminalApi.Data.Repositories;

public class AuditRepository : IAuditRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public AuditRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task LogAsync(string action, string entityType, string entityId, string performedBy, string? details = null, IDbTransaction? transaction = null)
    {
        const string sql = @"
            INSERT INTO [dbo].[AuditLogs] ([Action], EntityType, EntityId, PerformedBy, Details, CreatedAt)
            VALUES (@Action, @EntityType, @EntityId, @PerformedBy, @Details, GETUTCDATE())";

        var parameters = new { Action = action, EntityType = entityType, EntityId = entityId, PerformedBy = performedBy, Details = details };

        if (transaction != null)
        {
            await transaction.Connection!.ExecuteAsync(sql, parameters, transaction);
        }
        else
        {
            using var connection = _connectionFactory.CreateConnection();
            await connection.ExecuteAsync(sql, parameters);
        }
    }
}
