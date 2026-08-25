using FluentValidation;

namespace Accounting.Application.Queries.TransactionHead;

public class GetTransactionHeadsQueryValidator : AbstractValidator<GetTransactionHeadsQuery>
{
    public GetTransactionHeadsQueryValidator()
    {
        RuleFor(x => x.PageIndex).GreaterThanOrEqualTo(0);
        RuleFor(x => x.PageSize).GreaterThan(0);
    }
}
