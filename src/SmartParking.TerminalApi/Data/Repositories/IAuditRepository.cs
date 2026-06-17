using System.Data;

namespace SmartParking.TerminalApi.Data.Repositories;

public interface IAuditRepository
{
    Task LogAsync(string action, string entityType, string entityId, string performedBy, string? details = null, IDbTransaction? transaction = null);
}
