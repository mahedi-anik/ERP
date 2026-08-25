using FluentValidation;

namespace InventoryManagement.Application.Queries.Transactions.Deposits;

public class GetDepositsTotalQueryValidator : AbstractValidator<GetDepositsTotalQuery>
{
    public GetDepositsTotalQueryValidator() { }
}
