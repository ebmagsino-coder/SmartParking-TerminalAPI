using FluentValidation;
using SmartParking.TerminalApi.Models.Requests;

namespace SmartParking.TerminalApi.Validators;

public class TransactionHistoryRequestValidator : AbstractValidator<TransactionHistoryRequest>
{
    public TransactionHistoryRequestValidator()
    {
        RuleFor(x => x.CardId)
            .NotEmpty().WithMessage("CardId is required.")
            .MaximumLength(20).WithMessage("CardId must not exceed 20 characters.");

        RuleFor(x => x.Page)
            .GreaterThanOrEqualTo(1).WithMessage("Page must be at least 1.");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 50).WithMessage("PageSize must be between 1 and 50.");
    }
}
