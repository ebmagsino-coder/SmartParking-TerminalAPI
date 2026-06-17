using System.Data;
using SmartParking.TerminalApi.Models.Entities;

namespace SmartParking.TerminalApi.Data.Repositories;

public interface IPaymentRepository
{
    Task<Payment?> GetPaidBySessionIdAsync(string sessionId);
    Task CreateAsync(Payment payment, IDbTransaction? transaction = null);
    Task<(List<Payment> Payments, int TotalCount)> GetByCardIdPagedAsync(string cardId, int page, int pageSize);
}
