using FluentValidation;

namespace Accounting.Application.Commands.FinancialYear;

public class DeleteFinancialYearCommandValidator : AbstractValidator<DeleteFinancialYearCommand>
{
    public DeleteFinancialYearCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithMessage("Id is required.");
    }
}
