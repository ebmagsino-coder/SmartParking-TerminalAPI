using FluentValidation;
using SmartParking.TerminalApi.Models.Requests;

namespace SmartParking.TerminalApi.Validators;

public class ExitRequestValidator : AbstractValidator<ExitRequest>
{
    public ExitRequestValidator()
    {
        RuleFor(x => x.CardId)
            .NotEmpty().WithMessage("CardId is required.")
            .MaximumLength(20).WithMessage("CardId must not exceed 20 characters.");

        RuleFor(x => x.SessionId)
            .NotEmpty().WithMessage("SessionId is required.")
            .MaximumLength(16).WithMessage("SessionId must not exceed 16 characters.");

        RuleFor(x => x.ExitDate)
            .NotEmpty().WithMessage("ExitDate is required.")
            .Matches(@"^\d{2}/\d{2}/\d{4}$").WithMessage("ExitDate must be in MM/DD/YYYY format.");

        RuleFor(x => x.ExitTime)
            .NotEmpty().WithMessage("ExitTime is required.")
            .Matches(@"^\d{2}:\d{2}:\d{2}$").WithMessage("ExitTime must be in HH:mm:ss format.");

        RuleFor(x => x.ModeOfPayment)
            .NotEmpty().WithMessage("ModeOfPayment is required.")
            .Must(x => x == "CASH" || x == "PREPAID")
            .WithMessage("ModeOfPayment must be CASH or PREPAID.");
    }
}
