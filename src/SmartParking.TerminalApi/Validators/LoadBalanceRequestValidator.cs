using FluentValidation;
using SmartParking.TerminalApi.Models.Requests;

namespace SmartParking.TerminalApi.Validators;

public class LoadBalanceRequestValidator : AbstractValidator<LoadBalanceRequest>
{
    public LoadBalanceRequestValidator()
    {
        RuleFor(x => x.CardId)
            .NotEmpty().WithMessage("CardId is required.")
            .MaximumLength(20).WithMessage("CardId must not exceed 20 characters.");

        RuleFor(x => x.Amount)
            .GreaterThanOrEqualTo(100m).WithMessage("Minimum load amount is ₱100.");

        RuleFor(x => x.ModeOfPayment)
            .NotEmpty().WithMessage("ModeOfPayment is required.")
            .Equal("CASH").WithMessage("ModeOfPayment must be CASH.");
    }
}
