using System.Data;
using SmartParking.TerminalApi.Models.Entities;

namespace SmartParking.TerminalApi.Data.Repositories;

public interface ISessionRepository
{
    Task<ParkingSession?> GetByIdAsync(string sessionId);
    Task<ParkingSession?> GetActiveByCardIdAsync(string cardId);
    Task CreateAsync(ParkingSession session);
    Task UpdateExitAsync(ParkingSession session, IDbTransaction? transaction = null);
    Task CompleteSessionAsync(string sessionId, string modeOfPayment, IDbTransaction? transaction = null);
}
