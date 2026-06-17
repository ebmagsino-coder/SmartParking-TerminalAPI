using System.Data;
using Dapper;
using SmartParking.TerminalApi.Models.Entities;

namespace SmartParking.TerminalApi.Data.Repositories;

public class SessionRepository : ISessionRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public SessionRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<ParkingSession?> GetByIdAsync(string sessionId)
    {
        using var connection = _connectionFactory.CreateConnection();
        const string sql = @"
            SELECT SessionId, CardId, EntryDate, EntryTime, EntryDateTime,
                   ExitDate, ExitTime, ExitDateTime, DurationMinutes, FeeAmount,
                   [Status], ModeOfPayment, PaymentStatus, PaidAt, GracePeriodExpiry,
                   RowVersion, CreatedAt, UpdatedAt
            FROM [dbo].[ParkingSessions]
            WHERE SessionId = @SessionId";

        return await connection.QueryFirstOrDefaultAsync<ParkingSession>(sql, new { SessionId = sessionId });
    }

    public async Task<ParkingSession?> GetActiveByCardIdAsync(string cardId)
    {
        using var connection = _connectionFactory.CreateConnection();
        const string sql = @"
            SELECT SessionId, CardId, EntryDate, EntryTime, EntryDateTime,
                   ExitDate, ExitTime, ExitDateTime, DurationMinutes, FeeAmount,
                   [Status], ModeOfPayment, PaymentStatus, PaidAt, GracePeriodExpiry,
                   RowVersion, CreatedAt, UpdatedAt
            FROM [dbo].[ParkingSessions]
            WHERE CardId = @CardId AND [Status] = 'Active'";

        return await connection.QueryFirstOrDefaultAsync<ParkingSession>(sql, new { CardId = cardId });
    }

    public async Task CreateAsync(ParkingSession session)
    {
        using var connection = _connectionFactory.CreateConnection();
        const string sql = @"
            INSERT INTO [dbo].[ParkingSessions] 
                (SessionId, CardId, EntryDate, EntryTime, EntryDateTime, [Status], PaymentStatus, CreatedAt)
            VALUES 
                (@SessionId, @CardId, @EntryDate, @EntryTime, @EntryDateTime, @Status, @PaymentStatus, GETUTCDATE())";

        await connection.ExecuteAsync(sql, new
        {
            session.SessionId,
            session.CardId,
            session.EntryDate,
            session.EntryTime,
            session.EntryDateTime,
            session.Status,
            session.PaymentStatus
        });
    }

    public async Task UpdateExitAsync(ParkingSession session, IDbTransaction? transaction = null)
    {
        const string sql = @"
            UPDATE [dbo].[ParkingSessions]
            SET ExitDate = @ExitDate,
                ExitTime = @ExitTime,
                ExitDateTime = @ExitDateTime,
                DurationMinutes = @DurationMinutes,
                FeeAmount = @FeeAmount,
                UpdatedAt = GETUTCDATE()
            WHERE SessionId = @SessionId AND RowVersion = @RowVersion";

        if (transaction != null)
        {
            var rowsAffected = await transaction.Connection!.ExecuteAsync(sql, new
            {
                session.SessionId,
                session.ExitDate,
                session.ExitTime,
                session.ExitDateTime,
                session.DurationMinutes,
                session.FeeAmount,
                session.RowVersion
            }, transaction);

            if (rowsAffected == 0)
                throw new InvalidOperationException("Concurrency conflict: session was modified by another process.");
        }
        else
        {
            using var connection = _connectionFactory.CreateConnection();
            var rowsAffected = await connection.ExecuteAsync(sql, new
            {
                session.SessionId,
                session.ExitDate,
                session.ExitTime,
                session.ExitDateTime,
                session.DurationMinutes,
                session.FeeAmount,
                session.RowVersion
            });

            if (rowsAffected == 0)
                throw new InvalidOperationException("Concurrency conflict: session was modified by another process.");
        }
    }

    public async Task CompleteSessionAsync(string sessionId, string modeOfPayment, IDbTransaction? transaction = null)
    {
        const string sql = @"
            UPDATE [dbo].[ParkingSessions]
            SET [Status] = 'Completed',
                PaymentStatus = 'Paid',
                ModeOfPayment = @ModeOfPayment,
                PaidAt = GETUTCDATE(),
                UpdatedAt = GETUTCDATE()
            WHERE SessionId = @SessionId";

        if (transaction != null)
        {
            await transaction.Connection!.ExecuteAsync(sql, new { SessionId = sessionId, ModeOfPayment = modeOfPayment }, transaction);
        }
        else
        {
            using var connection = _connectionFactory.CreateConnection();
            await connection.ExecuteAsync(sql, new { SessionId = sessionId, ModeOfPayment = modeOfPayment });
        }
    }
}
