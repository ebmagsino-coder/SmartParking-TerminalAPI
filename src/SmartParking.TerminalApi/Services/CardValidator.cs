using SmartParking.TerminalApi.Data.Repositories;
using SmartParking.TerminalApi.Models.Entities;

namespace SmartParking.TerminalApi.Services;

public class CardValidator : ICardValidator
{
    private readonly ICardRepository _cardRepository;

    public CardValidator(ICardRepository cardRepository)
    {
        _cardRepository = cardRepository;
    }

    public async Task<(bool IsValid, Card? Card, string? ErrorCode, string? ErrorMessage)> ValidateCardAsync(string cardId)
    {
        var card = await _cardRepository.GetByCardIdAsync(cardId);

        if (card == null)
            return (false, null, "INVALID_CARD", "Card is not valid or inactive.");

        if (card.Status != "Active")
            return (false, card, "INVALID_CARD", "Card is not valid or inactive.");

        return (true, card, null, null);
    }
}
