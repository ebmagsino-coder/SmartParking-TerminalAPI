using FluentValidation;
using SmartParking.TerminalApi.Models.Requests;

namespace SmartParking.TerminalApi.Validators;

public class EntryRequestValidator : AbstractValidator<EntryRequest>
{
    public EntryRequestValidator()
    {
        RuleFor(x => x.CardId)
            .NotEmpty().WithMessage("CardId is required.")
            .MaximumLength(20).WithMessage("CardId must not exceed 20 characters.");

        RuleFor(x => x.SessionId)
            .NotEmpty().WithMessage("SessionId is required.")
            .MaximumLength(16).WithMessage("SessionId must not exceed 16 characters.");

        RuleFor(x => x.EntryDate)
            .NotEmpty().WithMessage("EntryDate is required.")
            .Matches(@"^\d{2}/\d{2}/\d{4}$").WithMessage("EntryDate must be in MM/DD/YYYY format.");

        RuleFor(x => x.EntryTime)
            .NotEmpty().WithMessage("EntryTime is required.")
            .Matches(@"^\d{2}:\d{2}:\d{2}$").WithMessage("EntryTime must be in HH:mm:ss format.");
    }
}
