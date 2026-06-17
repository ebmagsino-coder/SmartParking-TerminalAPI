using SmartParking.TerminalApi.Models.Entities;

namespace SmartParking.TerminalApi.Data.Repositories;

public interface ICardRepository
{
    Task<Card?> GetByCardIdAsync(string cardId);
    Task<decimal> GetBalanceAsync(string cardId);
    Task UpdateBalanceAsync(string cardId, decimal newBalance, System.Data.IDbTransaction? transaction = null);
}
