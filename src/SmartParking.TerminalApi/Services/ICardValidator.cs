using SmartParking.TerminalApi.Models.Entities;

namespace SmartParking.TerminalApi.Services;

public interface ICardValidator
{
    Task<(bool IsValid, Card? Card, string? ErrorCode, string? ErrorMessage)> ValidateCardAsync(string cardId);
}
