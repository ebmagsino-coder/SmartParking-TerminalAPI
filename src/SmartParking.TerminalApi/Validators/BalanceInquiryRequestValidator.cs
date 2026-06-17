using FluentValidation;
using SmartParking.TerminalApi.Models.Requests;

namespace SmartParking.TerminalApi.Validators;

public class BalanceInquiryRequestValidator : AbstractValidator<BalanceInquiryRequest>
{
    public BalanceInquiryRequestValidator()
    {
        RuleFor(x => x.CardId)
            .NotEmpty().WithMessage("CardId is required.")
            .MaximumLength(20).WithMessage("CardId must not exceed 20 characters.");
    }
}
