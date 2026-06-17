using Dapper;
using SmartParking.TerminalApi.Models.Entities;

namespace SmartParking.TerminalApi.Data.Repositories;

public class RateRepository : IRateRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public RateRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<RateConfiguration?> GetActiveRateAsync()
    {
        using var connection = _connectionFactory.CreateConnection();

        // Uses the stored procedure sp_GetActiveRateConfiguration
        return await connection.QueryFirstOrDefaultAsync<RateConfiguration>(
            "sp_GetActiveRateConfiguration",
            commandType: System.Data.CommandType.StoredProcedure);
    }
}
