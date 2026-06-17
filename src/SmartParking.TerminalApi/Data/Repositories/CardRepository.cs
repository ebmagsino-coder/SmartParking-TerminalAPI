using System.Data;
using Dapper;
using SmartParking.TerminalApi.Models.Entities;

namespace SmartParking.TerminalApi.Data.Repositories;

public class CardRepository : ICardRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public CardRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<Card?> GetByCardIdAsync(string cardId)
    {
        using var connection = _connectionFactory.CreateConnection();
        const string sql = @"
            SELECT CardId, CardType, [Status], IssuedDate, LinkedUserId, 
                   LinkedAt, Balance, CreatedAt, UpdatedAt
            FROM [dbo].[Cards]
            WHERE CardId = @CardId";

        return await connection.QueryFirstOrDefaultAsync<Card>(sql, new { CardId = cardId });
    }

    public async Task<decimal> GetBalanceAsync(string cardId)
    {
        using var connection = _connectionFactory.CreateConnection();
        const string sql = "SELECT Balance FROM [dbo].[Cards] WHERE CardId = @CardId";

        return await connection.QueryFirstOrDefaultAsync<decimal>(sql, new { CardId = cardId });
    }

    public async Task UpdateBalanceAsync(string cardId, decimal newBalance, IDbTransaction? transaction = null)
    {
        if (transaction != null)
        {
            const string sql = @"
                UPDATE [dbo].[Cards] 
                SET Balance = @NewBalance, UpdatedAt = GETUTCDATE()
                WHERE CardId = @CardId";

            await transaction.Connection!.ExecuteAsync(sql, new { CardId = cardId, NewBalance = newBalance }, transaction);
        }
        else
        {
            using var connection = _connectionFactory.CreateConnection();
            const string sql = @"
                UPDATE [dbo].[Cards] 
                SET Balance = @NewBalance, UpdatedAt = GETUTCDATE()
                WHERE CardId = @CardId";

            await connection.ExecuteAsync(sql, new { CardId = cardId, NewBalance = newBalance });
        }
    }
}
