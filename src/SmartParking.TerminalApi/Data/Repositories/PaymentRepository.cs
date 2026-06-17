using System.Data;
using Dapper;
using SmartParking.TerminalApi.Models.Entities;

namespace SmartParking.TerminalApi.Data.Repositories;

public class PaymentRepository : IPaymentRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public PaymentRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<Payment?> GetPaidBySessionIdAsync(string sessionId)
    {
        using var connection = _connectionFactory.CreateConnection();
        const string sql = @"
            SELECT TransactionId, SessionId, CardId, Amount, ModeOfPayment, [Status], PaidAt, CreatedAt
            FROM [dbo].[Payments]
            WHERE SessionId = @SessionId AND [Status] = 'Paid'
            ORDER BY PaidAt DESC";

        return await connection.QueryFirstOrDefaultAsync<Payment>(sql, new { SessionId = sessionId });
    }

    public async Task CreateAsync(Payment payment, IDbTransaction? transaction = null)
    {
        const string sql = @"
            INSERT INTO [dbo].[Payments] 
                (TransactionId, SessionId, CardId, Amount, ModeOfPayment, [Status], PaidAt, CreatedAt)
            VALUES 
                (@TransactionId, @SessionId, @CardId, @Amount, @ModeOfPayment, @Status, @PaidAt, GETUTCDATE())";

        if (transaction != null)
        {
            await transaction.Connection!.ExecuteAsync(sql, new
            {
                payment.TransactionId,
                payment.SessionId,
                payment.CardId,
                payment.Amount,
                payment.ModeOfPayment,
                payment.Status,
                payment.PaidAt
            }, transaction);
        }
        else
        {
            using var connection = _connectionFactory.CreateConnection();
            await connection.ExecuteAsync(sql, new
            {
                payment.TransactionId,
                payment.SessionId,
                payment.CardId,
                payment.Amount,
                payment.ModeOfPayment,
                payment.Status,
                payment.PaidAt
            });
        }
    }

    public async Task<(List<Payment> Payments, int TotalCount)> GetByCardIdPagedAsync(string cardId, int page, int pageSize)
    {
        using var connection = _connectionFactory.CreateConnection();

        const string countSql = @"
            SELECT COUNT(*) FROM [dbo].[Payments] WHERE CardId = @CardId AND [Status] = 'Paid'";

        const string dataSql = @"
            SELECT TransactionId, SessionId, CardId, Amount, ModeOfPayment, [Status], PaidAt, CreatedAt
            FROM [dbo].[Payments]
            WHERE CardId = @CardId AND [Status] = 'Paid'
            ORDER BY CreatedAt DESC
            OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";

        var totalCount = await connection.QueryFirstAsync<int>(countSql, new { CardId = cardId });
        var offset = (page - 1) * pageSize;
        var payments = (await connection.QueryAsync<Payment>(dataSql, new { CardId = cardId, Offset = offset, PageSize = pageSize })).ToList();

        return (payments, totalCount);
    }
}
